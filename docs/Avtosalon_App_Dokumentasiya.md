# Avtosalon İdarəetmə Sistemi — Biznes Analizi Sənədi

> **Versiya:** 0.2 (qaralama)
> **Tarix:** 13.12.2026
> **Platforma:** Konsol tətbiqi
> **Mərhələ:** Biznes proseslərinin analizi (kod mərhələsindən əvvəl)

---

## Mündəricat

1. [Layihənin məqsədi](#1-layihənin-məqsədi)
2. [Əsas qərarlar](#2-əsas-qərarlar)
3. [İstifadəçi rolları və icazələr](#3-istifadəçi-rolları-və-icazələr)
4. [Modullar](#4-modullar)
5. [Satış modulu (detallı)](#5-satış-modulu-detallı)
6. [Hesablama qaydaları və nümunələr](#6-hesablama-qaydaları-və-nümunələr)
7. [Statuslar](#7-statuslar)
8. [Açıq suallar](#8-açıq-suallar)
9. [Növbəti addımlar](#9-növbəti-addımlar)

---

## 1. Layihənin məqsədi

Avtosalonun satış və idarəetmə proseslərini tam əhatə edən konsol tətbiqi hazırlamaq. Sistem salonun inventarını, müştərilərini, satışlarını, ödənişlərini (o cümlədən kredit və hissə-hissə ödənişi), servis və ehtiyat hissələrini, işçilərin komissiyasını və maliyyə hesabatlarını idarə etməlidir.

---

## 2. Əsas qərarlar

| Mövzu | Qərar |
|---|---|
| Satılan maşınlar | Yeni + işlənmiş |
| Filial sayı | Hələlik bir (struktur gələcəkdə çox filiala genişlənə bilməlidir) |
| Ödəniş növləri | Nağd, köçürmə, bank krediti, daxili hissə-hissə ödəniş |
| Əlavə modullar | Servis + ehtiyat hissələri |
| İstifadəçilər | Alıcı, Satıcı, Sahib |
| Beh | İmtina halında salonda qalır |
| Rezerv müddəti | Default 7 gün, dəyişdirilə bilər |
| Trade-in | Var; köhnə maşını Satıcı qiymətləndirir, dəyəri yeni maşının qiymətindən çıxılır |
| Hissə-hissə ödəniş | Faizli, maksimum 60 ay; faiz dərəcəsi müddətə görə dəyişir; minimum ilkin ödəniş yoxdur |
| Gecikmə cəriməsi | Gündəlik faizlə |
| Satıcının komissiyası | Mənfəətin 15%-i |
| Servisin idarəsi | Sahib (ayrıca Usta / Anbardar rolu yoxdur) |

---

## 3. İstifadəçi rolları və icazələr

> Sistemdə üç rol var. "Satıcı" salonun işçisidir (satış meneceri). Servis və ehtiyat hissələrini Sahib idarə edir; ayrıca Usta və ya Anbardar rolu yoxdur.

### 3.1. 👤 Alıcı (müştəri)

- Kataloqa baxmaq; maşınları marka, model, qiymət, il, yeni/işlənmiş üzrə filtrləmək
- Maşının ətraflı məlumatını görmək (yalnız satış qiyməti; alış qiyməti gizlidir)
- Test sürüşünə yazılmaq
- Kredit və ya hissə-hissə ödəniş üçün ilkin hesablama etmək
- Öz alışlarını, ödəniş qrafikini və borc qalığını görmək
- Servisə yazılmaq, maşınının servis tarixçəsinə baxmaq
- Köhnə maşınını trade-in üçün təklif etmək

### 3.2. 🧑‍💼 Satıcı (satış meneceri)

- Müştəri müraciətlərini və test sürüşlərini idarə etmək
- Maşını rezerv etmək, beh qəbul etmək
- Trade-in üçün müştərinin köhnə maşınını qiymətləndirmək
- Satışı rəsmiləşdirmək (müqavilə, ödəniş növü)
- Müəyyən həddə qədər endirim etmək (məsələn, 3%-ə qədər); bu həddi aşan endirim Sahibin təsdiqini tələb edir
- Öz satışlarını və komissiyasını görmək
- **Görə bilməz:** maşının alış qiymətini, maya dəyərini və mənfəətini

### 3.3. 👑 Sahib (admin)

- Sistemin bütün məlumatlarını görmək və idarə etmək
- Maşın almaq, anbara əlavə etmək, satış qiymətini təyin etmək
- İşçiləri əlavə etmək, komissiya faizini təyin etmək
- Həddi aşan endirimləri təsdiqləmək
- Bütün maliyyə və mənfəət hesabatlarını görmək
- Servisi və ehtiyat hissələrini idarə etmək (servis qeydləri, görülən işlər, hissələrin anbarı)
- Sistem parametrlərini təyin etmək: default rezerv müddəti, müddətə görə faiz dərəcələri, gündəlik cərimə faizi, endirim limiti

### 3.4. İcazələr matrisi (qısa)

| Əməliyyat | Alıcı | Satıcı | Sahib |
|---|:---:|:---:|:---:|
| Kataloqa baxmaq | ✅ | ✅ | ✅ |
| Alış qiymətini / mənfəəti görmək | ❌ | ❌ | ✅ |
| Test sürüşünə yazılmaq / yazmaq | ✅ | ✅ | ✅ |
| Rezerv etmək, beh almaq | ❌ | ✅ | ✅ |
| Satışı rəsmiləşdirmək | ❌ | ✅ | ✅ |
| Limitə qədər endirim | ❌ | ✅ | ✅ |
| Limitdən çox endirimi təsdiqləmək | ❌ | ❌ | ✅ |
| Trade-in maşınını qiymətləndirmək | ❌ | ✅ | ✅ |
| Servis və ehtiyat hissələrini idarə etmək | ❌ | ❌ | ✅ |
| Sistem parametrlərini dəyişmək | ❌ | ❌ | ✅ |
| Maşını anbara əlavə etmək | ❌ | ❌ | ✅ |
| İşçiləri idarə etmək | ❌ | ❌ | ✅ |
| Öz ödəniş qrafikini görmək | ✅ | — | — |
| Bütün hesabatlar | ❌ | Yalnız özününkü | ✅ |

---

## 4. Modullar

### 4.1. Avtomobil inventarı (anbar)

Hər maşın üçün saxlanılan məlumatlar:

- VIN kod, marka, model, istehsal ili, rəng, mühərrik, komplektasiya
- Alış qiyməti, əlavə xərclər (nəqliyyat, gömrük, təmir), **maya dəyəri**
- Satış qiyməti
- Status (bax: [7.1](#71-maşının-statusları))
- Filial (gələcək genişlənmə üçün)

**İşlənmiş maşınlar üçün əlavə sahələr:**

- Yürüş
- Əvvəlki sahiblərin sayı
- Qəza tarixçəsi
- Texniki vəziyyət qiymətləndirməsi (məsələn, 1–10)
- Satışdan əvvəlki təmir xərcləri (maya dəyərinə əlavə olunur)

### 4.2. Təchizat və alış

- Təchizatçılar, distribyutorlar, idxal
- Trade-in vasitəsilə müştəridən alınan maşınlar
- Hər maşının ümumi maya dəyərinin hesablanması

### 4.3. Müştərilər (CRM)

- Müştəri kartı: əlaqə məlumatları, maraqlandığı maşınlar, büdcə
- Müraciət mənbəyi: zəng, sosial şəbəkə, salona gəliş, tövsiyə
- Əlaqə tarixçəsi və növbəti əlaqə xatırlatmaları

### 4.4. Satış

Bax: [5. Satış modulu (detallı)](#5-satış-modulu-detallı).

### 4.5. Ödəniş və maliyyə

- **Nağd / köçürmə:** tam ödəniş
- **Bank krediti:** salon vasitəçidir; bank, müraciət statusu və bankdan daxil olan məbləğ qeyd olunur
- **Daxili hissə-hissə ödəniş:**
  - İlkin ödəniş (minimum yoxdur, 0 da ola bilər), müddət (1–60 ay)
  - Faiz dərəcəsi müddətə görə təyin olunur (Sahibin təyin etdiyi cədvəl üzrə)
  - Avtomatik aylıq ödəniş qrafiki (annuitet üsulu)
  - Gecikən ödənişlərin izlənməsi və xatırlatma
  - Gecikmə cəriməsi: gecikən məbləğə gündəlik faiz
  - Borc bağlanana qədər maşının statusu "girovda"
- Beh və qalıq borcun izlənməsi
- Hər satışın mənfəəti

### 4.6. İşçilər və komissiya

- İşçi siyahısı və rolları
- Komissiya: mənfəətin 15%-i

### 4.7. Sənədləşmə

- Alqı-satqı müqaviləsi
- Qəbz, hesab-faktura
- Təhvil-təslim aktı

### 4.8. Servis

- Servisə yazılış
- Görülən işlər və xərclər
- Maşının servis tarixçəsi (təhvildən sonra başlayır)

### 4.9. Ehtiyat hissələri

- Hissələrin anbarı (say, alış/satış qiyməti)
- Servisdə istifadə olunan hissələrin silinməsi

### 4.10. Hesabatlar

- Gündəlik / aylıq satışlar
- Ən çox satılan modellər
- Uzun müddət satılmayan maşınlar
- İşçilərin performansı və komissiyası
- Ümumi və xalis mənfəət
- Hissə-hissə ödənişlər üzrə borclar və gecikmələr

---

## 5. Satış modulu (detallı)

### 5.1. Satış axını

```
Müraciət → Test sürüşü → Təklif → [Endirim təsdiqi] → Rezerv (beh)
   → Ödəniş növü seçimi:
        ├─ Nağd / köçürmə → Tam ödəniş
        ├─ Bank krediti   → Bank təsdiqi → Bankdan ödəniş
        └─ Hissə-hissə    → İlkin ödəniş → Ödəniş qrafiki
   → Müqavilə → Təhvil → (Servis tarixçəsi başlayır)
```

### 5.2. Biznes qaydaları

**Beh və rezerv**
- Rezerv zamanı beh alınır, maşın "rezervdə" statusuna keçir və başqa alıcıya satıla bilmir.
- Rezervin default müddəti **7 gündür**; bu müddət dəyişdirilə bilər.
- Müştəri imtina etsə, beh **salonun gəliri** kimi qeyd olunur və maşın yenidən satışa çıxır.
- Satış baş tutsa, beh ümumi məbləğdən çıxılır.

**Endirim**
- Satıcı müəyyən limitə qədər endirim edə bilər.
- Limiti aşan endirim Sahibin təsdiqini tələb edir.
- Endirim mənfəəti, deməli satıcının komissiyasını da azaldır.

**Trade-in**
- Müştərinin köhnə maşınını **Satıcı** qiymətləndirir; bu məbləğ yeni maşının qiymətindən çıxılır.
- Köhnə maşın avtomatik olaraq anbara **işlənmiş** maşın kimi əlavə olunur; maya dəyəri qiymətləndirmə məbləğinə bərabərdir.

**Hissə-hissə ödəniş**
- Faizli; müddət 1–60 ay.
- Faiz dərəcəsi müddətə görə dəyişir.
- Minimum ilkin ödəniş tələb olunmur.
- Aylıq ödəniş qrafiki avtomatik yaranır.
- Gecikən ödənişə gündəlik faizlə cərimə hesablanır.

**Komissiya**
- Satıcı satışın mənfəətinin 15%-ni alır.

---

## 6. Hesablama qaydaları və nümunələr

### 6.1. Düsturlar

```
Maya dəyəri        = Alış qiyməti + Əlavə xərclər (+ təmir xərcləri)
Mənfəət            = Satış qiyməti (endirimdən sonra) − Maya dəyəri
Komissiya          = Mənfəət × 15%
Salonun xalis mən. = Mənfəət − Komissiya

Trade-in ilə ödəniş = Satış qiyməti − Köhnə maşının qiymətləndirmə məbləği

Aylıq ödəniş (annuitet):
    A = P × r / (1 − (1 + r)^(−n))
    P = qalan borc, r = illik faiz / 12, n = ay sayı
    İllik faiz seçilən müddətə (n) görə cədvəldən götürülür

Gecikmə cəriməsi:
    Cərimə = Gecikən məbləğ × Gündəlik faiz × Gecikmə günlərinin sayı
```

### 6.2. Satış nümunəsi

| Addım | Məbləğ (AZN) |
|---|---:|
| Alış qiyməti | 20 000 |
| Əlavə xərclər | 1 500 |
| **Maya dəyəri** | **21 500** |
| Satış qiyməti | 25 000 |
| **Mənfəət** | **3 500** |
| Satıcının komissiyası (15%) | 525 |
| **Salonun xalis mənfəəti** | **2 975** |

### 6.3. Trade-in nümunəsi

- Köhnə maşının qiymətləndirilməsi: 8 000 AZN
- Müştərinin ödəyəcəyi: 25 000 − 8 000 = **17 000 AZN**
- Köhnə maşın anbara 8 000 AZN maya dəyəri ilə daxil olur

### 6.4. Hissə-hissə ödəniş nümunəsi

Şərtlər: satış qiyməti 25 000 AZN, ilkin ödəniş 30%, illik faiz 12%, müddət 24 ay.

| Göstərici | Məbləğ (AZN) |
|---|---:|
| İlkin ödəniş | 7 500 |
| Qalan borc | 17 500 |
| Aylıq ödəniş | ≈ 823.79 |
| Ümumi faiz gəliri | ≈ 2 271 |

> 12% nümunə üçün götürülüb. Müddətə görə faiz cədvəli hələ təsdiqlənməyib (bax: Açıq suallar).

---

## 7. Statuslar

### 7.1. Maşının statusları

```
Yolda → Anbarda → Vitrində → Rezervdə → Satılıb → Təhvil verilib
                                  │
                                  └─ (imtina) → Vitrində
Hissə-hissə satışda: Təhvil verilib + Girovda (borc bağlanana qədər)
Servisdə (əlavə status)
```

### 7.2. Satışın statusları

```
Müraciət → Test sürüşü → Təklif → Rezerv
   → Ödəniş gözlənilir → Ödənilib / Hissə-hissə aktiv
   → Təhvil verilib → Bağlanıb
   (istənilən mərhələdən) → Ləğv edilib
```

### 7.3. Bank krediti müraciətinin statusları

```
Göndərildi → Təsdiqləndi → Ödənildi
           └→ Rədd edildi
```

---

## 8. Açıq suallar

| № | Sual | Status |
|---|---|---|
### 8.1. Cavablanmış suallar

| № | Sual | Cavab |
|---|---|---|
| 1 | "Satıcı" kimdir? | Salonun işçisidir ✅ |
| 2 | Rezerv müddəti? | Default 7 gün, dəyişdirilə bilər ✅ |
| 3 | Trade-in-i kim qiymətləndirir? | Satıcı ✅ |
| 4 | Faiz sabitdir, yoxsa müddətə görə? | Müddətə görə ✅ |
| 5 | Minimum ilkin ödəniş? | Yoxdur ✅ |
| 7 | Gecikmə cəriməsi? | Gündəlik faiz ✅ |
| 8 | Servisi kim idarə edir? | Sahib ✅ |

### 8.2. Açıq suallar

| № | Sual | Status |
|---|---|---|
| 6 | Faiz gəliri satıcının komissiyasına daxildir, yoxsa komissiya yalnız maşının mənfəətindən hesablanır? | ❓ Açıq |
| 9 | Satıcının endirim limiti dəqiq neçə faizdir? (nümunədə 3%) | ❓ Açıq |
| 10 | Müddətə görə faiz cədvəli necədir? (məsələn, 1–12 ay: X%, 13–24 ay: Y%, ...) | ❓ Açıq |
| 11 | Gündəlik cərimə faizi neçədir? Güzəşt günləri olsun? (məsələn, ilk 3 gün cərimə yoxdur) | ❓ Açıq |
| 12 | Rezerv müddətini kim dəyişir: Sahib ümumi parametr kimi, yoxsa Satıcı hər rezerv üçün ayrıca? | ❓ Açıq |
| 13 | Rezerv müddəti bitəndə rezerv avtomatik ləğv olunsun (beh salonda qalır)? | ❓ Açıq |
| 14 | Satıcının trade-in qiymətləndirməsinə yuxarı limit olsun, yoxsa limiti aşanda Sahibin təsdiqi lazımdır? | ❓ Açıq |

---

## 9. Növbəti addımlar

1. Açıq sualları cavablandırıb satış modulunu tam bağlamaq
2. İnventar (anbar) modulunu detallandırmaq
3. Maliyyə və ödəniş modulunu detallandırmaq
4. Servis və ehtiyat hissələri modullarını detallandırmaq
5. Hesabatların siyahısını və formatını dəqiqləşdirmək
6. Məlumat modeli (entity-lər və əlaqələr)
7. Konsol menyularının strukturu
8. Kod mərhələsi
