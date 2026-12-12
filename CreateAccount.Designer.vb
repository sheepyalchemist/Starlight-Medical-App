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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CreateAccountForm))
        comboRole = New ComboBox()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        comboCity = New ComboBox()
        comboId = New ComboBox()
        backBttn = New Button()
        Label2 = New Label()
        Label11 = New Label()
        lblFnamePlaceholder = New Label()
        lblLnamePlaceholder = New Label()
        lblPhonePlaceholder = New Label()
        lblAddrPlaceholder = New Label()
        lblIdPlaceholder = New Label()
        lblEmailPlaceholder = New Label()
        lblPasswordPlaceholder = New Label()
        Label1 = New Label()
        pnlEmailLine = New Panel()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Panel4 = New Panel()
        Panel5 = New Panel()
        Panel6 = New Panel()
        Logo = New PictureBox()
        lblTitle = New Label()
        txtLname = New TextBox()
        txtFname = New TextBox()
        txtAddr = New TextBox()
        txtFnm = New TextBox()
        txtEmail = New TextBox()
        txtPassword = New TextBox()
        bttnSubmit = New Button()
        txtTele = New TextBox()
        txtId = New TextBox()
        pnlLoginCard = New Panel()
        lblConfPassword = New Label()
        txtConfirmPassword = New TextBox()
        Panel7 = New Panel()
        Panel8 = New Panel()
        PictureBox1 = New PictureBox()
        CType(Logo, ComponentModel.ISupportInitialize).BeginInit()
        pnlLoginCard.SuspendLayout()
        Panel8.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' comboRole
        ' 
        comboRole.Font = New Font("Segoe UI", 12F)
        comboRole.FormattingEnabled = True
        comboRole.Items.AddRange(New Object() {"Patient", "Doctor", "Technician", "CSR"})
        comboRole.Location = New Point(354, 301)
        comboRole.Name = "comboRole"
        comboRole.Size = New Size(211, 29)
        comboRole.TabIndex = 2
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' comboCity
        ' 
        comboCity.Font = New Font("Segoe UI", 12F)
        comboCity.FormattingEnabled = True
        comboCity.Items.AddRange(New Object() {"Siparia", "Penal–Debe", "Princes Town", "San Fernando", "Couva", "Tabaquite", "Talparo", "Chaguanas", "Tunapuna", "Piarco, ", "San Juan", "Laventille", "Diego Martin", "Sangre Grande", "Mayaro", "Rio Claro"})
        comboCity.Location = New Point(773, 439)
        comboCity.Name = "comboCity"
        comboCity.Size = New Size(229, 29)
        comboCity.TabIndex = 6
        ' 
        ' comboId
        ' 
        comboId.Font = New Font("Segoe UI", 12F)
        comboId.FormattingEnabled = True
        comboId.Items.AddRange(New Object() {"National ID", "Birth Cirtificate", "Drivers Permit"})
        comboId.Location = New Point(813, 624)
        comboId.Name = "comboId"
        comboId.Size = New Size(239, 29)
        comboId.TabIndex = 7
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
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Label2.Location = New Point(667, 446)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 21)
        Label2.TabIndex = 18
        Label2.Text = "Reigon / City"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Label11.Location = New Point(671, 632)
        Label11.Name = "Label11"
        Label11.Size = New Size(136, 21)
        Label11.TabIndex = 27
        Label11.Text = "Identification Type"
        ' 
        ' lblFnamePlaceholder
        ' 
        lblFnamePlaceholder.BackColor = Color.Transparent
        lblFnamePlaceholder.Cursor = Cursors.IBeam
        lblFnamePlaceholder.FlatStyle = FlatStyle.Flat
        lblFnamePlaceholder.Font = New Font("Segoe UI", 12F)
        lblFnamePlaceholder.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblFnamePlaceholder.Location = New Point(306, 240)
        lblFnamePlaceholder.Name = "lblFnamePlaceholder"
        lblFnamePlaceholder.Size = New Size(86, 23)
        lblFnamePlaceholder.TabIndex = 28
        lblFnamePlaceholder.Text = "First Name"
        ' 
        ' lblLnamePlaceholder
        ' 
        lblLnamePlaceholder.BackColor = Color.Transparent
        lblLnamePlaceholder.Cursor = Cursors.IBeam
        lblLnamePlaceholder.FlatStyle = FlatStyle.Flat
        lblLnamePlaceholder.Font = New Font("Segoe UI", 12F)
        lblLnamePlaceholder.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblLnamePlaceholder.Location = New Point(688, 240)
        lblLnamePlaceholder.Name = "lblLnamePlaceholder"
        lblLnamePlaceholder.Size = New Size(92, 23)
        lblLnamePlaceholder.TabIndex = 29
        lblLnamePlaceholder.Text = "Last Name"
        ' 
        ' lblPhonePlaceholder
        ' 
        lblPhonePlaceholder.BackColor = Color.Transparent
        lblPhonePlaceholder.Cursor = Cursors.IBeam
        lblPhonePlaceholder.FlatStyle = FlatStyle.Flat
        lblPhonePlaceholder.Font = New Font("Segoe UI", 12F)
        lblPhonePlaceholder.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblPhonePlaceholder.Location = New Point(302, 440)
        lblPhonePlaceholder.Name = "lblPhonePlaceholder"
        lblPhonePlaceholder.Size = New Size(64, 23)
        lblPhonePlaceholder.TabIndex = 30
        lblPhonePlaceholder.Text = "Phone"
        ' 
        ' lblAddrPlaceholder
        ' 
        lblAddrPlaceholder.BackColor = Color.Transparent
        lblAddrPlaceholder.Cursor = Cursors.IBeam
        lblAddrPlaceholder.FlatStyle = FlatStyle.Flat
        lblAddrPlaceholder.Font = New Font("Segoe UI", 12F)
        lblAddrPlaceholder.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblAddrPlaceholder.Location = New Point(302, 491)
        lblAddrPlaceholder.Name = "lblAddrPlaceholder"
        lblAddrPlaceholder.Size = New Size(81, 23)
        lblAddrPlaceholder.TabIndex = 31
        lblAddrPlaceholder.Text = "Address"
        ' 
        ' lblIdPlaceholder
        ' 
        lblIdPlaceholder.BackColor = Color.Transparent
        lblIdPlaceholder.Cursor = Cursors.IBeam
        lblIdPlaceholder.FlatStyle = FlatStyle.Flat
        lblIdPlaceholder.Font = New Font("Segoe UI", 12F)
        lblIdPlaceholder.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblIdPlaceholder.Location = New Point(306, 624)
        lblIdPlaceholder.Name = "lblIdPlaceholder"
        lblIdPlaceholder.Size = New Size(139, 23)
        lblIdPlaceholder.TabIndex = 32
        lblIdPlaceholder.Text = "Identification No."
        ' 
        ' lblEmailPlaceholder
        ' 
        lblEmailPlaceholder.BackColor = Color.Transparent
        lblEmailPlaceholder.Cursor = Cursors.IBeam
        lblEmailPlaceholder.FlatStyle = FlatStyle.Flat
        lblEmailPlaceholder.Font = New Font("Segoe UI", 12F)
        lblEmailPlaceholder.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblEmailPlaceholder.Location = New Point(306, 753)
        lblEmailPlaceholder.Name = "lblEmailPlaceholder"
        lblEmailPlaceholder.Size = New Size(53, 23)
        lblEmailPlaceholder.TabIndex = 33
        lblEmailPlaceholder.Text = "Email Address"
        ' 
        ' lblPasswordPlaceholder
        ' 
        lblPasswordPlaceholder.BackColor = Color.Transparent
        lblPasswordPlaceholder.Cursor = Cursors.IBeam
        lblPasswordPlaceholder.FlatStyle = FlatStyle.Flat
        lblPasswordPlaceholder.Font = New Font("Segoe UI", 12F)
        lblPasswordPlaceholder.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblPasswordPlaceholder.Location = New Point(306, 797)
        lblPasswordPlaceholder.Name = "lblPasswordPlaceholder"
        lblPasswordPlaceholder.Size = New Size(88, 23)
        lblPasswordPlaceholder.TabIndex = 34
        lblPasswordPlaceholder.Text = "Password"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Label1.Location = New Point(292, 304)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 21)
        Label1.TabIndex = 17
        Label1.Text = "I am a "
        ' 
        ' pnlEmailLine
        ' 
        pnlEmailLine.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        pnlEmailLine.Location = New Point(292, 266)
        pnlEmailLine.Name = "pnlEmailLine"
        pnlEmailLine.Size = New Size(275, 2)
        pnlEmailLine.TabIndex = 36
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel1.Location = New Point(671, 266)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(274, 2)
        Panel1.TabIndex = 37
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel2.Location = New Point(288, 466)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(240, 2)
        Panel2.TabIndex = 38
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel3.Location = New Point(288, 517)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(714, 2)
        Panel3.TabIndex = 39
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel4.Location = New Point(292, 651)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(240, 2)
        Panel4.TabIndex = 40
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel5.Location = New Point(292, 779)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(400, 2)
        Panel5.TabIndex = 41
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel6.Location = New Point(292, 823)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(250, 2)
        Panel6.TabIndex = 42
        ' 
        ' Logo
        ' 
        Logo.Image = CType(resources.GetObject("Logo.Image"), Image)
        Logo.Location = New Point(393, 49)
        Logo.Name = "Logo"
        Logo.Size = New Size(95, 65)
        Logo.SizeMode = PictureBoxSizeMode.Zoom
        Logo.TabIndex = 45
        Logo.TabStop = False
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 30F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblTitle.Location = New Point(297, 101)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(311, 54)
        lblTitle.TabIndex = 44
        lblTitle.Text = "Create Account"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtLname
        ' 
        txtLname.BorderStyle = BorderStyle.None
        txtLname.Font = New Font("Segoe UI", 12F)
        txtLname.Location = New Point(671, 246)
        txtLname.Name = "txtLname"
        txtLname.Size = New Size(273, 22)
        txtLname.TabIndex = 1
        ' 
        ' txtFname
        ' 
        txtFname.BorderStyle = BorderStyle.None
        txtFname.Font = New Font("Segoe UI", 12F)
        txtFname.Location = New Point(502, 243)
        txtFname.Name = "txtFname"
        txtFname.Size = New Size(273, 22)
        txtFname.TabIndex = 0
        ' 
        ' txtAddr
        ' 
        txtAddr.BorderStyle = BorderStyle.None
        txtAddr.Font = New Font("Segoe UI", 12F)
        txtAddr.Location = New Point(288, 497)
        txtAddr.Name = "txtAddr"
        txtAddr.Size = New Size(714, 22)
        txtAddr.TabIndex = 5
        ' 
        ' txtFnm
        ' 
        txtFnm.BorderStyle = BorderStyle.None
        txtFnm.Font = New Font("Segoe UI", 12F)
        txtFnm.Location = New Point(123, 246)
        txtFnm.Name = "txtFnm"
        txtFnm.Size = New Size(273, 22)
        txtFnm.TabIndex = 46
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.None
        txtEmail.Font = New Font("Segoe UI", 12F)
        txtEmail.Location = New Point(292, 759)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(399, 22)
        txtEmail.TabIndex = 9
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Font = New Font("Segoe UI", 12F)
        txtPassword.Location = New Point(292, 803)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(249, 22)
        txtPassword.TabIndex = 11
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' bttnSubmit
        ' 
        bttnSubmit.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        bttnSubmit.FlatStyle = FlatStyle.Flat
        bttnSubmit.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        bttnSubmit.ForeColor = Color.White
        bttnSubmit.Location = New Point(393, 937)
        bttnSubmit.Name = "bttnSubmit"
        bttnSubmit.Size = New Size(109, 36)
        bttnSubmit.TabIndex = 16
        bttnSubmit.Text = "Submit"
        bttnSubmit.UseVisualStyleBackColor = False
        ' 
        ' txtTele
        ' 
        txtTele.BorderStyle = BorderStyle.None
        txtTele.Font = New Font("Segoe UI", 12F)
        txtTele.Location = New Point(288, 446)
        txtTele.Name = "txtTele"
        txtTele.Size = New Size(240, 22)
        txtTele.TabIndex = 4
        ' 
        ' txtId
        ' 
        txtId.BorderStyle = BorderStyle.None
        txtId.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtId.Location = New Point(292, 631)
        txtId.Name = "txtId"
        txtId.Size = New Size(241, 22)
        txtId.TabIndex = 8
        ' 
        ' pnlLoginCard
        ' 
        pnlLoginCard.Controls.Add(lblConfPassword)
        pnlLoginCard.Controls.Add(txtConfirmPassword)
        pnlLoginCard.Controls.Add(txtFnm)
        pnlLoginCard.Controls.Add(lblTitle)
        pnlLoginCard.Controls.Add(Panel7)
        pnlLoginCard.Controls.Add(Logo)
        pnlLoginCard.Controls.Add(bttnSubmit)
        pnlLoginCard.Controls.Add(txtFname)
        pnlLoginCard.ForeColor = Color.White
        pnlLoginCard.Location = New Point(172, 0)
        pnlLoginCard.Name = "pnlLoginCard"
        pnlLoginCard.Size = New Size(956, 999)
        pnlLoginCard.TabIndex = 46
        ' 
        ' lblConfPassword
        ' 
        lblConfPassword.BackColor = Color.Transparent
        lblConfPassword.Cursor = Cursors.IBeam
        lblConfPassword.FlatStyle = FlatStyle.Flat
        lblConfPassword.Font = New Font("Segoe UI", 12F)
        lblConfPassword.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblConfPassword.Location = New Point(641, 797)
        lblConfPassword.Name = "lblConfPassword"
        lblConfPassword.Size = New Size(150, 23)
        lblConfPassword.TabIndex = 35
        lblConfPassword.Text = "Confirm Password"
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.BorderStyle = BorderStyle.None
        txtConfirmPassword.Font = New Font("Segoe UI", 12F)
        txtConfirmPassword.Location = New Point(630, 798)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.Size = New Size(249, 22)
        txtConfirmPassword.TabIndex = 12
        txtConfirmPassword.UseSystemPasswordChar = True
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel7.Location = New Point(630, 823)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(250, 2)
        Panel7.TabIndex = 43
        ' 
        ' Panel8
        ' 
        Panel8.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Panel8.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        Panel8.BackgroundImageLayout = ImageLayout.Stretch
        Panel8.Controls.Add(PictureBox1)
        Panel8.ForeColor = Color.White
        Panel8.Location = New Point(-54, 0)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(791, 999)
        Panel8.TabIndex = 3
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.None
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(3, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(381, 1008)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 47
        PictureBox1.TabStop = False
        ' 
        ' CreateAccountForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoValidate = AutoValidate.EnableAllowFocusChange
        BackColor = Color.White
        BackgroundImageLayout = ImageLayout.Center
        ClientSize = New Size(1128, 999)
        Controls.Add(Panel6)
        Controls.Add(Panel5)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(pnlEmailLine)
        Controls.Add(lblPasswordPlaceholder)
        Controls.Add(lblEmailPlaceholder)
        Controls.Add(lblIdPlaceholder)
        Controls.Add(lblAddrPlaceholder)
        Controls.Add(lblPhonePlaceholder)
        Controls.Add(lblLnamePlaceholder)
        Controls.Add(lblFnamePlaceholder)
        Controls.Add(Label11)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(backBttn)
        Controls.Add(txtPassword)
        Controls.Add(txtEmail)
        Controls.Add(txtId)
        Controls.Add(comboId)
        Controls.Add(comboCity)
        Controls.Add(txtAddr)
        Controls.Add(txtTele)
        Controls.Add(comboRole)
        Controls.Add(txtLname)
        Controls.Add(pnlLoginCard)
        Controls.Add(Panel8)
        FormBorderStyle = FormBorderStyle.None
        Name = "CreateAccountForm"
        Text = "Form2"
        CType(Logo, ComponentModel.ISupportInitialize).EndInit()
        pnlLoginCard.ResumeLayout(False)
        pnlLoginCard.PerformLayout()
        Panel8.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents comboRole As ComboBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents comboCity As ComboBox
    Friend WithEvents comboId As ComboBox
    Friend WithEvents backBttn As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lblFnamePlaceholder As Label
    Friend WithEvents lblLnamePlaceholder As Label
    Friend WithEvents lblPhonePlaceholder As Label
    Friend WithEvents lblAddrPlaceholder As Label
    Friend WithEvents lblIdPlaceholder As Label
    Friend WithEvents lblEmailPlaceholder As Label
    Friend WithEvents lblPasswordPlaceholder As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pnlEmailLine As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Logo As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents txtLname As TextBox
    Friend WithEvents txtFname As TextBox
    Friend WithEvents txtAddr As TextBox
    Friend WithEvents txtFnm As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents bttnSubmit As Button
    Friend WithEvents txtTele As TextBox
    Friend WithEvents txtId As TextBox
    Friend WithEvents pnlLoginCard As Panel
    Friend WithEvents Panel7 As Panel
    Friend WithEvents lblConfPassword As Label
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents Panel8 As Panel
    Friend WithEvents PictureBox1 As PictureBox
End Class
