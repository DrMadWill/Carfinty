# Carfinty — Modellərin Sənədi

> **Versiya:** 0.1 (qaralama)
> **Tarix:** 19.12.2026
> **Əsas:** [Biznes Analizi Sənədi](Avtosalon_App_Dokumentasiya.md) v0.2 və hazırkı kod

Bu sənəd sistemin bütün məlumat modellərini bir yerdə toplayır: kodda artıq yazılmış modelləri olduğu kimi, hələ yazılmamış modelləri isə təklif kimi təsvir edir.

**İşarələr**

| İşarə | Mənası |
|---|---|
| ✅ | Kodda var; sahələr koddakı ilə eynidir |
| 📝 | Planlaşdırılır; sahələr təklifdir və dəyişə bilər |

---

## Mündəricat

1. [Ümumi xəritə](#1-ümumi-xəritə)
2. [Identity](#2-identity)
3. [Maşınlar](#3-maşınlar)
4. [Rezerv](#4-rezerv)
5. [Satış](#5-satış)
6. [Ödəniş və maliyyə](#6-ödəniş-və-maliyyə)
7. [Müştərilər (CRM)](#7-müştərilər-crm)
8. [Təchizat](#8-təchizat)
9. [Servis və ehtiyat hissələri](#9-servis-və-ehtiyat-hissələri)
10. [Sənədləşmə](#10-sənədləşmə)
11. [Sistem parametrləri](#11-sistem-parametrləri)
12. [Enum-lar](#12-enum-lar)
13. [Hesablanan dəyərlər](#13-hesablanan-dəyərlər)
14. [Açıq məqamlar](#14-açıq-məqamlar)

---

## 1. Ümumi xəritə

### 1.1. Modellərin siyahısı

| Modul | Model | Vəziyyət | Qovluq |
|---|---|:---:|---|
| Identity | `Role` | ✅ | `Models/Identity` |
| Identity | `User` | ✅ | `Models/Identity` |
| Maşınlar | `Brand` | ✅ | `Models/Products/Cars` |
| Maşınlar | `CarVariant` | ✅ | `Models/Products/Cars` |
| Maşınlar | `Car` | ✅ | `Models/Products/Cars` |
| Rezerv | `Reservation` | ✅ | `Models/Reservations` |
| Satış | `Inquiry` | 📝 | `Models/Sales` |
| Satış | `TestDrive` | 📝 | `Models/Sales` |
| Satış | `Sale` | 📝 | `Models/Sales` |
| Satış | `TradeIn` | 📝 | `Models/Sales` |
| Ödəniş | `Payment` | 📝 | `Models/Payments` |
| Ödəniş | `InstallmentPlan` | 📝 | `Models/Payments` |
| Ödəniş | `InstallmentItem` | 📝 | `Models/Payments` |
| Ödəniş | `BankLoanApplication` | 📝 | `Models/Payments` |
| CRM | `CustomerCard` | 📝 | `Models/Customers` |
| CRM | `ContactLog` | 📝 | `Models/Customers` |
| Təchizat | `Supplier` | 📝 | `Models/Suppliers` |
| Servis | `ServiceAppointment` | 📝 | `Models/Services` |
| Servis | `ServiceRecord` | 📝 | `Models/Services` |
| Servis | `SparePart` | 📝 | `Models/Services` |
| Servis | `ServicePartUsage` | 📝 | `Models/Services` |
| Sənədləşmə | `Document` | 📝 | `Models/Documents` |
| Parametrlər | `SystemSettings` | 📝 | `Models/Settings` |
| Parametrlər | `InterestRate` | 📝 | `Models/Settings` |
| Parametrlər | `Branch` | 📝 | `Models/Settings` |

Planlaşdırılan modellərin qovluq adları təklifdir.

### 1.2. Əlaqələr

```mermaid
erDiagram
    Role ||--o{ User : "rolu"
    Brand ||--o{ CarVariant : "markası"
    CarVariant ||--o{ Car : "şablonu"
    Car ||--o{ Reservation : "rezerv olunur"
    User ||--o{ Reservation : "alıcı / satıcı"
    Car ||--o{ Sale : "satılır"
    User ||--o{ Sale : "alıcı / satıcı"
    Reservation |o--o| Sale : "satışa çevrilir"
    Sale ||--o{ Payment : "ödənişlər"
    Sale ||--o| InstallmentPlan : "hissə-hissə"
    InstallmentPlan ||--o{ InstallmentItem : "qrafik"
    Sale ||--o| BankLoanApplication : "bank krediti"
    Sale ||--o| TradeIn : "köhnə maşın"
    TradeIn ||--|| Car : "anbara düşür"
    Car ||--o{ TestDrive : "sınaq"
    User ||--o| CustomerCard : "müştəri kartı"
    CustomerCard ||--o{ ContactLog : "əlaqə tarixçəsi"
    Supplier ||--o{ Car : "təchiz edir"
    Car ||--o{ ServiceAppointment : "servisə yazılır"
    ServiceAppointment ||--o| ServiceRecord : "görülən iş"
    ServiceRecord ||--o{ ServicePartUsage : "işlənən hissə"
    SparePart ||--o{ ServicePartUsage : "hissə"
    Sale ||--o{ Document : "sənədlər"
```

### 1.3. Ümumi qaydalar

- **Açar sahələr.** Hər modelin `Id` sahəsi var. Başqa modelə istinad `XxxId` adlı sahə ilə verilir (məsələn `Car.CarVariantId`).
- **Naviqasiya property-ləri.** Əlaqəli obyektin özü də saxlanıla bilər (məsələn `Car.CarVariant`). Layihədə EF Core yoxdur, ona görə bu property-lər avtomatik dolmur — seed və ya controller onları əl ilə mənimsətməlidir.
- **Pul sahələri** `decimal` tipindədir.
- **Saxlanma.** Bütün məlumat `AppDbContext`-dəki `List<T>` siyahılarında, yaddaşda saxlanır.

---

## 2. Identity

### 2.1. `Role` ✅

Sistemdəki rol. Sənəddə rollar Alıcı, Satıcı, Sahib adlanır; kodda `Buyer`, `Seller`, `Admin`.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `Name` | `string` | Rolun adı |

Sabitlər: `Role.Admin`, `Role.Seller`, `Role.Buyer`. `Role.GetAllRoles()` üçünü siyahı kimi qaytarır.

### 2.2. `User` ✅

Sistemə daxil olan hər kəs: alıcı, satıcı və ya sahib.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `FullName` | `string` | Ad və soyad |
| `Email` | `string` | Login üçün istifadə olunur |
| `PhoneNumber` | `string` | Telefon |
| `Password` | `string` | Parol (tədris məqsədilə açıq mətn) |
| `RoleId` | `int` | → `Role` |

---

## 3. Maşınlar

Maşın məlumatı üç səviyyəyə bölünür:

```
Brand (Opel)  →  CarVariant (Astra J 1.3 CDI)  →  Car (VIN-i olan konkret maşın)
```

Eyni variantdan olan 10 maşının mühərriki, kuzovu və imkanları eynidir, ona görə bu məlumat bir dəfə `CarVariant`-da saxlanır. `Car`-da yalnız həmin nüsxəyə aid olanlar qalır: VIN, rəng, il, qiymət, status.

### 3.1. `Brand` ✅

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `Name` | `string` | Markanın adı, məsələn "BMW" |

### 3.2. `CarVariant` ✅

Maşının şablonu: bir modelin konkret mühərrik və komplektasiya ilə variantı.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `BrandId` | `int` | → `Brand` |
| `Brand` | `Brand?` | Naviqasiya property-si |
| `Model` | `string` | Model adı, məsələn "Astra" |
| `Generation` | `string` | Nəsil, məsələn "J" |
| `Trim` | `string` | Komplektasiya, məsələn "Cosmo" |
| `BodyType` | `BodyType` | Kuzov tipi |
| `SeatCount` | `int` | Oturacaq sayı |
| `DoorCount` | `int` | Qapı sayı |
| `Engine` | `string` | Mühərrikin adı, məsələn "1.3 CDI" |
| `FuelType` | `FuelType` | Yanacaq tipi |
| `EngineVolume` | `double` | Mühərrik həcmi, litr (elektrikdə 0) |
| `HorsePower` | `int` | At gücü |
| `Transmission` | `Transmission` | Sürətlər qutusu |
| `Drivetrain` | `Drivetrain` | Ötürücü |
| `Features` | `List<CarFeature>` | Standart imkanlar |

Metodlar: `HasFeature(CarFeature)` imkanın olub-olmadığını yoxlayır; `ToString()` "Opel Astra J 1.3 CDI" formatında ad qaytarır.

### 3.3. `Car` ✅

Anbardakı konkret maşın.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `Vin` | `string` | VIN kod (17 simvol) |
| `CarVariantId` | `int` | → `CarVariant` |
| `CarVariant` | `CarVariant?` | Naviqasiya property-si |
| `Year` | `int` | İstehsal ili |
| `Color` | `string` | Rəng |
| `Description` | `string` | Sərbəst təsvir |
| `PurchasePrice` | `decimal` | Alış qiyməti |
| `ExtraCosts` | `decimal` | Əlavə xərclər (nəqliyyat, gömrük) |
| `SalePrice` | `decimal` | Satış qiyməti |
| `Status` | `CarStatus` | Maşının statusu |
| `IsUsed` | `bool` | İşlənmişdir? |

Yalnız işlənmiş maşınlar üçün:

| Property | Tip | İzah |
|---|---|---|
| `Mileage` | `int` | Yürüş, km |
| `PreviousOwnersCount` | `int` | Əvvəlki sahiblərin sayı |
| `AccidentHistory` | `string` | Qəza tarixçəsi |
| `ConditionScore` | `int` | Texniki vəziyyət, 1–10 |
| `RepairCost` | `decimal` | Satışdan əvvəlki təmir xərci |

Hesablanan: `CostPrice` (maya dəyəri) = `PurchasePrice + ExtraCosts + RepairCost`.

> **İcazə qaydası.** `PurchasePrice`, `ExtraCosts`, `RepairCost` və `CostPrice` yalnız Sahibə göstərilir. Alıcı və Satıcı yalnız `SalePrice`-ı görür.

Planlaşdırılan əlavələr 📝:

| Property | Tip | Nə vaxt lazım olacaq |
|---|---|---|
| `IsPledged` | `bool` | Hissə-hissə satışda maşın "girovda" olanda |
| `InService` | `bool` | Maşın servisdə olanda |
| `SupplierId` | `int?` | Təchizat modulu yazılanda |
| `BranchId` | `int` | İkinci filial açılanda |

---

## 4. Rezerv

### 4.1. `Reservation` ✅

Alıcı beh verib maşını müəyyən müddətə saxlatdırır. Rezerv müddətində maşın başqasına satıla bilməz.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `long` | Açar |
| `CarId` | `int` | → `Car` |
| `BuyerId` | `int` | → `User` (alıcı) |
| `SellerId` | `int` | → `User` (behi qəbul edən satıcı) |
| `DepositAmount` | `decimal` | Beh məbləği |
| `StartDate` | `DateTime` | Rezervin başlanğıcı |
| `ExpireDate` | `DateTime` | Bitmə tarixi (default: başlanğıc + 7 gün) |
| `CreateAt` | `DateTime` | Qeydin yaradılma vaxtı |

Planlaşdırılan əlavə 📝: `Status` (`ReservationStatus`). Onsuz rezervin aktiv, tamamlanmış və ya ləğv edilmiş olduğunu ayırmaq mümkün deyil.

**Qaydalar**

- Rezerv yarananda `Car.Status` → `Reserved`.
- Müştəri imtina edəndə beh salonun gəliri olur, `Car.Status` → `InShowroom`.
- Satış baş tutanda beh ümumi məbləğdən çıxılır.

---

## 5. Satış

### 5.1. `Inquiry` 📝

Müştərinin maşınla bağlı ilk müraciəti; satış axınının başlanğıcı.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `BuyerId` | `int` | → `User` |
| `CarId` | `int?` | → `Car` (konkret maşın seçilibsə) |
| `SellerId` | `int?` | → `User` (müraciəti götürən satıcı) |
| `Source` | `LeadSource` | Müraciət mənbəyi |
| `Note` | `string` | Qeyd |
| `CreatedAt` | `DateTime` | Yaradılma vaxtı |

### 5.2. `TestDrive` 📝

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `CarId` | `int` | → `Car` |
| `BuyerId` | `int` | → `User` |
| `SellerId` | `int?` | → `User` |
| `ScheduledAt` | `DateTime` | Təyin olunan vaxt |
| `IsCompleted` | `bool` | Baş tutub? |
| `Note` | `string` | Qeyd |

### 5.3. `Sale` 📝

Sistemin mərkəzi modeli: bir maşının bir alıcıya satışı.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `CarId` | `int` | → `Car` |
| `BuyerId` | `int` | → `User` |
| `SellerId` | `int` | → `User` |
| `ReservationId` | `long?` | → `Reservation` (rezervdən keçibsə) |
| `Price` | `decimal` | Satış anındakı qiymət |
| `DiscountAmount` | `decimal` | Endirim məbləği |
| `DiscountApprovedById` | `int?` | → `User` (limiti aşan endirimi təsdiqləyən Sahib) |
| `PaymentType` | `PaymentType` | Ödəniş növü |
| `Status` | `SaleStatus` | Satışın statusu |
| `CreatedAt` | `DateTime` | Yaradılma vaxtı |
| `DeliveredAt` | `DateTime?` | Təhvil tarixi |

> `Price` ayrıca saxlanır, çünki `Car.SalePrice` sonradan dəyişə bilər, satışın məbləği isə dəyişməməlidir.

Hesablanan dəyərlər: yekun qiymət, mənfəət, komissiya, xalis mənfəət (bax: [13](#13-hesablanan-dəyərlər)).

### 5.4. `TradeIn` 📝

Müştərinin əvəzinə verdiyi köhnə maşın.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `SaleId` | `int` | → `Sale` |
| `AppraisedAmount` | `decimal` | Qiymətləndirmə məbləği |
| `AppraisedById` | `int` | → `User` (qiymətləndirən satıcı) |
| `CarId` | `int` | → `Car` (anbara əlavə olunan işlənmiş maşın) |
| `CreatedAt` | `DateTime` | Yaradılma vaxtı |

**Qayda.** Qiymətləndirmə məbləği yeni maşının qiymətindən çıxılır. Köhnə maşın anbara `IsUsed = true` və `PurchasePrice = AppraisedAmount` ilə daxil olur.

---

## 6. Ödəniş və maliyyə

### 6.1. `Payment` 📝

Salona faktiki daxil olan hər bir ödəniş: beh, tam ödəniş, ilkin ödəniş, aylıq ödəniş, bankdan gələn məbləğ.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `SaleId` | `int` | → `Sale` |
| `InstallmentItemId` | `int?` | → `InstallmentItem` (aylıq ödənişdirsə) |
| `Amount` | `decimal` | Məbləğ |
| `Type` | `PaymentType` | Nağd, köçürmə və s. |
| `PaidAt` | `DateTime` | Ödəniş vaxtı |
| `Note` | `string` | Qeyd |

### 6.2. `InstallmentPlan` 📝

Daxili hissə-hissə ödənişin şərtləri.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `SaleId` | `int` | → `Sale` |
| `DownPayment` | `decimal` | İlkin ödəniş (0 ola bilər) |
| `Principal` | `decimal` | Qalan borc (qiymət − ilkin ödəniş) |
| `Months` | `int` | Müddət, 1–60 ay |
| `AnnualRate` | `decimal` | İllik faiz, müddətə görə cədvəldən |
| `MonthlyPayment` | `decimal` | Aylıq ödəniş (annuitet) |
| `StartDate` | `DateTime` | Başlanğıc tarixi |

### 6.3. `InstallmentItem` 📝

Ödəniş qrafikinin bir sətri (bir ay).

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `InstallmentPlanId` | `int` | → `InstallmentPlan` |
| `Number` | `int` | Ayın sıra nömrəsi |
| `DueDate` | `DateTime` | Son ödəniş tarixi |
| `Amount` | `decimal` | Ödənilməli məbləğ |
| `PaidDate` | `DateTime?` | Ödənildiyi tarix (ödənilməyibsə boş) |
| `PenaltyAmount` | `decimal` | Hesablanmış gecikmə cəriməsi |

### 6.4. `BankLoanApplication` 📝

Bank krediti ilə satışda salon vasitəçidir; müraciətin gedişi burada izlənir.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `SaleId` | `int` | → `Sale` |
| `BankName` | `string` | Bankın adı |
| `RequestedAmount` | `decimal` | İstənilən məbləğ |
| `ReceivedAmount` | `decimal` | Bankdan daxil olan məbləğ |
| `Status` | `LoanStatus` | Müraciətin statusu |
| `SentAt` | `DateTime` | Göndərilmə tarixi |
| `DecidedAt` | `DateTime?` | Bankın qərar tarixi |

---

## 7. Müştərilər (CRM)

### 7.1. `CustomerCard` 📝

Alıcının `User` qeydinə əlavə olunan satış məlumatı.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `UserId` | `int` | → `User` |
| `Budget` | `decimal` | Büdcə |
| `InterestedIn` | `string` | Maraqlandığı maşınlar |
| `Source` | `LeadSource` | İlk müraciət mənbəyi |
| `NextContactDate` | `DateTime?` | Növbəti əlaqə xatırlatması |

### 7.2. `ContactLog` 📝

Müştəri ilə hər bir əlaqənin qeydi.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `CustomerCardId` | `int` | → `CustomerCard` |
| `SellerId` | `int` | → `User` |
| `ContactedAt` | `DateTime` | Əlaqə vaxtı |
| `Note` | `string` | Nə danışıldı |

---

## 8. Təchizat

### 8.1. `Supplier` 📝

Maşınların alındığı təchizatçı, distribyutor və ya idxalçı.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `Name` | `string` | Ad |
| `Phone` | `string` | Telefon |
| `Country` | `string` | Ölkə |

Trade-in ilə alınan maşınların təchizatçısı yoxdur; onların mənbəyi `TradeIn` qeydidir.

---

## 9. Servis və ehtiyat hissələri

Servisi və hissələri Sahib idarə edir. Maşının servis tarixçəsi təhvildən sonra başlayır.

### 9.1. `ServiceAppointment` 📝

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `CarId` | `int` | → `Car` |
| `OwnerId` | `int` | → `User` (maşının sahibi olan alıcı) |
| `ScheduledAt` | `DateTime` | Yazılış vaxtı |
| `Problem` | `string` | Müştərinin şikayəti |
| `Status` | `ServiceStatus` | Yazılışın statusu |

### 9.2. `ServiceRecord` 📝

Servisdə görülən iş.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `ServiceAppointmentId` | `int` | → `ServiceAppointment` |
| `CarId` | `int` | → `Car` |
| `WorkDone` | `string` | Görülən işlərin təsviri |
| `LaborCost` | `decimal` | İş haqqı |
| `CompletedAt` | `DateTime` | Bitmə tarixi |

Ümumi məbləğ hesablanır: `LaborCost` + istifadə olunan hissələrin cəmi.

### 9.3. `SparePart` 📝

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `Name` | `string` | Hissənin adı |
| `Code` | `string` | Artikul |
| `Quantity` | `int` | Anbardakı say |
| `PurchasePrice` | `decimal` | Alış qiyməti |
| `SalePrice` | `decimal` | Satış qiyməti |

### 9.4. `ServicePartUsage` 📝

Bir servis işində hansı hissədən neçə ədəd işləndiyini göstərir.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `ServiceRecordId` | `int` | → `ServiceRecord` |
| `SparePartId` | `int` | → `SparePart` |
| `Quantity` | `int` | İşlənən say |
| `UnitPrice` | `decimal` | Həmin andakı satış qiyməti |

**Qayda.** Qeyd yarananda `SparePart.Quantity` həmin say qədər azalır.

---

## 10. Sənədləşmə

### 10.1. `Document` 📝

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `SaleId` | `int` | → `Sale` |
| `Type` | `DocumentType` | Sənədin növü |
| `Number` | `string` | Sənədin nömrəsi |
| `CreatedAt` | `DateTime` | Tərtib tarixi |
| `Content` | `string` | Sənədin mətni |

---

## 11. Sistem parametrləri

### 11.1. `SystemSettings` 📝

Sahibin təyin etdiyi ümumi parametrlər. Sistemdə bir ədəd olur.

| Property | Tip | Default | İzah |
|---|---|---|---|
| `DefaultReservationDays` | `int` | 7 | Rezervin default müddəti |
| `SellerDiscountLimit` | `decimal` | açıq sual №9 | Satıcının təsdiqsiz edə biləcəyi endirim, % |
| `CommissionRate` | `decimal` | 15 | Satıcının komissiyası, mənfəətin %-i |
| `DailyPenaltyRate` | `decimal` | açıq sual №11 | Gündəlik gecikmə cəriməsi, % |
| `MaxInstallmentMonths` | `int` | 60 | Hissə-hissə ödənişin maksimum müddəti |

### 11.2. `InterestRate` 📝

Müddətə görə faiz cədvəlinin bir sətri.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `FromMonth` | `int` | Müddətin başlanğıcı, ay |
| `ToMonth` | `int` | Müddətin sonu, ay |
| `AnnualRate` | `decimal` | İllik faiz, % |

Cədvəlin dəyərləri hələ təsdiqlənməyib (açıq sual №10).

### 11.3. `Branch` 📝

Hələlik bir filial var; model gələcək genişlənmə üçündür.

| Property | Tip | İzah |
|---|---|---|
| `Id` | `int` | Açar |
| `Name` | `string` | Filialın adı |
| `Address` | `string` | Ünvan |

---

## 12. Enum-lar

### 12.1. Kodda olanlar ✅

| Enum | Dəyərlər |
|---|---|
| `CarStatus` | `OnTheWay` (Yolda), `InStock` (Anbarda), `InShowroom` (Vitrində), `Reserved` (Rezervdə), `Sold` (Satılıb), `Delivered` (Təhvil verilib) |
| `FuelType` | `Petrol` (Benzin), `Diesel` (Dizel), `Gas` (Qaz), `Hybrid` (Hibrid), `Electric` (Elektrik) |
| `Transmission` | `Manual` (Mexaniki), `Automatic` (Avtomat), `Robot`, `Variator` |
| `Drivetrain` | `FrontWheel` (Ön), `RearWheel` (Arxa), `AllWheel` (Tam) |
| `BodyType` | `Sedan`, `Hatchback`, `Wagon` (Universal), `Suv`, `Coupe`, `Minivan`, `Pickup` |
| `CarFeature` | 24 imkan, üç qrupda (aşağıda) |

`CarFeature` dəyərləri:

- **Rahatlıq:** `AirConditioner`, `ClimateControl`, `LeatherSeats`, `HeatedSeats`, `VentilatedSeats`, `Sunroof`, `PanoramicRoof`, `KeylessEntry`, `StartStopButton`, `CruiseControl`
- **Təhlükəsizlik:** `Abs`, `Esp`, `Airbags`, `ParkingSensors`, `RearCamera`, `Camera360`, `BlindSpotMonitor`, `LaneAssist`
- **Multimedia və işıq:** `Navigation`, `Bluetooth`, `TouchScreen`, `LedHeadlights`, `RainSensor`, `AlloyWheels`

### 12.2. Planlaşdırılanlar 📝

| Enum | Dəyərlər |
|---|---|
| `ReservationStatus` | `Active` (Aktiv), `Completed` (Satışa çevrildi), `Cancelled` (İmtina), `Expired` (Müddəti bitdi) |
| `SaleStatus` | `Inquiry` (Müraciət), `TestDrive` (Test sürüşü), `Offer` (Təklif), `Reserved` (Rezerv), `AwaitingPayment` (Ödəniş gözlənilir), `Paid` (Ödənilib), `InstallmentActive` (Hissə-hissə aktiv), `Delivered` (Təhvil verilib), `Closed` (Bağlanıb), `Cancelled` (Ləğv edilib) |
| `PaymentType` | `Cash` (Nağd), `Transfer` (Köçürmə), `BankLoan` (Bank krediti), `Installment` (Hissə-hissə) |
| `LoanStatus` | `Sent` (Göndərildi), `Approved` (Təsdiqləndi), `Rejected` (Rədd edildi), `Paid` (Ödənildi) |
| `LeadSource` | `Call` (Zəng), `SocialMedia` (Sosial şəbəkə), `Visit` (Salona gəliş), `Referral` (Tövsiyə) |
| `ServiceStatus` | `Scheduled` (Yazılıb), `InProgress` (İşlənir), `Completed` (Bitib), `Cancelled` (Ləğv edilib) |
| `DocumentType` | `Contract` (Alqı-satqı müqaviləsi), `Receipt` (Qəbz), `Invoice` (Hesab-faktura), `HandoverAct` (Təhvil-təslim aktı) |

### 12.3. Status keçidləri

**Maşın**

```
OnTheWay → InStock → InShowroom → Reserved → Sold → Delivered
                          ↑            │
                          └─ (imtina) ─┘
```

"Girovda" və "Servisdə" bu zəncirə daxil deyil: maşın eyni vaxtda həm təhvil verilmiş, həm də girovda ola bilər. Ona görə onlar ayrıca `bool` sahələr kimi planlaşdırılır (bax: [3.3](#33-car-)).

**Satış**

```
Inquiry → TestDrive → Offer → Reserved → AwaitingPayment
   → Paid / InstallmentActive → Delivered → Closed
   (istənilən mərhələdən) → Cancelled
```

**Bank krediti**

```
Sent → Approved → Paid
     └→ Rejected
```

---

## 13. Hesablanan dəyərlər

Bu dəyərlər sahə kimi saxlanmır; hər dəfə digər sahələrdən hesablanır.

| Dəyər | Düstur | Harada |
|---|---|---|
| Maya dəyəri | `PurchasePrice + ExtraCosts + RepairCost` | `Car.CostPrice` ✅ |
| Yekun qiymət | `Price − DiscountAmount` | `Sale` 📝 |
| Müştərinin ödəyəcəyi | Yekun qiymət − trade-in məbləği − beh | `Sale` 📝 |
| Mənfəət | Yekun qiymət − maya dəyəri | `Sale` 📝 |
| Komissiya | Mənfəət × `CommissionRate` | `Sale` 📝 |
| Salonun xalis mənfəəti | Mənfəət − komissiya | `Sale` 📝 |
| Aylıq ödəniş | `A = P × r / (1 − (1 + r)^(−n))` | `InstallmentPlan` 📝 |
| Gecikmə cəriməsi | Gecikən məbləğ × gündəlik faiz × gün sayı | `InstallmentItem` 📝 |
| Borc qalığı | Ödənilməmiş `InstallmentItem`-lərin cəmi | `InstallmentPlan` 📝 |
| Servisin məbləği | `LaborCost` + hissələrin (`Quantity × UnitPrice`) cəmi | `ServiceRecord` 📝 |

Annuitet düsturunda `P` qalan borc, `r` aylıq faiz (illik faiz / 12), `n` ay sayıdır.

**Nümunə** (biznes sənədi, §6.2): alış 20 000 + əlavə xərclər 1 500 = maya dəyəri 21 500; satış 25 000; mənfəət 3 500; komissiya 525; xalis mənfəət 2 975 AZN.

---

## 14. Açıq məqamlar

Biznes sənədinin açıq sualları modellərə belə təsir edir:

| № | Sual | Təsir etdiyi model |
|---|---|---|
| 6 | Faiz gəliri komissiyaya daxildir? | `Sale` — komissiyanın hesablanması |
| 9 | Satıcının endirim limiti neçə faizdir? | `SystemSettings.SellerDiscountLimit` |
| 10 | Müddətə görə faiz cədvəli necədir? | `InterestRate` sətirləri |
| 11 | Gündəlik cərimə faizi neçədir, güzəşt günləri var? | `SystemSettings.DailyPenaltyRate`; güzəşt olsa əlavə `PenaltyGraceDays` sahəsi |
| 12 | Rezerv müddətini kim dəyişir? | Model dəyişmir, yalnız icazə |
| 13 | Rezerv müddəti bitəndə avtomatik ləğv olunsun? | `ReservationStatus.Expired` lazımdır, ya yox |
| 14 | Trade-in qiymətləndirməsinə limit olsun? | Limit olsa `TradeIn.ApprovedById` və `SystemSettings`-də yeni sahə |

Koddakı modellərlə bağlı qeydlər:

- **`Reservation.Id` tipi `long`-dur**, digər modellərdə `Id` `int`-dir. `Sale.ReservationId` də buna uyğun `long?` olmalıdır.
- **`Reservation.CreateAt`** adı planlaşdırılan modellərdəki `CreatedAt` ilə fərqlənir; birini seçib hər yerdə eyni yazmaq lazımdır.
- **`Car.Year` variantın istehsal dövrü ilə yoxlanmır.** Yoxlamaq üçün `CarVariant`-a `YearFrom` və `YearTo` sahələri əlavə oluna bilər.
- **Rol adları:** sənəddə "Sahib", kodda `Admin`.
