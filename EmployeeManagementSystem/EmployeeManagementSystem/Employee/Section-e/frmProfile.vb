Imports Sash.UI.Controls

Public Class frmProfile

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim oldPass As String = txtoldpass.Text.Trim()
        Dim newPass As String = txtnewpass.Text.Trim()
        Dim confirmNewPass As String = txtnewpass2.Text.Trim()

        If Not SashField.AllFilled(txtoldpass, txtnewpass, txtnewpass2) Then Exit Sub

        GetQuery("SELECT password FROM tbllogin WHERE employeeid = @id", "tbllogin", P("@id", loggedinemployeeid))

        If ds.Tables("tbllogin").Rows.Count > 0 Then
            Dim currentPassword As String = ds.Tables("tbllogin").Rows(0)("password").ToString()

            If VerifyPassword(oldPass, currentPassword) Then
                If newPass = oldPass Then
                    txtnewpass.Refuse("This is the password you have now")
                    Exit Sub
                End If

                If newPass.Length < MinPasswordLength Then
                    txtnewpass.Refuse("Use at least " & MinPasswordLength & " characters")
                    Exit Sub
                End If
                If newPass = confirmNewPass Then
                    Try
                        EmployeeLogic.ChangePassword(loggedinemployeeid, newPass)
                    Catch ex As Exception
                        MsgBox(ex.Message, MsgBoxStyle.Critical, "Password Error")
                        Exit Sub
                    End Try

                    clearfields()
                    Toast.Notify("Password changed successfully!")
                Else
                    txtnewpass2.Refuse("The two new passwords do not match")
                End If
            Else
                txtoldpass.Refuse("This is not your current password")
            End If
        Else
            MsgBox("Employee not found. Please try again.", MsgBoxStyle.Critical, "Error")
        End If
    End Sub

    Public Sub clearfields()
        txtoldpass.Text = ""
        txtnewpass.Text = ""
        txtnewpass2.Text = ""
    End Sub
End Class
