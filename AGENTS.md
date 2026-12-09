# راهنمای ایجنت‌ها برای پروژهٔ Sudoku و اعمال تغییر در Lively

این فایل راهنمای کار در همین مخزن است. پیش از ویرایش یا اعمال والپیپر آن را بخوانید. اگر ابزار شما `AGENTS.md` را خودکار بارگذاری نمی‌کند، آن را دستی باز کنید. درخواست فعلی کاربر بر این راهنما اولویت دارد.

## ۱. هدف و محدودهٔ پروژه

این پروژه یک والپیپر تعاملی سودوکو برای Lively Wallpaper روی ویندوز است. سورس اصلی همین پوشهٔ Git است و Lively نیز فایل همین پوشه را اجرا می‌کند. ویرایش فایل به‌تنهایی لزوماً صفحهٔ باز در Lively را به‌روز نمی‌کند؛ اعمال و تأیید بارگذاری مرحله‌ای جداگانه است.

- `index.html`: رابط، CSS، منطق بازی، تولید سودوکو، ذخیره‌سازی و رسم Canvas؛ JavaScript به‌صورت inline است.
- `LivelyInfo.json`: مشخصات پروژه؛ `FileName` برابر `index.html` و `Id` برابر `sudoku` است.
- `LivelyProperties.json`: تعریف کنترل‌های پنل Customize در Lively.
- `thumbnail.jpg` و `preview.gif`: تصاویر کتابخانهٔ Lively.
- `AGENTS.md`: همین راهنما.
- `README.md`: توضیح قابلیت‌ها، محدودیت کلیک وسط در Lively و روش اجرا و توقف واسط دسکتاپ.
- `desktop-input/`: سورس واسط اختیاری کلیک وسط برای WebView2 و اسکریپت ساخت و اجرا؛ نیازمند .NET 10 SDK روی ویندوز.

صفحهٔ HTML این پروژه package manager، bundler، مرحلهٔ build و مجموعه‌تست آماده ندارد؛ واسط اختیاری `desktop-input` جداگانه با .NET ساخته می‌شود. نصب وابستگی برای ویرایش معمول صفحه لازم نیست. نام‌گذاری توابع عمدتاً ایتالیایی و سبک JavaScript فشرده و مبتنی بر `var` است؛ سبک اطراف تغییر را رعایت کنید و از بازنویسی گستردهٔ نامرتبط بپرهیزید.

## ۲. مسیرهای این محیط و نکتهٔ مهم نسخهٔ Microsoft Store

مسیر واقعی سورس، فایل‌های اجراشده و Git repository در این دستگاه:

```text
C:\Users\PC\AppData\Local\Packages\12030rocksdanister.LivelyWallpaper_97hta09mmv6hy\LocalCache\Local\Lively Wallpaper\Library\wallpapers\sudoku
```

نسخهٔ نصب‌شدهٔ Lively از Microsoft Store است. در این نسخه دو نمایش از مسیر کتابخانه وجود دارد:

| کاربرد | مسیر |
| --- | --- |
| مسیر واقعی برای ویرایش و بررسی سورس | `%LOCALAPPDATA%\Packages\12030rocksdanister.LivelyWallpaper_97hta09mmv6hy\LocalCache\Local\Lively Wallpaper\Library\wallpapers\sudoku` |
| مسیر منطقی برای ارسال به فرمان `setwp` | `%LOCALAPPDATA%\Lively Wallpaper\Library\wallpapers\sudoku` |
| چیدمان مانیتورها | `%LOCALAPPDATA%\Packages\12030rocksdanister.LivelyWallpaper_97hta09mmv6hy\LocalCache\Local\Lively Wallpaper\WallpaperLayout.json` |
| لاگ‌های برنامه | `%LOCALAPPDATA%\Packages\12030rocksdanister.LivelyWallpaper_97hta09mmv6hy\LocalCache\Local\Lively Wallpaper\logs` |
| مسیر تنظیمات اختصاصی والپیپر مانیتور ۱، مشاهده‌شده در آرگومان player | `%LOCALAPPDATA%\Lively Wallpaper\Library\SaveData\wpdata\sudoku\1\LivelyProperties.json` |

مسیر منطقی ممکن است از بیرون sandbox برنامه مثل یک مسیر عادی قابل دسترسی نباشد. برای فرمان `setwp` از آن استفاده کنید؛ فایل‌های سورس را در مسیر واقعی ویرایش کنید. پوشهٔ پروژهٔ دوم یا کپی جدید نسازید تا نسخه‌های متفاوت اشتباه اجرا نشوند.

این مسیرها و مشخصات نمایشگرها در تاریخ ۲۰۲۶-۱۲-۰۷ مشاهده شده‌اند. روی دستگاه دیگر یا پس از نصب مجدد، مسیر نصب، نوع نصب، فایل layout و آرگومان player را دوباره بررسی کنید. عدد نسخه در مسیر `WindowsApps` را ثابت ننویسید.

## ۳. شناسایی برنامه و مانیتور هدف پیش از اعمال

فرمان‌های این راهنما PowerShell هستند. برای اجرا از Git Bash، کد PowerShell را در فایل موقت `.ps1` قرار دهید و با این قالب اجرا کنید؛ اسکریپت موقت را داخل مخزن رها نکنید:

```bash
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\path\to\temporary-script.ps1'
```

برای کد کوتاه می‌توان از `powershell.exe -NoProfile -Command '...'` استفاده کرد. کوتیشن بیرونی تک از تفسیر `$` توسط Bash جلوگیری می‌کند. مسیرهای دارای فاصله را همیشه درست quote کنید.

برنامهٔ درحال‌اجرا و playerها را پیدا کنید:

```powershell
$livelyProcess = Get-Process -Name Lively -ErrorAction Stop | Select-Object -First 1
$livelyExe = $livelyProcess.Path
if (-not $livelyExe) { throw 'Cannot resolve the running Lively executable.' }

Get-CimInstance Win32_Process |
    Where-Object { $_.Name -eq 'Lively.Player.WebView2.exe' } |
    Select-Object ProcessId, CommandLine |
    ConvertTo-Json -Depth 3
```

خروجی player شامل `--wallpaper-url`، `--wallpaper-display`، `--wallpaper-geometry`، `--wallpaper-user-data` و `--wallpaper-property` است. URL را با فایل واقعی این مخزن تطبیق دهید.

برای خواندن چیدمان:

```powershell
$livelyData = Join-Path $env:LOCALAPPDATA 'Packages\12030rocksdanister.LivelyWallpaper_97hta09mmv6hy\LocalCache\Local\Lively Wallpaper'
$layout = Get-Content -LiteralPath (Join-Path $livelyData 'WallpaperLayout.json') -Raw | ConvertFrom-Json
$layout | ForEach-Object {
    [pscustomobject]@{
        Index = $_.LivelyScreen.Index
        DeviceName = $_.LivelyScreen.DeviceName
        DeviceId = $_.LivelyScreen.DeviceId
        Bounds = $_.LivelyScreen.Bounds
        IsPrimary = $_.LivelyScreen.IsPrimary
        Wallpaper = $_.LivelyInfoPath
    }
} | Format-List
```

چیدمان تأییدشدهٔ این دستگاه:

| شماره در Lively | نام ویندوز | مشخصات مشاهده‌شده | والپیپر |
| --- | --- | --- | --- |
| ۱ | `\\.\DISPLAY1` | عمودی، `1080x1920`، شناسه شامل `HPN3391`، غیر اصلی | همین پروژهٔ `sudoku` |
| ۲ | `\\.\DISPLAY2` | افقی، `1920x1080`، شناسه شامل `MSI40A2`، اصلی | پروژه‌ای دیگر |

مانیتور ۱ مانیتور اصلی ویندوز نیست. همیشه `--monitor 1` را صریح بفرستید. نبودن `--monitor` می‌تواند مانیتور اصلی را هدف بگیرد.

فایل layout ممکن است رکورد نمایشگرهای قطع‌شده را هم نگه دارد؛ در این دستگاه چنین رکوردهایی وجود داشت. صرف دیدن `Index: 1` در یک رکورد قدیمی کافی نیست. آن را با شناسهٔ player درحال‌اجرا تطبیق دهید. فایل layout را برای refresh دستی ویرایش نکنید.

اگر Lively اجرا نیست، با `Get-AppxPackage *Lively*` محل نصب فعلی را پیدا کنید و برنامه را با روش عادی نصب فعلی باز کنید. پیش از اجرای فرمان‌های اعمال، آماده‌بودن پردازش اصلی را تأیید کنید. اگر هدف یا سورس با اطلاعات بالا تطبیق ندارد، ابتدا اختلاف را بررسی کنید.

## ۴. روش تأییدشده برای اعمال نسخهٔ جدید روی مانیتور ۱

در این محیط، فرمان زیر در یک تلاش قبلی بدون خطای ظاهری برگشت، اما کاربر تأیید کرد که تغییر روی والپیپر دیده نشد:

```powershell
& $livelyExe seekwp --monitor 1 --value 0
```

طبق مستندات Lively این فرمان باید صفحهٔ وب را reload کند، اما خروج موفق آن برای اعلام اعمال تغییر کافی نیست. برای این پروژه روش تأییدشده، بستن والپیپر همان مانیتور و اجرای دوبارهٔ پروژه با `closewp` و `setwp` است.

وقتی کاربر درخواست اعمال روی Lively داده است، بعد از آماده‌سازی و بررسی تغییر، مراحل زیر را اجرا کنید. تغییر فایل مستندات به‌تنهایی نیاز به راه‌اندازی دوبارهٔ والپیپر ندارد.

### آماده‌سازی و ثبت وضعیت قبلی

این بلوک و بلوک‌های بعدی را در یک نشست PowerShell یا یک اسکریپت اجرا کنید تا متغیرها حفظ شوند:

```powershell
$ErrorActionPreference = 'Stop'
$livelyProcess = Get-Process -Name Lively | Select-Object -First 1
$livelyExe = $livelyProcess.Path
if (-not $livelyExe) { throw 'Cannot resolve the running Lively executable.' }

$targetMonitor = 1
$livelyData = Join-Path $env:LOCALAPPDATA 'Packages\12030rocksdanister.LivelyWallpaper_97hta09mmv6hy\LocalCache\Local\Lively Wallpaper'
$sourceProject = Join-Path $livelyData 'Library\wallpapers\sudoku'
$commandProject = Join-Path $env:LOCALAPPDATA 'Lively Wallpaper\Library\wallpapers\sudoku'

if (-not (Test-Path -LiteralPath (Join-Path $sourceProject 'index.html'))) {
    throw 'Sudoku source file was not found at the expected physical path.'
}
if (-not (Test-Path -LiteralPath (Join-Path $sourceProject 'LivelyInfo.json'))) {
    throw 'Lively project metadata was not found.'
}

$beforePlayers = @(Get-CimInstance Win32_Process |
    Where-Object { $_.Name -eq 'Lively.Player.WebView2.exe' })
$beforeSudoku = @($beforePlayers |
    Where-Object { $_.CommandLine -like '*\wallpapers\sudoku\index.html*' })
$beforePlayers | Select-Object ProcessId, CommandLine | Format-List

# This shortcut assumes the layout has already confirmed that Sudoku runs only on monitor 1.
if ($beforeSudoku.Count -ne 1) {
    throw 'Expected exactly one running Sudoku player; inspect monitor mapping before proceeding.'
}
$oldSudokuPid = $beforeSudoku[0].ProcessId
$otherPlayerIds = @($beforePlayers |
    Where-Object { $_.ProcessId -ne $oldSudokuPid } |
    Select-Object -ExpandProperty ProcessId)
$applyStarted = Get-Date
```

قبل از بستن، مطمئن شوید `$sourceProject` همان سورسی است که ویرایش کرده‌اید؛ مخصوصاً اگر در clone یا worktree دیگری کار می‌کنید. اگر هدف اعمال یک clone دیگر است، مسیرهای سورس و فرمان را آگاهانه با نصب فعلی هماهنگ کنید؛ تغییر یک clone به‌خودی‌خود نسخهٔ کتابخانه را عوض نمی‌کند.

### بستن فقط والپیپر مانیتور ۱

```powershell
& $livelyExe closewp --monitor $targetMonitor

$closeDeadline = (Get-Date).AddSeconds(15)
do {
    $oldPlayerStillRunning = Get-Process -Id $oldSudokuPid -ErrorAction SilentlyContinue
    if (-not $oldPlayerStillRunning) { break }
    Start-Sleep -Milliseconds 300
} while ((Get-Date) -lt $closeDeadline)

if ($oldPlayerStillRunning) {
    throw 'The old Sudoku player did not stop; inspect Lively logs before continuing.'
}
```

این انتظار کوتاه و محدود است. از `closewp --monitor -1`، بستن کل برنامه، `Stop-Process` عمومی برای همهٔ playerها یا تغییر layout استفاده نکنید. این کارها می‌توانند مانیتور دیگر را هم تحت تأثیر قرار دهند.

### اجرای پروژهٔ به‌روز روی همان مانیتور

پس از تأیید بسته‌شدن، این مرحله را فوراً انجام دهید تا مانیتور بدون والپیپر نماند:

```powershell
& $livelyExe setwp --file $commandProject --monitor $targetMonitor

$openDeadline = (Get-Date).AddSeconds(20)
do {
    $newSudokuPlayers = @(Get-CimInstance Win32_Process |
        Where-Object {
            $_.Name -eq 'Lively.Player.WebView2.exe' -and
            $_.CommandLine -like '*\wallpapers\sudoku\index.html*' -and
            $_.ProcessId -ne $oldSudokuPid
        })
    if ($newSudokuPlayers.Count -gt 0) { break }
    Start-Sleep -Milliseconds 500
} while ((Get-Date) -lt $openDeadline)

if ($newSudokuPlayers.Count -ne 1) {
    throw 'A single replacement Sudoku player was not detected; inspect Lively logs.'
}
$newSudokuPlayers | Select-Object ProcessId, CommandLine | Format-List

foreach ($otherPlayerId in $otherPlayerIds) {
    if (-not (Get-Process -Id $otherPlayerId -ErrorAction SilentlyContinue)) {
        Write-Warning "Another wallpaper player stopped: $otherPlayerId"
    }
}
```

اگر `setwp` شکست خورد، خطای مسیر یا لاگ را بررسی کنید و همان پروژه را روی همان مانیتور برگردانید. از تغییر مانیتورهای دیگر برای رفع مشکل پرهیز کنید. موفقیت این بخش باید با مرحلهٔ بعد تأیید شود.

## ۵. تأیید واقعی اعمال تغییر

صرف پایان‌یافتن فرمان یا exit code صفر اثبات نمایش نسخهٔ جدید نیست. پس از اجرا این شواهد را بررسی کنید:

1. player قدیمی سودوکو بسته شده و player جدید با PID متفاوت ایجاد شده است.
2. `--wallpaper-url` پردازش جدید به `sudoku\index.html` همین مخزن اشاره دارد.
3. `--wallpaper-display` آن با نمایشگر فعلی مانیتور ۱ تطبیق دارد.
4. لاگ تازه بارگذاری روی `\\.\DISPLAY1` و نتیجهٔ موفق همان player را نشان می‌دهد.
5. player مانیتور ۲ همچنان برقرار است.
6. اگر ابزار مشاهدهٔ دسکتاپ در دسترس است، تغییر ظاهری یا رفتار موردنظر را روی خود والپیپر هم بررسی کنید. تست در مرورگر عادی فقط صفحهٔ آزمایشی را تأیید می‌کند.

برای خواندن آخرین لاگ در ادامهٔ همان نشست:

```powershell
$latestLog = Get-ChildItem -LiteralPath (Join-Path $livelyData 'logs') -Filter '*.txt' |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1
if (-not $latestLog) { throw 'No Lively log file was found.' }

"Apply started: $($applyStarted.ToString('yyyy-MM-dd HH:mm:ss'))"
Get-Content -LiteralPath $latestLog.FullName -Tail 50
```

در لاگ موفق این توالی مشاهده شد؛ PID و شناسهٔ `Wv` در اجرای بعدی متفاوت خواهند بود:

```text
Setting wallpaper: Sudoku | ...\Library\wallpapers\sudoku\index.html
Wv211: Opening local project: ...\wallpapers\sudoku\index.html
Sending wallpaper(Screen): \\.\DISPLAY1 | ...Width=1080,Height=1920...
Adding program to watchdog: 18988
Wv211: {"Type":2,"Success":true}
```

زمان رکوردها باید بعد از شروع اعمال باشد. `Success:true` قدیمی یا مربوط به player دیگر را به‌عنوان تأیید حساب نکنید. اگر لاگ هنوز کامل نیست، بعد از انتظار کوتاه و محدود دوباره بررسی کنید.

در گزارش نهایی تفکیک کنید چه چیزی واقعاً بررسی شده است: تغییر فایل، تست منطق، راه‌اندازی مجدد player، بارگذاری موفق در لاگ و مشاهدهٔ بصری. اگر مشاهدهٔ بصری انجام نشده است، آن را ادعا نکنید. اگر کاربر می‌گوید به‌روزرسانی دیده نشده، این بازخورد را مبنای بررسی دوباره قرار دهید.

## ۶. وضعیت بازی، تنظیمات و حفظ داده

- وضعیت بازی در `localStorage` و با کلید `sudoku-notturno-v2` ذخیره می‌شود.
- دادهٔ ذخیره‌شده شامل جدول اولیه، جواب، اعداد واردشده، یادداشت‌ها، سطح، زمان و شمارندهٔ خطاست؛ جزئیات نهایی را در `salva` و `carica` بررسی کنید.
- پروفایل player در آرگومان `--wallpaper-user-data` مشخص است و در این نصب زیر `%TEMP%\Lively Wallpaper\CEF\...` دیده شد.
- در راه‌اندازی مجدد تأییدشده، مسیر پروفایل موقت عوض شد. حفظ بازی جاری بین بستن و اجرای دوباره در این محیط تأیید نشده است؛ آن را تضمین نکنید. اگر حفظ بازی شرط کاربر است، پیش از بستن راه حفظ یا انتقال داده را بررسی کنید.
- فایل `LivelyProperties.json` داخل مخزن تعریف و پیش‌فرض کنترل‌هاست. تنظیمات ذخیره‌شدهٔ کاربر ممکن است در مسیر `SaveData\wpdata` بر آن تقدم داشته باشد؛ تغییر پیش‌فرض لزوماً مقدار فعلی پنل را عوض نمی‌کند.
- پوشهٔ پروفایل، `localStorage`، SaveData و تنظیمات کاربر را برای refresh حذف نکنید.
- `new grid`، تغییر سطح و `clear` دادهٔ بازی را تغییر می‌دهند؛ برای تست بی‌دلیل روی بازی واقعی کلیک نکنید. در صفحهٔ آزمایشی جدا بررسی کنید.

## ۷. نکات لازم هنگام تغییر کد

### کلیک وسط و واسط دسکتاپ

در بررسی ۲۰۲۶-۱۲-۰۹، Lively نصب‌شده با نسخهٔ `2.7.1.0` کلیک وسط را به والپیپر WebView2 ارسال نمی‌کرد؛ روشن‌بودن `InputForward` و reload صفحه این محدودیت را رفع نمی‌کند. موفقیت handler در مرورگر را به‌عنوان تأیید ورودی دسکتاپ گزارش نکنید. توضیح، مرجع سورس Lively و فرمان‌های اجرا و توقف در `README.md` آمده است.

`desktop-input/Start-Bridge.ps1` فقط پس از تطبیق مسیر HTML و نمایشگر فعال مانیتور ۱، واسط را به player سودوکو متصل می‌کند. build و لاگ در `%LOCALAPPDATA%\SudokuDesktopInput` هستند. واسط اجرای خودکار ندارد و با بسته‌شدن player خارج می‌شود؛ پس از `closewp` و `setwp` در صورت نیاز به کلیک وسط، اسکریپت را دوباره اجرا کنید. برای توقف از همان اسکریپت با `-Stop` استفاده کنید تا دکمهٔ درحال‌فشار رها شود.

واسط به پنجرهٔ `Chrome_WidgetWin_1` زیر `Chrome_WidgetWin_0` همان player پیام می‌فرستد و کلیک خارج از پس‌زمینهٔ سودوکو را رد می‌کند. پنجرهٔ ورودی ممکن است متعلق به پردازش فرزند WebView باشد؛ مالکیت را با ancestry تأیید کنید، نه فقط PID مستقیم آن. ورودی‌ها را به تمام playerها ارسال نکنید و تغییر برنامه یا startup ویندوز را از درخواست ویرایش HTML نتیجه نگیرید.

### منطق صفحه

- `S` وضعیت مشترک بازی است؛ `S.dati` اعداد ثابت، `S.sol` پاسخ، `S.mie` ورودی‌ها و `S.note` ماسک یادداشت‌هاست.
- `val` مقدار فعلی خانه، `scrivi` مسیر اصلی ورود عدد/یادداشت، `sporca` مسیر به‌روزرسانی نمایش و دکمه‌های رقم است.
- `cifraCompleta` تکمیل رقم را بر اساس ۹ جای‌گذاری صحیح نسبت به پاسخ می‌سنجد؛ صرف وجود ۹ عدد یکسان کافی نیست.
- `prossimaCifra` باید از رقم بعد از رقم تکمیل‌شده به‌صورت دوری جست‌وجو کند، از ۹ به ۱ برگردد و اگر همه کامل‌اند `0` برگرداند.
- رقم انتخاب‌شده، حالت quick entry، یادداشت‌ها، شمارش اشتباهات و تشخیص تعارض را هنگام تغییر ورودی‌ها با هم بررسی کنید.
- callbackهای `window.livelyPropertyListener` و `window.livelyWallpaperPlaybackChanged` قرارداد ارتباط با Lively هستند. آن‌ها را بدون دلیل تغییر ندهید.
- کلیدهای کنونی Customize عبارت‌اند از `difficolta`، `nuovaPartita`، `cancellaTutto`، `mostraAiuti`، `dimensioneGriglia`، `spazioBasso`، `raggioLuce` و `mostraBarra`؛ نام کنترل در JSON و listener باید هماهنگ بماند.
- listener در شروع برای جلوگیری از عملیات ناخواستهٔ ساخت/پاک‌کردن بازی یک بازهٔ اولیهٔ ۱۸۰۰ میلی‌ثانیه‌ای دارد؛ اثر آن را در تست تنظیمات لحاظ کنید.
- در تست رابط، چیدمان عمودی `1080x1920`، کنترل‌های پایین صفحه و فضای taskbar را بررسی کنید.

برای ارسال تنظیمات پس از اطمینان از کلید و اثر آن، قالب فرمان این است:

```powershell
# Example: grid size on monitor 1; run only when changing that setting is intended.
& $livelyExe setprop --monitor 1 --property 'dimensioneGriglia=66'
```

## ۸. بررسی‌های پیش از تحویل

ابتدا `git status --short` و diff را بررسی کنید؛ تغییرات قبلی کاربر را حفظ کنید. برای تغییر منطق، بررسی رفتاری متناسب با همان تغییر انجام دهید. پروژه ابزار build ندارد؛ موفقیت کامپایل syntax را با صحت بازی یکی نگیرید.

اگر Node.js نصب است، فرمان زیر را از ریشهٔ مخزن در Git Bash اجرا کنید تا syntax اسکریپت‌های inline و JSONها بررسی شود؛ این فرمان برنامهٔ بازی را اجرا نمی‌کند:

```bash
node <<'NODE'
const fs = require('node:fs');
const vm = require('node:vm');
const html = fs.readFileSync('index.html', 'utf8');
let count = 0;
for (const match of html.matchAll(/<script\b([^>]*)>([\s\S]*?)<\/script>/gi)) {
  if (/\bsrc\s*=/i.test(match[1])) continue;
  new vm.Script(match[2], { filename: `index.inline.${++count}.js` });
}
if (!count) throw new Error('No inline scripts found; inspect the page structure.');
for (const name of ['LivelyInfo.json', 'LivelyProperties.json']) {
  JSON.parse(fs.readFileSync(name, 'utf8'));
}
console.log(`${count} inline script(s) parsed; project JSON files are valid.`);
NODE

git diff --check
```

برای تغییر UI، در صورت دسترسی از ابزار مجاز مرورگر برای آزمون تعامل و تصویر استفاده کنید؛ اگر ابزار به skill نیاز دارد، دستور همان محیط را رعایت کنید. صفحهٔ مرورگر معمولی callbackها و ورودی دسکتاپ Lively را کامل شبیه‌سازی نمی‌کند. تست نهایی Lively همچنان طبق بخش‌های ۴ و ۵ است.

## ۹. Git، مجوز کار و گزارش نهایی

- شاخهٔ فعال و وضعیت مخزن را هر بار بررسی کنید؛ نام شاخه یا هش قدیمی را فرض نگیرید.
- commit فقط در صورت درخواست کاربر یا مجوز صریح همان کار انجام شود؛ درخواست قبلی commit به همهٔ کارهای آینده تعمیم داده نمی‌شود.
- فقط فایل‌های مرتبط را stage کنید و قبل از commit diff staged را بخوانید.
- push، انتشار و تغییرات نامرتبط از درخواست ویرایش/اعمال روی مانیتور نتیجه نمی‌شوند.
- اگر کاربر اعمال روی مانیتور مشخص را خواسته، عملیات لازم را پس از بررسی انجام دهید؛ درخواست تأیید تکراری برای همان کار نکنید. این راهنما به‌خودی‌خود درخواست اجرای فرمان نیست.
- در پایان، فایل‌های تغییرکرده، بررسی‌های انجام‌شده، وضعیت commit در صورت درخواست، و شواهد اعمال روی مانیتور هدف را کوتاه و دقیق گزارش کنید.

## ۱۰. عیب‌یابی سریع

| نشانه | اقدام |
| --- | --- |
| فایل تغییر کرده ولی دسکتاپ قدیمی است | URL پردازش را با مخزن تطبیق دهید، سپس فقط همان مانیتور را با `closewp` و `setwp` دوباره راه‌اندازی کنید. |
| فرمان بدون خروجی یا خطا تمام می‌شود | لاگ و PID را بررسی کنید؛ خروج موفق فرمان کافی نیست. |
| پروژه پیدا نمی‌شود | تفاوت مسیر واقعی Store و مسیر منطقی فرمان را بررسی کنید؛ نام و `FileName` در `LivelyInfo.json` را بخوانید. |
| مانیتور اشتباه تغییر می‌کند | `--monitor` را صریح بفرستید؛ شمارهٔ Lively را با layout و DeviceId فعال تطبیق دهید. |
| layout چند رکورد با شمارهٔ یکسان دارد | رکوردهای قطع‌شده را از روی player فعال تشخیص دهید؛ layout را دستی پاک‌سازی نکنید. |
| تنظیم JSON در ظاهر اثر ندارد | مقدار ذخیره‌شدهٔ Customize و callback مرتبط را بررسی کنید. |
| پس از close والپیپر برنمی‌گردد | لاگ تازه را بخوانید، مسیر درست را اصلاح کنید و پروژه را روی همان مانیتور دوباره `setwp` کنید. |
| بازی جاری پس از restart حفظ نشده | مسیر پروفایل player را مقایسه کنید؛ داده‌ها را حذف نکنید و حفظ وضعیت را بدون بررسی تضمین نکنید. |

مرجع رسمی فرمان‌های Lively:
https://github.com/rocksdanister/lively/wiki/Command-Line-Controls

اگر این نصب در آینده تغییر کرد، بخش‌های محیطی و فرمان‌ها را با شواهد جدید اصلاح کنید و روش تأیید بارگذاری را حفظ کنید.
