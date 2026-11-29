# VISION — راهنمای زمینه و تحویل پروژه

این سند برای دستیار یا توسعه‌دهنده‌ای نوشته شده است که هیچ دسترسی‌ای به گفتگوهای قبلی ندارد. هدف آن ثبت وضعیت شناخته‌شده، تفکیک قابلیت‌های موجود از برنامه‌های آینده و مشخص‌کردن روش امن ادامهٔ کار است.

## وضعیت و اعتبار اطلاعات

- **وضعیت کد و Git** بر اساس بررسی 2026-11-28 است: `HEAD` برابر `31690174d37aedbe9d2a52e4d0413c643d0977c9` و با `origin/master` برابر بود. در working tree، foundation کاتالوگ در Domain/Application و تغییرات harnessها محلی و commit‌نشده‌اند.
- **نتایج تست** با منبع و زمان مشخص ثبت می‌شوند. Domain و Application در اجرای واقعی قابل مشاهده در نشست پیاده‌سازی اخیر به‌ترتیب ۲۱ و ۱۴ تست موفق داشتند؛ در کار مستندسازی فعلی build یا test اجرا نشده است. نتیجهٔ Integration قدیمی‌تر است و جداگانه برچسب خورده است.
- **Drive Model / Parameter Catalog** در حال حاضر foundation دامنه و Application دارد؛ آن را با persistence کامل اشتباه نگیرید. جداول، EF mapping و migration برای کاتالوگ وجود ندارند.
- **Acquisition Policy، Collector صنعتی، Historian و ارتباط Modbus** قابلیت‌های آینده‌اند و هنوز پیاده‌سازی نشده‌اند.
- جزئیات تثبیت‌شده و مرزهای معماری در [architecture.md](architecture.md) آمده است. این handoff آن سند را جایگزین نمی‌کند.

## ۱. هویت و هدف محصول

VISION یک پلتفرم پایش صنعتی است که در مرحلهٔ نخست روی Variable Frequency Driveها (VFD) تمرکز دارد و در آینده می‌تواند تجهیزات صنعتی دیگری مانند PLC، کنتور انرژی و حسگر را پوشش دهد. کاربران هدف، کارکنان بهره‌برداری و نگهداری‌اند که از طریق مرورگر وضعیت تجهیزات کارخانه را مشاهده می‌کنند.

هر نصب Factory/Edge باید روی شبکهٔ محلی خود کار کند و برای عملکرد عادی به اینترنت یا سرویس ابری وابسته نباشد. داده‌های کارخانه به‌صورت پیش‌فرض محلی باقی می‌مانند. چشم‌انداز بلندمدت ممکن است شامل اکوسیستم مرکزی مدیریت مشتریان و کارخانه‌ها شود، اما cloud، central identity، licensing، synchronization و fleet management در مخزن فعلی پیاده‌سازی نشده‌اند و خارج از scope فعلی‌اند.

مالک پروژه بر معماری قابل اتکا، مدرن و قابل گسترش و توسعهٔ سنجیده و مرحله‌ای تأکید دارد؛ سرعت نباید باعث فرض‌سازی یا abstraction زودرس شود. جهت‌گیری صنعتی و محلی در [architecture.md](architecture.md) و سند اولیه در [Copilot instructions](../.github/copilot-instructions.md) ثبت شده است. فایل Copilot اکنون علاوه بر معماری اولیه، قواعد نگهداری مستندات را نیز دارد.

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
| `3169017` | Add project context and progress documentation | افزودن handoff و ثبت progress |

وضعیت Git در بررسی 2026-11-28: branch برابر `master`، HEAD برابر `31690174d37aedbe9d2a52e4d0413c643d0977c9` و `origin/master` روی همان commit بود. پیش از مستندسازی، دو harness تست تغییرکرده و ۳۰ فایل جدید Domain/Application در working tree وجود داشتند؛ این‌ها تغییرات جاری کاتالوگ‌اند و نباید حذف یا بازنویسی شوند. پس از این به‌روزرسانی، چهار سند نیز تغییر محلی دارند؛ هیچ‌یک از این تغییرات commit نشده‌اند.

این تاریخچه، milestoneهای Git را نشان می‌دهد؛ پیام commit به‌تنهایی نتیجهٔ اجرای build یا تست را اثبات نمی‌کند.

## ۳. ساختار Solution و مسئولیت لایه‌ها

ساختار backend در [VISION.sln](../VISION.sln) است:

- [VISION.Domain](../src/VISION.Domain/) — موجودیت‌ها، اعتبارسنجی دامنه و رویدادها؛ شامل foundation کاتالوگ Manufacturer/DriveModel/Profile/Parameter/Mapping؛ مستقل از EF Core و دیتابیس.
- [VISION.Application](../src/VISION.Application/) — use caseها، سرویس‌ها، قراردادهای repository و Unit of Work؛ شامل سرویس‌ها و قراردادهای کاتالوگ، ارجاع به Domain دارد و نباید به EF یا Infrastructure وابسته شود.
- [VISION.Infrastructure](../src/VISION.Infrastructure/) — EF Core/Npgsql، DbContext، Fluent API، repositoryها، DI و migrationها.
- [VISION.Api](../src/VISION.Api/) — مرز HTTP؛ در حال حاضر endpoint کسب‌وکاری برای مدل‌های VISION ندارد.
- [VISION.Collector](../src/VISION.Collector/) — process مستقل Worker؛ زیرساخت persistence به آن تزریق می‌شود، اما دریافت صنعتی در آن پیاده‌سازی نشده است.
- [VISION.Web](../src/VISION.Web/) — برنامهٔ React و TypeScript؛ در Solution دات‌نت نیست و فعلاً به API وصل نشده است.
- [تست‌های Domain](../tests/VISION.Domain.Tests/)، [تست‌های Application](../tests/VISION.Application.Tests/) و [تست‌های یکپارچگی Infrastructure](../tests/VISION.Infrastructure.IntegrationTests/).

`VISION.sln` شامل Domain، Application، Infrastructure، API، Collector و سه پروژهٔ تست Domain/Application/Infrastructure Integration است؛ وب React/TypeScript در Solution دات‌نت نیست. Dependency direction در کد: Application به Domain؛ Infrastructure به Application و Domain؛ API و Collector به Application و Infrastructure. Domain و Application به EF Core وابستگی ندارند.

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
- `Device` فیزیکی از `DriveModel` و `DriveProfile` قابل‌استفادهٔ مجدد جداست؛ فعلاً ارتباط persisted بین Device و profile یا تنظیمات ارتباطی Device (مثل آدرس، پورت و baud rate) وجود ندارد. اطلاعات این بخش در UI mock هستند.

### Foundation فعلی Drive Model و Parameter Catalog

کد محلی و commit‌نشده در Domain/Application این زنجیره را مدل می‌کند:

```text
Manufacturer
└── DriveModel
    └── DriveProfile (دارای Version و Lifecycle)
        └── DriveProfileParameter ── ParameterDefinition
            └── RegisterMapping(s)
```

- `Manufacturer` و `DriveModel` هویت سازنده و مدل قابل استفادهٔ مجدد را نگه می‌دارند؛ هویت مدل از Device فیزیکی مستقل است.
- `DriveProfile` به یک `DriveModelId` تعلق دارد و وضعیت‌های `Draft`, `Review`, `Documented`, `HardwareValidated`, `Deprecated`, `Retired` دارد. محتوای profile فقط در Draft قابل تغییر است.
- `ParameterDefinition` تعریف معنایی و protocol-independent پارامتر را دارد: Key، Name، Description اختیاری، DataType، EngineeringUnit برای نوع‌های عددی و گزینه‌های معنایی Enumeration. Register address در این تعریف قرار ندارد.
- `DriveProfileParameter` پارامتر را به profile وصل می‌کند و metadata مدل‌محور مانند حدود مهندسی، کدهای Enumeration پشتیبانی‌شده و Notes را نگه می‌دارد. Association تکراری در یک profile رد می‌شود.
- `RegisterMapping` به association تعلق دارد. `RegisterMappingDefinition` protocol، address، function code و register count لازم برحسب پروتکل، raw data type، signedness، byte/word order، scale، offset و نگاشت raw enumeration به semantic option را نگه می‌دارد. برای Modbus TCP/RTU وجود function code و register count الزامی و count مثبت است؛ آدرس به قالب عددی خاصی محدود نشده است.
- Mapping می‌تواند datasheet provenance شامل Document Identifier، Revision و Page/Section داشته باشد. Hardware evidence با DriveModelId canonical، firmware دقیق، transport و timestamp ثبت می‌شود؛ mapping و profile فقط با evidence همان مدل معتبر می‌شوند.
- مستندکردن profile به حداقل یک mapping معتبر برای هر association نیاز دارد؛ هر mapping فعال باید Documented یا HardwareVerified باشد. `HardwareValidated` شدن profile نیازمند HardwareVerified بودن همهٔ mappingهای داخل scope است. Rejected/Deprecated mappings مدرک release محسوب نمی‌شوند.
- Firmware فقط با شناسه‌های دقیق و صریح مقایسه می‌شود؛ firmware ناشناخته، خالی، malformed یا ثبت‌نشده fail-closed است. عبارت متنی سازنده به‌تنهایی compatibility برقرار نمی‌کند.
- هویت‌های Manufacturer Code، DriveModel Code، Profile Version، Parameter Key و protocol identifier trim می‌شوند و مقایسهٔ فعلی ordinal/case-sensitive است.
- `IsMappingEligibleForAcquisition` فقط predicate دامنه است؛ policy واقعی، polling، decoding، ارتباط Modbus یا Collector پیاده نشده است.

این foundation در `VisionDbContext`، Infrastructure repositories، schema و migration وارد نشده است؛ بنابراین داده‌های کاتالوگ فعلاً persistence ندارند.

## ۵. Application و Infrastructure

سرویس‌های Application شامل Customer، Factory، Location، Device، Equipment، Device–Equipment link و نیز Manufacturer، DriveModel، DriveProfile، ParameterDefinition، association و RegisterMapping هستند. قراردادهای repository و Unit of Work در [Persistence abstractions](../src/VISION.Application/Abstractions/Persistence/) قرار دارند. سرویس‌های کاتالوگ از Domain aggregate یعنی `DriveProfile` برای تغییر associationها و mappingها استفاده می‌کنند تا قاعده‌های lifecycle در Domain enforce شوند.

در کاتالوگ، Application وجود Manufacturer/DriveModel/Profile/Definition را برای use caseهای وابسته بررسی و هویت تکراری و association تکراری را رد می‌کند؛ این بررسی‌ها جای قید یکتایی دیتابیس و جلوگیری از race condition را نمی‌گیرند. قراردادهای repository کاتالوگ فعلاً interface هستند و Infrastructure implementation ندارند. بازیابی‌های زیادی فقط بر اساس GUID هستند و actor/customer authorization عمومی ندارند. چون API فعلی business endpoint ندارد، Authentication/Authorization برای پیش از انتشار endpointهای محافظت‌شده لازم است.

Infrastructure از EF Core 10 و Npgsql استفاده می‌کند. [VisionDbContext](../src/VISION.Infrastructure/Persistence/VisionDbContext.cs) تنظیمات Fluent API را بارگذاری می‌کند و repositoryها DbContext scoped مشترک دارند. EF برای هر `SaveChangesAsync` transaction دیتابیسی خود را مدیریت می‌کند؛ transaction مرزبندی‌شدهٔ چندمرحله‌ای در Application تعریف نشده است.

### PostgreSQL و migration

Migration اولیه در [20261127194606_InitialPostgresSchema.cs](../src/VISION.Infrastructure/Persistence/Migrations/20261127194606_InitialPostgresSchema.cs) است؛ snapshot نیز در [VisionDbContextModelSnapshot.cs](../src/VISION.Infrastructure/Persistence/Migrations/VisionDbContextModelSnapshot.cs) قرار دارد. جدول‌ها:

`customers`, `factories`, `locations`, `equipment`, `devices`, `device_equipment_links`

کاتالوگ Drive Model/Parameter به این schema اضافه نشده: `VisionDbContext` فقط DbSetهای شش جدول بالا دارد و migration اولیه برای `Manufacturer`, `DriveModel`, `DriveProfile`, `ParameterDefinition`, association یا `RegisterMapping` جدول ندارد. ایجاد migration یا معرفی persistence به‌عنوان قابلیت انجام‌شده نادرست است.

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

[Program.cs](../src/VISION.Api/Program.cs) controllerها، OpenAPI و Infrastructure را ثبت می‌کند. Controller فعلی [WeatherForecastController.cs](../src/VISION.Api/Controllers/WeatherForecastController.cs) نمونهٔ قالب است؛ APIهای Customer/Factory/Device هنوز وجود ندارند. احراز هویت/مجوزدهی کاربردی، endpointهای protected و customer-scoped هنوز پیاده نشده‌اند. **پیش از نمایش دادهٔ مشتری یا کارخانه از API، Authentication و Authorization لازم است.** foundation داخلی کاتالوگ endpoint عمومی ایجاد نمی‌کند و این الزام را تغییر نمی‌دهد.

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
- foundation محلی و commit‌نشدهٔ Manufacturer/DriveModel/DriveProfile/Parameter Catalog در Domain و Application، همراه validation، lifecycle، source provenance، hardware evidence و firmware fail-closed؛ **بدون persistence و migration**؛
- Compose توسعه‌ای دیتابیس؛
- UI دوزبانهٔ نمونه؛
- اعتبارسنجی atomic در `Location.Update` و regression tests موجود در تست‌های Domain.

### نتایج تست واقعاً اجراشده و گزارش‌شده

| مجموعه | نتیجه | منبع/زمان |
|---|---:|---|
| Domain executable harness | ۲۱ موفق | اجرای واقعی در نشست پیاده‌سازی اخیر، 2026-11-28 |
| Application executable harness | ۱۴ موفق | اجرای واقعی در نشست پیاده‌سازی اخیر، 2026-11-28 |
| PostgreSQL Integration | ۷ موفق | نتیجهٔ تأییدشدهٔ قبلی مالک طبق progress پیشین؛ در این کار دوباره اجرا نشده است |

در این کار مستندسازی هیچ build یا test اجرا نشد. Domain و Application harnessها executable هستند و نتیجهٔ بالا از خروجی اجرای واقعی قبلی ثبت شده است. Integration harness بر پایهٔ PostgreSQL/Testcontainers است؛ نتیجهٔ ۷ مورد قدیمی‌تر است و قبل از تغییرات کاتالوگ گرفته شده، پس coverage persistence کاتالوگ محسوب نمی‌شود.

## ۸. تصمیم‌ها، مرزها و امنیت

- هر نصب Edge باید مستقل و local-first باشد؛ دیتابیس مشترک بین نصب‌ها یا cloud dependency پیش‌فرض نسازید.
- Domain و Application از EF/Infrastructure مستقل می‌مانند.
- Device فیزیکی، مدل/پروفایل دستگاه و پارامترهای مدل مفاهیم جدا هستند.
- ارتباط با تجهیز در دامنهٔ پایش باید read-only بماند؛ start/stop، نوشتن رجیستر یا تغییر پارامتر در این دامنه مجاز نیست.
- Customer فعلی local ownership است، نه cloud customer identity.
- Authentication/Authorization پیش‌نیاز APIهای محافظت‌شده است؛ foundation فعلی کاتالوگ در Domain/Application endpoint عمومی ایجاد نکرده و این پیش‌نیاز را دور نمی‌زند.
- Connection string باید از configuration/environment بیاید. credential واقعی، محتوای `.env` یا secret را در مستندات، log یا Git درج نکنید.
- Domain Event را Audit Log پایدار حساب نکنید. Audit آتی باید به‌طور جداگانه و قابل اتکا actor، زمان، عملیات و تغییرات لازم را ثبت کند، بدون ثبت secret.
- عدم دسترسی PostgreSQL، readiness/health، backup/restore و hardening تولید از قابلیت‌های تکمیل‌شدهٔ این milestone نیستند.
- از افزودن microservice، orchestrator، cloud dependency یا بستهٔ جدید بدون نیاز فنی و تأیید معماری پرهیز کنید.

## ۹. قابلیت‌های موجود و کارهای آیندهٔ کاتالوگ

Foundation مدل/Profile، Parameter Catalog، mapping، provenance و statusهای آن در Domain/Application موجود است؛ جزئیات در [بخش foundation دامنه](#foundation-فعلی-drive-model-و-parameter-catalog) و [architecture.md](architecture.md) آمده است. این foundation هنوز:

- در PostgreSQL نگهداری نمی‌شود و migration یا repository implementation ندارد؛
- به Device فیزیکی متصل نشده و تنظیمات ارتباطی/Acquisition Policy ندارد؛
- Modbus communication، decode اجراشونده، polling یا Collector ندارد؛
- Measurement، Historian، alarm یا data quality pipeline ندارد؛
- شامل register address یا mapping واقعیِ تأییدشدهٔ یک سازنده نیست.

Acquisition Policy باید مستقل از تعریف پارامتر و تنظیمات ارتباطی Device طراحی شود؛ مسئولیت Collector دریافت read-only است و Historian مسئولیت ذخیره‌سازی Measurement زمانی را دارد. هیچ‌کدام از این سه قابلیت در این foundation پیاده نشده‌اند.

استراتژی تأییدشدهٔ مالک برای دادهٔ کاتالوگ: datasheetهای سازنده ابتدا پوشش وسیع مدل‌ها را فراهم کنند؛ سپس روی یک یا دو Drive واقعی و شبکه‌های متفاوت اعتبارسنجی انجام شود. register map یا ویژگی firmware را از روی حدس یا شباهت مدل‌ها نسازید.

## ۱۰. نقشهٔ راه سطح بالا

ترتیب زیر پیشنهاد مرحله‌ای بر اساس وابستگی‌هاست؛ مراحل آینده تا تصویب scope قطعی نیستند:

1. اکنون: بازبینی و تأیید تغییرات محلی Domain/Application کاتالوگ؛ سپس طراحی جداگانهٔ persistence و قیود یکتایی/ارجاعی آن پیش از پیاده‌سازی Infrastructure و migration.
2. پس از تأیید persistence design: repository/EF mapping و migration کاتالوگ و تست‌های PostgreSQL؛ بدون انتقال منطق دامنه به Infrastructure.
3. فراهم‌کردن و ثبت datasheet provenance برای مدل‌های هدف؛ عدم افزودن دادهٔ فنی حدسی.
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
- قواعد نگهداری مستندات در [Copilot instructions](../.github/copilot-instructions.md) را اجرا کن؛ اسناد باید با کد و Git جاری سازگار باشند.
- قابلیت‌های deferred را بدون تأیید صریح پیاده نکن؛ به‌خصوص Modbus واقعی، Historian، cloud، licensing، synchronization و control.
- پیش از تغییر schema، migration، حذف داده یا تصمیم معماری پرریسک، اثر و راه بازگشت را روشن کن و مجوز بگیر.
- از نمایش یا ثبت secretها خودداری کن؛ فایل `.env` را نخوان مگر درخواست مستقیمی وجود داشته باشد و نیاز ایمنی آن روشن باشد.
- استفاده از ابزارهای Copilot را حداقلی و هدفمند نگه دار و از auditهای گستردهٔ تکراری که به سؤال فعلی کمک نمی‌کنند پرهیز کن.

## ۱۲. شروع در یک گفتگوی جدید

1. ابتدا این سند، [وضعیت پیشرفت](progress.md)، [معماری جاری](architecture.md) و [دستورالعمل موجود Copilot](../.github/copilot-instructions.md) را بخوان.
2. `git status --short --branch` و `git rev-parse HEAD` را بررسی کن؛ وضعیت این سندها ممکن است از زمان ثبت در progress تغییر کرده باشد.
3. اقدام جاری را در [progress.md](progress.md) بخوان: بازبینی foundation کاتالوگ و طراحی مرحلهٔ persistence، نه فرض‌کردن persistence موجود.
4. اگر working tree دارای تغییرات catalog باشد، حفظشان را برگرداندن/بازنویسی‌کردن مقدم بدان؛ فقط Scope تأییدشده را تغییر بده.
5. در کار پیاده‌سازی، تست‌های مرتبط را اجرا و نتیجه را ثبت کن؛ در کار مستندسازی، build/test اجرا نکن مگر درخواست شود.
6. برای داده‌های Drive از datasheet معتبر استفاده و واقعیت موجود، تصمیم تثبیت‌شده و برنامهٔ آینده را صریحاً جدا کن.
