' Keeps a switched-off button's caption readable.
'
' Windows draws a disabled button's caption in grey whatever ForeColor says.
' On the filled near-black buttons that grey was all but invisible, so a
' disabled button drops its fill and keeps only a grey outline: the caption
' then sits on the page colour, where it reads clearly while still looking
' switched off.

Imports System.Drawing
Imports System.Windows.Forms

Module Ui

    Private ReadOnly page As Color = Color.FromArgb(250, 244, 228)
    Private ReadOnly offLine As Color = Color.FromArgb(196, 186, 170)

    ' How each button looks while it is live.
    Private ReadOnly liveFill As New Dictionary(Of Button, Color)
    Private ReadOnly liveText As New Dictionary(Of Button, Color)
    Private ReadOnly liveLine As New Dictionary(Of Button, Color)

    ' The padlock badges drawn over a button, which have to follow its fill.
    Private ReadOnly badges As New Dictionary(Of Button, List(Of Control))

    ' Call once from a form's Load. Every flat button on it, at any depth,
    ' is tracked.
    Public Sub TrackButtons(where As Control)
        For Each child As Control In where.Controls
            Dim b As Button = TryCast(child, Button)
            If b IsNot Nothing AndAlso b.FlatStyle = FlatStyle.Flat Then
                If Not liveFill.ContainsKey(b) Then
                    liveFill(b) = b.BackColor
                    liveText(b) = b.ForeColor
                    liveLine(b) = b.FlatAppearance.BorderColor
                    badges(b) = BadgesOver(b)
                    AddHandler b.EnabledChanged, AddressOf ButtonEnabledChanged
                End If
                Repaint(b)
            End If
            If child.HasChildren Then TrackButtons(child)
        Next
    End Sub

    Private Sub ButtonEnabledChanged(sender As Object, e As EventArgs)
        Repaint(DirectCast(sender, Button))
    End Sub

    ' Anything drawn on top of the button: the padlock marking an action that
    ' is not available yet is a sibling picture box laid over it, not a child.
    Private Function BadgesOver(b As Button) As List(Of Control)
        Dim over As New List(Of Control)
        If b.Parent Is Nothing Then Return over
        For Each other As Control In b.Parent.Controls
            If other IsNot b AndAlso b.Bounds.Contains(other.Bounds) Then over.Add(other)
        Next
        Return over
    End Function

    ' The colour showing through behind the button, so a switched-off button
    ' reads as part of the card or page it sits on.
    Private Function Surface(b As Button) As Color
        Dim owner As Control = b.Parent
        Do While owner IsNot Nothing
            If owner.BackColor.A = 255 AndAlso owner.BackColor <> Color.Transparent Then Return owner.BackColor
            owner = owner.Parent
        Loop
        Return page
    End Function

    Private Sub Repaint(b As Button)
        If Not liveFill.ContainsKey(b) Then Return

        For Each badge As Control In badges(b)
            badge.BackColor = If(b.Enabled, liveFill(b), Surface(b))
        Next

        If b.Enabled Then
            b.BackColor = liveFill(b)
            b.ForeColor = liveText(b)
            b.FlatAppearance.BorderColor = liveLine(b)
        Else
            ' Whatever the button sits on goes behind the grey caption, and an
            ' outline that no longer suggests the button can be pressed.
            b.BackColor = Surface(b)
            b.FlatAppearance.BorderColor = offLine
        End If
    End Sub

End Module
