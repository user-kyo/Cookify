Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Verify.InitForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub btnSkip_Click(sender As Object, e As EventArgs) Handles btnSkip.Click
        Me.Close()
    End Sub

    Private otpMailer As EmailOTPSender

    Private Sub btnVerifyNow_Click(sender As Object, e As EventArgs) Handles btnVerifyNow.Click
        otpMailer = New EmailOTPSender(UserLog.curEmail, EmailOTPSender.TemplateKind.VerifyEmail)
        otpMailer.GenerateOTP()
        otpMailer.Send()

        Verify.ToggleVerify()
    End Sub

    Private Sub pcbShowEmail_Click(sender As Object, e As EventArgs) Handles pcbShowEmail.Click
        Verify.ToggleShowMail(lblEmail, pcbShowEmail)
    End Sub

    Private Sub lnkResend_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkResend.LinkClicked
        otpMailer = New EmailOTPSender(UserLog.curEmail, EmailOTPSender.TemplateKind.VerifyEmail)
        otpMailer.GenerateOTP()
        otpMailer.Send()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnVerifyCode_Click(sender As Object, e As EventArgs) Handles btnVerifyCode.Click
        If Not Verify.IsCodeValid Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim code As String = txtCode.Text

        If otpMailer.VerifyOTP(code) Then
            MessageBox.Show("Email has been successfully verified!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim handler As New UserHandler()
            Dim user As User = handler.FetchByEmail(UserLog.curEmail)

            user.IsEmailVerified = True
            handler.Update(user)

            Verify.ResetForm()
            Me.Close()
        Else
            txtCode.Clear()
            txtCode.Select()
        End If
    End Sub
End Class