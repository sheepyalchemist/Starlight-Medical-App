Imports System.Drawing.Drawing2D
Public Class Login

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub pnlLoginCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlLoginCard.Paint
        Dim radius As Integer = 30

        Dim rect As New Rectangle(0, 0, pnlLoginCard.Width, pnlLoginCard.Height)


        Dim path As New GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()

        pnlLoginCard.Region = New Region(path)
    End Sub



    Private Sub btnLogin_Paint(sender As Object, e As PaintEventArgs) Handles btnLogin.Paint

        Dim radius As Integer = 22

        Dim rect As New Rectangle(0, 0, btnLogin.Width, btnLogin.Height)

        Dim path As New GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()

        btnLogin.Region = New Region(path)
    End Sub

    Private Sub btnLogin_MouseEnter(sender As Object, e As EventArgs) Handles btnLogin.MouseEnter

        btnLogin.BackColor = Color.FromArgb(80, 82, 210)
        btnLogin.Cursor = Cursors.Hand

    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave

        btnLogin.BackColor = Color.FromArgb(80, 82, 210) ' Your original purple color

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        ' 1. Check if the textboxes are empty (Assuming you named them txtEmail and txtPassword)
        If txtEmail.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Please enter both Email and Password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Here is where you would check the database.
        ' For now, let's pretend the login was successful!

        MessageBox.Show("Login Successful! Welcome to StarLightMed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' 3. Open the Main Dashboard form and hide the login form
        ' (You will need to create a new form called DashboardForm later)
        ' Dim dashboard As New DashboardForm()
        ' dashboard.Show()
        ' Me.Hide()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles pnlEmailLine.Paint

    End Sub

    Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged
        lblEmailPlaceholder.Visible = String.IsNullOrEmpty(txtEmail.Text)
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        lblPasswordPlaceholder.Visible = String.IsNullOrEmpty(txtPassword.Text)
    End Sub

    Private Sub lblEmailPlaceholder_Click(sender As Object, e As EventArgs) Handles lblEmailPlaceholder.Click
        txtEmail.Focus()
    End Sub

    Private Sub lblPasswordPlaceholder_Click(sender As Object, e As EventArgs) Handles lblPasswordPlaceholder.Click
        txtPassword.Focus()
    End Sub

    Private Sub picEye_Click(sender As Object, e As EventArgs) Handles picEye.Click

        If txtPassword.UseSystemPasswordChar = True Then
            txtPassword.UseSystemPasswordChar = False
        Else
            txtPassword.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub lblPasswordPlaceholder_TextChanged(sender As Object, e As EventArgs) Handles lblPasswordPlaceholder.TextChanged

    End Sub

    Private Sub pnlPasswordLine_Paint(sender As Object, e As PaintEventArgs) Handles pnlPasswordLine.Paint

    End Sub

    Private Sub lblTitle_Click(sender As Object, e As EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub lblTitle_Click_1(sender As Object, e As EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub Logo_Click(sender As Object, e As EventArgs) Handles Logo.Click

    End Sub

    Private Sub backBttn_Paint(sender As Object, e As PaintEventArgs) Handles backBttn.Paint
        Dim radius As Integer = 22

        Dim rect As New Rectangle(0, 0, backBttn.Width, backBttn.Height)

        Dim path As New GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()

        backBttn.Region = New Region(path)

    End Sub

    Private Sub backBttn_MouseEnter(sender As Object, e As EventArgs) Handles backBttn.MouseEnter

        backBttn.BackColor = Color.FromArgb(80, 82, 210)
        backBttn.Cursor = Cursors.Hand

    End Sub

    Private Sub backBttn_MouseLeave(sender As Object, e As EventArgs) Handles backBttn.MouseLeave

        backBttn.BackColor = Color.FromArgb(80, 82, 210) ' Your original purple color

    End Sub

    Private Sub backBttn_Click(sender As Object, e As EventArgs) Handles backBttn.Click
        Dim welcome As New WelcomeForm()
        welcome.Show()
        Me.Hide()
    End Sub
End Class
