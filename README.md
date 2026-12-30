# Currency Converter Application — نظام تحويل العملات

تطبيق مكتبي بلغة C# وWindows Forms لعرض أسعار الصرف من ملفات JSON يومية، والتحويل بين العملات، وحفظ الأزواج المفضلة مؤقتاً، وتحليل تغيّر الأسعار. يعمل دون إنترنت ودون قاعدة بيانات.

## التشغيل
1. افتح `CurrencyConverter.sln` في Visual Studio (يحتاج .NET Framework 4.7.2).
2. اضغط F5.
3. بيانات الدخول: `Admin` / `123`.

ملفات الأسعار في مجلد `Data` وتُنسخ تلقائياً بجانب البرنامج عند البناء.

## الأصناف (Classes)
| الصنف | الملف | الوظيفة |
|---|---|---|
| `RateSheet` | Services.cs | أسعار يوم واحد: التاريخ وقاموس الأسعار |
| `RateFile` | Services.cs | شكل ملف JSON كما يُقرأ |
| `IRateRepository` | Services.cs | واجهة برمجية لمصدر الأسعار |
| `JsonRateRepository` | Services.cs | قراءة ملفات JSON والتحقق منها وحفظها في الأرشيف |
| `Converter` | Services.cs | معادلة التحويل، منفصلة عن أحداث الأزرار |
| `Ui` | Program.cs | الألوان ورسائل التنبيه العربية |
| `BaseForm` | Program.cs | الصنف الأب للشاشات: الاتجاه العربي وإنشاء العناصر |
| `LoginForm` | Program.cs | تسجيل الدخول |
| `MainForm` | Program.cs | القائمة الجانبية وعرض الصفحات داخل Panel |
| `HomePage` | Pages.cs | الصفحة الترحيبية |
| `RatesPage` | Pages.cs | عرض الأسعار حسب التاريخ واستيراد JSON |
| `ConvertPage` | Pages.cs | التحويل بأحدث الأسعار |
| `FavoritesPage` | Pages.cs | الأزواج المفضلة |
| `HistoryPage` | Pages.cs | الرسم البياني والإحصاءات |

## مبادئ OOP
- **التغليف:** الأرشيف `private` داخل `JsonRateRepository`، ولا يُعدَّل إلا عبر دالة الاستيراد بعد التحقق.
- **التجريد:** `BaseForm` صنف `abstract`، و`IRateRepository` تحدد الوظائف دون تفاصيل التنفيذ.
- **الوراثة:** كل الشاشات ترث `BaseForm`.
- **تعدد الأشكال:** `MainForm.OpenShahd` تستقبل أي صفحة من نوع `BaseForm`، والشاشات تتعامل مع `IRateRepository` لا مع الصنف الفعلي.

## تراكيب البيانات (Data Structures)
| التركيب | الاستخدام | السبب |
|---|---|---|
| `Dictionary<string, decimal>` | أسعار اليوم | الوصول للسعر مباشرة برمز العملة |
| `SortedList<DateTime, RateSheet>` | الأرشيف الزمني | مرتب بالتاريخ دائماً، وآخر عنصر هو الأحدث |
| `List<Tuple<string, string>>` | المفضلة | زوج عملات بسيط، ويسهل كشف تكراره |
| `List<decimal>` | قيم الرسم | حساب الأدنى والأعلى والمتوسط |

## قاعدة الحساب
الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)

## حالات الاختبار (Test Cases)
| # | الحالة | المتوقع | النتيجة الفعلية |
|---|---|---|---|
| 1 | تحويل 100 USD إلى ILS بأسعار 2026-12-01 | 324.82 | 324.82 — نجح |
| 2 | تحويل 100 ILS إلى USD بأسعار 2026-12-01 | 30.79 | 30.79 — نجح |
| 3 | تحويل 1000 ILS إلى JOD بأسعار 2026-12-01 | 218.27 | 218.27 — نجح |
| 4 | ملف بتاريخ غير صحيح أو سعر سالب أو دون USD | رفض الملف | رُفض — نجح |
| 5 | ملف فارغ أو ليس JSON | رفض الملف | رُفض — نجح |
| 6 | استخدام زوج محدد من المفضلة | فتح التحويل بالزوج نفسه | نجح |
| 7 | حذف زوج محدد من المفضلة | حذف الزوج المحدد فقط | نجح |
| 8 | تسجيل الخروج | مسح المفضلة | نجح |
| 9 | الدخول بـ Admin / 123 | فتح النظام | نجح |
| 10 | الدخول بكلمة مرور خاطئة | رسالة ومسح كلمة المرور | نجح |
| 11 | سعر ILS في 2026-12-01 ثم 2026-12-05 | 3.2482 ثم 3.2839 | 3.2482 ثم 3.2839 — نجح |
| 12 | إضافة USD إلى ILS للمفضلة مرتين | صف واحد فقط | صف واحد — نجح |
| 13 | تحليل ILS من 2026-12-01 إلى 2026-12-05 | 5 نقاط، وأعلى سعر 3.2904 | |

## المصادر والمراجع
- قراءة JSON: [JavaScriptSerializer.Deserialize](https://learn.microsoft.com/en-us/dotnet/api/system.web.script.serialization.javascriptserializer.deserialize?view=netframework-4.8.1)
- عرض Form داخل Panel: [Form.TopLevel](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.toplevel?view=netframework-4.8.1)
- النقر المزدوج في الجدول: [DataGridView.CellDoubleClick](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview.celldoubleclick?view=windowsdesktop-9.0)
- الرسم البياني: [Chart Class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datavisualization.charting.chart?view=netframework-4.8.1)
- أداة الذكاء الاصطناعي Claude: المساعدة في كتابة الكود ومراجعته واختباره وإعداد التوثيق
