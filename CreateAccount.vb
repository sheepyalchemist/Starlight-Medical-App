Imports System.Drawing.Drawing2D

Public Class CreateAccountForm


    'BACK BUTTOIN'
    Private Sub backBttn_Click(sender As Object, e As EventArgs) Handles backBttn.Click
        Dim welcome As New WelcomeForm
        welcome.Show
        Hide
    End Sub

    Private Sub backBttn_Paint(sender As Object, e As PaintEventArgs) Handles backBttn.Paint
        Dim radius = 22

        Dim rect As New Rectangle(0, 0, backBttn.Width, backBttn.Height)

        Dim path As New GraphicsPath
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure

        backBttn.Region = New Region(path)

    End Sub



    Private Sub bttnSubmit_Paint(sender As Object, e As PaintEventArgs)
        Dim radius = 22

        Dim rect As New Rectangle(0, 0, bttnSubmit.Width, bttnSubmit.Height)

        Dim path As New GraphicsPath
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure

        bttnSubmit.Region = New Region(path)

    End Sub




    'PLACEHOLDERS'
    Private Sub lblFnamePlaceholder_Click(sender As Object, e As EventArgs) Handles lblFnamePlaceholder.Click
        txtFnm.Focus()
    End Sub

    Private Sub lblLnamePlaceholder_Click(sender As Object, e As EventArgs) Handles lblLnamePlaceholder.Click
        txtLname.Focus()
    End Sub

    Private Sub lblPhonePlaceholder_Click(sender As Object, e As EventArgs) Handles lblPhonePlaceholder.Click
        txtTele.Focus()
    End Sub

    Private Sub lblAddrPlaceholder_Click(sender As Object, e As EventArgs) Handles lblAddrPlaceholder.Click
        txtAddr.Focus()
    End Sub

    Private Sub lblIdPlaceholder_Click(sender As Object, e As EventArgs) Handles lblIdPlaceholder.Click
        txtId.Focus()
    End Sub

    Private Sub lblEmailPlaceholder_Click(sender As Object, e As EventArgs) Handles lblEmailPlaceholder.Click
        txtEmail.Focus
    End Sub

    Private Sub lblPasswordPlaceholder_Click(sender As Object, e As EventArgs) Handles lblPasswordPlaceholder.Click
        txtPassword.Focus
    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs)
        txtConfirmPassword.Focus

    End Sub



    'TEXT CHANGE'
    Private Sub txtFnm_TextChanged(sender As Object, e As EventArgs) Handles txtFnm.TextChanged
        lblFnamePlaceholder.Visible = String.IsNullOrEmpty(txtFnm.Text)
    End Sub


    Private Sub txtLname_TextChanged(sender As Object, e As EventArgs) Handles txtLname.TextChanged
        lblLnamePlaceholder.Visible = String.IsNullOrEmpty(txtLname.Text)
    End Sub

    Private Sub txtTele_TextChanged(sender As Object, e As EventArgs) Handles txtTele.TextChanged
        lblPhonePlaceholder.Visible = String.IsNullOrEmpty(txtTele.Text)
    End Sub

    Private Sub txtAddr_TextChanged(sender As Object, e As EventArgs) Handles txtAddr.TextChanged
        lblAddrPlaceholder.Visible = String.IsNullOrEmpty(txtAddr.Text)
    End Sub

    Private Sub txtId_TextChanged(sender As Object, e As EventArgs) Handles txtId.TextChanged
        lblIdPlaceholder.Visible = String.IsNullOrEmpty(txtId.Text)
    End Sub

    Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged
        lblEmailPlaceholder.Visible = String.IsNullOrEmpty(txtEmail.Text)
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        lblPasswordPlaceholder.Visible = String.IsNullOrEmpty(txtPassword.Text)
    End Sub

    Private Sub txtConfirmPassword_TextChanged(sender As Object, e As EventArgs) Handles txtConfirmPassword.TextChanged
        lblConfPassword.Visible = String.IsNullOrEmpty(txtConfirmPassword.Text)
    End Sub



    'SUBMIT BUTTON VALIDATIONS'
    Private Sub bttnSubmit_Click(sender As Object, e As EventArgs) Handles bttnSubmit.Click

        ' --- 1. CHECK FOR EMPTY FIELDS (Required Fields) ---
        ' Check if any of the textboxes or comboboxes are empty
        If String.IsNullOrWhiteSpace(txtFname.Text) OrElse
           String.IsNullOrWhiteSpace(txtLname.Text) OrElse
           String.IsNullOrWhiteSpace(txtTele.Text) OrElse
           String.IsNullOrWhiteSpace(txtAddr.Text) OrElse
           String.IsNullOrWhiteSpace(txtId.Text) OrElse
           String.IsNullOrWhiteSpace(txtEmail.Text) OrElse
           String.IsNullOrWhiteSpace(txtPassword.Text) Then

            MessageBox.Show("Please fill in all required fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Check if dropdowns are selected (SelectedIndex = -1 means nothing is selected)
        If comboRole.SelectedIndex = -1 OrElse comboCity.SelectedIndex = -1 OrElse comboId.SelectedIndex = -1 Then
            MessageBox.Show("Please make sure you have selected a Role, City, and ID Type.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' --- 2. VALIDATE PHONE NUMBER ---
        ' Checks if the phone number is exactly 7 digits (assuming Trinidad numbers)
        Dim phone = txtTele.Text.Trim
        If phone.Length <> 7 OrElse Not IsNumeric(phone) Then
            MessageBox.Show("Please enter a valid 7-digit phone number (e.g., 5551234).", "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtTele.Focus()
            Exit Sub
        End If

        ' --- 3. VALIDATE EMAIL ---
        ' Checks if the email has an '@' symbol and a '.' after it
        If Not txtEmail.Text.Contains("@") OrElse Not txtEmail.Text.Contains(".") Then
            MessageBox.Show("Please enter a valid email address (e.g., name@example.com).", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtEmail.Focus()
            Exit Sub
        End If

        ' --- 4. VALIDATE PASSWORD ---
        ' 4a. Check if passwords match
        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match! Please try again.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtConfirmPassword.Clear()
            txtConfirmPassword.Focus()
            Exit Sub
        End If

        ' 4b. Check password strength (Must be at least 8 characters long)
        If txtPassword.Text.Length < 8 Then
            MessageBox.Show("For security, your password must be at least 8 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Exit Sub
        End If

        ' --- 5. SUCCESS! ---
        ' If the code makes it this far, all validations passed.
        MessageBox.Show("Account successfully created for " & txtFname.Text & " " & txtLname.Text & "!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Send them back to login
        Dim login As New Login
        login.Show()
        Close()

    End Sub


    'CURVING THE WHITE PANEL BACKGROUND'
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





    ' --- CODE TO MAKE THE FORM DRAGGABLE VIA PANEL ---


    Private isDragging As Boolean = False
    Private dragStartPoint As Point

    ' 1. When they press the mouse down on the white panel
    Private Sub pnlLoginCard_MouseDown(sender As Object, e As MouseEventArgs) Handles pnlLoginCard.MouseDown
        isDragging = True
        dragStartPoint = e.Location ' Remember where on the panel they clicked
    End Sub

    ' 2. When they move the mouse while holding it down
    Private Sub pnlLoginCard_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlLoginCard.MouseMove
        If isDragging Then
            ' Calculate the new position of the form based on the mouse movement
            Me.Location = New Point(Me.Location.X + e.X - dragStartPoint.X, Me.Location.Y + e.Y - dragStartPoint.Y)
        End If
    End Sub

    ' 3. When they let go of the mouse
    Private Sub pnlLoginCard_MouseUp(sender As Object, e As MouseEventArgs) Handles pnlLoginCard.MouseUp
        isDragging = False
    End Sub


End Class