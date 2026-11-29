# VISION — وضعیت پیشرفت

این سند وضعیت عملیاتی پروژه را برای ادامهٔ کار ثبت می‌کند. جزئیات معماری در [architecture.md](architecture.md) و شرح لایه‌ها/محدودیت‌ها در [project-context.md](project-context.md) است.

## وضعیت Git

آخرین بررسی: **2026-11-28**

- Branch: `master` (`master...origin/master`)
- HEAD: `31690174d37aedbe9d2a52e4d0413c643d0977c9`
- `origin/master` در همان commit قرار دارد؛ commit یا push در این کار انجام نشده است.
- پیش از به‌روزرسانی مستندات، working tree شامل دو harness تست تغییرکرده و ۳۰ فایل جدید Domain/Application برای کاتالوگ بود.
- وضعیت پس از این به‌روزرسانی: شش فایل tracked تغییرکرده‌اند (چهار سند بالا و دو harness تست) و ۳۰ فایل جدید Domain/Application همچنان untracked هستند. تغییرات پیشین حفظ شده‌اند.

## آخرین milestone

Foundation کاتالوگ Drive در Domain و Application پیاده‌سازی شده و harnessهای مرتبط اجرا شده‌اند؛ این تغییرات هنوز محلی و commit‌نشده‌اند. این milestone شامل persistence نیست.

### Milestoneهای تکمیل‌شده

- راه‌اندازی Solution و Frontend اولیه.
- هستهٔ Domain و Application.
- بازطراحی ناوبری/layout فرانت‌اند.
- Customer ownership و persistence اولیهٔ PostgreSQL، migration اولیه و تست‌های یکپارچگی.
- اصلاح atomicity در اعتبارسنجی `Location.Update`.
- foundation کاتالوگ Manufacturer، DriveModel، DriveProfile، ParameterDefinition، association و RegisterMapping در Domain/Application؛ lifecycle، provenance، hardware evidence و firmware compatibility دقیق.

### نتایج تست واقعاً اجراشده

| مجموعه | نتیجه | زمینه |
|---|---:|---|
| Domain executable harness | ۲۱ موفق | اجرای واقعی در کار پیاده‌سازی اخیر، 2026-11-28 |
| Application executable harness | ۱۴ موفق | اجرای واقعی در کار پیاده‌سازی اخیر، 2026-11-28 |
| PostgreSQL Integration | ۷ موفق | نتیجهٔ تأییدشدهٔ قبلی مالک؛ پیش از تغییر کاتالوگ و بدون اجرای مجدد در این کار |

در کار مستندسازی فعلی build، test یا migration اجرا نشده است؛ نتایج Domain/Application بالا از خروجی واقعی اجرای پیشین‌اند. تست Integration قدیمی‌تر است و صحت persistence کاتالوگ را اثبات نمی‌کند.

## وضعیت جاری و محدودیت‌ها

- کد کاتالوگ در working tree است، نه commit؛ repository interfaces در Application وجود دارند اما Infrastructure implementation ندارند.
- `VisionDbContext`، schema PostgreSQL و migration اولیه فقط Customer/Factory/Location/Equipment/Device/DeviceEquipmentLink را نگه می‌دارند؛ persistence کاتالوگ انجام نشده است.
- سرویس‌های API کسب‌وکاری، authentication/authorization، Acquisition Policy، Collector صنعتی، ارتباط واقعی Modbus، Historian و ذخیرهٔ Measurement پیاده نشده‌اند.
- هیچ register map واقعی یا دادهٔ فنی حدسی نباید افزوده شود؛ datasheet سازنده منبع اصلی است و اعتبارسنجی سخت‌افزاری بعدی باید روی یک یا دو Drive و شبکه‌های متفاوت انجام شود.
- محدودیت‌ها و تصمیم‌های فعلی در [project-context.md](project-context.md) و [architecture.md](architecture.md) شرح داده شده‌اند.

## milestone جاری و قدم بعدی دقیق

**جاری:** بازبینی مالک روی foundation محلی و commit‌نشدهٔ Drive Model/Parameter Catalog و تأیید مستندات همگام‌شده.

**قدم بعدی:** پس از تأیید مالک، ابتدا design review جداگانه برای persistence کاتالوگ (جداول، روابط، uniqueness constraints، repository loading برای aggregate و migration) انجام شود؛ تا آن زمان Infrastructure، schema و migration کاتالوگ را پیاده‌سازی نکنید.

## روش ادامه

- [ ] چهار سند راهنما را بخوان و با `git status --short --branch` و `git rev-parse HEAD` وضعیت را دوباره بررسی کن.
- [ ] تمام تغییرات محلی Domain/Application و تست‌های کاتالوگ را حفظ کن؛ commit یا تغییرات کاربر را بازنویسی نکن.
- [ ] ابتدا از مالک تأیید review و scope بگیر؛ persistence را با تصمیم‌های حدسی شروع نکن.
- [ ] در هر تغییر معنادار، مستندات مرتبط را همان زمان به‌روز کن و فقط تست‌هایی را ثبت کن که واقعاً اجرا شده‌اند.
- [ ] هیچ قابلیت برنامه‌ریزی‌شده‌ای را تکمیل‌شده معرفی نکن؛ به‌خصوص persistence کاتالوگ، Modbus، Collector و Historian.
