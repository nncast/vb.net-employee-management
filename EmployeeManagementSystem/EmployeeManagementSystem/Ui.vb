' How the Sash.UI controls look in this app.

Imports System.Drawing
Imports Sash.UI.Theming

Module Ui

    ' The controls read these as they are created, so this runs before the first
    ' form does (ApplicationEvents.vb). The accent is the near-black plum the app already uses.
    ' SashTheme.Validate lists any pair here that is too faint to read.
    Public Sub UseTheme()
        SashTheme.Current = New SashTheme() With {
            .Surface = Color.White,
            .OnAccent = Color.White,
            .Danger = Color.FromArgb(164, 35, 26),
            .DangerHover = Color.FromArgb(139, 29, 21),
            .DangerPressed = Color.FromArgb(113, 23, 17),
            .Page = Color.FromArgb(250, 244, 228),
            .SurfaceBorder = Color.FromArgb(226, 218, 200),
            .Ink = Color.FromArgb(27, 3, 29),
            .InkMuted = Color.FromArgb(95, 82, 97),
            .Accent = Color.FromArgb(27, 3, 29),
            .AccentHover = Color.FromArgb(66, 30, 69),
            .AccentPressed = Color.FromArgb(89, 48, 92),
            .AccentSubtle = Color.FromArgb(244, 238, 245),
            .Outline = Color.FromArgb(122, 110, 124),
            .OutlineFocus = Color.FromArgb(27, 3, 29),
            .Disabled = Color.FromArgb(236, 233, 236),
            .DisabledInk = Color.FromArgb(96, 88, 98)}
    End Sub

End Module
