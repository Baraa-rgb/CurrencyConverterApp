# التوثيق البرمجي — نظام تحويل العملات (Currency Converter Application)

**المساق:** البرمجة المرئية (C# — Windows Forms — .NET Framework 4.7.2)  
**القسم:** نظم المعلومات الإدارية — جامعة الأقصى (غزة)

---

## 1. فكرة المشروع
تطبيق مكتبي (Desktop Application) يعمل دون اتصال بالإنترنت ودون قاعدة بيانات، لإدارة أسعار صرف العملات اليومية المخزّنة في ملفات JSON (الدولار الأمريكي `USD` هو العملة المرجعية)، وعرضها حسب التاريخ، وتحويل المبالغ بين أي عملتين باستخدام أحدث الأسعار المتاحة، وحفظ أزواج التحويل المفضلة مؤقتاً في الذاكرة طوال مدة الجلسة، وتحليل تغيّر أسعار الصرف تاريخياً مقابل الدولار برسوم بيانية وإحصاءات.

---

## 2. هيكلية المشروع والأصناف (Classes & Interfaces)

### أ) الواجهات البرمجية (داخل `Services.cs`)
| الواجهة | الوظيفة |
| :--- | :--- |
| `IAuthService` | تعريف دالة التحقق من بيانات تسجيل الدخول `Authenticate(username, password)`. |
| `IRateLoader` | تعريف عقد تحميل ملفات أسعار الصرف وإرجاع `ExchangeRateSnapshot`. |
| `ICurrencyConverter` | تعريف دالة التحويل `Convert(amount, from, to, out unitRate)` لفصل منطق التحويل عن أزرار الواجهة. |
| `IFavoriteService` | تعريف عمليات إدارة المفضلة المؤقتة (`Add`, `Remove`, `Contains`, `Clear`, `GetAll`). |

### ب) نماذج البيانات (داخل `Models.cs`)
| الصنف | الوصف |
| :--- | :--- |
| `ExchangeRateSnapshot` | يمثل أسعار صرف يوم واحد (`Date`, `BaseCurrency`, `Rates`) مع تغليف داخلي (`_rates`) وكشف القراءة فقط عبر `IReadOnlyDictionary<string, decimal>`. |
| `CurrencyCatalog` | قاموس ثابت يربط رمز العملة باسمها العربي (مثل `USD` → `دولار أمريكي`، `ILS` → `شيكل`). |
| `CurrencyDateOption` | يغلّف كائن `DateTime` ويعيد تعريف `ToString()` لعرض التاريخ داخل `ComboBox` بصيغة `dd-MM-yyyy`. |
| `CurrencyRateItem` | نموذج صف واحد لعرضه في `DataGridView` داخل شاشة أسعار العملات (الرمز، العملة، لكل دولار). |
| `FavoritePairItem` | نموذج صف واحد لعرضه في `DataGridView` داخل شاشة المفضلة (من عملة، إلى عملة). |
| `HistoryDataPoint` | يمثل نقطة واحدة في الرسم البياني التاريخي (`Date`, `Rate`, `ShortDateLabel`). |
| `HistoryStatistics` | يجمع نقاط الرسم البياني مع عدد الأيام، أدنى سعر، أعلى سعر، والمتوسط الحسابي (باستخدام `decimal`). |

### ج) طبقة الخدمات (داخل `Services.cs`)
| الصنف | الوصف |
| :--- | :--- |
| `AuthService` | يطبق `IAuthService` للتحقق من بيانات الدخول التعليمية (`Admin` / `123`). |
| `RateLoaderBase` | صنف مجرد (`abstract class`) يطبق `IRateLoader` وينفذ التحقق المشترك (وجود الملف، `base == USD`، وجود `USD == 1`). |
| `JsonRateLoader` | يرث من `RateLoaderBase` ويطبق `ParseContent()` لقراءة JSON باستخدام `JavaScriptSerializer` والتحقق من التاريخ (`yyyy-MM-dd`) والأسعار الموجبة. |
| `RateArchiveService` | يحتفظ بالأرشيف الزمني باستخدام `SortedList<DateTime, ExchangeRateSnapshot>` ويدعم تحميل مجلد `Data` واستيراد ملفات متعددة مع حدث `ArchiveChanged`. |
| `CurrencyConverterService` | يطبق `ICurrencyConverter` باستخدام المعادلة: `Result = Amount * (RateTo / RateFrom)` بنوع البيانات `decimal`. |
| `FavoriteService` | يطبق `IFavoriteService` داخل الذاكرة فقط باستخدام `List<Tuple<string, string>>` مع منع التكرار ومسح القائمة عند تسجيل الخروج. |
| `HistoryAnalysisService` | يستخرج النقاط الفعلية فقط من الأرشيف ضمن الفترة المحددة (دون اختلاق أيام مفقودة) ويحسب الأدنى والأعلى والمتوسط الحسابي. |

### د) الواجهات (`Forms/`) وتنسيق التصميم (`AppTheme.cs`)
| الصنف | الوصف |
| :--- | :--- |
| `AppTheme` | يوحّد الألوان والخطوط وتنسيق الأزرار وجداول `DataGridView`. |
| `BasePageForm` | صنف أساسي للشاشات الفرعية داخل `Panel` يضم إعدادات RTL ودالة افتراضية `RefreshPageData()`. |
| `LoginForm` | شاشة تسجيل الدخول (`Admin` / `123`) مع إخفاء كلمة المرور وإنهاء التطبيق عند الإغلاق. |
| `MainForm` | الشاشة الرئيسية بقائمة جانبية يمينية قابلة للطي (`Panel` + `Button`) ومنطقة محتوى تعرض الشاشات الفرعية داخل `Panel`. |
| `HomeForm` | الصفحة الرئيسية الترحيبية مع ملخص عدد الأيام وأحدث تاريخ متاح. |
| `RatesForm` | استعراض أسعار الصرف اليومية في جدول من 3 أعمدة واستيراد ملفات JSON متعددة. |
| `ConverterForm` | التحويل بين عملتين بأحدث أسعار، تبديل العملتين، التحديث التلقائي، والإضافة للمفضلة. |
| `FavoritesForm` | عرض المفضلة في جدول من عمودين، استخدام الزوج بالنقر المزدوج (مع تجاهل رأس الجدول) أو بالزر، وحذف المحدد. |
| `HistoryForm` | رسم بياني خطي (`Chart`) لتغير سعر العملة المختارة (باستثناء `USD`) مقابل الدولار مع الإحصاءات. |

---

## 3. تطبيق مبادئ البرمجة كائنية التوجه (OOP)

1. **التغليف (Encapsulation):**
   - في `ExchangeRateSnapshot`: الحقل `_rates` خاص (`private readonly`) ولا يُعرض إلا كـ `IReadOnlyDictionary` لمنع تعديل الأسعار مباشرة من الواجهة.
   - في `FavoriteService`: القائمة `_favorites` خاصة ولا تُعدّل إلا عبر `Add` / `Remove` / `Clear` مما يضمن عدم تكرار الأزواج.
   - في `AuthService`: بيانات الدخول محفوظة في حقول خاصة داخل الصنف.
2. **التجريد (Abstraction):**
   - الصنف المجرد `RateLoaderBase` يفصل خطوات التحميل والتحقق العامة عن تفاصيل تحليل صيغة الملف عبر الدالة المجردة `ParseContent()`.
3. **الوراثة (Inheritance):**
   - `JsonRateLoader` يرث من `RateLoaderBase`.
   - الشاشات `HomeForm`، `RatesForm`، `ConverterForm`، `FavoritesForm`، `HistoryForm` جميعها ترث من `BasePageForm` (الذي يرث من `Form`).
4. **تعدد الأشكال (Polymorphism):**
   - استدعاء `page.RefreshPageData()` داخل `MainForm.ShowPage(BasePageForm page, Button navButton)` ينفذ سلوكاً مختلفاً حسب نوع الشاشة الفعلية المعروضة (`override`).
   - إعادة تعريف `ParseContent()` في `JsonRateLoader` و`ToString()` في `CurrencyDateOption` و`HistoryDataPoint`.
5. **الواجهات البرمجية (Interfaces):**
   - الواجهات `IAuthService`، `IRateLoader`، `ICurrencyConverter`، `IFavoriteService` تفصل العقود البرمجية عن التنفيذ الفعلي داخل الواجهات (`Forms`).

---

## 4. تراكيب البيانات المستخدمة (Data Structures)

| تركيب البيانات | مكان الاستخدام | سبب الاختيار |
| :--- | :--- | :--- |
| `Dictionary<string, decimal>` | `ExchangeRateSnapshot` | وصول سريع جداً `O(1)` لسعر الصرف باستخدام رمز العملة. |
| `Dictionary<string, string>` | `CurrencyCatalog` | ربط رمز العملة باسمها العربي للعرض في الجدول والرسم البياني. |
| `SortedList<DateTime, ExchangeRateSnapshot>` | `RateArchiveService` | الاحتفاظ بالملفات اليومية مرتبة زمنياً تلقائياً حسب التاريخ. |
| `List<Tuple<string, string>>` | `FavoriteService` | تخزين أزواج `(من عملة، إلى عملة)` مؤقتاً في الذاكرة دون مبلغ أو تاريخ. |
| `List<CurrencyRateItem>` | `RatesForm` | ربط بيانات الجدول (`DataGridView.DataSource`) بأعمدة محددة مسبقاً. |
| `List<HistoryDataPoint>` | `HistoryAnalysisService` | حفظ نقاط الرسم البياني مرتبة زمنياً وحساب الإحصاءات منها. |

---

## 5. الأجزاء التقنية المطبّقة (التعلم الذاتي)

- **قراءة JSON دون مكتبات خارجية:** عبر `System.Web.Script.Serialization.JavaScriptSerializer` (المضمنة في `System.Web.Extensions`) مع التحقق الصارم من القيم العددية الموجبة، وصيغة التاريخ `yyyy-MM-dd` عبر `DateTime.TryParseExact`.
- **تنسيق التاريخ داخل `ComboBox`:** تغليف `DateTime` داخل `CurrencyDateOption` وإعادة تعريف `ToString()` لترجع `dd-MM-yyyy`.
- **عرض `Form` داخل `Panel`:** ضبط `TopLevel = false` و`FormBorderStyle = FormBorderStyle.None` و`Dock = DockStyle.Fill` وإضافتها إلى `panelContent.Controls`.
- **معالجة النقر المزدوج في `DataGridView`:** استخدام حدث `CellDoubleClick` والتحقق من `if (e.RowIndex < 0) return;` لتجاهل النقر على رؤوس الأعمدة.
- **الرسم البياني الخطي:** استخدام أداة `System.Windows.Forms.DataVisualization.Charting.Chart` بنوع `SeriesChartType.Line` مع ضبط المحاور ديناميكياً وإظهار تلميحات النقاط (`ToolTip`).
- **تنسيق التاريخ والأرقام في الواجهة العربية (RTL):** استخدام محرف التوجيه `\u200E` حول التواريخ و`RightToLeft.No` لحقول الأرقام والرموز لمنع انعكاس عرض `05-12-2026` أو `1 USD = 3.283900 ILS`.

---

## 6. حالات الاختبار (Test Cases)

| # | الشاشة / الوظيفة | المدخلات | النتيجة المتوقعة | النتيجة الفعلية |
| :---: | :--- | :--- | :--- | :---: |
| 1 | تسجيل الدخول (صحيح) | `Admin` / `123` | فتح الشاشة الرئيسية | ناجح |
| 2 | تسجيل الدخول (خاطئ) | `Admin` / `wrong` | رفض الدخول، رسالة خطأ، مسح كلمة المرور | ناجح |
| 3 | أسعار العملات | `2026-12-01` ثم `2026-12-05` | 11 عملة؛ تغيّر `ILS` من `3.2482` إلى `3.2839` | ناجح |
| 4 | استيراد JSON غير صالح | ملفات بعملة مرجعية خاطئة / دولار ≠ 1 / سعر سالب / تاريخ خاطئ / JSON تالف | رفض الملف وإظهار رسالة خطأ عربية واضحة | ناجح |
| 5 | التحويل المباشر (الأحدث) | `100 USD` → `ILS` (`2026-12-05`) | `328.3900 ILS` و`1 USD = 3.283900 ILS` | ناجح |
| 6 | أمثلة الصفحة 6 | `2026-12-01`: `100 USD→ILS`، `100 ILS→USD`، `1000 ILS→JOD` | `324.82 ILS`، `30.79 USD`، `218.27 JOD` | ناجح |
| 7 | المفضلة (منع التكرار) | إضافة `USD → ILS` مرتين | ظهور صف واحد فقط، وفتح التحويل بالزوج عند النقر المزدوج | ناجح |
| 8 | التحليل التاريخي | `ILS` من `2026-12-01` إلى `2026-12-05` | 5 نقاط، أدنى `3.2482`، أعلى `3.2904`، متوسط `3.2693` | ناجح |
| 9 | التحليل التاريخي (فترة فارغة) | `ILS` من `2026-11-01` إلى `2026-11-05` | مسح الرسم وإظهار رسالة عدم وجود بيانات دون اختلاق قيم | ناجح |
| 10 | تسجيل الخروج | الضغط على `تسجيل الخروج` | مسح المفضلة والعودة إلى شاشة تسجيل الدخول | ناجح |

---

## 7. المصادر والمراجع التعليمية

### أ) الكتاب والمراجع الأساسية للمساق
1. *Visual C# How to Program*, Paul Deitel & Harvey Deitel (2016):  
   https://drive.google.com/file/d/1rM9kexZ83begiDO3BpgeO1w00oiIfR9y/view?usp=sharing
2. المختبر العملي للمعيد أ. عبد الناصر الأعرج:  
   https://www.youtube.com/watch?v=uwwdVO4wlHw&list=PLmoWijvitK0Ry_ZHeihcU44SVQqHwpIvn
3. البرمجة كائنية التوجه في لغة C# OOP:  
   https://www.youtube.com/watch?v=rModMTu7_LY&list=PLkIliLHi5M4KANvzDWXsbfn52Z7vEBU-n&index=1
4. دورة السي شارب كاملة (د. محمود الفرا):  
   https://www.youtube.com/watch?v=ljtlO2Y0cfo&list=PL86JZGzAEh4sxvpjxJPEP1yVR6kkh8X7Q&index=1

### ب) مبادئ البرمجة كائنية التوجه (OOP)
1. **التغليف والوراثة:**
   - البرمجة الشيئية (PDF): https://drive.google.com/file/d/1KoVt8FXWdwLORDoLF4zmLKoFm-s9YcS8/view?usp=sharing
   - الوراثة (PDF): https://drive.google.com/file/d/13hkr_gumGNUc1D12Dp0blC9RHJvp7EmX/view?usp=sharing
   - مراجعة OOP — شرح إنشاء صنف `Account` (فيديو): https://www.youtube.com/watch?v=4vgcS67heFw&list=PLbkJdOC6w2d7xAPafeXKaIaAX6Bh64oN2&index=35
2. **تعدد الأشكال (Polymorphism):**
   - شرح نظري (PDF): https://drive.google.com/file/d/1ugynJAo1TV4uf8sjgm1cIS_kXq145mRc/view
   - فيديو الشرح: https://www.youtube.com/watch?v=rEt0yjQqJI8&list=PLbkJdOC6w2d7xAPafeXKaIaAX6Bh64oN2&index=19
3. **التجريد والصنف المجرد (Abstract Class):**
   - شرح نظري (PDF): https://drive.google.com/file/d/1D52M8eodEHlq3Y3Il3a4E1TETlvJO5g_/view
   - فيديو الشرح: https://www.youtube.com/watch?v=I2Q5xJL6kxM&list=PLbkJdOC6w2d7xAPafeXKaIaAX6Bh64oN2&index=17
4. **الواجهات البرمجية (Interface):**
   - شرح نظري (PDF): https://drive.google.com/file/d/1cuBlcBdoL_8WJisU5a70yX12WoEgxIH3/view
   - فيديو الشرح: https://www.youtube.com/watch?v=1h_twQFq24A&list=PLbkJdOC6w2d7xAPafeXKaIaAX6Bh64oN2&index=16

### ج) تراكيب البيانات (Data Structures)
1. **`List` و`ArrayList`:**
   - شرح نظري (PPT): https://drive.google.com/file/d/1gMo_zRDNweFMWmYHNkQcsq0bPiJl1mu7/view
   - فيديو `List`: https://www.youtube.com/watch?v=PUar5TuIue4&list=PLbkJdOC6w2d7xAPafeXKaIaAX6Bh64oN2&index=8
2. **`Dictionary` و`SortedList`:**
   - شرح نظري (PDF): https://drive.google.com/file/d/1j-iXi-urXq6vYvIfsvYMqfMxPbvacTvm/view
   - فيديو الشرح: https://www.youtube.com/watch?v=hVeniQJi2io&list=PLfHpC6JZ316ciHMql4eXK1zfzuttajevf&index=3
3. **`Tuple` و`ValueTuple`:**
   - شرح نظري (PPT): https://drive.google.com/file/d/1ePJxjO5mqgfy91LJ7DJWDboGJrCNB7Lh/view
   - فيديو الشرح: https://www.youtube.com/watch?v=fR8ll2oFjfQ&list=PLfHpC6JZ316ciHMql4eXK1zfzuttajevf&index=5

### د) الأجزاء التقنية الإضافية (التعلم الذاتي)
1. **قراءة وتحليل ملفات JSON:**
   - Microsoft Learn — `JavaScriptSerializer`: https://learn.microsoft.com/ar-sa/dotnet/api/system.web.script.serialization.javascriptserializer
   - شرح JSON (`Serialize` و`Deserialize`) في C# — كود بالمصري: https://www.youtube.com/watch?v=FkrbyR2uigE
2. **عرض `Form` داخل `Panel`:**
   - Microsoft Learn — `Form.TopLevel`: https://learn.microsoft.com/ar-sa/dotnet/api/system.windows.forms.form.toplevel
   - فتح `Form` داخل `Panel` في C# — محمد عيد عطوة: https://www.youtube.com/watch?v=NVJmksrRzes
3. **جداول البيانات والنقر المزدوج (`DataGridView`):**
   - Microsoft Learn — نظرة عامة على `DataGridView`: https://learn.microsoft.com/ar-sa/dotnet/desktop/winforms/controls/datagridview-control-overview-windows-forms
   - Microsoft Learn — `DataGridView.CellDoubleClick`: https://learn.microsoft.com/ar-sa/dotnet/api/system.windows.forms.datagridview.celldoubleclick
   - خصائص وأحداث `DataGridView` — Z-Codeaty: https://www.youtube.com/watch?v=NuiK4Q-93U0
4. **الرسم البياني (`Chart`):**
   - Microsoft Learn — `Chart` (`DataVisualization.Charting`): https://learn.microsoft.com/ar-sa/dotnet/api/system.windows.forms.datavisualization.charting.chart
   - استخدام أداة الرسم البياني `Chart` في C# — Hassouna Academy: https://www.youtube.com/watch?v=SaA_7Mb95hQ

---

**ملاحظة حول ملفات البيانات:** الملفات الخمسة (`2026-12-01.json` إلى `2026-12-05.json`) في مجلد `CurrencyConverterApp/Data/` هي الملفات الرسمية المستخرجة من أرشيف `Data.rar` المرفق مع المشروع.
