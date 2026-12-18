Module GlobalModule
    Public loggedinadminid As Integer = 0
    Public loggedinemployeeid As Integer = 0

    ' Marks which section is open. The reference layout shows this with a bar
    ' beside the open item and brighter text, rather than a filled block: a
    ' block the width of the list would cut across the panel's rounded edge.
    '
    ' Everything is read off the clicked item's own sidebar, so the window
    ' doing the clicking is the one that updates. Looking the labels up on the
    ' default instance instead left a second window showing Home as open while
    ' another section was on screen.
    Private ReadOnly navOpen As Color = Color.FromArgb(250, 244, 228)
    Private ReadOnly navRest As Color = Color.FromArgb(169, 155, 171)

    ' The icon label drawn beside a nav item is named after it: lblleave has
    ' icoleave. A label without one is not a nav item.
    Private Function IconFor(item As Label) As Label
        If Not item.Name.StartsWith("lbl") OrElse item.Parent Is Nothing Then Return Nothing
        Dim found As Control() = item.Parent.Controls.Find("ico" & item.Name.Substring(3), False)
        If found.Length = 0 Then Return Nothing
        Return TryCast(found(0), Label)
    End Function

    Private Sub NavClicked(lbl As Label)
        Dim sidebar As Control = lbl.Parent
        If sidebar Is Nothing Then Return

        For Each child As Control In sidebar.Controls
            Dim item As Label = TryCast(child, Label)
            If item Is Nothing Then Continue For
            Dim ico As Label = IconFor(item)
            If ico Is Nothing Then Continue For

            Dim shade As Color = If(item Is lbl, navOpen, navRest)
            item.ForeColor = shade
            ico.ForeColor = shade
        Next

        Dim marker As Control() = sidebar.Controls.Find("pnlnavmark", False)
        If marker.Length = 0 Then Return
        marker(0).Top = lbl.Top + (lbl.Height - marker(0).Height) \ 2
        marker(0).Visible = True
        marker(0).BringToFront()
    End Sub

    Public Sub labelclickedA(lbl As Label)
        NavClicked(lbl)
    End Sub

    Public Sub labelclickedE(lbl As Label)
        NavClicked(lbl)
    End Sub

    ' Replaces a plain-text password left over from before hashing with its hash.
    Public Sub UpgradeLegacyPassword(employeeid As Integer, password As String, stored As String)
        If NeedsRehash(stored) Then
            SetQuery("UPDATE tbllogin SET password = @p WHERE employeeid = @id", P("@p", HashPassword(password)), P("@id", employeeid))
        End If
    End Sub

    ' Number of accounts with the Admin role, optionally ignoring one employee.
    Public Function AdminCount(Optional exceptEmployeeId As Integer = -1) As Integer
        Return CInt(GetValue("SELECT COUNT(*) FROM tbllogin WHERE role = 'Admin' AND employeeid <> @id", P("@id", exceptEmployeeId)))
    End Function
End Module
