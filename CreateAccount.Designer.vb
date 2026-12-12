<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateAccountForm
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
        components = New ComponentModel.Container()
        txtFname = New TextBox()
        txtLname = New TextBox()
        comboRole = New ComboBox()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        txtTele = New TextBox()
        txtAddr = New TextBox()
        comboCity = New ComboBox()
        comboId = New ComboBox()
        txtId = New TextBox()
        txtEmail = New TextBox()
        ToolStrip1 = New ToolStrip()
        txtPassword = New TextBox()
        txtConfirmPassword = New TextBox()
        backBttn = New Button()
        bttnSubmit = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        SuspendLayout()
        ' 
        ' txtFname
        ' 
        txtFname.Location = New Point(387, 246)
        txtFname.Name = "txtFname"
        txtFname.Size = New Size(240, 23)
        txtFname.TabIndex = 0
        ' 
        ' txtLname
        ' 
        txtLname.Location = New Point(780, 246)
        txtLname.Name = "txtLname"
        txtLname.Size = New Size(239, 23)
        txtLname.TabIndex = 1
        ' 
        ' comboRole
        ' 
        comboRole.FormattingEnabled = True
        comboRole.Location = New Point(387, 302)
        comboRole.Name = "comboRole"
        comboRole.Size = New Size(178, 23)
        comboRole.TabIndex = 2
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' txtTele
        ' 
        txtTele.Location = New Point(398, 408)
        txtTele.Name = "txtTele"
        txtTele.Size = New Size(240, 23)
        txtTele.TabIndex = 4
        ' 
        ' txtAddr
        ' 
        txtAddr.Location = New Point(398, 462)
        txtAddr.Name = "txtAddr"
        txtAddr.Size = New Size(425, 23)
        txtAddr.TabIndex = 5
        ' 
        ' comboCity
        ' 
        comboCity.Font = New Font("Segoe UI", 12F)
        comboCity.FormattingEnabled = True
        comboCity.Items.AddRange(New Object() {"Siparia", "Penal–Debe", "Princes Town", "San Fernando", "Couva", "Tabaquite", "Talparo", "Chaguanas", "Tunapuna", "Piarco, ", "San Juan", "Laventille", "Diego Martin", "Sangre Grande", "Mayaro", "Rio Claro"})
        comboCity.Location = New Point(398, 523)
        comboCity.Name = "comboCity"
        comboCity.Size = New Size(229, 29)
        comboCity.TabIndex = 6
        ' 
        ' comboId
        ' 
        comboId.Font = New Font("Segoe UI", 12F)
        comboId.FormattingEnabled = True
        comboId.Items.AddRange(New Object() {"National ID", "Birth Cirtificate", "Drivers Permit"})
        comboId.Location = New Point(865, 635)
        comboId.Name = "comboId"
        comboId.Size = New Size(195, 29)
        comboId.TabIndex = 7
        ' 
        ' txtId
        ' 
        txtId.Location = New Point(426, 635)
        txtId.Name = "txtId"
        txtId.Size = New Size(241, 23)
        txtId.TabIndex = 8
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(435, 727)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(399, 23)
        txtEmail.TabIndex = 9
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Location = New Point(0, 0)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.Size = New Size(1128, 25)
        ToolStrip1.TabIndex = 10
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(435, 771)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(249, 23)
        txtPassword.TabIndex = 11
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Location = New Point(435, 816)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.Size = New Size(249, 23)
        txtConfirmPassword.TabIndex = 12
        ' 
        ' backBttn
        ' 
        backBttn.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        backBttn.FlatStyle = FlatStyle.Flat
        backBttn.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        backBttn.ForeColor = Color.White
        backBttn.Location = New Point(1053, 0)
        backBttn.Name = "backBttn"
        backBttn.Size = New Size(75, 38)
        backBttn.TabIndex = 15
        backBttn.Text = "Back"
        backBttn.UseVisualStyleBackColor = False
        ' 
        ' bttnSubmit
        ' 
        bttnSubmit.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        bttnSubmit.FlatStyle = FlatStyle.Flat
        bttnSubmit.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        bttnSubmit.ForeColor = Color.White
        bttnSubmit.Location = New Point(1015, 955)
        bttnSubmit.Name = "bttnSubmit"
        bttnSubmit.Size = New Size(109, 36)
        bttnSubmit.TabIndex = 16
        bttnSubmit.Text = "Submit"
        bttnSubmit.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(292, 304)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 21)
        Label1.TabIndex = 17
        Label1.Text = "I am a "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(292, 525)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 21)
        Label2.TabIndex = 18
        Label2.Text = "Reigon / City"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(292, 248)
        Label3.Name = "Label3"
        Label3.Size = New Size(83, 21)
        Label3.TabIndex = 19
        Label3.Text = "First name"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(682, 248)
        Label4.Name = "Label4"
        Label4.Size = New Size(81, 21)
        Label4.TabIndex = 20
        Label4.Text = "Last name"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(292, 410)
        Label5.Name = "Label5"
        Label5.Size = New Size(54, 21)
        Label5.TabIndex = 21
        Label5.Text = "Phone"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(292, 464)
        Label6.Name = "Label6"
        Label6.Size = New Size(66, 21)
        Label6.TabIndex = 22
        Label6.Text = "Address"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(292, 637)
        Label7.Name = "Label7"
        Label7.Size = New Size(128, 21)
        Label7.TabIndex = 23
        Label7.Text = "Identification No."
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(292, 729)
        Label8.Name = "Label8"
        Label8.Size = New Size(48, 21)
        Label8.TabIndex = 24
        Label8.Text = "Email"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(292, 773)
        Label9.Name = "Label9"
        Label9.Size = New Size(76, 21)
        Label9.TabIndex = 25
        Label9.Text = "Password"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(292, 818)
        Label10.Name = "Label10"
        Label10.Size = New Size(137, 21)
        Label10.TabIndex = 26
        Label10.Text = "Confirm Password"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(711, 637)
        Label11.Name = "Label11"
        Label11.Size = New Size(136, 21)
        Label11.TabIndex = 27
        Label11.Text = "Identification Type"
        ' 
        ' CreateAccountForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1128, 1005)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(bttnSubmit)
        Controls.Add(backBttn)
        Controls.Add(txtConfirmPassword)
        Controls.Add(txtPassword)
        Controls.Add(ToolStrip1)
        Controls.Add(txtEmail)
        Controls.Add(txtId)
        Controls.Add(comboId)
        Controls.Add(comboCity)
        Controls.Add(txtAddr)
        Controls.Add(txtTele)
        Controls.Add(comboRole)
        Controls.Add(txtLname)
        Controls.Add(txtFname)
        FormBorderStyle = FormBorderStyle.None
        Name = "CreateAccountForm"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtFname As TextBox
    Friend WithEvents txtLname As TextBox
    Friend WithEvents comboRole As ComboBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents txtTele As TextBox
    Friend WithEvents txtAddr As TextBox
    Friend WithEvents comboCity As ComboBox
    Friend WithEvents comboId As ComboBox
    Friend WithEvents txtId As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents backBttn As Button
    Friend WithEvents bttnSubmit As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
End Class
