<h1 align="center">StudioManagement API</h1>

<p align="center"><strong>Stüdyonun salonlarını, eğitmenlerini, ders programını, üyelerini ve tahsilatını yöneten Web API.</strong></p>

<p align="center">
  <a href="https://dotnet.microsoft.com/download/dotnet/10.0"><img alt=".NET 10" src="https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img alt="C#" src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white"></a>
  <a href="https://learn.microsoft.com/aspnet/core/web-api/"><img alt="ASP.NET Core Web API" src="https://img.shields.io/badge/ASP.NET_CORE-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="https://www.nuget.org/packages/Swashbuckle.AspNetCore/10.3.1"><img alt="Swagger" src="https://img.shields.io/badge/SWAGGER-85EA2D?style=for-the-badge&logo=swagger&logoColor=black"></a>
  <a href="https://www.npgsql.org"><img alt="PostgreSQL" src="https://img.shields.io/badge/POSTGRESQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white"></a>
  <a href="https://supabase.com/docs/guides/database/connecting-to-postgres"><img alt="Supabase" src="https://img.shields.io/badge/SUPABASE-3FCF8E?style=for-the-badge&logo=supabase&logoColor=white"></a>
  <a href="Dockerfile"><img alt="Docker" src="https://img.shields.io/badge/DOCKER-2496ED?style=for-the-badge&logo=docker&logoColor=white"></a>
  <a href="https://github.com/caglarsapmaz/studio-management-ui"><img alt="React arayüzü" src="https://img.shields.io/badge/REACT_ARAY%C3%9CZ%C3%9C-61DAFB?style=for-the-badge&logo=react&logoColor=black"></a>
</p>

<p align="center"><a href="#türkçe">🇹🇷 Türkçe</a> · <a href="#english">🇬🇧 English</a></p>

İzmir Tınaztepe Üniversitesi Yazılım Mimarisi dersi için hazırlanmış, controller tabanlı bir **.NET 10 Web API**.
Her istek controller → service → repository katmanlarından geçer; veriler Supabase'deki PostgreSQL
veritabanında kalıcı saklanır. Hesap açmadan denemek için bellekteki örnek veriyle de çalışır.

<img width="800" alt="StudioManagement Swagger ekranı" src="docs/swagger.jpg" />

<details>
<summary><b>Bu API'yi kullanan React paneli</b></summary>
<br>
<img width="800" alt="Nova Studio yönetim paneli" src="docs/panel.jpg" />
<p>Arayüz: <a href="https://github.com/caglarsapmaz/studio-management-ui">caglarsapmaz/studio-management-ui</a></p>
</details>

## Türkçe

### Başlangıç reposu ve eklenenler

Proje, dersin [goncakoprulu/studio-management-api](https://github.com/goncakoprulu/studio-management-api)
başlangıç reposundan geliştirildi.

| | Kapsam |
| --- | --- |
| **Hazır gelen** | Katmanlı yapı, listeleme uçları, üye ve oturum ekleme/güncelleme, üye–ders türü kaydı, aidat ve eğitmen ücreti güncelleme, Memory/Postgres seçimi, Docker ve `verify-*.ps1` betikleri |
| **Değiştirilen** | `01_schema.sql` (üye–oturum tablosu, ödeme tarihi, silme izinleri), hata filtresi (409), CORS (`DELETE`), oturum listesinde ad sorgularının istek başına bire indirilmesi |
| **Eklenen** | Salon, eğitmen ve ders türü için ekleme/düzenleme/silme; üye, oturum ve aidat silme; oturum katılımcıları; salon ve eğitmen saat çakışması kontrolü; haftalık/aylık tahsilat raporu; `verify-crud.mjs` testi |

**Alınan kararlar**

- **Bağlı kayıt varken silme engellenir (409).** Oturumu olan salon, eğitmen veya ders türü silinmez; mesaj kaç oturum olduğunu söyler. Kontrol serviste yapılır, veritabanındaki yabancı anahtar son güvencedir.
- **Ödenmiş aidatı olan üye silinmez.** Silinseydi geçmiş tahsilat raporu değişirdi. Hatalı aidat ayrıca silinebilir.
- **Tahsilat ödeme tarihine göre toplanır.** Toplamı `SUM` ile veritabanı hesaplar; bütün aidat satırları API'ye taşınmaz. Bekleyen aidatlar ayrı alanda döner.

### Özellikler

- **Açıklayıcı route'lar:** her adres yaptığı işi söyler, örneğin `getMembers`, `updateTrainerFee/1`. Network panelinde isteğin amacı URL'den okunur.
- **Katmanlı yapı:** HTTP'yi controller, iş kuralını service, veriyi repository üstlenir
- **İki depolama modu:** varsayılan **Memory** (yeniden başlayınca sıfırlanır) ve **PostgreSQL / Supabase** (kalıcı)
- **Swagger** ile her endpoint tarayıcıdan denenebilir; döndürebileceği HTTP kodları (201, 204, 400, 404, 409) orada listelenir (yalnızca Development ortamında)
- **Ad kuralları** (`InputRules`): üye ad ve soyad ister, eğitmen adı yalnızca harf olur, salon ve ders türü en az bir harf içerir
- **Doğrulama ve anlaşılır hatalar:** geçersiz istekler `ProblemDetails` (`title`, `detail`, `errors`) ile 400, bulunamayan kayıt 404, mevcut kayıtlarla çakışan işlem 409 döner
- **İzmir saati:** "bugün" her istekte `Europe/Istanbul` saat dilimine göre hesaplanır
- **Public demo sınırı:** Render gibi ortamlarda yalnızca iki sentetik okuma ucu açıktır
- **Docker** ile root olmayan kullanıcıda çalışan küçük bir çalışma imajı
- **Kilitli paket sürümleri** (`packages.lock.json`) ve PowerShell doğrulama betikleri

### Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (runtime yetmez, SDK gerekir)
- İlk çalıştırmada NuGet paketlerini indirmek için internet bağlantısı
- İsteğe bağlı: Docker (container ve Postgres testleri), kalıcı veri için Supabase projesi

### Kurulum ve çalıştırma

```bash
git clone https://github.com/caglarsapmaz/studio-management-api.git
cd studio-management-api
dotnet restore --locked-mode
dotnet build --no-restore
dotnet run --no-build --launch-profile http
```

Mac / VS Code terminali ve Windows / PowerShell için komutlar aynıdır.

| Adres | |
| --- | --- |
| API | **http://localhost:5050** |
| Swagger | **http://localhost:5050/swagger/index.html** |

Çalışan API'yi `Ctrl+C` ile durdurun. Windows Visual Studio'da .NET 10 destekleyen sürümle
`StudioManagement.csproj` dosyasını açıp `http` profilini seçerek de çalıştırabilirsiniz.
Swagger yalnızca `Development` ortamında açıktır; `http` profili bu ortamı ayarlar.
Yerel örnek HTTP kullanır, HTTPS sertifikası gerektirmez.

### Endpoint'ler

`{id}` sayıdır, `{period}` `yyyy-MM` biçimindedir. Tutarlar TRY, eğitmen ücreti saatliktir.
Tablodaki JSON yanıt örneğidir; listeler kısaltılmıştır.

| UI ekranı | HTTP metodu / route | Service metodu | Örnek yanıt JSON |
| --- | --- | --- | --- |
| HomePage kartları | GET `/api/dashboard/getDashboardSummary` | DashboardService.GetSummary | `{"rooms":3,"members":12,"trainers":4}` |
| ScheduleTable | GET `/api/sessions/getTodaySessions` | SessionService.GetToday | `[{"id":1,"time":"17.00","lesson":"Reformer","room":"Salon 1","trainer":"Ece"}]` |
| Salonlar / oturum seçimi | GET `/api/rooms/getRooms` | RoomService.GetRooms | `[{"id":1,"name":"Salon 1"}]` |
| Eğitmenler / oturum seçimi | GET `/api/trainers/getTrainers` | TrainerService.GetTrainers | `[{"id":1,"name":"Ece"}]` |
| Eğitmen ücreti | GET `/api/trainers/getTrainerFee/{id}`, PUT `/api/trainers/updateTrainerFee/{id}` | TrainerService.GetTrainerFee / UpdateTrainerFee | `{"trainerId":1,"hourlyFee":600,"currency":"TRY"}` |
| Ders türü seçimi | GET `/api/lesson-types/getLessonTypes` | LessonTypeService.GetLessonTypes | `[{"id":1,"name":"Reformer"}]` |
| Ders Programı | GET `/api/sessions/getSessions?date=2026-12-03&roomId=1` | SessionService.GetSessions | `[{"id":1,"date":"2026-12-03","time":"17.00","lessonTypeId":1,"lesson":"Reformer","roomId":1,"room":"Salon 1","trainerId":1,"trainer":"Ece"}]` |
| Oturum detayı / kaydet | GET `/api/sessions/getSessionById/{id}`, PUT `/api/sessions/updateSession/{id}`, POST `/api/sessions/createSession` | SessionService.GetById / Update / Create | `{"id":5,"date":"2026-12-03","time":"19.00","lessonTypeId":1,"lesson":"Reformer","roomId":1,"room":"Salon 1","trainerId":1,"trainer":"Ece"}` |
| Üyeler | GET `/api/members/getMembers` | MemberService.GetMembers | `[{"id":1,"name":"Örnek Üye 01"}]` |
| Üye detayı / kaydet | GET `/api/members/getMemberById/{id}`, PUT `/api/members/updateMember/{id}`, POST `/api/members/createMember` | MemberService.GetById / Update / Create | `{"id":13,"name":"Kurgusal Üye"}` |
| Üyenin dersleri | GET `/api/members/getMemberLessons/{id}`, PUT `/api/members/updateMemberLessons/{id}` | MemberLessonService.GetLessons / UpdateLessons | `{"memberId":1,"lessons":[{"id":1,"name":"Reformer"}]}` |
| Aylık aidat tanımı | GET `/api/members/getMemberMonthlyFee/{id}`, PUT `/api/members/updateMemberMonthlyFee/{id}` | MembershipFeeService.GetMonthlyFee / UpdateMonthlyFee | `{"memberId":1,"monthlyFee":1800,"currency":"TRY"}` |
| Dönem ödeme durumu | GET `/api/members/getMemberDue/{id}/{period}`, PUT `/api/members/updateMemberDue/{id}/{period}` | MembershipFeeService.GetDue / UpdateDue | `{"memberId":1,"period":"2026-12","amount":1800,"isPaid":true,"isRecorded":true,"paidOn":"2026-12-24","currency":"TRY"}` |
| Salon ekle / düzenle / sil | POST `/api/rooms/createRoom`, PUT `/api/rooms/updateRoom/{id}`, DELETE `/api/rooms/deleteRoom/{id}` | RoomService.Create / Update / Delete | `{"id":4,"name":"Salon 4"}` |
| Eğitmen ekle / düzenle / sil | POST `/api/trainers/createTrainer`, PUT `/api/trainers/updateTrainer/{id}`, DELETE `/api/trainers/deleteTrainer/{id}` | TrainerService.Create / Update / Delete | `{"id":5,"name":"Zeynep"}` |
| Ders türü ekle / düzenle / sil | POST `/api/lesson-types/createLessonType`, PUT `/api/lesson-types/updateLessonType/{id}`, DELETE `/api/lesson-types/deleteLessonType/{id}` | LessonTypeService.Create / Update / Delete | `{"id":4,"name":"Barre"}` |
| Üye sil | DELETE `/api/members/deleteMember/{id}` | MemberService.Delete | 204, gövde yok |
| Aidat kaydını sil | DELETE `/api/members/deleteMemberDue/{id}/{period}` | MembershipFeeService.DeleteDue | 204, gövde yok |
| Oturum sil | DELETE `/api/sessions/deleteSession/{id}` | SessionService.Delete | 204, gövde yok |
| Oturum katılımcıları | GET `/api/sessions/getSessionMembers/{id}`, POST `/api/sessions/addSessionMember/{id}/{memberId}`, DELETE `/api/sessions/removeSessionMember/{id}/{memberId}` | SessionService.GetMembers / AddMember / RemoveMember | `[{"id":1,"name":"Örnek Üye 01"}]` |
| Raporlar | GET `/api/reports/getCollectionReport?date=2026-12-24` | ReportService.GetCollectionReport | `{"week":{"from":"2026-12-21","to":"2026-12-27","amount":1800,"count":1},"month":{…},"pendingAmount":1800,"pending":[…],"currency":"TRY"}` |

Bu açıklayıcı yollar API'nin tek geçerli yollarıdır; eski kısa yollar kaldırıldı.
Tarih ve salon filtreleri isteğe bağlıdır; beraber kullanılırsa iki koşul da uygulanır.
`date` İzmir yerel günüdür, UTC zaman damgası değildir. POST işlemleri 201 ve kaydın açıklayıcı
GET yolunu gösteren `Location` başlığını; PUT işlemleri 200 ve güncel DTO'yu; DELETE işlemleri 204 döndürür.

**Swagger'da Request body için yazma örnekleri:**

| İşlem | Gönderilecek JSON |
| --- | --- |
| Oturum POST / PUT | `{"date":"2026-12-03","time":"19.00","lessonTypeId":1,"roomId":1,"trainerId":1}` |
| Üye, salon, eğitmen, ders türü POST / PUT | `{"name":"Kurgusal Ad"}` |
| Üyenin derslerini PUT | `{"lessonTypeIds":[1,3]}` |
| Aylık aidatı PUT | `{"monthlyFee":2200}` |
| Dönem ödemesini PUT | `{"amount":2200,"isPaid":true}` |
| Eğitmen ücretini PUT | `{"hourlyFee":650}` |

Örnek oturum tarihini bugüne uyarlayın. PUT gönderdiğiniz alanları tamamen değiştirir; derslerde
`[]` tüm kayıtları kaldırır. Üyenin dersleri ders türü kayıtlarıdır; belirli bir
oturuma katılım `session_members` tablosunda ayrı tutulur. Yeni üyenin aidatı 0, ders listesi boştur. Aylık aidat tanımı ödeme kaydı
oluşturmaz. Bir dönem henüz kaydedilmediyse GET, aylık tutarı öneri olarak `isPaid:false` ve
`isRecorded:false` ile döndürür. Dönem PUT işlemi tutarı ve ödeme durumunu kaydeder. Sonraki
aylık ücret değişiklikleri kayıtlı dönemleri değiştirmez.

### Teknoloji yığını

| Parça | Seçim |
| --- | --- |
| Dil ve çatı | C#, .NET 10, controller tabanlı ASP.NET Core Web API |
| API belgesi | Swashbuckle.AspNetCore 10.3.1 (Swagger / OpenAPI) |
| Veri erişimi | `IStudioRepository` sözleşmesi; bellek için `MockStudioRepository`, PostgreSQL için Npgsql 10 ile `PostgresStudioRepository` |
| Veritabanı | PostgreSQL / Supabase, `studio` şeması, RLS ve kısıtlı `studio_backend` rolü |
| Gizli ayarlar | `dotnet user-secrets` veya `ConnectionStrings__StudioDatabase` ortam değişkeni |
| Container | Çok aşamalı `Dockerfile`, root olmayan kullanıcı, `PORT` ile dinleme |
| Doğrulama | `scripts/verify-crud.mjs` (Node.js) ve PowerShell test betikleri |

Paket sürümleri ve bağımlılıklar `packages.lock.json` ile kilitlidir.

### Nasıl çalışır

Swagger'da `GET /api/dashboard/getDashboardSummary` → **Try it out** → **Execute** →
**Response body** alanını okuyun:

```json
{"rooms":3,"members":12,"trainers":4}
```

Bu isteğin geçtiği yol:

1. `Controllers/DashboardController.cs` → `GetSummary()`: HTTP isteğini alır, servisi çağırır ve
   `Ok(...)` ile 200 döndürür.
2. `Services/DashboardService.cs` → `GetSummary()`: repository'den gelen koleksiyonların `Count`
   değerlerini hesaplar.
3. `Repositories/IStudioRepository.cs` → `GetRooms()`, `GetMembers()`, `GetTrainers()`: veri erişim
   sözleşmesidir.
4. Çalışan repository: varsayılan `Repositories/MockStudioRepository.cs` koleksiyonları; Postgres
   seçildiğinde `Repositories/PostgresStudioRepository.cs` aynı metotlarla `studio` şemasındaki
   tabloları okur.
5. `DTOs/DashboardSummaryDto.cs`: servis bu DTO'yu oluşturur; yanıtı ASP.NET Core camelCase JSON'a çevirir.

**Bir endpoint'in dosyasını bulmak:** Swagger'da metodu ve adresi bulun, `Controllers/` altında
ilgili `[Route]` satırını açın ve controller'ın kurucusunda adı yazan servise geçin.

| Alan | HTTP giriş noktası | İş kuralının dosyası |
| --- | --- | --- |
| Özet kartları | `DashboardController.cs` | `DashboardService.cs` |
| Salonlar | `RoomsController.cs` | `RoomService.cs` |
| Eğitmenler ve saatlik ücret | `TrainersController.cs` | `TrainerService.cs` |
| Ders türleri | `LessonTypesController.cs` | `LessonTypeService.cs` |
| Ders programı | `SessionsController.cs` | `SessionService.cs` |
| Üye listesi ve üye adı | `MembersController.cs` | `MemberService.cs` |
| Üyenin ders seçimleri | `MembersController.cs` | `MemberLessonService.cs` |
| Aylık aidat ve dönem ödemesi | `MembersController.cs` | `MembershipFeeService.cs` |
| Tahsilat raporu | `ReportsController.cs` | `ReportService.cs` |

Örneğin `PUT /api/trainers/updateTrainerFee/1` için
`TrainersController.UpdateFee → TrainerService.UpdateTrainerFee → IStudioRepository.UpdateTrainer`
yolunu izleyin. Ücretin geçerli olup olmadığını servis kontrol eder; çalışan repository tutarı kaydeder.

**Silme örneği:** `DELETE /api/rooms/deleteRoom/1` →
`RoomsController.Delete → RoomService.Delete → IStudioRepository.CountSessions`. Oturum varsa servis
`ConflictException` fırlatır, `ApiExceptionFilter` bunu 409 ve açıklamaya çevirir. Oturum yoksa
`DeleteRoom` çalışır ve 204 döner.

`Program.cs`, `Storage:Provider` ayarına göre repository'yi kaydeder, CORS'u ve public demo sınırını
ayarlar. Bellek repository'si `Singleton` olduğu için tüm HTTP istekleri aynı veriyi görür; servisler
`Scoped` olduğu için her istekte oluşturulur. Üye ekleyince özetin üye sayısı da artar; sayılar sabit
JSON değildir.

`GET /api/sessions/getTodaySessions` başlangıç yanıtı:

```json
[
  {"id":1,"time":"17.00","lesson":"Reformer","room":"Salon 1","trainer":"Ece"},
  {"id":2,"time":"18.00","lesson":"Mat Pilates","room":"Salon 2","trainer":"Deniz"}
]
```

`SessionService.GetToday()` tarihi her istekte `StudioClock.Today` üzerinden `Europe/Istanbul` saat
dilimiyle bulur. Saat alanı `HH.mm` biçiminde metindir. Ders türü (`LessonType`), tarih/saat ve seçim
kimliklerini tutan oturumdan (`Session`) ayrıdır. Model veri yapısını, DTO JSON sözleşmesini temsil
eder. C# `record` ifadeleri değiştirilemez veri kayıtlarıdır; `with` bir kaydın değiştirilmiş
kopyasını oluşturur.

### React bağlantısı

React arayüzü ayrı [`studio-management-ui`](https://github.com/caglarsapmaz/studio-management-ui)
deposundadır. Vite'ın varsayılan adresi `http://localhost:5173`, `appsettings.json` →
`Cors:AllowedOrigins` içinde izinlidir. Başka bir yerel port kullanıyorsanız yalnızca o origin'i
ekleyip API'yi yeniden başlatın. `127.0.0.1` ile `localhost` farklı origin'lerdir.

```js
const apiUrl = (import.meta.env.VITE_API_URL || "http://localhost:5050").replace(/\/$/, "");
const response = await fetch(`${apiUrl}/api/dashboard/getDashboardSummary`);
if (!response.ok) throw new Error("Özet alınamadı");
const summary = await response.json(); // summary.rooms, summary.members, summary.trainers

const sessionsResponse = await fetch(`${apiUrl}/api/sessions/getTodaySessions`);
if (!sessionsResponse.ok) throw new Error("Oturumlar alınamadı");
const sessions = await sessionsResponse.json(); // id, time, lesson, room, trainer
```

React oda kartı doğrudan **`summary.rooms`** okur: `<div>Oda: {summary.rooms}</div>`. Başlangıçta
`3` görünür. Tablo satırları `session.id`, `session.time`, `session.lesson`, `session.room`,
`session.trainer` alanlarını kullanır; `roomCount` veya `trainerName` gibi alanlar yoktur.
`Toolbar` içindeki `studio.name` yerel kalır. Sidebar, DashboardLayout ve AppFooter için endpoint yoktur.

### Örnek veri ve kalıcılık

Veriyi `Repositories/MockStudioRepository.cs` içinde değiştirin. Üç salon, dört eğitmen, on iki
kurgusal üye, üç ders türü, ders kayıtları ve ödenmiş / ödenmemiş aidat örnekleri hazırdır.
Oturumlar ilk veri oluşturulurken bugün, dün ve yarına göre yerleştirilir. Uygulama günlerce açık
kalırsa bu oturumların tarihleri ilerlemez; yeni gün örneklerini almak için yeniden başlatın.

**Varsayılan Memory modunda yeniden başlatma bütün değişiklikleri sıfırlar.** Postgres modunda
değişiklikler veritabanında kalır. Giriş sistemi ve gerçek ödeme entegrasyonu yoktur. Public demo
yalnızca sentetik Memory verisi kullanır; bu modda bugünkü örnek oturumların günü her okumada güncellenir.

<details>
<summary><b>Supabase PostgreSQL ile kalıcı veri (veritabanı kurulumu)</b></summary>
<br>

SQL dosyaları mevcut C# modellerinden
türetilmiştir; daha önce var olan bir Supabase şeması varsayılmaz.

| Model | `studio` tablosu ve sütunları |
| --- | --- |
| Room | `rooms(id, name)` |
| Trainer | `trainers(id, name, hourly_fee)` |
| LessonType | `lesson_types(id, name)` |
| Session | `sessions(id, session_date, start_time, lesson_type_id, room_id, trainer_id)` |
| Member | `members(id, name, monthly_fee)` |
| Enrollment | `enrollments(member_id, lesson_type_id)` |
| Üye–oturum kaydı | `session_members(session_id, member_id)` |
| MembershipDue | `membership_dues(member_id, period, amount, is_paid, paid_on)` |

DTO'daki `lesson`, `room`, `trainer` ilgili kimliklerden okunur; `currency` servisin `TRY` değeridir,
`isRecorded` dönem kaydının varlığından hesaplanır. JSON saat metni SQL `time` alanına çevrilir.
Üye ve oturum kimliklerini DB üretir.

1. Ayrılmış boş bir Supabase ders projesinde **SQL Editor** açın; yönetici (`postgres`) rolüyle önce
   `database/01_schema.sql`, sonra `database/02_seed.sql` içeriğini çalıştırın. İlk dosya `studio`
   şemasını, sekiz tabloyu, ilişkileri, RLS ve `studio_backend` rolünü oluşturur. İsimler zaten varsa
   hata verir; mevcut şemayı silmeyin. İkinci dosya yalnızca sentetik veri ekler ve tekrar
   çalıştırıldığında mevcut kayıtları ezmez. Tarihler ilk seed gününe göredir.
2. `studio_backend` için özel bir yönetici oturumunda güçlü bir parola atayın:
   `ALTER ROLE studio_backend PASSWORD '<yalnızca sizin belirlediğiniz parola>';`.
   Gerçek parolayı proje dosyasına veya paylaşılacak SQL'e kaydetmeyin.
3. Supabase **Connect** panelinden host, port ve database bilgisini alın. Direct bağlantıda kullanıcı
   `studio_backend`; IPv4 gereken ortamda **Session pooler** kullanıcı adı
   `studio_backend.<project-ref>` olur. Pooler host ve portunu panelden aynen alın; varsaymayın.
4. Bağlantıyı yalnızca backend user-secrets'e kaydedin (proje klasöründe):

```bash
dotnet user-secrets set "ConnectionStrings:StudioDatabase" "Host=<host>;Port=<port>;Database=postgres;Username=<backend-kullanici>;Password=<parola>;SSL Mode=VerifyFull;Timeout=15"
# Her çalıştırmada Postgres seçilsin:
dotnet user-secrets set "Storage:Provider" "Postgres"
```

Sertifika doğrulaması için Supabase'in sağladığı CA gerekirse bağlantıya
`Root Certificate=<yerel-sertifika-yolu>` ekleyin; doğrulamayı kapatmayın. Alternatif ortam
değişkeninin tam adı **`ConnectionStrings__StudioDatabase`**. Bağlantı dizesi `appsettings.json` ve
komut satırından okunmaz. User-secrets yalnızca Development ortamında okunur; ortam değişkeni önceliklidir.

Postgres moduyla başlatmak için Windows PowerShell:

```powershell
$env:Storage__Provider = "Postgres"
dotnet run --launch-profile http
```

Mac terminali:

```bash
Storage__Provider=Postgres dotnet run --launch-profile http
```

DB seçilmiş ama bağlantı eksik/bozuk, sunucu ulaşılamaz veya şema eksikse uygulama anlaşılır hatayla
durur; sessizce Memory moduna dönmez. `studio` şemasını Supabase Data API exposed schemas listesine
eklemeyin. Backend rolü tablo sahibi veya RLS bypass rolü değildir; yalnızca repository'nin
gerektirdiği okuma/yazma yetkilerine sahiptir. `anon`, `authenticated` ve `service_role` için bu
şemanın erişimi kaldırılır. React'e DB parolası, bağlantı dizesi veya `service_role` anahtarı verilmez.

**Kalıcılığı gösterme:** Swagger ile POST `/api/members/createMember`, gövde
`{"name":"Kalici Ornek Uye"}` gönderin. Dönen `id` ile GET `/api/members/getMemberById/{id}` okuyun.
API'yi `Ctrl+C` ile kapatın, aynı Postgres ayarıyla yeniden başlatıp aynı GET'i çağırın: kayıt
durmalıdır. Seed'i yeniden çalıştırmak gerekmez. Memory'ye dönmek için Windows'ta
`$env:Storage__Provider="Memory"`, Mac'te `Storage__Provider=Memory dotnet run --launch-profile http`
kullanın.

</details>

<details>
<summary><b>Render public sınıf demosu ve Docker</b></summary>
<br>

Repo kökündeki çok aşamalı `Dockerfile`, .NET 10 ile derleyip ASP.NET runtime imajında root olmayan
kullanıcıyla çalıştırır. `PORT` okunur ve `http://0.0.0.0:<PORT>` dinlenir. Varsayılan container portu `10000`.

Render'da **New → Web Service → Docker** seçildiğinde:

| Ayar | Değer |
| --- | --- |
| Root Directory / Docker Build Context | `StudioManagement.csproj` bulunan repo kökü (`.`) |
| Dockerfile Path | `./Dockerfile` |
| Docker Command | Boş bırakın; Dockerfile ENTRYPOINT kullanılır |
| Health Check Path | `/api/dashboard/getDashboardSummary` |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Storage__Provider` | `Memory` |
| `Demo__Public` | `true` |
| `PORT` | Render'ın verdiği değer; varsayılan `10000` |
| `AllowedHosts` | Dockerfile varsayılanı `*`; istenirse gerçek API hostname'i |
| `Cors__AllowedOrigins__0` | Gerçek React frontend origin'i, ör. `https://panel.example.com` |
| `Cors__AllowedOrigins__1` | Yalnızca gerekiyorsa ikinci frontend origin'i |

Origin'de path veya sonda `/` kullanmayın. İlk CORS girdisini değiştirince varsayılan localhost
girdisi de değiştirilir. CORS erişim yetkilendirmesi değildir. Sunucu tarafında yalnızca şu iki
sentetik okuma işlemi açıktır:

```text
GET /api/dashboard/getDashboardSummary
GET /api/sessions/getTodaySessions
```

Bu yollar için GET'e yönelik CORS preflight OPTIONS desteklenir. Üyeler, aidat, ücret, diğer
listeler, bütün yazma metotları ve Swagger public ortamda **404** döner. Development dışındaki
ortamlar, Render (`RENDER=true`) veya container her zaman public sınırı uygular; `Demo__Public=false`
bu sınırı kaldırmaz. Public + Postgres seçimi başlangıçta reddedilir; public demo kalıcı/özel
veritabanını okuyamaz. Tam yönetici API'si yerel Development içindir.

Vite projesinde:

```dotenv
VITE_API_URL=https://<servis-adiniz>.onrender.com
```

Vite'ı yeniden başlatın veya canlı frontend'i yeniden derleyin; `VITE_` ayarları istemciye açıktır,
yalnızca API adresini koyun. Dağıtımdan sonra canlı GET doğrulaması:

```bash
curl https://<servis-adiniz>.onrender.com/api/dashboard/getDashboardSummary
curl https://<servis-adiniz>.onrender.com/api/sessions/getTodaySessions
```

İlk yanıt `{"rooms":3,"members":12,"trainers":4}` olmalı; ikinci yanıtta `id,time,lesson,room,trainer`
alanları görülmeli. `/api/members/getMembers` ise 404 dönmeli. Render'a henüz deploy yapılmadı.

Yerel container kontrolü (Docker kuruluysa):

```bash
docker build -t studio-management-api .
docker run --rm -p 5052:10000 -e Cors__AllowedOrigins__0=http://localhost:5173 studio-management-api
```

Container adresi `http://localhost:5052/api/dashboard/getDashboardSummary`; burada Swagger kapalıdır.
Yerel Swagger için yukarıdaki `dotnet run` komutunu kullanın.

</details>

### Sık takılınan yerler

| Belirti | Çözüm |
| --- | --- |
| `dotnet` bulunamıyor | Runtime yerine **SDK 10** kurun, terminali yeniden açın |
| 5050 kullanımda | Önce açık olan API'yi durdurun; aynı projeyi iki kez başlatmayın |
| Swagger 404 | `--launch-profile http` ile Development ortamında çalıştırın |
| React ağ hatası | API'nin açık olduğunu, portu ve CORS origin'ini kontrol edin |
| 400 | `title`, `detail` veya `errors` alanını okuyun. Saat `17.00`, tarih `yyyy-MM-dd`, dönem `yyyy-MM` olmalı. Para JSON sayısıdır (`725.50`); negatif değer, eksik alan, iki basamaktan fazla kuruş ve geçersiz seçim reddedilir |
| 404 | URL'deki kayıt bulunamadı (yazma gövdesindeki geçersiz seçim ise 400 döner) |

Oturum süresi ve kapasite modellenmedi; çakışma aynı başlangıç saatine göre kontrol edilir.

### Doğrulama betikleri

API çalışırken CRUD, 400/404/409 yanıtları ve rapor hesabı şu komutla denenir (Node.js yeterlidir).
Betik kendi oluşturduğu kayıtları sonunda siler:

```bash
node scripts/verify-crud.mjs http://localhost:5050
```

Windows'ta API'yi temiz başlangıç verisiyle çalıştırdıktan sonra ikinci terminalde:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/verify-api.ps1
```

Testi temiz Memory başlangıcında çalıştırın; bitince API'yi yeniden başlatın. Postgres modunda aynı
test kalıcı değişiklik yapar; yalnızca geçici test DB'si kullanın. Mac'te PowerShell 7 kuruluysa
`pwsh -File scripts/verify-api.ps1` kullanılabilir; API'yi çalıştırmak için PowerShell gerekmez.

```powershell
# Docker ile geçici PostgreSQL 17 oluşturur, test edip kaldırır; Supabase'e bağlanmaz.
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/verify-postgres.ps1
# Public container çalışırken (yukarıdaki localhost CORS ayarıyla):
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/verify-public.ps1 -BaseUrl http://localhost:5052 -Origin http://localhost:5173
```

Test PostgreSQL'i yalnızca `127.0.0.1:55439` üzerinde geçici/parolasız açar; bu ayar canlı kurulum
için kullanılmaz. Test API portu `5053`.

### Proje yapısı

```
studio-management-api/
├── Program.cs                  # Servisler, repository seçimi, CORS, public demo sınırı
├── StudioManagement.csproj     # .NET 10 projesi ve paketler
├── packages.lock.json          # Kilitli paket sürümleri
├── appsettings.json            # Storage, Demo ve CORS ayarları
├── Dockerfile                  # Çok aşamalı container imajı
├── Controllers/                # HTTP giriş noktaları, hata filtresi ve Swagger yanıt kodları
├── Services/                   # İş kuralları (Dashboard, Session, Room, Trainer, LessonType,
│                               #   Member, MemberLesson, MembershipFee, Report), StudioClock, InputRules
├── Repositories/               # IStudioRepository, Mock (bellek) ve Postgres uygulamaları
├── Models/                     # Veri kayıtları
├── DTOs/                       # JSON istek ve yanıt sözleşmeleri
├── database/                   # 01_schema.sql, 02_seed.sql
├── scripts/                    # verify-crud (Node.js); verify-api, verify-postgres, verify-public (PowerShell)
└── docs/                       # README görselleri
```

**Kurulum referansları:** [Render Web Services](https://render.com/docs/web-services) ·
[Supabase bağlantıları](https://supabase.com/docs/guides/database/connecting-to-postgres) ·
[Npgsql veri erişimi](https://www.npgsql.org/doc/basic-usage.html) ·
[Swashbuckle.AspNetCore 10.3.1](https://www.nuget.org/packages/Swashbuckle.AspNetCore/10.3.1)

---

## English

**A Web API that manages a studio's rooms, trainers, class schedule, members and collections.**
Built for the Software Architecture course at İzmir Tınaztepe University on top of the
[course starter](https://github.com/goncakoprulu/studio-management-api). Every request goes through the
controller → service → repository layers and data is stored in PostgreSQL on Supabase. It can also run
on in-memory sample data without an account.

**Added to the starter:** full CRUD for rooms, trainers and lesson types; deleting members, sessions
and dues; session participants; room and trainer time conflict check; weekly and monthly collection
report; 409 responses that explain why a record cannot be deleted.

### Features

- **Descriptive routes:** every URL names its action, e.g. `getMembers`, `updateTrainerFee/1`
- **Layered design:** controllers handle HTTP, services hold the rules, repositories own the data
- **Two storage modes:** in-memory by default (resets on restart) and persistent **PostgreSQL / Supabase**
- **Swagger** to try every endpoint in the browser, with its possible status codes listed (Development only)
- **Name rules** (`InputRules`): members need first and last name, trainer names are letters only, rooms and lesson types need a letter
- **Validation** with `ProblemDetails` errors (`title`, `detail`, `errors`)
- **Public demo limit:** only two synthetic read endpoints are exposed on hosts like Render
- **Docker** image that runs as a non-root user

### Run

```bash
git clone https://github.com/caglarsapmaz/studio-management-api.git
cd studio-management-api
dotnet restore --locked-mode
dotnet build --no-restore
dotnet run --no-build --launch-profile http
```

API: **http://localhost:5050** · Swagger: **http://localhost:5050/swagger/index.html**.
Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

### Endpoints

| Area | Routes |
| --- | --- |
| Dashboard | GET `/api/dashboard/getDashboardSummary` |
| Sessions | GET `getTodaySessions`, `getSessions?date&roomId`, `getSessionById/{id}` · POST `createSession` · PUT `updateSession/{id}` under `/api/sessions` |
| Rooms | GET `/api/rooms/getRooms` |
| Lesson types | GET `/api/lesson-types/getLessonTypes` |
| Trainers | GET `getTrainers`, `getTrainerFee/{id}` · PUT `updateTrainerFee/{id}` under `/api/trainers` |
| Members | GET `getMembers`, `getMemberById/{id}` · POST `createMember` · PUT `updateMember/{id}` under `/api/members` |
| Member lessons | GET `getMemberLessons/{id}` · PUT `updateMemberLessons/{id}` under `/api/members` |
| Fees and dues | GET `getMemberMonthlyFee/{id}`, `getMemberDue/{id}/{yyyy-MM}` · PUT `updateMemberMonthlyFee/{id}`, `updateMemberDue/{id}/{yyyy-MM}` under `/api/members` |

The Turkish section above has sample JSON for every endpoint and the write payloads.

### How it works

A request such as `GET /api/dashboard/getDashboardSummary` enters `DashboardController`, which calls
`DashboardService`; the service reads collections through `IStudioRepository` and returns a DTO that
ASP.NET Core serializes as camelCase JSON. `Program.cs` picks `MockStudioRepository` or
`PostgresStudioRepository` from the `Storage:Provider` setting. "Today" is computed per request in the
`Europe/Istanbul` time zone. The React UI lives in
[studio-management-ui](https://github.com/caglarsapmaz/studio-management-ui) and is allowed by CORS on
`http://localhost:5173`.

<p align="center"><sub><b>Çağlar Sapmaz</b> · <a href="https://github.com/caglarsapmaz">github.com/caglarsapmaz</a></sub></p>
