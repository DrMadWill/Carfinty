# Carfinty — Avtosalon İdarəetmə Sistemi

Avtosalonun satış və idarəetmə proseslərini əhatə edən **konsol tətbiqi** (.NET 8, C#).

Sistem salonun inventarını, müştərilərini, satışlarını, ödənişlərini (bank krediti və daxili hissə-hissə ödəniş daxil olmaqla), servis və ehtiyat hissələrini, satıcıların komissiyasını və maliyyə hesabatlarını idarə etmək üçün nəzərdə tutulub.

> **Status:** layihə ilkin mərhələdədir. Biznes analizi sənədi hazırdır (v0.2, qaralama), kod bazası isə hələ skelet səviyyəsindədir.

## Sənədləşmə

Tam biznes analizi sənədi: [docs/Avtosalon_App_Dokumentasiya.md](docs/Avtosalon_App_Dokumentasiya.md)

Sənəddə rollar və icazələr, modullar, satış axını, hesablama düsturları, statuslar və hələ cavablandırılmamış açıq suallar yer alır.

## İstifadəçi rolları

| Rol | Qısa təsvir |
|---|---|
| 👤 **Alıcı** | Kataloqa baxır, test sürüşünə və servisə yazılır, öz alışlarını və ödəniş qrafikini görür, trade-in təklif edir |
| 🧑‍💼 **Satıcı** | Müraciətləri idarə edir, rezerv edir və beh alır, trade-in maşınını qiymətləndirir, satışı rəsmiləşdirir, limitə qədər endirim edir |
| 👑 **Sahib** | Bütün məlumatları, işçiləri, anbarı, servisi, sistem parametrlərini və maliyyə hesabatlarını idarə edir |

Satıcı maşının alış qiymətini, maya dəyərini və mənfəətini görə bilməz.

## Planlaşdırılan modullar

- **Avtomobil inventarı** — yeni və işlənmiş maşınlar, maya dəyəri, statuslar
- **Təchizat və alış** — təchizatçılar, idxal, trade-in ilə alınan maşınlar
- **Müştərilər (CRM)** — müştəri kartı, müraciət mənbəyi, əlaqə tarixçəsi
- **Satış** — müraciət → test sürüşü → təklif → rezerv (beh) → ödəniş → müqavilə → təhvil
- **Ödəniş və maliyyə** — nağd, köçürmə, bank krediti, daxili hissə-hissə ödəniş (annuitet, maks. 60 ay)
- **İşçilər və komissiya** — satıcı mənfəətin 15%-ni alır
- **Sənədləşmə** — müqavilə, qəbz, hesab-faktura, təhvil-təslim aktı
- **Servis və ehtiyat hissələri** — servis yazılışı, görülən işlər, hissələrin anbarı
- **Hesabatlar** — satışlar, mənfəət, performans, borclar və gecikmələr

## Əsas biznes qaydaları

- Rezerv zamanı beh alınır; default rezerv müddəti **7 gündür**. Müştəri imtina etsə, beh salonda qalır.
- Satıcı limitə qədər endirim edə bilər; limiti aşan endirim Sahibin təsdiqini tələb edir.
- Trade-in maşınını Satıcı qiymətləndirir; məbləğ yeni maşının qiymətindən çıxılır və köhnə maşın anbara işlənmiş maşın kimi daxil olur.
- Hissə-hissə ödəniş faizlidir (1–60 ay), faiz dərəcəsi müddətə görə dəyişir, minimum ilkin ödəniş yoxdur; gecikməyə gündəlik faizlə cərimə hesablanır.

```
Maya dəyəri = Alış qiyməti + Əlavə xərclər (+ təmir xərcləri)
Mənfəət     = Satış qiyməti (endirimdən sonra) − Maya dəyəri
Komissiya   = Mənfəət × 15%
Aylıq ödəniş (annuitet): A = P × r / (1 − (1 + r)^(−n))
```

## Layihənin strukturu

```
Carfinty/
├── Carfinty.sln          # Solution faylı
├── Carfinty.csproj       # Konsol layihəsi (net8.0)
├── Program.cs            # Giriş nöqtəsi
├── Controllers/          # Konsol menyuları və axınlar
├── Data/                 # AppDbContext və ilkin (seed) məlumatlar
├── Models/               # Domen modelləri (Identity: User, Role)
├── Extensions/           # Köməkçi extension metodlar
├── Systems/              # Sistem xidmətləri
└── docs/                 # Biznes analizi sənədi
```

## Tələblər

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## İşə salmaq

```bash
dotnet build
```

```bash
dotnet run --project Carfinty.csproj
```

## Növbəti addımlar

1. Açıq sualları cavablandırıb satış modulunu tam bağlamaq
2. İnventar, maliyyə, servis və ehtiyat hissələri modullarını detallandırmaq
3. Hesabatların siyahısını və formatını dəqiqləşdirmək
4. Məlumat modeli (entity-lər və əlaqələr)
5. Konsol menyularının strukturu
6. Kod mərhələsi
