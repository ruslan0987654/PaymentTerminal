# PayPoint — Designer Edition

Windows Forms (.NET 8), PostgreSQL və Npgsql əsasında tədris ödəniş simulyasiyasıdır. Real bank xidməti deyil; yalnız uydurma test məlumatlarından istifadə edin.

## Yenilənmiş layihəni açmaq

1. ZIP-i ayrıca qovluğa çıxarın. Köhnə layihənizi ehtiyat nüsxə kimi saxlayın.
2. Visual Studio 2022-də `PaymentTerminal.sln` (alternativ olaraq `PaymentTerminal.csproj`) faylını açın.
3. .NET Desktop Development workload və .NET 8 SDK quraşdırılmış olmalıdır.
4. `appsettings.json` faylında köhnə işlək layihənizdəki PostgreSQL bağlantı məlumatlarını yazın. ZIP-də orijinal konfiqurasiya saxlanılıb, buna görə YOUR_PASSWORD yerində öz PostgreSQL şifrənizi istifadə edin.
5. Build → Build Solution (Ctrl+Shift+B) edin. NuGet paketləri bərpa olunmalıdır.
6. F5 basın.

**Mövcud paypoint_terminal_db bazasını saxlayın.** Database yaradılıbsa, schema.sql və seed.sql-i yenidən icra etməyə ehtiyac yoxdur. Bazanın strukturu, seed, bağlantı kodu, modellər və Designer faylları dəyişdirilməyib. Repository-də yalnız dinamik abunəçi və onun ödəniş məntiqi yenilənib.

## Dizaynı kod yazmadan redaktə etmək

Solution Explorer-də aşağıdakı əsas .cs fayllarından birini seçin, sağ klik → View Designer və ya Shift+F7 edin. .Designer.cs faylını deyil, əsas .cs faylını seçin. Toolbox və Properties pəncərələrindən istifadə edin. UserControl səhifələrini açmazdan əvvəl layihəni bir dəfə Build etmək faydalıdır.

| Fayl | Dizayn sahəsi |
|---|---|
| Forms/MainForm.cs | Yan menyu, başlıq, ümumi pəncərə çərçivəsi |
| Pages/HomePage.cs | Ana səhifə, statistika və 6 kateqoriya |
| Forms/LoginForm.cs | Giriş |
| Forms/RegisterForm.cs | Qeydiyyat |
| Pages/CategoryPage.cs | Xidmətlərin səhifəsi |
| Pages/ServiceTile.cs | Bazadan gələn hər xidmət üçün kart şablonu |
| Pages/CardsPage.cs | Kartlarım səhifəsi |
| Pages/CardTile.cs | Hər bank kartının şablonu |
| Forms/AddCardForm.cs | Test kartı əlavə etmək |
| Forms/PaymentForm.cs | Ödəniş |
| Forms/ReceiptForm.cs | Qəbz |
| Pages/HistoryPage.cs | Əməliyyat tarixçəsi |
| Pages/ProfilePage.cs | Profil |

Hər forma/səhifə üçün əsas .cs, .Designer.cs və .resx ayrılıb. Əsas konstruktorlar parametrsizdir və Designer açılarkən database sorğusu işləmir. Məlumatlar proqramın işləməsi zamanı ayrıca metodlarda gətirilir.

CategoryPage və CardsPage ekranlarında görünən nümunə kartlar yalnız dizayn önizləməsidir; runtime-da bazadan gələn real test məlumatları ilə əvəz olunur. Kartın dizaynını bütün xidmətlər üçün dəyişmək istəyirsinizsə, ServiceTile və CardTile fayllarını Designer-də açın. Kateqoriya rəngləri və ikonları HomePage-dəki ikonların ForeColor, BackColor və Text xassələrindən götürülür.

PaymentForm-da destinationPanel (abunəçi/kart) və methodPanel (kart artırılması üsulu) eyni sahədə növbəli göstərilir. MethodPanel-i redaktə etmək üçün View → Other Windows → Document Outline-dan paneli seçin. İstifadə zamanı növünə uyğun panel avtomatik görünür.

## Dizayn yanaşması

- Tünd göy yan menyu, açıq neytral fon, firuzəyi əsas düymələr.
- Kateqoriyalara uyğun rənglər və Windows 11/10-da olan Segoe MDL2 Assets ikonları.
- Ana səhifədə 3 sütun × 2 sətir; kiçik hündürlüklərdə şaquli scroll.
- Yüksək DPI üçün .NET PerMonitorV2 və AutoScaleMode.Dpi.
- Xidmət və kart siyahıları yerə uyğun sütun sayı ilə düzülür.
- UI elementlərinin statik hissələri standart WinForms komponentləridir.

## Dinamik test abunəçiləri

Artıq yalnız seed.sql-dəki əvvəlcədən yaradılmış kodlarla məhdudlaşmırsınız. Bütün qeyri-bank xidmətlərində (kommunal, internet, TV, təhsil, cərimə, digər xidmətlər və mobil operatorlar) yeni, düzgün formatlı test identifikatoru daxil edilə bilər.

- Məsələn, Elektrik xidmətində `123456` və ya `EL-987654` yazıb **Yoxla** seçin. Yeni hesab service_accounts cədvəlində 100.00 AZN ilkin simulyasiya borcu ilə yaradılır.
- 10 AZN ödədikdən sonra abunəçi borcu 90 AZN olur. Komissiya kart balansından ayrıca tutulur.
- Eyni kodu eyni xidmətdə yenidən yoxladıqda mövcud borc göstərilir. Borc sıfıra düşdükdə avtomatik olaraq bərpa olunmur. Ödəniş cari borcdan çox ola bilməz.
- Eyni kod müxtəlif xidmətlərdə ayrı hesablar yaradır. Kod hərf/rəqəmlə başlamalıdır, maksimum 50 simvol ola bilər; daha sonra İngilis əlifbasının hərfləri, rəqəmlər, tire və alt xətt qəbul edilir. Böyük/kiçik hərflər fərqləndirilir.
- Mobil operatorlarda 10 rəqəmli, düzgün operator prefiksi olan yeni nömrə 0 AZN borcla test hesabı kimi yadda saxlanılır. Mobil ödəniş əvvəlki kimi borc məhdudiyyəti olmadan, kart balansından və komissiya ilə həyata keçirilir; mobil balans modeli əlavə edilməyib.
- Əvvəlcədən mövcud olan test hesablarının borcu dəyişdirilmir; deaktiv hesablar təkrar yaradılmır.
- Bank kartının artırılması və kartdan-karta köçürmə mexanizmi saxlanılıb. Köçürmədə qəbul edən kart bazada olan aktiv test kartı olmalıdır.
- Real provayderdən məlumat alınmır. Yeni hesabın borcu və abunəçi adı tədris simulyasiyasıdır, real borc və ya abunəçi məlumatı deyil. Yalnız uydurma kod və nömrələrlə sınaq edin.

## Test məlumatları

Əvvəlki test girişləri:
- test1@example.test / Demo1234!
- test2@example.test / Demo1234!

Abunəçilər: EL-100200, GA-200300, WA-300400, CN-400500, TV-500600, EDU-600700, FINE-700800, OTH-800900. Mobil: 0501234567, 0551234567, 0701234567.

Qəbzi PDF etmək üçün Çap / PDF düyməsindən Microsoft Print to PDF printerini seçin.

## Yoxlama məhdudiyyətləri

Mənbə faylları, Designer strukturu, hadisə metodları, XML və ZIP bütövlüyü yoxlanılıb. Hazırlama mühiti Linux olduğuna və .NET/Windows Forms runtime və Visual Studio Designer mövcud olmadığına görə Windows build, vizual render və PostgreSQL ilə canlı əməliyyat testi aparılmayıb. İlk istifadədə Ctrl+Shift+B, sonra Designer və F5 ilə yoxlayın.
