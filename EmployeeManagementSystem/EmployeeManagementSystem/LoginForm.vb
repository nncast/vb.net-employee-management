Imports Sash.UI.Controls

Public Class LoginForm
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AppIcon.Hook()
        Connect()

        ' The password is hidden while typing; the eye icon shows it.
    End Sub

    Public Sub clearfields()
        txtusername.Text = ""
        txtpassword.Text = ""
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim username As String = txtusername.Text.Trim
        Dim password As String = txtpassword.Text.Trim

        If Not SashField.AllFilled(txtusername, txtpassword) Then Exit Sub

        GetQuery("SELECT employeeid, password, role FROM tbllogin WHERE username = @u", "tbllogin", P("@u", username))

        If ds.Tables("tbllogin").Rows.Count > 0 AndAlso VerifyPassword(password, ds.Tables("tbllogin").Rows(0)("password").ToString()) Then
            Dim row = ds.Tables("tbllogin").Rows(0)
            Dim status As String = row("role").ToString()
            Dim employeeid As Integer = CInt(row("employeeid"))
            UpgradeLegacyPassword(employeeid, password, row("password").ToString())

            clearfields()

            If status = "Admin" Then
                loggedinadminid = employeeid
                loggedinemployeeid = 0
                MsgBox("Welcome, Admin!", MsgBoxStyle.Information, "Login Successful")
                Me.Hide()
                frmDashboard_a.Show()
                frmDashboard_a.LoadAdminInfo()
                frmDashboard_a.switchPanel(frmHome)
                labelclickedA(frmDashboard_a.lblhome)
                frmHome.fill()
            ElseIf status = "Employee" Then
                loggedinemployeeid = employeeid
                loggedinadminid = 0
                MsgBox("Welcome, Employee!", MsgBoxStyle.Information, "Login Successful")
                Me.Hide()
                frmDashboard_e.Show()
                frmDashboard_e.LoadEmployeeInfo()
                frmDashboard_e.switchPanel(frmHome_e)
                labelclickedE(frmDashboard_e.lblhome)
                frmHome_e.fill()
            Else
                MsgBox("Invalid user role detected.", MsgBoxStyle.Critical, "Login Error")
                clearfields()
            End If
        Else
            clearfields()
            txtusername.Refuse("Incorrect username or password")
        End If
    End Sub
End Class
