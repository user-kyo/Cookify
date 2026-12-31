Imports System.Configuration
Imports System.Data.SqlClient
Imports System.Net
Imports System.Net.Mail
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

' base class for accounts
Public Class Account
    ' account identifier
    Public Property Id As Integer

    ' account username
    Public Property Username As String

    ' account linked email
    Public Property Email As String
End Class

' derived class for accounts
Public Class User
    Inherits Account

    ' account password (hashed)
    Public Property Password As String

    ' account email verification status
    Public Property IsEmailVerified As Boolean

    ' constructor to initialize new account
    Public Sub New(user As String, email As String, pass As String, Optional isEmailVer As Boolean = False)
        Me.Username = user
        Me.Email = email
        Me.Password = pass
        Me.IsEmailVerified = isEmailVer
    End Sub
End Class

' base class for handling database (sql) operations
Public MustInherit Class DatabaseHandler
    ' connection string in app.config file
    Protected connString As String = ConfigurationManager.ConnectionStrings("AppDataConnectionString").ConnectionString

    ' creating account sub
    Public MustOverride Sub Create(acc As Account)

    ' updating account sub
    Public MustOverride Sub Update(acc As Account)

    ' deleting account sub
    Public MustOverride Sub Delete(user As String)
End Class

' derived class for user-related database (sql) operations
Public Class UserHandler
    Inherits DatabaseHandler

    ' creates a new account
    Public Overrides Sub Create(acc As Account)
        ' cast the account object to user type
        Dim user = CType(acc, User)

        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to insert new user
            Dim cmd As New SqlCommand("INSERT INTO Users (Username, Email, Password, IsEmailVerified) VALUES (@u, @e, @p, @v)", conn)

            ' sql parameters
            cmd.Parameters.AddWithValue("@u", user.Username)
            cmd.Parameters.AddWithValue("@e", user.Email)
            cmd.Parameters.AddWithValue("@p", user.Password)
            cmd.Parameters.AddWithValue("@v", user.IsEmailVerified)

            ' execute the create command
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' updates an existing account
    Public Overrides Sub Update(acc As Account)
        ' cast the account object to user type
        Dim user = CType(acc, User)

        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to update the user
            Dim cmd As New SqlCommand("UPDATE Users SET Username=@u, Email=@e, Password=@p, IsEmailVerified=@v WHERE Id=@id", conn)

            ' sql parameters
            cmd.Parameters.AddWithValue("@u", user.Username)
            cmd.Parameters.AddWithValue("@e", user.Email)
            cmd.Parameters.AddWithValue("@p", user.Password)
            cmd.Parameters.AddWithValue("@v", user.IsEmailVerified)
            cmd.Parameters.AddWithValue("@id", user.Id)

            ' execute the update command
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' deletes an existing account
    Public Overrides Sub Delete(user As String)
        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to delete the user
            Dim cmd As New SqlCommand("DELETE FROM Users WHERE Username=@u", conn)

            ' sql parameteres
            cmd.Parameters.AddWithValue("@u", user)

            ' execute the delete command
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' retreive user data from username
    Public Function FetchByUser(user As String) As User
        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to fetch user data
            Dim cmd As New SqlCommand("SELECT * FROM Users WHERE Username=@u", conn)

            ' sql parameters
            cmd.Parameters.AddWithValue("@u", user)

            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                ' create a new user object from the retrieved data
                Dim u As New User(
                    reader("Username").ToString(),
                    reader("Email").ToString(),
                    reader("Password").ToString(),
                    Convert.ToBoolean(reader("IsEmailVerified"))
                )
                u.Id = Convert.ToInt32(reader("Id"))
                Return u
            Else
                ' return nothing if no user is found
                Return Nothing
            End If
        End Using
    End Function

    ' retreive user data from email
    Public Function FetchByEmail(email As String) As User
        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to fetch user data
            Dim cmd As New SqlCommand("SELECT * FROM Users WHERE Email = @e", conn)

            ' sql parameters
            cmd.Parameters.AddWithValue("@e", email)

            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                ' create a new user object from the retrieved data
                Dim u As New User(
                    reader("Username").ToString(),
                    reader("Email").ToString(),
                    reader("Password").ToString(),
                    Convert.ToBoolean(reader("IsEmailVerified"))
                )
                u.Id = Convert.ToInt32(reader("Id"))
                Return u
            Else
                ' return nothing if no user is found
                Return Nothing
            End If
        End Using
    End Function

    ' checks if username is already taken
    Public Function IsUserTaken(user As String) As Boolean
        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to get username
            Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @u", conn)

            ' sql parameters
            cmd.Parameters.AddWithValue("@u", user)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            ' return true if found/taken
            Return count > 0
        End Using
    End Function

    ' checks if email is already taken
    Public Function IsEmailTaken(email As String) As Boolean
        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to get email
            Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @e", conn)

            ' sql parameteres
            cmd.Parameters.AddWithValue("@e", email)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            ' return true if found/taken
            Return count > 0
        End Using
    End Function

    ' checks is email is verified
    Public Function IsEmailVerified(email As String) As Boolean
        Using conn As New SqlConnection(connString)
            conn.Open()

            ' sql command to get email verification status based on the email
            Dim cmd As New SqlCommand("SELECT IsEmailVerified FROM Users WHERE Email = @e", conn)

            ' sql parameteres
            cmd.Parameters.AddWithValue("@e", email)

            ' get the result
            Dim result As Object = cmd.ExecuteScalar()

            ' return status if email exists
            If result IsNot Nothing AndAlso Not Convert.IsDBNull(result) Then
                Return Convert.ToBoolean(result)
            Else
                ' false if email is not found
                Return False
            End If
        End Using
    End Function
End Class

' base class for input validation
Public MustInherit Class Validator
    ' input value to be validated
    Public Property Value As String

    ' error message if validation fails
    Public Property ErrorMsg As String

    ' constructor to accept input value to be validated
    Public Sub New(input As String)
        Me.Value = input
    End Sub

    ' validation function
    Public MustOverride Function Validate() As Boolean
End Class

' derived class for username validation
Public Class UserValidator
    Inherits Validator

    ' constructor to accept input to the base validator class
    Public Sub New(input As String)
        MyBase.New(input)
    End Sub

    ' implement validation logic
    Public Overrides Function Validate() As Boolean
        ' must be at least 5 characters long
        If Value.Length < 5 Then
            ErrorMsg = "Username must be at least 5 characters long."
            Return False
        End If

        ' must have 1 digit
        If Not Value.Any(AddressOf Char.IsDigit) Then
            ErrorMsg = "Username must contain at least 1 number."
            Return False
        End If

        ' must not contain space
        If Value.Contains(" ") Then
            ErrorMsg = "Username must not contain spaces."
            Return False
        End If

        Return True
    End Function
End Class

' derived class for email validation
Public Class EmailValidator
    Inherits Validator

    ' constructor to accept input to the base validator class
    Public Sub New(value As String)
        MyBase.New(value)
    End Sub

    ' implement validation logic
    Public Overrides Function Validate() As Boolean
        Dim pattern As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"

        ' must be same pattern of a valid email
        If Not Regex.IsMatch(Value, pattern) Then
            ErrorMsg = "Please enter a valid email address."
            Return False
        End If

        Return True
    End Function
End Class

' derived class for password validation
Public Class PassValidator
    Inherits Validator

    ' constructor to accept input to the base validator class
    Public Sub New(value As String)
        MyBase.New(value)
    End Sub

    ' implement validation logic
    Public Overrides Function Validate() As Boolean
        ' must be at least 6 characters long
        If Value.Length < 6 Then
            ErrorMsg = "Password must be at least 6 characters long."
            Return False
        End If

        ' must have 1 uppercase letter
        If Not Value.Any(AddressOf Char.IsUpper) Then
            ErrorMsg = "Password must contain at least 1 uppercase letter."
            Return False
        End If

        ' must have 1 digit
        If Not Value.Any(AddressOf Char.IsDigit) Then
            ErrorMsg = "Password must contain at least 1 number."
            Return False
        End If

        ' must not contain space
        If Value.Contains(" ") Then
            ErrorMsg = "Password must not contain spaces."
            Return False
        End If

        Return True
    End Function
End Class

' derived class for password matching validation
Public Class PassMatchValidator
    Inherits Validator

    ' confirmation password variable
    Private conPass As String

    ' constructor to accept input to the base validator class
    Public Sub New(value As String, pass As String)
        MyBase.New(value)
        conPass = pass
    End Sub

    ' implement validation logic
    Public Overrides Function Validate() As Boolean
        ' must be the same value
        If Value <> conPass Then
            ErrorMsg = "Passwords do not match."
            Return False
        End If

        Return True
    End Function
End Class

' base class for hashing password
Public MustInherit Class PassHasher
    ' original password to be hashed
    Public Property Password As String

    ' fixed salt length
    Public Property SaltLength As Integer = 5

    ' hashed password
    Public Property HashedPass As String

    ' constructor to initialize password to be hashed
    Public Sub New(pass As String)
        Me.Password = pass
    End Sub

    ' hash password function
    Public MustOverride Function GenerateHash() As String

    ' verify hashed password from stored hash
    Public MustOverride Function Verify(storedHash As String) As Boolean
End Class

' dervived class for hashing password
Public Class SHAHasher
    Inherits PassHasher

    ' constructor that initialize password to be hashed
    Public Sub New(pass As String)
        MyBase.New(pass)
    End Sub

    ' generate salted SHA-256 hash of the the password
    Public Overrides Function GenerateHash() As String
        ' create a byte array based on salt length
        Dim saltBytes(SaltLength) As Byte

        ' fill the salt with random bytes
        Using rng = RandomNumberGenerator.Create()
            rng.GetBytes(saltBytes)
        End Using

        ' convert the salt to base64 string
        Dim salt = Convert.ToBase64String(saltBytes)

        ' concatenate salt and password, then compute SHA-256 hash
        Dim hash = ComputeSHA(salt & Password)

        ' store the final hash
        HashedPass = $"{salt}:{hash}"

        Return HashedPass
    End Function

    ' verifies if stored hash match current password
    Public Overrides Function Verify(storedHash As String) As Boolean
        ' split the stored hash into salt and hash parts
        Dim parts = storedHash.Split(":"c)
        If parts.Length <> 2 Then Return False

        Dim salt = parts(0)
        Dim hash = parts(1)

        ' recompute the hash with the stored salt and compare
        Return ComputeSHA(salt & Password) = hash
    End Function

    ' computer SHA-256 hash function
    Private Function ComputeSHA(input As String) As String
        Using sha = SHA256.Create()

            ' compute the hash and return in base64 format
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input))
            Return Convert.ToBase64String(bytes)
        End Using
    End Function
End Class

' base class for one-time password emails
Public MustInherit Class OTPSender
    ' recipient's email address
    Public Property recipientMail As String

    ' generated otp
    Public Property OTP As String

    ' stored otp/active otp
    Private Shared storedOTP As String

    ' random number generator for otp
    Protected Property rand As New Random()

    ' constructor initialize recipient email
    Public Sub New(email As String)
        Me.recipientMail = email
    End Sub

    ' generate a random 6-digit otp
    Public Function GenerateOTP() As String
        Me.OTP = rand.Next(100000, 999999).ToString()

        ' store the generated otp
        storedOTP = OTP
        Return Me.OTP
    End Function

    ' mask an email address for display
    Public Function MaskMail(email As String) As String
        Dim i As Integer = email.IndexOf("@"c)
        Dim name As String = email.Substring(0, i)
        Dim dom As String = email.Substring(i + 1)

        Dim maskedName As String
        Select Case name.Length
            Case 1 : maskedName = name
            Case 2 : maskedName = $"{name(0)}•"
            Case Else : maskedName = $"{name(0)}{New String("•"c, name.Length - 1)}"
        End Select

        Return $"{maskedName}@{dom}"
    End Function

    ' verifies otp based on input code, return true if correct and false if not
    Public Function VerifyOTP(code As String) As Boolean
        If code = storedOTP Then
            MessageBox.Show("OTP verified successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return True
        Else
            MessageBox.Show("Invalid OTP. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function

    ' build mail message to be sent
    Public MustOverride Function BuildMail() As MailMessage

    ' send mail message
    Public MustOverride Sub Send()
End Class

' derived class for sending otp using smtp
Public Class EmailOTPSender
    Inherits OTPSender

    ' defines the type of otp to be sent
    Public Property TemplateType As TemplateKind

    ' smtp client configured for gmail (cookify gmail)
    Private smtpClient As New SmtpClient("smtp.gmail.com", 587) With {
        .Credentials = New NetworkCredential("contactcookify@gmail.com", "gytd qsqf uhqw ojzb"),
        .EnableSsl = True
    }

    ' enumerate different otp use-case templates
    Public Enum TemplateKind
        VerifyEmail
        ResetPassword
        DeleteAccount
    End Enum

    ' constructor to set recipient email and type of email
    Public Sub New(email As String, template As TemplateKind)
        MyBase.New(email)
        Me.TemplateType = template
    End Sub

    ' build email message content based on template type
    Public Overrides Function BuildMail() As MailMessage
        Dim body As String = ""
        Dim subject As String = ""

        ' create subject and body based on template
        Select Case TemplateType
            Case TemplateKind.VerifyEmail
                subject = "Verify Your Cookify Account"
                body = $"Hi there,{vbCrLf}Thank you for creating an account with Cookify! {vbCrLf}We received a request to verify your email address for you Cookify account. {vbCrLf}To complete your registration, please verify email address by using the code below: {vbCrLf}{vbCrLf}Verification Code: {OTP}{vbCrLf}{vbCrLf}If you did not sign up for an Acadex account, please ignore this email. {vbCrLf}{vbCrLf}— The Cookify Team"

            Case TemplateKind.ResetPassword
                subject = "Reset Your Cookify Password"
                body = $"Hi there,{vbCrLf}We received a request to reset your password for you Cookify account. {vbCrLf}Use the code below to proceed with resetting your password: {vbCrLf}{vbCrLf}Reset Code: {OTP} {vbCrLf}{vbCrLf}If you didn't request a password reset, you can ignore this email. {vbCrLf}{vbCrLf}— The Cookify Team"

            Case TemplateKind.DeleteAccount
                subject = "Confirm Account Deletion"
                body = $"Hi there,{vbCrLf}We received a request to delete your Cookify account associated with this email address. {vbCrLf}If you initiated this request, please confirm the deletion by using the code below: {vbCrLf}{vbCrLf}Confirmation Code: {OTP} {vbCrLf}{vbCrLf}If you did not request to delete your account, please ignore this message or contact our support team immediately. {vbCrLf}{vbCrLf}— The Cookify Team"
        End Select

        ' create and configure mail message object
        Dim mail As New MailMessage With {
            .From = New MailAddress("contactcookify@gmail.com"),
            .Subject = subject,
            .Body = body
        }

        ' add the recipient
        mail.To.Add(recipientMail)
        Return mail
    End Function

    ' send the email
    Public Overrides Sub Send()
        smtpClient.Send(BuildMail())
        MessageBox.Show($"A verification code has been sent to your email: {vbCrLf}{MaskMail(recipientMail)}", "Verification Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class