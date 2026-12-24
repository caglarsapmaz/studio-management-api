// CRUD, çakışma ve rapor kurallarını çalışan API üzerinde dener; oluşturduğu kayıtları sonunda siler.
// Kullanım: node scripts/verify-crud.mjs [http://localhost:5050]
import assert from 'node:assert/strict';

const base = process.argv[2] ?? 'http://localhost:5050';
let checks = 0;

async function send(method, path, expected, body) {
  const response = await fetch(`${base}/api/${path}`, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : {},
    body: body && JSON.stringify(body)
  });
  const text = await response.text();
  assert.equal(response.status, expected, `${method} ${path}: ${text}`);
  checks += 1;
  console.log(`PASS: ${method} ${path} -> ${expected}`);
  return text ? JSON.parse(text) : null;
}
const has = (list, id) => list.some((item) => item.id === id);
const report = () => send('GET', 'reports/getCollectionReport', 200);

// Salon, eğitmen, ders türü: ekle, düzenle, boş adı reddet
const created = {};
for (const [path, kind] of [['rooms', 'Room'], ['trainers', 'Trainer'], ['lesson-types', 'LessonType']]) {
  const item = await send('POST', `${path}/create${kind}`, 201, { name: `Test ${kind}` });
  await send('PUT', `${path}/update${kind}/${item.id}`, 200, { name: `Yeni ${kind}` });
  const list = await send('GET', `${path}/get${kind}s`, 200);
  assert.equal(list.find((x) => x.id === item.id).name, `Yeni ${kind}`);
  await send('POST', `${path}/create${kind}`, 400, { name: '   ' });
  await send('PUT', `${path}/update${kind}/999999`, 404, { name: 'Olmayan' });
  await send('DELETE', `${path}/delete${kind}/999999`, 404);
  created[kind] = item.id;
}
await send('PUT', `trainers/updateTrainerFee/${created.Trainer}`, 200, { hourlyFee: 700 });
await send('PUT', `trainers/updateTrainer/${created.Trainer}`, 200, { name: 'Ad Değişti' });
assert.equal((await send('GET', `trainers/getTrainerFee/${created.Trainer}`, 200)).hourlyFee, 700);

// Aynı adlı iki üyeden yalnızca seçilen silinir
const first = await send('POST', 'members/createMember', 201, { name: 'Aynı Ad' });
const second = await send('POST', 'members/createMember', 201, { name: 'Aynı Ad' });

// Üye ad ve soyad ister; eğitmende tek ad yeter. Salon ve ders türünde rakam olabilir ama harf de gerekir.
for (const name of ['a', 'aa', 'string', '12345', 'Ali 123', '!!!!', 'A B', '- -', 'a'.repeat(101)])
  await send('POST', 'members/createMember', 400, { name });
await send('PUT', `members/updateMember/${first.id}`, 400, { name: 'string' });
for (const name of ["Ayşe Nur  O'Neil-Öztürk", 'Aynı Ad']) {
  const saved = await send('PUT', `members/updateMember/${first.id}`, 200, { name });
  assert.equal(saved.name, name.replace('  ', ' '));
}
for (const name of ['123', 'Ece1']) await send('POST', 'trainers/createTrainer', 400, { name });
await send('POST', 'rooms/createRoom', 400, { name: '123' });
await send('POST', 'lesson-types/createLessonType', 400, { name: '!!' });
for (const amount of [-1, 1000001, 10.555])
  await send('PUT', `members/updateMemberDue/${first.id}/2031-01`, 400, { amount, isPaid: false });

// Oturum, katılımcı, çakışma ve bağlı kaydı silme engeli
const sessionBody = {
  date: '2031-01-06', time: '09.00',
  lessonTypeId: created.LessonType, roomId: created.Room, trainerId: created.Trainer
};
const session = await send('POST', 'sessions/createSession', 201, sessionBody);
await send('POST', 'sessions/createSession', 409, sessionBody);
await send('PUT', `sessions/updateSession/${session.id}`, 200, { ...sessionBody, time: '10.30' });
for (const [path, kind] of [['rooms', 'Room'], ['trainers', 'Trainer'], ['lesson-types', 'LessonType']]) {
  const problem = await send('DELETE', `${path}/delete${kind}/${created[kind]}`, 409);
  assert.match(problem.detail, /oturum/);
}
await send('POST', `sessions/addSessionMember/${session.id}/${first.id}`, 201);
await send('POST', `sessions/addSessionMember/${session.id}/${second.id}`, 201);
await send('POST', `sessions/addSessionMember/${session.id}/${first.id}`, 409);
await send('POST', `sessions/addSessionMember/${session.id}/999999`, 404);
await send('DELETE', `sessions/removeSessionMember/${session.id}/${first.id}`, 204);
await send('DELETE', `sessions/removeSessionMember/${session.id}/${first.id}`, 404);
const participants = await send('GET', `sessions/getSessionMembers/${session.id}`, 200);
assert.deepEqual(participants.map((x) => x.id), [second.id]);
await send('GET', `members/getMemberById/${first.id}`, 200);

// Rapor: biri ödenmiş, biri bekleyen iki 1.000 TL'den tahsilata yalnızca 1.000 TL girer
const before = await report();
await send('PUT', `members/updateMemberDue/${first.id}/2031-01`, 200, { amount: 1000, isPaid: true });
await send('PUT', `members/updateMemberDue/${second.id}/2031-01`, 200, { amount: 1000, isPaid: false });
const after = await report();
assert.equal(after.week.amount - before.week.amount, 1000);
assert.equal(after.month.amount - before.month.amount, 1000);
assert.equal(after.pendingAmount - before.pendingAmount, 1000);
assert.ok(after.pending.some((x) => x.memberId === second.id && x.period === '2031-01'));
const paid = await send('GET', `members/getMemberDue/${first.id}/2031-01`, 200);
assert.ok(paid.paidOn);
const empty = await send('GET', 'reports/getCollectionReport?date=2001-05-06', 200);
assert.deepEqual([empty.week.from, empty.week.to, empty.week.amount], ['2001-04-30', '2001-05-06', 0]);
await send('GET', 'reports/getCollectionReport?date=0001-01-01', 200);
await send('GET', 'reports/getCollectionReport?date=9999-12-31', 200);

// Ödenmiş aidat üyenin silinmesini engeller; hatalı aidat silinince engel kalkar
await send('DELETE', `members/deleteMember/${first.id}`, 409);
await send('PUT', `members/updateMemberDue/${first.id}/2031-01`, 200, { amount: 1000, isPaid: false });
assert.equal((await send('GET', `members/getMemberDue/${first.id}/2031-01`, 200)).paidOn, null);
await send('DELETE', `members/deleteMemberDue/${first.id}/2031-01`, 204);
await send('DELETE', `members/deleteMemberDue/${first.id}/2031-01`, 404);
await send('DELETE', `members/deleteMember/${first.id}`, 204);
const members = await send('GET', 'members/getMembers', 200);
assert.ok(!has(members, first.id) && has(members, second.id));

// Temizlik: bekleyen aidatı ve oturum kaydı olan üye de tek işlemde silinir
await send('DELETE', `members/deleteMember/${second.id}`, 204);
assert.equal((await send('GET', `sessions/getSessionMembers/${session.id}`, 200)).length, 0);
await send('DELETE', `sessions/deleteSession/${session.id}`, 204);
await send('GET', `sessions/getSessionById/${session.id}`, 404);
await send('DELETE', `rooms/deleteRoom/${created.Room}`, 204);
await send('DELETE', `trainers/deleteTrainer/${created.Trainer}`, 204);
await send('DELETE', `lesson-types/deleteLessonType/${created.LessonType}`, 204);
assert.deepEqual(await report(), before);
console.log(`SUCCESS: ${checks} istek beklenen yanıtı verdi.`);
