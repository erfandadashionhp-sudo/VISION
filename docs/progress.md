# VISION — وضعیت پیشرفت

این سند وضعیت عملیاتی پروژه را برای ادامهٔ کار ثبت می‌کند. جزئیات ساختار و مرزهای معماری در [project-context.md](project-context.md) و [architecture.md](architecture.md) است.

## وضعیت Git

- **Branch:** `master`
- **HEAD:** `85bcde81725996d69a330ffaa68dcbce3ef34cc7`
- **پیام:** `Add customer ownership and PostgreSQL persistence`
- **Remote:** طبق تأیید مالک، `origin/master` تا همین commit push شده بود.
- **آخرین بررسی قبل از این مستندسازی:** 2026-11-28؛ `master...origin/master` و working tree clean بود.
- **وضعیت فعلی این کار:** دو فایل مستندات جدید (`docs/project-context.md` و `docs/progress.md`) به‌صورت تغییر محلی و commit‌نشده ایجاد شده‌اند. هیچ فایل دیگری نباید در این کار تغییر کند.

## milestoneها

### تکمیل‌شده

- ایجاد Solution و پایهٔ Frontend — `96a885f`
- هستهٔ Domain — `3996468`
- پایهٔ Application — `73b2733`
- بازطراحی ناوبری و layout فرانت‌اند — `deccd40`
- Customer ownership و PostgreSQL persistence — `85bcde8`
- Migration اولیهٔ EF Core و تست‌های PostgreSQL Integration
- اصلاح atomicity در اعتبارسنجی `Location.Update` و regression test

این فهرست وضعیت تکمیل‌شدهٔ تأییدشدهٔ پروژه را نشان می‌دهد؛ برای جزئیات پیاده‌سازی و مرزهای لایه‌ها به [project-context.md](project-context.md) مراجعه کنید.

### آخرین نتایج تست تأییدشده

مالک پروژه تأیید کرده که executableهای تست واقعاً اجرا شده‌اند:

| مجموعه | نتیجه |
|---|---:|
| Domain | ۱۴ موفق |
| Application | ۱۰ موفق |
| PostgreSQL Integration | ۷ موفق |

این‌ها **آخرین نتایج گزارش‌شده توسط مالک** هستند و نتیجهٔ اجرای این مستندسازی نیستند. تاریخ دقیق اجرای آن‌ها در تأیید مالک مشخص نشده است. در این کار تست، build یا migration اجرا نشده است.

## milestone جاری

**بازبینی خواندنی طراحی Drive Model / Parameter Catalog / Protocol Register Mapping / Acquisition Policy.**

هیچ پیاده‌سازی تا پایان بازبینی و تأیید طراحی انجام نشود. این بازبینی، طراحی کاتالوگ پارامتر را مسدود به احراز هویت نمی‌کند؛ اما احراز هویت و مجوزدهی باید پیش از ارائهٔ APIهای محافظت‌شدهٔ Customer/Factory پیاده شود.

## اقدام بعدی دقیق

یک design review فقط‌خواندنی انجام بده و خروجی‌ای ارائه کن که:

1. مسئولیت و مرز هر مفهوم را جدا کند: مدل/پروفایل Drive، تعریف پارامتر، نگاشت رجیستر پروتکل، Acquisition Policy، Collector و Historian؛
2. مشخص کند کدام داده‌ها reusable در سطح مدل‌اند و کدام تنظیمات به Device فیزیکی یا policy مربوط می‌شوند؛
3. وابستگی‌ها، گزینه‌های طراحی، پرسش‌های باز و trade-offها را فهرست کند؛
4. راهبرد datasheet-first و اعتبارسنجی بعدی روی یک یا دو drive واقعی و شبکه‌های متفاوت را در نظر بگیرد؛
5. read-only بودن دریافت و عدم فرض register map بین مدل‌های مختلف را حفظ کند؛
6. در پایان منتظر تأیید مالک بماند و هیچ کد، migration یا فایل پروژه‌ای را تغییر ندهد.

## موارد deferred

- Modbus واقعی، driverها و polling در Collector؛
- Historian و ذخیره‌سازی Measurement؛
- cloud، central identity، licensing، synchronization و fleet management؛
- احراز هویت/مجوزدهی تا پیش از مرحلهٔ APIهای محافظت‌شده؛
- APIهای کسب‌وکاری و اتصال Frontend به backend؛
- کنترل تجهیزات یا هرگونه نوشتن پارامتر/رجیستر؛
- deployment تولیدی، backup/restore و hardening نهایی.

## روش ادامه در نشست بعدی

- [ ] `git status --short --branch` و `git rev-parse HEAD` را بررسی کن؛ فایل‌های همین مستندسازی را حفظ کن.
- [ ] [project-context.md](project-context.md) و [architecture.md](architecture.md) را بخوان.
- [ ] فقط شواهد لازم برای design review را از Domain، Application و تست‌های جاری بخوان.
- [ ] واقعیت موجود را از پیشنهاد طراحی و تصمیم نیازمند تأیید تفکیک کن.
- [ ] بازبینی را بدون تغییر فایل‌ها خاتمه بده؛ تا تأیید مالک implementation نکن.
- [ ] هیچ نتیجهٔ تست/build را بدون اجرای واقعی و خروجی قابل مشاهده گزارش نکن.
