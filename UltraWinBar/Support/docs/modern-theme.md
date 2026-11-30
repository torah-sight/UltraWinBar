# Modern Glass theme

**Languages:** **English** · [עברית](modern-theme.he.md) · [Русский](modern-theme.ru.md)

The only theme family of UltraWinBar, in two variants: Modern Glass Light (`Assets/Themes/Other/Modern Glass Light.xaml`), the default, with slate-200 surfaces (not white), the blur and dark text, and Modern Glass (`Assets/Themes/Other/Modern Glass.xaml`), the dark one: slate surfaces, matte glass and a neon accent, for the panel and for every window and menu of the program. The classic themes of earlier versions are gone. [Back to the README](../../../README.md).

## Rules it is built on

Speed comes first, so the theme is made of plain brushes:

- no `Effect` (blur, drop shadow, glow): WPF draws them slowly;
- no gradients (the theme check refuses them in every theme) and no animations or storyboards: a state change is one property change and one repaint;
- no animated popups: the popups of menus and drop-downs are ordinary windows, so their corners are square;
- the only layered window (`AllowsTransparency`) is the panel, because the blur behind it needs one; the windows are ordinary ones.

`ModernThemeChecks` reads the files of the theme and fails on any of these, and on a file of over 1000 lines.

## The accent and the blur

- The accent colors everything: the surfaces are slate-900, 950 and 800 (Tailwind CSS, MIT) tinted with the accent (14, 10 and 20 percent), the glass layers are the accent itself at 8, 15 and 22 percent (rest, pointer over, pressed) and the hairlines are the accent at 25 and 45 percent. A change of the accent changes the whole look. In the light variant the surfaces are slate-100 to 400 tinted the same way and the accent is one shade deeper.
- The desktop is blurred behind the panel and behind the windows (the blur DWM does, Windows 10 version 1803 or later; the "blur behind" setting of the settings window turns it off). The panel is the theme's layered window and the existing blur-behind machinery of the program blurs it; its fill is the tinted panel color, by default 15 percent dense (85 percent transparent): the slider "Taskbar glass transparency" of the settings window (`Settings.PanelGlassTransparency`, 0 to 90 percent, only the panels: the windows keep their fill) sets it; the task buttons are layers of the accent over it.
- A window is not layered: `ModernBackdrop` makes its client area part of the frame (`DwmExtendFrameIntoClientArea`), sets the plain DWM blur on it (not the acrylic one, which stutters when the window is dragged) and the window's own fill is the tinted base at 72 percent. Where DWM refuses the blur the windows paint themselves opaque; with the setting off, or under another theme, nothing is blurred and the fills are opaque.

## Neon, text and corners

- Neon: the accent color as a one-pixel border, and two rings of it at 25 and 12 percent outside the border, shown only on focus (buttons, boxes, drop-downs), on a checked box and on the slider's thumb under the pointer. The active task has a bar of the accent along its foot, and the panel a hairline of it on the side that faces the desktop.
- Text: slate-200, muted slate-400, faint slate-500; dark slate-950 on an accent-colored fill. The check keeps the text readable on the tinted surfaces of every accent. The light variant has dark text, and its panel text is semibold, because text on a layered panel has no ClearType. The panel's text (the task labels and the clock) has a thin sharp outline opposite to its color all around the letters, so that it does not dissolve into the glass over a desktop of its own color: the brush `PanelTextShadow` (slate-950 at 70 percent under the light text, near white under the dark text of the light variant) is set by the theme, and `ShadowText` draws the outline of the letters under the text with a pen 1.5 pixels thick (no blur and no bitmap effect: a layered window renders those on the processor).
- Corners: 6 pixels for buttons and fields, 8 for cards, lists and trees (Tailwind `rounded-md` and `rounded-lg`).
- The window title bar is dark through DWM (`DWMWA_USE_IMMERSIVE_DARK_MODE`) in the dark variant, set by `ModernTheme.Track` on every window of the program while the theme is chosen; DWM draws it, so it costs nothing. The calendar has a title bar of its own (the style `OwnTitleWindow`).

## The accent colors

`Settings.AccentColor` is one of twenty-two: `cyan`, `sky`, `blue`, `indigo`, `violet`, `purple`, `fuchsia`, `pink`, `rose` (default), `red`, `orange`, `amber`, `yellow`, `lime`, `green`, `emerald`, `teal` (the 400 and 500 shades of those Tailwind colors, in the order of the spectrum), two metals that are not Tailwind's, `copper` (#B87333, the classic copper, with a lighter shade) and `gold` (duller than amber), and three silvers of different brightness, `silver-dark`, `silver` and `silver-bright` (the 400/500, 300/400 and 100/200 shades of the zinc of Tailwind). A silver is nearly white and would wash the surfaces out under the text, so each tints them with a darker step of zinc; on the light variant each takes a deeper step (zinc 700, 600 and 500) that keeps the order of brightness and shows against slate-200. The theme's dictionary holds the cyan brushes as defaults; `ModernTheme.Apply` (run when the theme is read and when the accent or the blur setting changes, before the flat panel brushes of `FlatTheme.Apply`, which derive from the surfaces it sets; `ModernTheme.ApplyPanel` after them) puts the chosen accent and the tinted surfaces over them at the application level, and takes them away when another theme is chosen. The row to choose it is in the settings under the theme, shown only for this theme. No restart is needed.

## Where it lives

- `Assets/Themes/Other/Modern Glass Light.xaml` and `Modern Glass.xaml`: the palette, the brushes of the panel, the window style, and the system colors (`SystemColors.*BrushKey`) that plain Windows controls without a template of their own follow.
- `Assets/Resources/Brand/ModernControls.xaml` and `ModernMenus.xaml`: templates of buttons, check boxes, text boxes, group boxes, tabs, lists, scroll bars, the slider, tool tips, drop-downs, menus and trees. The theme merges them.
- `Assets/Resources/Brand/FlatControls.xaml`: the panel's templates; the hairline of the panel (`FlatPanelEdge`) and the bar of the active task (`FlatActiveBar`) are transparent unless a theme colors them.
- `Core/Appearance/Themes/ModernTheme.cs`: the accent, the tinted surfaces and the dark title bar; `ModernBackdrop.cs`: the blur behind a window.
- The windows' own styles (`Shell/Dialogs/SettingsStyles.xaml` and the ones inside the calendar and place windows) extend the controls of the theme with `BasedOn="{StaticResource {x:Type ...}}"`; `Assets/Themes/Core/System.xaml` holds empty base styles for them so that a custom theme keeps its look. The open settings window reads its styles again when a theme is chosen in it.

## Colors

The palette is the one of Tailwind CSS (MIT License, Copyright (c) Tailwind Labs, Inc.); only the color values are used.

## Applying the theme

A theme change puts the new theme together off to the side: the theme's dictionary, then the brushes it derives from the accent (`ModernTheme.Apply`, `FlatTheme.Apply`, `ModernTheme.ApplyPanel`), collected in a dictionary of their own (`ThemeBatch`) inside the same layer. The layer is merged in one step (`DictionaryManager.SetThemeFromSettings`) and the previous one goes after it. There is no moment with the base alone or with half a theme (a window open at such a moment took the plain system look, the default frame, colors and templates, for as long as it lasted), and the windows are walked twice: every key put into the application's resources makes WPF walk all its windows to refresh what refers to the key, and about seventy keys put one by one made a theme change hang. The base (`System.xaml`) is read once, and again only when the system colors change. A change of the accent or of the blur setting makes the derived brushes again inside the layer (`DictionaryManager.ApplyDerivedBrushes`). The log names the time of each step (`DictionaryManager: theme ... loaded, ms: ...`), and `Settings: Theme changed, its subscribers took ... ms` when the subscribers are slow.
