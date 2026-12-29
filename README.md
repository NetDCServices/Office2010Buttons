# Office2010Button

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2%20%7C%204.8%20%7C%204.8.1-512BD4?logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/language-VB.NET-004B87)
![UI](https://img.shields.io/badge/UI-WinForms-0078D4)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![Control](https://img.shields.io/badge/control-Button-6A737D)
![Dependencies](https://img.shields.io/badge/NuGet%20dependencies-none-brightgreen)
![License](https://img.shields.io/badge/License-MIT-green)

<img width="470" height="352" alt="Office2010Buttons" src="https://github.com/user-attachments/assets/4c78b487-5eda-4570-9269-f30d776bcded" />

A themed Windows Forms button control written in VB.NET, in a single file.

[English](#english) | [فارسی](#persian)

<a id="english"></a>
## English

### Requirements

- .NET Framework **4.7.2**, **4.8** or **4.8.1**
- Windows Forms

### References

| Reference | Used for | In a WinForms project |
|---|---|---|
| `System.Drawing` | Drawing the button, colors and gradients | Usually present |
| `System.Windows.Forms` | The `Button` and `ControlDesigner` classes | Usually present |
| `System.Design` | The smart tag (`DesignerActionList`) | **Add it yourself** |

No NuGet packages are needed. In a Class Library project, add them from **Add Reference > Assemblies > Framework**.

### Installation

1. Add `Office2010Button.vb` to your project.
2. Add a reference to `System.Design` (**Add Reference > Assemblies**).
3. **Rebuild** the solution.
4. Drag `Office2010Button` from the Toolbox onto your form.

The class is in the `ManiX` namespace. VB.NET puts the project's root namespace in front of it, for example `MyApp.ManiX.Office2010Button`.

### Features

- Office 2010 look with gradient, center glow and rounded corners
- Hover, pressed, disabled and keyboard focus states
- 8 themes, including the Windows accent color
- Modern Mode
- Smart tag with **Theme** and **Modern Mode**
- Right-to-left text support
- Default size: 170 × 50

### Themes

| Theme | Main color |
|---|---|
| `MSOffice2010_BLUE` (default) | Blue |
| `MSOffice2010_WHITE` | White |
| `MSOffice2010_RED` | Orange red |
| `MSOffice2010_Green` | Green |
| `MSOffice2010_Pink` | Pink |
| `MSOffice2010_Yellow` | Yellow |
| `MSOffice2010_Publisher` | Teal |
| `Windows_Accent` | The user's Windows accent color |

### Windows accent color

With `Theme = Windows_Accent`, the button takes its normal colors from the accent color of Windows 10 or 11.

- No administrator rights are needed. The registry is only read.
- The button updates when the user changes the accent color while the app is running.
- On older Windows, or if the color cannot be read, the Blue theme is used.
- The color comes from the registry value `HKCU\Software\Microsoft\Windows\DWM\AccentColor`, which is not a documented API.

### Modern Mode

| State | `ModernMode = False` (default) | `ModernMode = True` |
|---|---|---|
| Normal | Theme color | Theme color |
| Hover | Light yellow | Theme color, 15% darker |
| Pressed | Gold | Theme color, 30% darker |

### Usage

```vb
Dim button As New ManiX.Office2010Button() With {
    .Text = "Save",
    .Theme = ManiX.Theme.Windows_Accent,
    .ModernMode = True
}
Controls.Add(button)
```

Custom colors can be set through `ColorTable` **in code**. The designer does not save them, and changing `Theme` replaces them.

```vb
button.ColorTable.TextColor = Color.Yellow
button.Invalidate()
```

---

<a id="persian"></a>
<div dir="rtl">

## فارسی

یک دکمه تم‌دار برای Windows Forms که با VB.NET و در یک فایل نوشته شده است.

### پیش‌نیازها

- ‏.NET Framework نسخه **4.7.2**، **4.8** یا **4.8.1**
- ‏Windows Forms

### رفرنس‌ها

| رفرنس | کاربرد | در پروژه WinForms |
|---|---|---|
| `System.Drawing` | رسم دکمه، رنگ‌ها و گرادیان | معمولاً از قبل هست |
| `System.Windows.Forms` | کلاس‌های `Button` و `ControlDesigner` | معمولاً از قبل هست |
| `System.Design` | منوی تگ (`DesignerActionList`) | **باید خودتان اضافه کنید** |

به هیچ پکیج NuGet نیاز نیست. در پروژه Class Library آن‌ها را از **Add Reference > Assemblies > Framework** اضافه کنید.

### نصب

1. فایل `Office2010Button.vb` را به پروژه اضافه کنید.
2. از مسیر **Add Reference > Assemblies** رفرنس `System.Design` را اضافه کنید.
3. پروژه را **Rebuild** کنید.
4. کنترل `Office2010Button` را از Toolbox روی فرم بکشید.

کلاس در فضای نام `ManiX` قرار دارد. ‏VB.NET نام Root Namespace پروژه را قبل از آن اضافه می‌کند، مثلاً `MyApp.ManiX.Office2010Button`.

### امکانات

- ظاهر Office 2010 با گرادیان، هاله میانی و گوشه‌های گرد
- حالت‌های هاور، کلیک، غیرفعال و فوکوس کیبورد
- ۸ تم، شامل رنگ Accent ویندوز
- حالت Modern Mode
- منوی تگ با گزینه‌های **Theme** و **Modern Mode**
- پشتیبانی از متن راست‌به‌چپ
- اندازه پیش‌فرض: عرض ۱۷۰ و ارتفاع ۵۰

### تم‌ها

| تم | رنگ اصلی |
|---|---|
| `MSOffice2010_BLUE` (پیش‌فرض) | آبی |
| `MSOffice2010_WHITE` | سفید |
| `MSOffice2010_RED` | قرمز نارنجی |
| `MSOffice2010_Green` | سبز |
| `MSOffice2010_Pink` | صورتی |
| `MSOffice2010_Yellow` | زرد |
| `MSOffice2010_Publisher` | سبزآبی |
| `Windows_Accent` | رنگ Accent ویندوز کاربر |

### رنگ Accent ویندوز

با انتخاب `Theme = Windows_Accent`، رنگ حالت عادی دکمه از رنگ Accent ویندوز 10 یا 11 گرفته می‌شود.

- به دسترسی ادمین نیاز ندارد و رجیستری فقط خوانده می‌شود.
- اگر کاربر هنگام اجرای برنامه رنگ را تغییر دهد، دکمه به‌روز می‌شود.
- در ویندوزهای قدیمی‌تر، یا اگر خواندن رنگ ممکن نباشد، تم آبی استفاده می‌شود.
- رنگ از مقدار رجیستری `HKCU\Software\Microsoft\Windows\DWM\AccentColor` خوانده می‌شود که API مستند رسمی نیست.

### حالت Modern Mode

| حالت | `ModernMode = False` (پیش‌فرض) | `ModernMode = True` |
|---|---|---|
| عادی | رنگ تم | رنگ تم |
| هاور | زرد روشن | رنگ تم، ۱۵٪ تیره‌تر |
| کلیک | طلایی | رنگ تم، ۳۰٪ تیره‌تر |

### نحوه استفاده

نمونه کد در [بخش انگلیسی](#english) آمده است. رنگ‌های سفارشی را می‌توان با `ColorTable` و **در کد** تنظیم کرد. ‏Designer آن‌ها را ذخیره نمی‌کند و تغییر `Theme` آن‌ها را جایگزین می‌کند.

</div>
