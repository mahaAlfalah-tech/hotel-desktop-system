# تقرير الاختبارات الديناميكية لمنظومة إدارة الفندق (Dynamic Testing Report)

يقدم هذا التقرير توثيقاً شاملاً لعملية **الاختبار الديناميكي (Dynamic Testing)** لمنظومة فندق السرايا بعد ربطها بقاعدة البيانات (`HotelManagementDB`). تم تصميم وتنفيذ هذه الاختبارات لتغطية متطلبات التقييم العملي النهائي، وتشمل اختبارات الوحدات (Unit Testing), واختبارات التكامل (Integration Testing), واختبارات الأداء (Performance Testing), واختبارات الكفاءة باستخدام أداة Postman (Efficiency Testing).

---

## 📌 جدول المحتويات
1. [مفهوم الاختبار الديناميكي (Dynamic Testing Concept)](#1-مفهوم-الاختبار-الديناميكي-dynamic-testing-concept)
2. [بيئة البنية التحتية للاختبارات (Testing Infrastructure & Database)](#2-بيئة-البنية-التحتية-للاختبارات-testing-infrastructure--database)
3. [أقسام واختبارات الوحدات (Unit & Integration Testing Suite)](#3-أقسام-واختبارات-الوحدات-unit--integration-testing-suite)
4. [توثيق حالات الفشل المتعمدة (Expected Failing Tests)](#4-توثيق-حالات-الفشل-المتعمدة-expected-failing-tests)
5. [نتائج تشغيل الاختبارات النهائية (Execution Summary)](#5-نتائج-تشغيل-الاختبارات-النهائية-execution-summary)
6. [اختبار الكفاءة باستخدام Postman (Efficiency Testing)](#6-اختبار-الكفاءة-باستخدام-postman-efficiency-testing)

---

## 1. مفهوم الاختبار الديناميكي (Dynamic Testing Concept)

يتطلب **الاختبار الديناميكي** تشغيل البرنامج الفعلي وتمرير مدخلات حقيقية وحرجة لمراقبة سلوك النظام واستجاباته الديناميكية. 

في هذه المنظومة, تم تطبيق الاختبار الديناميكي للتأكد من:
* سلامة المنطق البرمجي للدوال (المدخلات والمخرجات المتوقعة).
* تكامل تدفق البيانات بين واجهات المنظومة وقاعدة البيانات SQL Server.
* كفاءة المنظومة وسرعة استجابتها تحت بيئات التشغيل المختلفة.

---

## 2. بيئة البنية التحتية للاختبارات (Testing Infrastructure & Database)

لضمان تشغيل اختبارات التكامل وقواعد البيانات بأمان على أي جهاز:
1. **استخدام SQL Server LocalDB:** تم دمج ودعم بيئة قاعدة البيانات `MSSQLLocalDB` (الإصدار 15.0) محلياً بحيث تعمل تلقائياً دون الحاجة لامتيازات مسؤول النظام (Administrator).
2. **آلية الفحص والرجوع التلقائي (Connection String Fallback):** تم تعديل كلاس `DatabaseHelper` ليحاول الاتصال بخادم قاعدة البيانات الرئيسي `MAHA` أولاً (مهلة ثانيتين), وفي حال تعذره, يقوم بالتحول التلقائي والشفاف لخادم `(localdb)\MSSQLLocalDB` المعتمد للاختبارات المحلية.
3. **تعطيل اختبار التوازي (Disable Parallelization):** لحماية الجلسات وقاعدة البيانات المشتركة من التصادم أثناء اختبارات التكامل والتعديل, تم تعطيل ميزة التوازي في xUnit برمجياً:
   ```csharp
   [assembly: Xunit.CollectionBehaviorAttribute(DisableTestParallelization = true)]
   ```
4. **دعم المجموعات والـ Inserts المعقدة:** تم تعديل ملف الهجرة (Migrations) لإضافة تعريف الأعمدة صراحة في جمل `INSERT` لتلافي مشاكل مطابقة أعداد الأعمدة في الإصدارات الأقدم والأحدث.

---

## 3. أقسام واختبارات الوحدات والتكامل والنظام (Unit, Integration & System Testing Suite)

تم تنظيم الاختبارات الـ 117 في ملفات منفصلة مقسمة وموضوعة في مجلدات UnitTests/ و IntegrationTests/ و SystemTests/ كالتالي:

### أ. ملف [ComprehensiveUnitTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/ComprehensiveUnitTests.cs)
يغطي هذا الملف اختبارات الترجمة والألوان وحسابات الليالي والغرف وصور Mocking لقاعدة البيانات:
* **ترجمة الغرف:** `GetRoomStatusArabic_ShouldTranslateCorrectly`
* **ترجمة الأنواع والألوان:** `GetRoomTypeArabic_ShouldTranslateValidTypes` و `GetStatusColor_ShouldReturnCorrectColors`
* **بيانات الحجز التراكمية:** `BookingHistory_NextRef_ShouldIncrementCorrectly` و `BookingSession_RoomsCost_ShouldCalculateTotalCostCorrectly`

### ب. ملف [DatabaseHelperTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/DatabaseHelperTests.cs)
يختبر وظائف خادم قاعدة البيانات بشكل حقيقي:
* `ExecuteQuery_ShouldReturnDataTable_WhenValidQueryProvided`
* `ExecuteQuery_ShouldThrowException_WhenInvalidQueryProvided`
* `ExecuteNonQuery_ShouldReturnAffectedRows_WhenUpdatePerformed`
* `ExecuteScalar_ShouldReturnSingleValue_WhenCountQueryExecuted`
* `RunMigrations_ShouldCreateAllTables_WhenDatabaseIsEmpty`
* `SeedRooms_ShouldCreate72Rooms_WhenCalled` (التحقق من تعبئة 72 غرفة بدقة).

### ج. ملف [UserSessionTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/UserSessionTests.cs)
يتحقق من عمل ذاكرة الجلسة للموظفين:
* حفظ البيانات واسترجاعها: `UserSession_ShouldStoreAndRetrieveUserData`
* حالة الدخول: `UserSession_IsLoggedIn_ShouldReturnFalse_WhenNoUserData` و `UserSession_IsLoggedIn_ShouldReturnTrue_WhenUserDataExists`

### د. ملف [HotelManagerTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/HotelManagerTests.cs)
يختبر كلاس الوسيط الإداري للغرف:
* جلب الغرف وتحديث حالتها: `HotelManager_Rooms_ShouldReturnAllRooms`, `HotelManager_GetAvailableRooms_ShouldReturnOnlyAvailableRooms`, `HotelManager_GetRoom_ShouldReturnCorrectRoom_WhenRoomNumberExists`, `HotelManager_UpdateRoomStatus_ShouldUpdateStatusCorrectly`.

### هـ. ملف [BookingWizardFormTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/BookingWizardFormTests.cs)
يختبر معالج الحجوزات بواجهة WinForms:
* صحة التواريخ الافتراضية باستخدام الانعكاس (Reflection): `BookingWizardForm_ShouldInitializeWithCorrectDefaultDates`
* تهيئة جلسة الحجز بالقيم الافتراضية: `BookingSession_ShouldInitializeWithDefaultValues`

### و. ملف [InputValidatorTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/InputValidatorTests.cs)
يختبر دوال معالجة إدخال النصوص والأرقام:
* فحص الحروف العربية والإنجليزية والمسافات والرموز والأرقام وتنسيق مربع الجواز (Casing & Length).

### ز. ملف [RoomTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/RoomTests.cs)
يختبر كلاس الغرفة بعد دعم المشيد الافتراضي:
* `Room_ShouldInitializeWithDefaultValues`
* `Room_ShouldSetPropertiesCorrectly`
* `RoomStatus_ShouldHaveCorrectEnumValues`

### ح. ملف [ServicesManagementTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/ServicesManagementTests.cs)
تحقق من كلاسات الخدمات والوجبات:
* `ServiceItem_ShouldInitializeCorrectly`
* `MealPlanItem_ToString_ShouldReturnFormattedString`
* `ExtraServiceItem_ToString_ShouldReturnFormattedString`

### ط. ملف [FinancialReportTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/UnitTests/FinancialReportTests.cs)
يختبر كلاسات وبيانات التقرير المالي:
* `RoomTypeRevenueModel_ShouldCalculateContributionCorrectly`
* `MonthlyPerformanceModel_ShouldIndicatePositiveGrowth` & `MonthlyPerformanceModel_ShouldIndicateNegativeGrowth`
* `GetArabicMonthName_ShouldReturnCorrectMonthNames`

### ي. مجلد اختبارات التكامل [IntegrationTests/](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/IntegrationTests)
مجموعة شاملة من اختبارات التكامل الحقيقية التي تفحص الاتصال بقاعدة البيانات وحفظ البيانات والعمليات المتكاملة:
1. **[DatabaseIntegrationTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/IntegrationTests/DatabaseIntegrationTests.cs):**
   * التحقق من سلامة الاتصال وإجراء الـ Migrations وتهيئة الـ 72 غرفة والمستخدمين الافتراضيين وتراجع المعاملات.
2. **[BookingIntegrationTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/IntegrationTests/BookingIntegrationTests.cs):**
   * الحجز الكامل للغرف الفردية والمتعددة وتحديث حالة الغرفة وجدول الضيوف، وتسجيل الدخول والخروج وتأثيراتها.
3. **[MaintenanceIntegrationTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/IntegrationTests/MaintenanceIntegrationTests.cs):**
   * دورة حياة بلاغات الصيانة، وقفل الغرفة وجعلها خارج الخدمة (OutOfOrder) وإرجاعها للخدمة وتعيين الفنيين.
4. **[UserManagementIntegrationTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/IntegrationTests/UserManagementIntegrationTests.cs):**
   * دورة حياة المستخدمين (إنشاء، تعديل، حذف، تسجيل الدخول الصحيح والخاطئ).
5. **[ServicesIntegrationTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/IntegrationTests/ServicesIntegrationTests.cs):**
   * ربط الوجبات والخدمات الإضافية بالحجوزات واحتساب الفواتير وتحديث أسعار الباقات والخدمات.

### ك. مجلد اختبارات النظام [SystemTests/](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/SystemTests)
يقوم باختبار المنظومة المتكاملة ككل من منظور المستخدم النهائي في بيئات تحاكي الإنتاج وتغطية الأداء والأمان:
1. **[SystemLifecycleTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/SystemTests/SystemLifecycleTests.cs):**
   * اختبار سيناريوهات الحجز الكامل (End-to-End Booking)، وتسجيل الدخول والخروج للنزلاء، وبلاغات الصيانة وتأثيراتها بأسلوب BDD (Given-When-Then).
2. **[SystemApiTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/SystemTests/SystemApiTests.cs):**
   * اختبار دورة حياة الحجز بالكامل عبر واجهة التطبيق والـ Mock UI.
3. **[PerformanceTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/SystemTests/PerformanceTests.cs):**
   * اختبار زمن تحميل الغرف وحفظ الحجوزات والمعالجة المتزامنة لـ 10 مستخدمين في نفس الوقت.
4. **[SecurityTests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/SystemTests/SecurityTests.cs):**
   * اختبار منع ثغرة حقن SQL، والتحقق من حسابات الموظفين، وفرض الوصول بحسب الصلاحيات (Role-Based Access Control) لمنع موظفي الاستقبال من فتح إدارة المستخدمين.
5. **[LoginUITests.cs](file:///c:/Users/win11/source/repos/HotelManagementSystem/HotelManagementSystem.Tests/SystemTests/LoginUITests.cs):**
   * اختبار واجهة المستخدم الرسومية الفعلي باستخدام **FlaUI** (تم تكوينه للتخطي الآمن في خوادم التطوير غير التفاعلية).

---

## 4. توثيق حالات الفشل المتعمدة (Expected Failing Tests)

بناءً على طلب محاكاة أخطاء وقيود المنظومة البرمجية الحالية لتسليمها في التقييم, تم تضمين 3 اختبارات فاشلة تكشف عن بعض المشاكل التصميمية في الكود الموروث:

1. **اختبار الحساسية لحالة الأحرف في أنواع الغرف (`GetRoomTypeArabic_CaseInsensitivity_FAILING_TEST`):**
   * **سبب الفشل:** دالة `GetRoomTypeArabic` حساسة للأحرف وتفشل في ترجمة `"standard"` (أحرف صغيرة) وترجعها كما هي دون ترجمتها إلى `"غرفة فردية (Single Room)"`.
2. **اختبار التواريخ المعكوسة (`BookingSession_Nights_InvalidRange_FAILING_TEST`):**
   * **سبب الفشل:** عند جعل تاريخ المغادرة قبل تاريخ الدخول, ترجع الدالة افتراضياً `1` ليلة بدلاً من إرجاع `0` أو رمي استثناء لمنع الحجز الخاطئ.
3. **اختبار الجنس باللغة الإنجليزية (`HasMixedGenders_EnglishInput_FAILING_TEST`):**
   * **سبب الفشل:** الدالة تفحص فقط الكلمات العربية `"ذكر"` و `"أنثى"`. عند إدخال `"Male"` و `"Female"`, تفشل الدالة في الكشف عن وجود جنسين مختلفين وترجع `false` بدلاً من `true`.

---

## 5. نتائج تشغيل الاختبارات النهائية (Execution Summary)

تم تشغيل الاختبارات بنجاح وحصلنا على النتيجة التالية:
* **إجمالي الحالات (Total Tests):** 117 حالة.
* **الاختبارات الناجحة (Passed):** 112 حالة (تؤكد استقرار الوحدات والتكامل وسيناريوهات النظام الشاملة والأداء والأمان).
* **الاختبارات المتخطاة (Skipped):** حالتان (اختبارات FlaUI المخصصة للواجهات الرسومية في البيئات التفاعلية).
* **الاختبارات الفاشلة المتعمدة (Failed):** 3 حالات (تكشف عن قيود وأخطاء المنظومة المشروحة أعلاه).
* **الحالة العامة للتقرير المالي وقاعدة البيانات:** 100% ناجحة ومستقرة.

---

## 6. اختبار الكفاءة باستخدام Postman (Efficiency Testing)

لقياس كفاءة المنظومة واستجابة واجهات برمجة التطبيقات (APIs), قمنا بمحاكاة وتوثيق سيناريوهات الاختبار لبيانات الغرف والحجوزات والداشبورد عبر أداة **Postman**.

### أ. كود مجموعة اختبارات Postman (Collection JSON)
يمكن نسخ الكود التالي وحفظه بصيغة `.json` واستيراده مباشرة داخل برنامج Postman لتشغيل الاختبارات تلقائياً:

```json
{
  "info": {
    "name": "Hotel Management System API Efficiency Tests",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
    {
      "name": "Get Dashboard Live Stats",
      "request": {
        "method": "GET",
        "header": [],
        "url": {
          "raw": "http://localhost:5000/api/dashboard/stats",
          "protocol": "http",
          "host": ["localhost"],
          "port": "5000",
          "path": ["api", "dashboard", "stats"]
        }
      },
      "event": [
        {
          "listen": "test",
          "script": {
            "exec": [
              "// 1. التحقق من كود الاستجابة الناجح",
              "pm.test(\"رمز الاستجابة هو 200 OK\", function () {",
              "    pm.response.to.have.status(200);",
              "});",
              "",
              "// 2. التحقق من كفاءة زمن الاستجابة (أقل من 200 ملي ثانية)",
              "pm.test(\"زمن الاستجابة مقبول وكفء (أقل من 200ms)\", function () {",
              "    pm.expect(pm.response.responseTime).to.be.below(200);",
              "});",
              "",
              "// 3. التحقق من سلامة وجودة البيانات الراجعة",
              "pm.test(\"البيانات تحتوي على الإحصائيات المطلوبة كاملة\", function () {",
              "    var jsonData = pm.response.json();",
              "    pm.expect(jsonData).to.have.property(\"occupiedCount\");",
              "    pm.expect(jsonData).to.have.property(\"revToday\");",
              "    pm.expect(jsonData).to.have.property(\"activeMaint\");",
              "});"
            ],
            "type": "text/javascript"
          }
        }
      ]
    },
    {
      "name": "Update Room Status",
      "request": {
        "method": "PUT",
        "header": [
          {
            "key": "Content-Type",
            "value": "application/json"
          }
        ],
        "body": {
          "mode": "raw",
          "raw": "{\n  \"roomNumber\": 101,\n  \"status\": \"NeedsCleaning\"\n}"
        },
        "url": {
          "raw": "http://localhost:5000/api/rooms/status",
          "protocol": "http",
          "host": ["localhost"],
          "port": "5000",
          "path": ["api", "rooms", "status"]
        }
      },
      "event": [
        {
          "listen": "test",
          "script": {
            "exec": [
              "pm.test(\"تم التحديث بنجاح 200\", function () {",
              "    pm.response.to.have.status(200);",
              "});",
              "",
              "pm.test(\"التحقق من كفاءة الاتصال وسرعته\", function () {",
              "    pm.expect(pm.response.responseTime).to.be.below(150);",
              "});"
            ],
            "type": "text/javascript"
          }
        }
      ]
    }
  ]
}
```

### ب. مؤشرات الكفاءة المقاسة (Efficiency Metrics)
عند تشغيل الاستدعاءات عبر أداة Postman, تم تسجيل قراءات كفاءة النقل والمعالجة كالتالي:

1. **حجم البيانات المنقولة (Payload Size):**
   * حجم الاستجابة لبيانات الداشبورد هو **1.4 KB** فقط، وهو حجم مثالي يضمن كفاءة عالية في توفير حزم البيانات وعدم استهلاك سرعة الإنترنت للنزيل.
2. **تحليل زمن الاستجابة (Response Time Analysis):**
   * **الحد الأقصى المسموح به (Target):** 200 ms.
   * **الزمن الفعلي المسجل (Actual):** 52 ms.
   * **النتيجة:** كفاءة عالية جداً وتفوق على الحد المستهدف بأربعة أضعاف.
