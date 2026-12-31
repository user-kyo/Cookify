Imports System.Runtime.InteropServices

Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Login.InitForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose1.Click, pcbClose2.Click, pcbClose3.Click, pcbClose4.Click, pcbClose5.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub pcbLogShowPass_Click(sender As Object, e As EventArgs) Handles pcbLogShowPass.Click
        Login.ToggleShowPass(txtLogPass, pcbLogShowPass)
    End Sub

    Private Sub lnkForgot_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgot1.LinkClicked, lnkForgot2.LinkClicked
        Forgot.InitForm()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Not Login.IsAccValid() Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim user As String = txtLogUser.Text
        Dim pass As String = txtLogPass.Text

        Dim handler As New UserHandler()
        Dim foundUser As User = handler.FetchByUser(user)

        If foundUser Is Nothing OrElse Not New SHAHasher(pass).Verify(foundUser.Password) Then
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        UserLog.curUser = foundUser.Username
        UserLog.curEmail = foundUser.Email
        UserLog.isCurEmailVer = foundUser.IsEmailVerified

        Database.FetchData(user)

        MessageBox.Show($"Login successful. Welcome, {user}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Login.InitForm()

        Form4.Show() : Me.Hide()
    End Sub

    Private Sub lnkRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkRegister.LinkClicked
        Register.InitForm()
    End Sub

    Private Sub pcbRegShowPass_Click(sender As Object, e As EventArgs) Handles pcbRegShowPass.Click
        Register.ToggleShowPass(txtRegPass, txtRegConPass, pcbRegShowPass)
    End Sub

    Private Sub lnkTnC_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkTnC.LinkClicked
        Register.ToggleTnC()
    End Sub

    Private Sub pcbTnCBack_Click(sender As Object, e As EventArgs) Handles pcbTnCBack.Click
        Register.ToggleRegister()
    End Sub

    Private Sub lnkPP_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkPP.LinkClicked
        Register.TogglePP()
    End Sub

    Private Sub pcbPPBack_Click(sender As Object, e As EventArgs) Handles pcbPPBack.Click
        Register.ToggleRegister()
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        If Not Register.IsAccValid() Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim user As String = txtRegUser.Text
        Dim email As String = txtRegEmail.Text
        Dim pass As String = txtRegPass.Text
        Dim conPass As String = txtRegConPass.Text

        Dim validators As New List(Of Validator) From {
            New UserValidator(user),
            New EmailValidator(email),
            New PassValidator(pass),
            New PassMatchValidator(pass, conPass)
        }

        For Each validator As Validator In validators
            If Not validator.Validate() Then
                MessageBox.Show(validator.ErrorMsg, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        Next

        If Not Register.IsAgree(chkAgree) Then
            MessageBox.Show("You must agree to the Terms and Conditions and Privacy Policy.", "Agreement Required", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim handler As New UserHandler()

        If handler.IsUserTaken(user) Then
            MessageBox.Show("Username is already taken. Please choose a different one", "Username Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim hasher As New SHAHasher(pass)
        Dim hashedPass As String = hasher.GenerateHash

        Dim newUser As New User(user, email, hashedPass)
        handler.Create(newUser)

        Database.AddNewUser(New UserProfile(user))

        UserLog.curEmail = email

        Form3.ShowDialog()

        MessageBox.Show("Account successfully created!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Register.ResetForm()
        Login.InitForm()
    End Sub

    Private Sub lnkLogin_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLogin1.LinkClicked, lnkLogin2.LinkClicked, lnkLogin3.LinkClicked
        Login.InitForm()
    End Sub

    Private otpMailer As EmailOTPSender

    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        If Not Forgot.IsEmailValid() Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim email As String = txtForEmail.Text

        Dim handler As New UserHandler

        If Not handler.IsEmailTaken(email) Then
            MessageBox.Show("No account is associated with this email address.", "Email Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not handler.IsEmailVerified(email) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            UserLog.curEmail = email

            Form3.ShowDialog()
            Exit Sub
        End If

        otpMailer = New EmailOTPSender(email, EmailOTPSender.TemplateKind.ResetPassword)
        otpMailer.GenerateOTP()
        otpMailer.Send()

        Forgot.ToggleForCode()
    End Sub

    Private Sub lnkResend_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkResend.LinkClicked
        otpMailer = New EmailOTPSender(UserLog.curEmail, EmailOTPSender.TemplateKind.ResetPassword)
        otpMailer.GenerateOTP()
        otpMailer.Send()
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        If Not Forgot.IsCodeValid() Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim code As String = txtForCode.Text

        If otpMailer.VerifyOTP(code) Then
            Forgot.ToggleForPass()
        Else
            txtForCode.Clear()
            txtForCode.Select()
        End If
    End Sub

    Private Sub pcbForShowPass_Click(sender As Object, e As EventArgs) Handles pcbForShowPass.Click
        Forgot.ToggleShowPass(txtForPass, txtForConPass, pcbForShowPass)
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If Not Forgot.IsPassValid() Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim newPass As String = txtForPass.Text
        Dim conPass As String = txtForConPass.Text

        Dim validators As New List(Of Validator) From {
            New PassValidator(newPass),
            New PassMatchValidator(newPass, conPass)
        }

        For Each validator As Validator In validators
            If Not validator.Validate() Then
                MessageBox.Show(validator.ErrorMsg, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        Next

        Dim handler As New UserHandler()
        Dim user As User = handler.FetchByEmail(UserLog.curEmail)

        Dim hasher As New SHAHasher(newPass)
        Dim hashedPass As String = hasher.GenerateHash

        user.Password = hashedPass
        handler.Update(user)

        MessageBox.Show("Password has been successfully reset. You may now log in with your new password.", "Password Reset Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Forgot.ResetForm()
        Login.InitForm()
    End Sub
End Class