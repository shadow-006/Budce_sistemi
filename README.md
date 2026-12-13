# Budce_sistemi — Şəxsi Büdcə İdarəetmə Tətbiqi

C# / .NET 10 WinForms ilə hazırlanmış sadə şəxsi büdcə idarəetmə proqramı.
Gəlir və xərcləri qeyd etməyə, kateqoriyalar üzrə statistika görməyə və aylıq xərc limitini izləməyə imkan verir.

## Funksiyalar

- **Əməliyyat əlavə etmə** — tarix, növ (Gəlir/Xərc), kateqoriya, təsvir və məbləğ
- **Gəlir kateqoriyası yoxlaması** — gəlir üçün yalnız "Maaş" və "Digər" seçilə bilər
- **Sətir silmə** — seçilmiş əməliyyatı təsdiqlə silir
- **Statistika** — ümumi gəlir, ümumi xərc, balans və kateqoriyalar üzrə faiz bölgüsü
- **Ən çox xərc çəkilən kateqoriya** avtomatik göstərilir
- **Aylıq limit** — limit aşıldıqda progress bar qırmızıya keçir və xəbərdarlıq çıxır
- **Fayla yazma / fayldan oxuma** — `;` ilə ayrılmış `.txt` formatı
- **Çap etmə** — cari statistikanı printerə göndərir
- **Menyu** — yadda saxla, aç, çıxış, menyu rəngini dəyiş, tam ekran, çap
- **Canlı saat** və klaviatura qısayolları (`Enter` — əlavə et, `Delete` — sil)

## Texnologiyalar

- C# 13
- .NET 10 (`net10.0-windows`)
- Windows Forms

## Başlamaq

```bash
git clone https://github.com/shadow-006/Budce_sistemi.git
cd Budce_sistemi
dotnet run
```

> Tələb olunur: .NET 10 SDK və Windows.

## Layihə strukturu

| Fayl | Təyinat |
| --- | --- |
| `Program.cs` | Tətbiqin giriş nöqtəsi |
| `Form1.cs` | Biznes məntiqi (əməliyyatlar, statistika, fayl, çap) |
| `Form1.Designer.cs` | Formanın interfeys tərifi |
| `Form1.resx` | Forma resursları |
| `Budce_sistemi.csproj` | Layihə konfiqurasiyası |

## Fayl formatı

Saxlanılan `.txt` faylında hər sətir bir əməliyyatdır:

```
dd.MM.yyyy;Növ;Kateqoriya;Təsvir;Məbləğ
```

Nümunə:

```
13.12.2026;Gəlir;Maaş;Aylıq əmək haqqı;1500.00
13.12.2026;Xərc;Yemək;Market alış-verişi;85.50
```

## Lisenziya

Bu layihə təhsil məqsədilə hazırlanıb.
