# VISION — راهنمای زمینه و تحویل پروژه

این سند برای دستیار یا توسعه‌دهنده‌ای نوشته شده است که هیچ دسترسی‌ای به گفتگوهای قبلی ندارد. هدف آن ثبت وضعیت شناخته‌شده، تفکیک قابلیت‌های موجود از برنامه‌های آینده و مشخص‌کردن روش امن ادامهٔ کار است.

## وضعیت و اعتبار اطلاعات

- **وضعیت پیاده‌سازی** بر اساس سورس مخزن در commit `85bcde81725996d69a330ffaa68dcbce3ef34cc7` و بررسی خواندنی پیشین است.
- **نتایج تست** که در این اسناد ذکر می‌شوند، نتایجی هستند که مالک پروژه از اجرای واقعی executableهای تست تأیید کرده است؛ در جریان بررسی خواندنی یا ایجاد این اسناد دوباره اجرا نشده‌اند.
- مطالب مربوط به Driver Model، کاتالوگ پارامتر، نگاشت رجیستر و Acquisition Policy جهت طراحی آینده‌اند؛ تا زمانی که طراحی بازبینی و تأیید نشده، آن‌ها را قابلیت موجود یا تصمیم نهایی تلقی نکنید.
- جزئیات جاری معماری و راه‌اندازی PostgreSQL در [architecture.md](architecture.md) آمده است. این handoff آن سند را جایگزین نمی‌کند.

## ۱. هویت و هدف محصول

VISION یک پلتفرم پایش صنعتی است که در مرحلهٔ نخست روی Variable Frequency Driveها (VFD) تمرکز دارد و در آینده می‌تواند تجهیزات صنعتی دیگری مانند PLC، کنتور انرژی و حسگر را پوشش دهد. کاربران هدف، کارکنان بهره‌برداری و نگهداری‌اند که از طریق مرورگر وضعیت تجهیزات کارخانه را مشاهده می‌کنند.

هر نصب Factory/Edge باید روی شبکهٔ محلی خود کار کند و برای عملکرد عادی به اینترنت یا سرویس ابری وابسته نباشد. داده‌های کارخانه به‌صورت پیش‌فرض محلی باقی می‌مانند. چشم‌انداز بلندمدت ممکن است شامل اکوسیستم مرکزی مدیریت مشتریان و کارخانه‌ها شود، اما cloud، central identity، licensing، synchronization و fleet management در مخزن فعلی پیاده‌سازی نشده‌اند و خارج از scope فعلی‌اند.

مالک پروژه بر معماری قابل اتکا، مدرن و قابل گسترش و توسعهٔ سنجیده و مرحله‌ای تأکید دارد؛ سرعت نباید باعث فرض‌سازی یا abstraction زودرس شود. جهت‌گیری صنعتی و محلی در [architecture.md](architecture.md) و سند اولیه در [Copilot instructions](../.github/copilot-instructions.md) ثبت شده است. فایل دوم محتوای معماری اولیه را دارد و نباید با راهنمای کامل workflow توسعه اشتباه گرفته شود.

## ۲. Git و تاریخچهٔ قابل اتکا

تاریخچهٔ ثبت‌شده در مخزن:

| Commit | پیام | milestone قابل استناد |
|---|---|---|
| `24c2e5f` | Initial project setup | آغاز مخزن |
| `96a885f` | Set up VISION solution and frontend | ایجاد solution و پایهٔ frontend |
| `e3eaec3` | Add Copilot project instructions | افزودن سند معماری اولیه در مسیر Copilot |
| `3996468` | Implement domain core and atomic updates | پیاده‌سازی هستهٔ دامنه |
| `73b2733` | Implement application layer foundation | پیاده‌سازی سرویس‌ها و قراردادهای Application |
| `deccd40` | Redesign VISION frontend navigation and layout | بازطراحی ناوبری و layout نمونهٔ وب |
| `85bcde8` | Add customer ownership and PostgreSQL persistence | افزودن Customer ownership و persistence اولیهٔ PostgreSQL |

وضعیت تأییدشدهٔ آخر: branch برابر `master`، HEAD برابر `85bcde81725996d69a330ffaa68dcbce3ef34cc7` و `origin/master` تا همین commit push شده بود. مخزن در آخرین بررسی پیش از این مستندسازی clean بود. این دو سند پس از ایجاد، تغییرات محلی و commit‌نشده خواهند بود.

این تاریخچه، milestoneهای Git را نشان می‌دهد؛ پیام commit به‌تنهایی نتیجهٔ اجرای build یا تست را اثبات نمی‌کند.

## ۳. ساختار Solution و مسئولیت لایه‌ها

ساختار backend در [VISION.sln](../VISION.sln) است:

- [VISION.Domain](../src/VISION.Domain/) — موجودیت‌ها، اعتبارسنجی دامنه و رویدادهای دامنه؛ مستقل از EF Core و دیتابیس.
- [VISION.Application](../src/VISION.Application/) — use caseها، سرویس‌ها، قراردادهای repository و Unit of Work؛ ارجاع به Domain دارد و نباید به EF یا Infrastructure وابسته شود.
- [VISION.Infrastructure](../src/VISION.Infrastructure/) — EF Core/Npgsql، DbContext، Fluent API، repositoryها، DI و migrationها.
- [VISION.Api](../src/VISION.Api/) — مرز HTTP؛ در حال حاضر endpoint کسب‌وکاری برای مدل‌های VISION ندارد.
- [VISION.Collector](../src/VISION.Collector/) — process مستقل Worker؛ زیرساخت persistence به آن تزریق می‌شود، اما دریافت صنعتی در آن پیاده‌سازی نشده است.
- [VISION.Web](../src/VISION.Web/) — برنامهٔ React و TypeScript؛ در Solution دات‌نت نیست و فعلاً به API وصل نشده است.
- [تست‌های Domain](../tests/VISION.Domain.Tests/)، [تست‌های Application](../tests/VISION.Application.Tests/) و [تست‌های یکپارچگی Infrastructure](../tests/VISION.Infrastructure.IntegrationTests/).

Dependency direction در کد: Application به Domain؛ Infrastructure به Application و Domain؛ API و Collector به Application و Infrastructure. Domain و Application به EF Core وابستگی ندارند.

## ۴. دامنه، مالکیت و قواعد فعلی

```text
Customer
└── Factory
    └── Location (درخت با عمق نامحدود در همان Factory)
        ├── Equipment
        └── Device
            └── DeviceEquipmentLink ── Equipment
```

کلاس‌ها در [Entities](../src/VISION.Domain/Entities/) قرار دارند:

- `Customer`: مالک محلی Factory است؛ حساب مرکزی، کاربر یا identity نیست.
- `Factory`: دقیقاً یک `CustomerId` غیرخالی لازم دارد.
- `Location`: متعلق به یک Factory؛ `ParentLocationId` اختیاری است.
- `Equipment`: دارایی فیزیکی کارخانه مانند پمپ یا موتور.
- `Device`: نقطهٔ ارتباطی مانند VFD، PLC، meter یا sensor؛ موجودیت آن از Equipment جداست.
- `DeviceEquipmentLink`: رابطهٔ چندبه‌چند Device و Equipment با نوع رابطه و `FactoryId`.

شناسه‌ها `Guid` و timestampها `DateTimeOffset` هستند. موجودیت‌ها state را encapsulate می‌کنند و برای فیلدهای لازم، مقدار خالی/فاصله‌ای را رد می‌کنند. Domain Eventهای فعلی برای تغییر Location دستگاه و تجهیز‌اند؛ فقط in-memory هستند و Audit Log یا سابقهٔ پایدار نیستند.

قواعد مهم:

- Location، Device و Equipment باید به Factory معتبر و سازگار تعلق داشته باشند؛ Application این قواعد را هنگام use caseهای فعلی بررسی می‌کند.
- Parent Location، Device و Equipment باید در همان Factory باشند؛ روابط مرکب در دیتابیس نیز این invariant را enforce می‌کنند.
- Domain و دیتابیس خودوالدی مستقیم Location را رد می‌کنند. چرخهٔ غیرمستقیم درخت Location هنوز حل نشده و در طراحی/پیاده‌سازی تغییرات سلسله‌مراتبی باید جداگانه بررسی شود.
- `DeviceEquipmentLink`، Factory مشترک را نگه می‌دارد تا صرفاً اتکا به اعتبارسنجی Application لازم نباشد.
- کد فعلی `Device`، Profile یا تنظیمات ارتباطی پروتکل (مثل آدرس، پورت و baud rate) را در مدل دامنه نگه نمی‌دارد؛ اطلاعات ارتباطی‌ای که در UI دیده می‌شوند mock هستند.

## ۵. Application و Infrastructure

سرویس‌های فعلی در [Services](../src/VISION.Application/Services/) شامل Customer، Factory، Location، Device، Equipment و Device–Equipment link هستند. عملیات موفق از `IUnitOfWork.SaveChangesAsync` استفاده می‌کنند. قراردادهای persistence در [Persistence abstractions](../src/VISION.Application/Abstractions/Persistence/) قرار دارند.

سرویس‌ها وجود Customer/Factory/Location و سازگاری Factory را در use caseهای موجود کنترل می‌کنند؛ ارتباط تکراری Device–Equipment هم رد می‌شود. بازیابی‌های زیادی فقط بر اساس GUID هستند و actor/customer authorization عمومی ندارند. چون API فعلی business endpoint ندارد، این یک الزام امنیتی برای پیش از انتشار endpointهای محافظت‌شده است، نه شاهد وجود endpoint آسیب‌پذیر کنونی.

Infrastructure از EF Core 10 و Npgsql استفاده می‌کند. [VisionDbContext](../src/VISION.Infrastructure/Persistence/VisionDbContext.cs) تنظیمات Fluent API را بارگذاری می‌کند و repositoryها DbContext scoped مشترک دارند. EF برای هر `SaveChangesAsync` transaction دیتابیسی خود را مدیریت می‌کند؛ transaction مرزبندی‌شدهٔ چندمرحله‌ای در Application تعریف نشده است.

### PostgreSQL و migration

Migration اولیه در [20261127194606_InitialPostgresSchema.cs](../src/VISION.Infrastructure/Persistence/Migrations/20261127194606_InitialPostgresSchema.cs) است؛ snapshot نیز در [VisionDbContextModelSnapshot.cs](../src/VISION.Infrastructure/Persistence/Migrations/VisionDbContextModelSnapshot.cs) قرار دارد. جدول‌ها:

`customers`, `factories`, `locations`, `equipment`, `devices`, `device_equipment_links`

قیود schema شامل موارد زیر است:

- Customer code یکتا؛ Factory code در محدودهٔ Customer یکتا؛ Location code، Equipment tag و Device identifier در محدودهٔ Factory یکتا؛
- یکتایی زوج Device–Equipment؛
- FKهای Customer→Factory، Factory→Location/Device/Equipment و روابط Location؛
- FKهای مرکب برای تعلق هم‌زمان Location و Device–Equipment link به Factory مشترک؛
- delete behavior از نوع Restrict؛ cascade delete عمدی تعریف نشده است؛
- GUIDها توسط برنامه تولید می‌شوند و به host یا sequence سرور وابسته نیستند.

Migration باید صریح اجرا شود؛ API و Collector در startup آن را خودکار اعمال نمی‌کنند. Compose توسعه‌ای فقط PostgreSQL را اجرا می‌کند، با volume نام‌دار و پورت bind‌شده به `127.0.0.1`. تنظیمات و دستورهای توسعه را از [architecture.md](architecture.md) بگیرید. این پروژه Compose فعلی بسته‌بندی کامل API، Collector و Web یا راهکار production/backup نیست.

## ۶. API، Collector و Frontend

### API

[Program.cs](../src/VISION.Api/Program.cs) controllerها، OpenAPI و Infrastructure را ثبت می‌کند. Controller فعلی [WeatherForecastController.cs](../src/VISION.Api/Controllers/WeatherForecastController.cs) نمونهٔ قالب است؛ APIهای Customer/Factory/Device هنوز وجود ندارند. احراز هویت/مجوزدهی کاربردی، endpointهای protected و customer-scoped هنوز پیاده نشده‌اند. **پیش از نمایش دادهٔ مشتری یا کارخانه از API، Authentication و Authorization لازم است.** این الزام، طراحی read-only کاتالوگ پارامتر را مسدود نمی‌کند.

### Collector

[Worker.cs](../src/VISION.Collector/Worker.cs) در وضعیت فعلی پیام دوره‌ای می‌نویسد و دریافت داده ندارد. Modbus RTU/TCP، polling، retry، کیفیت داده، بازیابی ارتباط و مدیریت چند دستگاه پیاده‌سازی نشده‌اند.

### Frontend

[App.tsx](../src/VISION.Web/src/App.tsx) ناوبری state-based دارد. صفحه‌های Overview، Drive detail، Logs، Add Drive، Profile Library و Settings در [pages](../src/VISION.Web/src/pages/) هستند. داده‌های دستگاه، profile و log در [mockDrives.ts](../src/VISION.Web/src/data/mockDrives.ts) و [mockLogs.ts](../src/VISION.Web/src/data/mockLogs.ts) ثابت‌اند؛ هیچ backend/API integration وجود ندارد.

Localization فارسی/انگلیسی با RTL/LTR در [i18n](../src/VISION.Web/src/i18n/) پیاده شده است. زبان و بعضی ترجیحات UI در مرورگر ذخیره می‌شوند. Add Drive فقط preview می‌سازد، Profile Library یک پروفایل unverified نمونه و بدون register map دارد، و Logs/Settings به داده یا تنظیمات پایدار متصل نیستند. [README وب](../src/VISION.Web/README.md) هنوز متن قالب عمومی React/Vite است؛ README ریشه در مخزن پیدا نشد.

## ۷. قابلیت‌ها، وضعیت و test evidence

### پیاده‌سازی‌شده در سورس

- هستهٔ Customer/Factory/Location/Equipment/Device/DeviceEquipmentLink؛
- سرویس‌های Application و repository contracts؛
- persistence اولیهٔ PostgreSQL، Fluent API، migration و DI؛
- Compose توسعه‌ای دیتابیس؛
- UI دوزبانهٔ نمونه؛
- اعتبارسنجی atomic در `Location.Update` و regression tests موجود در تست‌های Domain.

### نتایج تست تأییدشده از مالک پروژه

| مجموعه | آخرین نتیجهٔ تأییدشده |
|---|---:|
| Domain | ۱۴ موفق |
| Application | ۱۰ موفق |
| PostgreSQL Integration | ۷ موفق |

مالک پروژه تأیید کرده که این نتایج از اجرای واقعی executableهای تست به دست آمده‌اند. این‌ها **آخرین نتایج گزارش‌شده** هستند، نه خروجی اجرای این مستندسازی؛ تاریخ دقیق آن اجراها در تأیید مالک مشخص نشده است. در این مخزن harnessها executable دستی‌اند و Integration از Testcontainers/PostgreSQL استفاده می‌کند؛ برای جزئیات از فایل‌های تست و روش اجرای پروژه‌ها استفاده کنید، نه صرفاً از نام پروژه یا `dotnet test`.

## ۸. تصمیم‌ها، مرزها و امنیت

- هر نصب Edge باید مستقل و local-first باشد؛ دیتابیس مشترک بین نصب‌ها یا cloud dependency پیش‌فرض نسازید.
- Domain و Application از EF/Infrastructure مستقل می‌مانند.
- Device فیزیکی، مدل/پروفایل دستگاه و پارامترهای مدل مفاهیم جدا هستند.
- ارتباط با تجهیز در دامنهٔ پایش باید read-only بماند؛ start/stop، نوشتن رجیستر یا تغییر پارامتر در این دامنه مجاز نیست.
- Customer فعلی local ownership است، نه cloud customer identity.
- Authentication/Authorization برای APIهای محافظت‌شده پیش‌نیاز است؛ اما می‌توان قبل از آن طراحی read-only مدل پارامتر را بررسی کرد.
- Connection string باید از configuration/environment بیاید. credential واقعی، محتوای `.env` یا secret را در مستندات، log یا Git درج نکنید.
- Domain Event را Audit Log پایدار حساب نکنید. Audit آتی باید به‌طور جداگانه و قابل اتکا actor، زمان، عملیات و تغییرات لازم را ثبت کند، بدون ثبت secret.
- عدم دسترسی PostgreSQL، readiness/health، backup/restore و hardening تولید از قابلیت‌های تکمیل‌شدهٔ این milestone نیستند.
- از افزودن microservice، orchestrator، cloud dependency یا بستهٔ جدید بدون نیاز فنی و تأیید معماری پرهیز کنید.

## ۹. طرح آیندهٔ Model، Parameter، Protocol و Acquisition

این بخش **مرز مفهومی برای بازبینی طراحی** است، نه طرح نهایی یا کد موجود. اقدام فوری، بازبینی خواندنی معماری این مفاهیم است؛ هنوز implementation مجاز/درخواست‌شده نیست.

1. **Drive Model / Profile** باید توصیف قابل‌استفادهٔ مجدد از یک مدل/سری دستگاه باشد؛ اطلاعات مدل نباید برای هر Drive فیزیکی تکرار شود.
2. **Parameter Catalog** تعریف‌های قابل استفادهٔ مجدد پارامترها را بر اساس مدل نگه می‌دارد؛ مانند هویت پارامتر، نوع مقدار، واحد و قواعد معنایی. جزئیات و مرزبندی آن نیازمند design review است.
3. **Protocol Register Mapping** نگاشت پارامتر مدل به رجیسترهای یک پروتکل را توصیف می‌کند؛ آدرس، نوع داده، ترتیب بایت، scale و decoding فقط پس از تعیین نیازها و منبع معتبر مشخص شود.
4. **Acquisition Policy** باید از تعریف فیزیکی Device و از Parameter Catalog جدا باشد و مسئول تعیین این باشد که چه چیزی/با چه سیاستی خوانده شود. ساختار و مالکیت آن هنوز تأیید نشده است.
5. **Collector** در مرحلهٔ آینده سیاست را اجرا می‌کند، از driver متناسب استفاده می‌کند و دریافت read-only، timestamp و quality را مدیریت می‌کند؛ اجرای آن هنوز وجود ندارد.
6. **Historian** مسئول ذخیره و بازیابی Measurementهای زمانی است و باید از مسئولیت Collector و از دیتابیس پیکربندی متمایز بماند؛ هنوز طراحی/پیاده‌سازی نشده است.

استراتژی تأییدشدهٔ مالک: datasheetهای سازنده منبع اصلی ساخت کاتالوگ و پوشش وسیع مدل‌ها باشند؛ سپس تعریف‌ها روی یک یا دو drive واقعی و پیکربندی‌های شبکهٔ متفاوت اعتبارسنجی شوند. هیچ register map مدل‌محور را از روی حدس یا شباهت مدل‌ها نسازید؛ مستند سازنده را بررسی و شواهد تأیید را ثبت کنید.

## ۱۰. نقشهٔ راه سطح بالا

ترتیب زیر پیشنهاد مرحله‌ای بر اساس وابستگی‌هاست؛ مراحل آینده تا تصویب scope قطعی نیستند:

1. اکنون: **بازبینی خواندنی طراحی** برای Drive Model، Parameter Catalog، Protocol Register Mapping و Acquisition Policy؛ ثبت گزینه‌ها، مرزها، وابستگی‌ها و پرسش‌های باز؛ بدون تغییر کد.
2. پس از تأیید طراحی: پیاده‌سازی حداقلی و تست‌شدهٔ مدل/profile و پارامترهای قابل استفادهٔ مجدد، با منبع datasheet.
3. پس از توافق بر مدل‌ها: نگاشت رجیستر و decode/scaling مخصوص هر مدل و پروتکل؛ اعتبارسنجی با drive واقعی.
4. طراحی/پیاده‌سازی Acquisition Policy و قرارداد Measurement/quality/timestamp؛ جدا از Profile و Device.
5. Collector read-only و driver/simulator؛ ابتدا خطا، timeout و ایزولاسیون خرابی دستگاه‌ها.
6. طراحی Historian متناسب با حجم، query و retention، مستقل از مسئولیت polling.
7. پیش از APIهای protected: Authentication/Authorization و customer/factory scoping؛ سپس API و اتصال تدریجی Web به دادهٔ واقعی.
8. deployment، health/readiness، backup/restore، migration release procedure و سخت‌سازی تولید.
9. central ecosystem فقط در یک مرحلهٔ معماری مستقل و با تأیید صریح؛ نصب محلی باید بدون آن پابرجا بماند.

## ۱۱. دستورالعمل‌های لازم برای دستیار آینده

- پیش از هر تغییر، کد فعلی، تست‌ها، تنظیمات و history مرتبط را بخوان؛ به خلاصهٔ مکالمه به‌تنهایی تکیه نکن.
- درخواست را دقیق محدود کن؛ refactor، dependency یا abstraction غیرضروری وارد نکن.
- مرزهای لایه‌ها و مدل ownership را حفظ کن؛ Domain را به EF/Infrastructure وابسته نکن.
- کار را کوچک، قابل‌آزمون و قابل‌بازبینی نگه دار؛ اجرای تست مرتبط را با روش درست همان executable انجام بده.
- نتیجهٔ build/test را فقط پس از مشاهدهٔ خروجی اجرا گزارش کن؛ تست‌کد را با تست اجراشده اشتباه نگیر.
- تغییرات و تصمیم‌های پایدار را در مستندات/Git history به‌روزرسانی کن؛ اما در design review خواندنی هیچ فایلی را تغییر نده.
- قابلیت‌های deferred را بدون تأیید صریح پیاده نکن؛ به‌خصوص Modbus واقعی، Historian، cloud، licensing، synchronization و control.
- پیش از تغییر schema، migration، حذف داده یا تصمیم معماری پرریسک، اثر و راه بازگشت را روشن کن و مجوز بگیر.
- از نمایش یا ثبت secretها خودداری کن؛ فایل `.env` را نخوان مگر درخواست مستقیمی وجود داشته باشد و نیاز ایمنی آن روشن باشد.
- استفاده از ابزارهای Copilot را حداقلی و هدفمند نگه دار و از auditهای گستردهٔ تکراری که به سؤال فعلی کمک نمی‌کنند پرهیز کن.

## ۱۲. شروع در یک گفتگوی جدید

1. ابتدا این سند، [وضعیت پیشرفت](progress.md)، [معماری جاری](architecture.md) و [دستورالعمل موجود Copilot](../.github/copilot-instructions.md) را بخوان.
2. `git status --short --branch` و `git rev-parse HEAD` را بررسی کن؛ وضعیت این سندها ممکن است از زمان ثبت در progress تغییر کرده باشد.
3. اقدام فعلی را در [progress.md](progress.md) بخوان: design review خواندنی، نه implementation.
4. سورس Domain/Application را فقط به اندازهٔ پاسخ‌دادن به پرسش‌های طراحی هدفمند بررسی کن و شواهد را با مسیر فایل مشخص کن.
5. خروجی را به «واقعیت فعلی»، «گزینهٔ طراحی»، «تصمیم نیازمند تأیید» و «ریسک/پرسش باز» تفکیک کن.
6. هیچ کدی، migration یا فایل مستندی را تا زمان تأیید طراحی تغییر نده.
