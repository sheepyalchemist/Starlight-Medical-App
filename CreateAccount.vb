Public Class CreateAccountForm
    Private Sub backBttn_Click(sender As Object, e As EventArgs) Handles backBttn.Click
        Dim welcome As New WelcomeForm()
        welcome.Show()
        Me.Hide()
    End Sub

    Private Sub bttnSubmit_Click(sender As Object, e As EventArgs) Handles bttnSubmit.Click
        ' 1. Check if names are filled
        If txtFname.Text = "" Or txtLname.Text = "" Then
            MessageBox.Show("Please enter your First and Last name.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Check if password and confirm password match
        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' 3. If everything is good, show success
        MessageBox.Show("Account created successfully for " & txtFname.Text & "!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Send them back to login
        Dim login As New Login()
        login.Show()
        Me.Close()
    End Sub

End Class