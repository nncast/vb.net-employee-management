<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgPayroll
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
        Me.txttax = New Sash.UI.Controls.SashTextBox()
        Me.txtallowance = New Sash.UI.Controls.SashTextBox()
        Me.txtsalary = New Sash.UI.Controls.SashTextBox()
        Me.txtempid = New Sash.UI.Controls.SashTextBox()
        Me.dtppaymentdate = New Sash.UI.Controls.SashDateBox()
        Me.ShapeContainer2 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape2 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtsearchemp = New System.Windows.Forms.TextBox()
        Me.lvemp = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.pnlheader.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlinput.SuspendLayout()
        Me.Panel2.SuspendLayout()

        Me.SuspendLayout()
        '
        'pnlheader
        '
        Me.pnlheader.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(3, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.pnlheader.Controls.Add(Me.lbltitle)
        Me.pnlheader.Controls.Add(Me.lblrecordid)
        Me.pnlheader.Location = New System.Drawing.Point(0, 0)
        Me.pnlheader.Name = "pnlheader"
        Me.pnlheader.Size = New System.Drawing.Size(1124, 56)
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
        Me.lbltitle.Text = "New payroll record"
        '
        'lblrecordid
        '
        Me.lblrecordid.AutoSize = True
        Me.lblrecordid.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(3, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.lblrecordid.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblrecordid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(171, Byte), Integer))
        Me.lblrecordid.Location = New System.Drawing.Point(1004, 18)
        Me.lblrecordid.Name = "lblrecordid"
        Me.lblrecordid.Size = New System.Drawing.Size(40, 24)
        Me.lblrecordid.TabIndex = 1
        Me.lblrecordid.Text = "new"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.pnlinput)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Location = New System.Drawing.Point(12, 56)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1100, 313)
        Me.Panel1.TabIndex = 1
        '
        'pnlinput
        '
        Me.pnlinput.Controls.Add(Me.txttax)
        Me.pnlinput.Controls.Add(Me.txtallowance)
        Me.pnlinput.Controls.Add(Me.txtsalary)
        Me.pnlinput.Controls.Add(Me.dtppaymentdate)
        Me.pnlinput.Controls.Add(Me.txtempid)
        Me.pnlinput.Controls.Add(Me.ShapeContainer2)
        Me.pnlinput.Location = New System.Drawing.Point(445, 3)
        Me.pnlinput.Name = "pnlinput"
        Me.pnlinput.Size = New System.Drawing.Size(652, 298)
        Me.pnlinput.TabIndex = 17
        '
        'txttax
        '
        Me.txttax.HintText = "Blank counts as 0"
        Me.txttax.LabelText = "Tax"
        Me.txttax.Location = New System.Drawing.Point(431, 154)
        Me.txttax.Name = "txttax"
        Me.txttax.Size = New System.Drawing.Size(176, 90)
        Me.txttax.TabIndex = 4
        '
        'txtallowance
        '
        Me.txtallowance.HintText = "Blank counts as 0"
        Me.txtallowance.LabelText = "Allowance"
        Me.txtallowance.Location = New System.Drawing.Point(239, 154)
        Me.txtallowance.Name = "txtallowance"
        Me.txtallowance.Size = New System.Drawing.Size(176, 90)
        Me.txtallowance.TabIndex = 3
        '
        'txtsalary
        '
        Me.txtsalary.LabelText = "Basic salary"
        Me.txtsalary.Location = New System.Drawing.Point(47, 154)
        Me.txtsalary.Name = "txtsalary"
        Me.txtsalary.Size = New System.Drawing.Size(176, 90)
        Me.txtsalary.TabIndex = 2
        '
        'txtempid
        '
        Me.txtempid.Enabled = False
        Me.txtempid.LabelText = "Employee ID"
        Me.txtempid.Location = New System.Drawing.Point(47, 44)
        Me.txtempid.Name = "txtempid"
        Me.txtempid.Size = New System.Drawing.Size(176, 90)
        Me.txtempid.TabIndex = 0
        '
        'dtppaymentdate
        '
        Me.dtppaymentdate.LabelText = "Date"
        Me.dtppaymentdate.Location = New System.Drawing.Point(239, 44)
        Me.dtppaymentdate.Name = "dtppaymentdate"
        Me.dtppaymentdate.Size = New System.Drawing.Size(368, 90)
        Me.dtppaymentdate.TabIndex = 1
        '
        'ShapeContainer2
        '
        Me.ShapeContainer2.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer2.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer2.Name = "ShapeContainer2"
        Me.ShapeContainer2.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape2})
        Me.ShapeContainer2.Size = New System.Drawing.Size(652, 298)
        Me.ShapeContainer2.TabIndex = 17
        Me.ShapeContainer2.TabStop = False
        '
        'RectangleShape2
        '
        Me.RectangleShape2.BackColor = System.Drawing.Color.White
        Me.RectangleShape2.CornerRadius = 20
        Me.RectangleShape2.FillColor = System.Drawing.Color.White
        Me.RectangleShape2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape2.Location = New System.Drawing.Point(8, 5)
        Me.RectangleShape2.Name = "RectangleShape2"
        Me.RectangleShape2.Size = New System.Drawing.Size(641, 287)
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtsearchemp)
        Me.Panel2.Controls.Add(Me.lvemp)
        Me.Panel2.Controls.Add(Me.ShapeContainer1)
        Me.Panel2.Location = New System.Drawing.Point(3, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(436, 298)
        Me.Panel2.TabIndex = 5
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.White
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(3, Byte), Integer), CType(CType(29, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(195, 15)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 28)
        Me.Label6.TabIndex = 33
        Me.Label6.Text = "Search:"
        '
        'txtsearchemp
        '
        Me.txtsearchemp.Location = New System.Drawing.Point(272, 12)
        Me.txtsearchemp.Name = "txtsearchemp"
        Me.txtsearchemp.Size = New System.Drawing.Size(146, 34)
        Me.txtsearchemp.TabIndex = 25
        '
        'lvemp
        '
        Me.lvemp.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lvemp.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4})
        Me.lvemp.FullRowSelect = True
        Me.lvemp.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.lvemp.Location = New System.Drawing.Point(14, 52)
        Me.lvemp.Name = "lvemp"
        Me.lvemp.Size = New System.Drawing.Size(404, 238)
        Me.lvemp.TabIndex = 0
        Me.lvemp.UseCompatibleStateImageBehavior = False
        Me.lvemp.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "ID"
        Me.ColumnHeader1.Width = 40
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Name"
        Me.ColumnHeader2.Width = 160
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Department"
        Me.ColumnHeader3.Width = 100
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "Salary"
        Me.ColumnHeader4.Width = 100
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(436, 298)
        Me.ShapeContainer1.TabIndex = 1
        Me.ShapeContainer1.TabStop = False
        '
        'RectangleShape1
        '
        Me.RectangleShape1.CornerRadius = 20
        Me.RectangleShape1.FillColor = System.Drawing.Color.White
        Me.RectangleShape1.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape1.Location = New System.Drawing.Point(4, 6)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(427, 291)
        '
        'btncancel
        '
        Me.btncancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btncancel.Location = New System.Drawing.Point(832, 383)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(129, 45)
        Me.btncancel.TabIndex = 30
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnsave
        '
        Me.btnsave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsave.Location = New System.Drawing.Point(977, 383)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(129, 45)
        Me.btnsave.TabIndex = 31
        Me.btnsave.Text = "Save"
        '
        'DlgPayroll
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(1124, 446)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.Panel1)

        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgPayroll"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New payroll record"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlinput.ResumeLayout(False)
        Me.pnlinput.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()

        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents lblrecordid As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pnlinput As System.Windows.Forms.Panel
    Friend WithEvents txttax As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtallowance As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtsalary As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtempid As Sash.UI.Controls.SashTextBox
    Friend WithEvents dtppaymentdate As Sash.UI.Controls.SashDateBox
    Friend WithEvents ShapeContainer2 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape2 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtsearchemp As System.Windows.Forms.TextBox
    Friend WithEvents lvemp As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader4 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape1 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
End Class
