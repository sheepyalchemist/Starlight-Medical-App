<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        pnlLoginCard = New Panel()
        Label1 = New Label()
        backBttn = New Button()
        lblTitle = New Label()
        picEye = New PictureBox()
        lblPasswordPlaceholder = New Label()
        lblEmailPlaceholder = New Label()
        pnlPasswordLine = New Panel()
        pnlEmailLine = New Panel()
        txtEmail = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        Logo = New PictureBox()
        pnlLoginCard.SuspendLayout()
        CType(picEye, ComponentModel.ISupportInitialize).BeginInit()
        CType(Logo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlLoginCard
        ' 
        pnlLoginCard.Controls.Add(Label1)
        pnlLoginCard.Controls.Add(backBttn)
        pnlLoginCard.Controls.Add(lblTitle)
        pnlLoginCard.Controls.Add(picEye)
        pnlLoginCard.Controls.Add(lblPasswordPlaceholder)
        pnlLoginCard.Controls.Add(lblEmailPlaceholder)
        pnlLoginCard.Controls.Add(pnlPasswordLine)
        pnlLoginCard.Controls.Add(pnlEmailLine)
        pnlLoginCard.Controls.Add(txtEmail)
        pnlLoginCard.Controls.Add(txtPassword)
        pnlLoginCard.Controls.Add(btnLogin)
        pnlLoginCard.Controls.Add(Logo)
        pnlLoginCard.ForeColor = Color.White
        pnlLoginCard.Location = New Point(254, 0)
        pnlLoginCard.Name = "pnlLoginCard"
        pnlLoginCard.Size = New Size(425, 508)
        pnlLoginCard.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.FlatStyle = FlatStyle.Flat
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(CByte(135), CByte(142), CByte(194))
        Label1.Location = New Point(164, 83)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 15)
        Label1.TabIndex = 3
        Label1.Text = "Starlight Medical"
        ' 
        ' backBttn
        ' 
        backBttn.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        backBttn.FlatStyle = FlatStyle.Flat
        backBttn.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        backBttn.Location = New Point(350, 0)
        backBttn.Name = "backBttn"
        backBttn.Size = New Size(75, 38)
        backBttn.TabIndex = 10
        backBttn.Text = "Back"
        backBttn.UseVisualStyleBackColor = False
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 30F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        lblTitle.Location = New Point(146, 143)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(127, 54)
        lblTitle.TabIndex = 8
        lblTitle.Text = "Login"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' picEye
        ' 
        picEye.Image = CType(resources.GetObject("picEye.Image"), Image)
        picEye.Location = New Point(338, 288)
        picEye.Name = "picEye"
        picEye.Size = New Size(32, 29)
        picEye.SizeMode = PictureBoxSizeMode.Zoom
        picEye.TabIndex = 7
        picEye.TabStop = False
        ' 
        ' lblPasswordPlaceholder
        ' 
        lblPasswordPlaceholder.BackColor = Color.White
        lblPasswordPlaceholder.Cursor = Cursors.IBeam
        lblPasswordPlaceholder.FlatStyle = FlatStyle.Flat
        lblPasswordPlaceholder.Font = New Font("Segoe UI", 12F)
        lblPasswordPlaceholder.ForeColor = Color.Gray
        lblPasswordPlaceholder.Location = New Point(81, 295)
        lblPasswordPlaceholder.Name = "lblPasswordPlaceholder"
        lblPasswordPlaceholder.Size = New Size(88, 23)
        lblPasswordPlaceholder.TabIndex = 6
        lblPasswordPlaceholder.Text = "Password"
        ' 
        ' lblEmailPlaceholder
        ' 
        lblEmailPlaceholder.BackColor = Color.White
        lblEmailPlaceholder.Cursor = Cursors.IBeam
        lblEmailPlaceholder.FlatStyle = FlatStyle.Flat
        lblEmailPlaceholder.Font = New Font("Segoe UI", 12F)
        lblEmailPlaceholder.ForeColor = Color.Gray
        lblEmailPlaceholder.Location = New Point(81, 252)
        lblEmailPlaceholder.Name = "lblEmailPlaceholder"
        lblEmailPlaceholder.Size = New Size(53, 23)
        lblEmailPlaceholder.TabIndex = 5
        lblEmailPlaceholder.Text = "Email Address"
        ' 
        ' pnlPasswordLine
        ' 
        pnlPasswordLine.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        pnlPasswordLine.Font = New Font("Segoe UI", 12F)
        pnlPasswordLine.Location = New Point(70, 323)
        pnlPasswordLine.Name = "pnlPasswordLine"
        pnlPasswordLine.Size = New Size(300, 2)
        pnlPasswordLine.TabIndex = 4
        ' 
        ' pnlEmailLine
        ' 
        pnlEmailLine.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        pnlEmailLine.Location = New Point(70, 280)
        pnlEmailLine.Name = "pnlEmailLine"
        pnlEmailLine.Size = New Size(300, 2)
        pnlEmailLine.TabIndex = 3
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.None
        txtEmail.Cursor = Cursors.IBeam
        txtEmail.Font = New Font("Segoe UI", 12F)
        txtEmail.Location = New Point(70, 252)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(300, 22)
        txtEmail.TabIndex = 2
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Cursor = Cursors.IBeam
        txtPassword.Font = New Font("Segoe UI", 12F)
        txtPassword.Location = New Point(70, 295)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(300, 22)
        txtPassword.TabIndex = 1
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(72), CByte(86), CByte(164))
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.Location = New Point(164, 407)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(109, 36)
        btnLogin.TabIndex = 0
        btnLogin.Text = "Log In"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' Logo
        ' 
        Logo.Image = CType(resources.GetObject("Logo.Image"), Image)
        Logo.Location = New Point(164, 37)
        Logo.Name = "Logo"
        Logo.Size = New Size(95, 61)
        Logo.SizeMode = PictureBoxSizeMode.Zoom
        Logo.TabIndex = 9
        Logo.TabStop = False
        ' 
        ' Login
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(677, 507)
        Controls.Add(pnlLoginCard)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        Name = "Login"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        pnlLoginCard.ResumeLayout(False)
        pnlLoginCard.PerformLayout()
        CType(picEye, ComponentModel.ISupportInitialize).EndInit()
        CType(Logo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents pnlLoginCard As Panel
    Friend WithEvents btnLogin As Button
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents pnlEmailLine As Panel
    Friend WithEvents pnlPasswordLine As Panel
    Friend WithEvents lblEmailPlaceholder As Label
    Friend WithEvents lblPasswordPlaceholder As Label
    Friend WithEvents picEye As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents Logo As PictureBox
    Friend WithEvents backBttn As Button
    Friend WithEvents Label1 As Label

End Class
