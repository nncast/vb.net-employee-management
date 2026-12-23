<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgEmployee
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlheader = New System.Windows.Forms.Panel()
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.lblrecordid = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlinput = New System.Windows.Forms.Panel()
        Me.txtsalary = New Sash.UI.Controls.SashTextBox()
        Me.cmbposition = New Sash.UI.Controls.SashComboBox()
        Me.cmbdept = New Sash.UI.Controls.SashComboBox()
        Me.dtbdob = New Sash.UI.Controls.SashDateBox()
        Me.txtlname = New Sash.UI.Controls.SashTextBox()
        Me.cmbmaritalstatus = New Sash.UI.Controls.SashComboBox()
        Me.cmbsex = New Sash.UI.Controls.SashComboBox()
        Me.txtfname = New Sash.UI.Controls.SashTextBox()
        Me.cmbrole = New Sash.UI.Controls.SashComboBox()
        Me.txtpassword = New Sash.UI.Controls.SashTextBox()
        Me.txtusername = New Sash.UI.Controls.SashTextBox()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.pnlheader.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlinput.SuspendLayout()

        Me.SuspendLayout()
        '
        'pnlheader
        '
        Me.pnlheader.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(3, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.pnlheader.Controls.Add(Me.lbltitle)
        Me.pnlheader.Controls.Add(Me.lblrecordid)
        Me.pnlheader.Location = New System.Drawing.Point(0, 0)
        Me.pnlheader.Name = "pnlheader"
        Me.pnlheader.Size = New System.Drawing.Size(1142, 56)
        Me.pnlheader.TabIndex = 0
        '
        'lbltitle
        '
        Me.lbltitle.AutoSize = True
        Me.lbltitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(3, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.lbltitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.lbltitle.Location = New System.Drawing.Point(18, 11)
        Me.lbltitle.Name = "lbltitle"
        Me.lbltitle.Size = New System.Drawing.Size(160, 33)
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "New employee"
        '
        'lblrecordid
        '
        Me.lblrecordid.AutoSize = True
        Me.lblrecordid.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(3, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.lblrecordid.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblrecordid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(171, Byte), Integer))
        Me.lblrecordid.Location = New System.Drawing.Point(1022, 18)
        Me.lblrecordid.Name = "lblrecordid"
        Me.lblrecordid.Size = New System.Drawing.Size(40, 24)
        Me.lblrecordid.TabIndex = 1
        Me.lblrecordid.Text = "new"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.pnlinput)
        Me.Panel1.Controls.Add(Me.ShapeContainer1)
        Me.Panel1.Location = New System.Drawing.Point(0, 56)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1142, 337)
        Me.Panel1.TabIndex = 0
        '
        'pnlinput
        '
        Me.pnlinput.BackColor = System.Drawing.Color.White
        Me.pnlinput.Controls.Add(Me.cmbrole)
        Me.pnlinput.Controls.Add(Me.txtpassword)
        Me.pnlinput.Controls.Add(Me.txtusername)
        Me.pnlinput.Controls.Add(Me.txtsalary)
        Me.pnlinput.Controls.Add(Me.cmbposition)
        Me.pnlinput.Controls.Add(Me.cmbdept)
        Me.pnlinput.Controls.Add(Me.dtbdob)
        Me.pnlinput.Controls.Add(Me.cmbmaritalstatus)
        Me.pnlinput.Controls.Add(Me.cmbsex)
        Me.pnlinput.Controls.Add(Me.txtlname)
        Me.pnlinput.Controls.Add(Me.txtfname)
        Me.pnlinput.Location = New System.Drawing.Point(24, 15)
        Me.pnlinput.Name = "pnlinput"
        Me.pnlinput.Size = New System.Drawing.Size(1083, 302)
        Me.pnlinput.TabIndex = 2
        '
        'txtsalary
        '
        Me.txtsalary.LabelText = "Salary"
        Me.txtsalary.Location = New System.Drawing.Point(430, 202)
        Me.txtsalary.Name = "txtsalary"
        Me.txtsalary.Size = New System.Drawing.Size(280, 90)
        Me.txtsalary.TabIndex = 7
        '
        'cmbposition
        '
        Me.cmbposition.LabelText = "Position"
        Me.cmbposition.Location = New System.Drawing.Point(430, 104)
        Me.cmbposition.Name = "cmbposition"
        Me.cmbposition.Size = New System.Drawing.Size(280, 90)
        Me.cmbposition.TabIndex = 6
        '
        'cmbdept
        '
        Me.cmbdept.LabelText = "Department"
        Me.cmbdept.Location = New System.Drawing.Point(430, 6)
        Me.cmbdept.Name = "cmbdept"
        Me.cmbdept.Size = New System.Drawing.Size(280, 90)
        Me.cmbdept.TabIndex = 5
        '
        'dtbdob
        '
        Me.dtbdob.LabelText = "Date of birth"
        Me.dtbdob.Location = New System.Drawing.Point(34, 202)
        Me.dtbdob.Name = "dtbdob"
        Me.dtbdob.Size = New System.Drawing.Size(360, 90)
        Me.dtbdob.TabIndex = 4
        '
        'txtlname
        '
        Me.txtlname.LabelText = "Last name"
        Me.txtlname.Location = New System.Drawing.Point(222, 6)
        Me.txtlname.Name = "txtlname"
        Me.txtlname.Size = New System.Drawing.Size(172, 90)
        Me.txtlname.TabIndex = 1
        '
        'cmbmaritalstatus
        '
        Me.cmbmaritalstatus.Items.AddRange(New Object() {"Single", "Married", "Widowed"})
        Me.cmbmaritalstatus.LabelText = "Marital status"
        Me.cmbmaritalstatus.Location = New System.Drawing.Point(222, 104)
        Me.cmbmaritalstatus.Name = "cmbmaritalstatus"
        Me.cmbmaritalstatus.Size = New System.Drawing.Size(172, 90)
        Me.cmbmaritalstatus.TabIndex = 3
        '
        'cmbsex
        '
        Me.cmbsex.Items.AddRange(New Object() {"Male", "Female"})
        Me.cmbsex.LabelText = "Sex"
        Me.cmbsex.Location = New System.Drawing.Point(34, 104)
        Me.cmbsex.Name = "cmbsex"
        Me.cmbsex.Size = New System.Drawing.Size(172, 90)
        Me.cmbsex.TabIndex = 2
        '
        'txtfname
        '
        Me.txtfname.LabelText = "First name"
        Me.txtfname.Location = New System.Drawing.Point(34, 6)
        Me.txtfname.Name = "txtfname"
        Me.txtfname.Size = New System.Drawing.Size(172, 90)
        Me.txtfname.TabIndex = 0
        '
        'cmbrole
        '
        Me.cmbrole.Items.AddRange(New Object() {"Admin", "Employee"})
        Me.cmbrole.LabelText = "Role"
        Me.cmbrole.Location = New System.Drawing.Point(746, 202)
        Me.cmbrole.Name = "cmbrole"
        Me.cmbrole.Size = New System.Drawing.Size(300, 90)
        Me.cmbrole.TabIndex = 10
        '
        'txtpassword
        '
        Me.txtpassword.LabelText = "Password"
        Me.txtpassword.Location = New System.Drawing.Point(746, 104)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.Size = New System.Drawing.Size(300, 90)
        Me.txtpassword.TabIndex = 9
        '
        'txtusername
        '
        Me.txtusername.LabelText = "Username"
        Me.txtusername.Location = New System.Drawing.Point(746, 6)
        Me.txtusername.Name = "txtusername"
        Me.txtusername.Size = New System.Drawing.Size(300, 90)
        Me.txtusername.TabIndex = 8
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(1142, 337)
        Me.ShapeContainer1.TabIndex = 0
        Me.ShapeContainer1.TabStop = False
        '
        'RectangleShape1
        '
        Me.RectangleShape1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(3, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.RectangleShape1.CornerRadius = 20
        Me.RectangleShape1.FillColor = System.Drawing.Color.White
        Me.RectangleShape1.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape1.Location = New System.Drawing.Point(7, 7)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(1109, 318)
        '
        'btncancel
        '
        Me.btncancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btncancel.Location = New System.Drawing.Point(850, 407)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(129, 45)
        Me.btncancel.TabIndex = 4
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnsave
        '
        Me.btnsave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsave.Location = New System.Drawing.Point(995, 407)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(129, 45)
        Me.btnsave.TabIndex = 5
        Me.btnsave.Text = "Save"
        '
        'DlgEmployee
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(1142, 470)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.Panel1)

        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgEmployee"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New employee"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlinput.ResumeLayout(False)
        Me.pnlinput.PerformLayout()

        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents lblrecordid As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pnlinput As System.Windows.Forms.Panel
    Friend WithEvents txtsalary As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbposition As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbdept As Sash.UI.Controls.SashComboBox
    Friend WithEvents dtbdob As Sash.UI.Controls.SashDateBox
    Friend WithEvents txtlname As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbmaritalstatus As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbsex As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtfname As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbrole As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtpassword As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtusername As Sash.UI.Controls.SashTextBox
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape1 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
End Class
