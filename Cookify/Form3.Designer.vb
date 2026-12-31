<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        Me.pnlBrand = New System.Windows.Forms.Panel()
        Me.pcbClose = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pcbLogo = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.pnlVerify1 = New System.Windows.Forms.Panel()
        Me.btnVerifyNow = New System.Windows.Forms.Button()
        Me.btnSkip = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pnlVerify2 = New System.Windows.Forms.Panel()
        Me.btnVerifyCode = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.lnkResend = New System.Windows.Forms.LinkLabel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.pnlCode = New System.Windows.Forms.Panel()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.pcbCode = New System.Windows.Forms.PictureBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.pcbShowEmail = New System.Windows.Forms.PictureBox()
        Me.pnlEmail = New System.Windows.Forms.Panel()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.pcbEmail = New System.Windows.Forms.PictureBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.pnlBrand.SuspendLayout()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pcbLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlVerify1.SuspendLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlVerify2.SuspendLayout()
        Me.pnlCode.SuspendLayout()
        CType(Me.pcbCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pcbShowEmail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlEmail.SuspendLayout()
        CType(Me.pcbEmail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlBrand
        '
        Me.pnlBrand.Controls.Add(Me.pcbClose)
        Me.pnlBrand.Controls.Add(Me.Label1)
        Me.pnlBrand.Controls.Add(Me.pcbLogo)
        Me.pnlBrand.Location = New System.Drawing.Point(0, 0)
        Me.pnlBrand.Name = "pnlBrand"
        Me.pnlBrand.Size = New System.Drawing.Size(800, 50)
        Me.pnlBrand.TabIndex = 0
        '
        'pcbClose
        '
        Me.pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), System.Drawing.Image)
        Me.pcbClose.Location = New System.Drawing.Point(755, 5)
        Me.pcbClose.Name = "pcbClose"
        Me.pcbClose.Size = New System.Drawing.Size(40, 40)
        Me.pcbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbClose.TabIndex = 1
        Me.pcbClose.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Poppins", 16.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(51, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 39)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Cookify"
        '
        'pcbLogo
        '
        Me.pcbLogo.Image = CType(resources.GetObject("pcbLogo.Image"), System.Drawing.Image)
        Me.pcbLogo.Location = New System.Drawing.Point(5, 5)
        Me.pcbLogo.Name = "pcbLogo"
        Me.pcbLogo.Size = New System.Drawing.Size(40, 40)
        Me.pcbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbLogo.TabIndex = 1
        Me.pcbLogo.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Poppins", 24.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(106, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(494, 56)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Your Email Is Not Yet Verified"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(50, 50)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(50, 50)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'pnlVerify1
        '
        Me.pnlVerify1.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.pnlVerify1.Controls.Add(Me.btnVerifyNow)
        Me.pnlVerify1.Controls.Add(Me.btnSkip)
        Me.pnlVerify1.Controls.Add(Me.Label6)
        Me.pnlVerify1.Controls.Add(Me.Label5)
        Me.pnlVerify1.Controls.Add(Me.PictureBox4)
        Me.pnlVerify1.Controls.Add(Me.Label4)
        Me.pnlVerify1.Controls.Add(Me.PictureBox3)
        Me.pnlVerify1.Controls.Add(Me.Label3)
        Me.pnlVerify1.Controls.Add(Me.PictureBox2)
        Me.pnlVerify1.Controls.Add(Me.Label2)
        Me.pnlVerify1.Location = New System.Drawing.Point(0, 50)
        Me.pnlVerify1.Name = "pnlVerify1"
        Me.pnlVerify1.Size = New System.Drawing.Size(800, 512)
        Me.pnlVerify1.TabIndex = 4
        '
        'btnVerifyNow
        '
        Me.btnVerifyNow.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnVerifyNow.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnVerifyNow.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnVerifyNow.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnVerifyNow.Location = New System.Drawing.Point(625, 447)
        Me.btnVerifyNow.Name = "btnVerifyNow"
        Me.btnVerifyNow.Size = New System.Drawing.Size(150, 40)
        Me.btnVerifyNow.TabIndex = 11
        Me.btnVerifyNow.Text = "Verify Now"
        Me.btnVerifyNow.UseVisualStyleBackColor = False
        '
        'btnSkip
        '
        Me.btnSkip.BackColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnSkip.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSkip.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnSkip.ForeColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnSkip.Location = New System.Drawing.Point(469, 447)
        Me.btnSkip.Name = "btnSkip"
        Me.btnSkip.Size = New System.Drawing.Size(150, 40)
        Me.btnSkip.TabIndex = 10
        Me.btnSkip.Text = "Skip for Later"
        Me.btnSkip.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label6.Location = New System.Drawing.Point(43, 319)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(517, 39)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Please Verify your email to access all features"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label5.Location = New System.Drawing.Point(93, 260)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(198, 39)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Forgot Password"
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), System.Drawing.Image)
        Me.PictureBox4.Location = New System.Drawing.Point(57, 263)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 7
        Me.PictureBox4.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label4.Location = New System.Drawing.Point(93, 209)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(266, 39)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Change Email Address"
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(57, 212)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 5
        Me.PictureBox3.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label3.Location = New System.Drawing.Point(43, 150)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(586, 39)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Some features are currently locked for your security:"
        '
        'pnlVerify2
        '
        Me.pnlVerify2.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.pnlVerify2.Controls.Add(Me.btnVerifyCode)
        Me.pnlVerify2.Controls.Add(Me.btnCancel)
        Me.pnlVerify2.Controls.Add(Me.lnkResend)
        Me.pnlVerify2.Controls.Add(Me.Label9)
        Me.pnlVerify2.Controls.Add(Me.pnlCode)
        Me.pnlVerify2.Controls.Add(Me.Label8)
        Me.pnlVerify2.Controls.Add(Me.pcbShowEmail)
        Me.pnlVerify2.Controls.Add(Me.pnlEmail)
        Me.pnlVerify2.Controls.Add(Me.Label10)
        Me.pnlVerify2.Controls.Add(Me.Label11)
        Me.pnlVerify2.Location = New System.Drawing.Point(0, 50)
        Me.pnlVerify2.Name = "pnlVerify2"
        Me.pnlVerify2.Size = New System.Drawing.Size(800, 512)
        Me.pnlVerify2.TabIndex = 5
        '
        'btnVerifyCode
        '
        Me.btnVerifyCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnVerifyCode.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnVerifyCode.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnVerifyCode.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnVerifyCode.Location = New System.Drawing.Point(405, 445)
        Me.btnVerifyCode.Name = "btnVerifyCode"
        Me.btnVerifyCode.Size = New System.Drawing.Size(145, 40)
        Me.btnVerifyCode.TabIndex = 19
        Me.btnVerifyCode.Text = "Verify Code"
        Me.btnVerifyCode.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnCancel.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnCancel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnCancel.Location = New System.Drawing.Point(250, 445)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(145, 40)
        Me.btnCancel.TabIndex = 18
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'lnkResend
        '
        Me.lnkResend.AutoSize = True
        Me.lnkResend.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.lnkResend.ForeColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.lnkResend.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.lnkResend.LinkColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.lnkResend.Location = New System.Drawing.Point(455, 375)
        Me.lnkResend.Name = "lnkResend"
        Me.lnkResend.Size = New System.Drawing.Size(164, 39)
        Me.lnkResend.TabIndex = 17
        Me.lnkResend.TabStop = True
        Me.lnkResend.Text = "Resend Code"
        Me.lnkResend.VisitedLinkColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label9.Location = New System.Drawing.Point(180, 375)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(280, 39)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Didn't receive the code?"
        '
        'pnlCode
        '
        Me.pnlCode.Controls.Add(Me.txtCode)
        Me.pnlCode.Controls.Add(Me.pcbCode)
        Me.pnlCode.Location = New System.Drawing.Point(250, 305)
        Me.pnlCode.Name = "pnlCode"
        Me.pnlCode.Size = New System.Drawing.Size(300, 50)
        Me.pnlCode.TabIndex = 15
        '
        'txtCode
        '
        Me.txtCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtCode.Location = New System.Drawing.Point(51, 13)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(244, 24)
        Me.txtCode.TabIndex = 5
        '
        'pcbCode
        '
        Me.pcbCode.Image = CType(resources.GetObject("pcbCode.Image"), System.Drawing.Image)
        Me.pcbCode.Location = New System.Drawing.Point(5, 5)
        Me.pcbCode.Name = "pcbCode"
        Me.pcbCode.Size = New System.Drawing.Size(40, 40)
        Me.pcbCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbCode.TabIndex = 4
        Me.pcbCode.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label8.Location = New System.Drawing.Point(111, 250)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(577, 39)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Please enter the code below to verify your account:"
        '
        'pcbShowEmail
        '
        Me.pcbShowEmail.Image = CType(resources.GetObject("pcbShowEmail.Image"), System.Drawing.Image)
        Me.pcbShowEmail.Location = New System.Drawing.Point(540, 192)
        Me.pcbShowEmail.Name = "pcbShowEmail"
        Me.pcbShowEmail.Size = New System.Drawing.Size(25, 25)
        Me.pcbShowEmail.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbShowEmail.TabIndex = 13
        Me.pcbShowEmail.TabStop = False
        '
        'pnlEmail
        '
        Me.pnlEmail.Controls.Add(Me.lblEmail)
        Me.pnlEmail.Controls.Add(Me.pcbEmail)
        Me.pnlEmail.Location = New System.Drawing.Point(234, 180)
        Me.pnlEmail.Name = "pnlEmail"
        Me.pnlEmail.Size = New System.Drawing.Size(300, 50)
        Me.pnlEmail.TabIndex = 12
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.lblEmail.Location = New System.Drawing.Point(51, 12)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(143, 28)
        Me.lblEmail.TabIndex = 5
        Me.lblEmail.Text = "[EMAIL ADDRESS]"
        '
        'pcbEmail
        '
        Me.pcbEmail.Image = CType(resources.GetObject("pcbEmail.Image"), System.Drawing.Image)
        Me.pcbEmail.Location = New System.Drawing.Point(5, 5)
        Me.pcbEmail.Name = "pcbEmail"
        Me.pcbEmail.Size = New System.Drawing.Size(40, 40)
        Me.pcbEmail.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbEmail.TabIndex = 4
        Me.pcbEmail.TabStop = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label10.Location = New System.Drawing.Point(111, 125)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(578, 39)
        Me.Label10.TabIndex = 4
        Me.Label10.Text = "We've sent a 6-digit verification code to your email:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Poppins", 24.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.Location = New System.Drawing.Point(175, 50)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(449, 56)
        Me.Label11.TabIndex = 2
        Me.Label11.Text = "Verify Your Email Address"
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 562)
        Me.Controls.Add(Me.pnlVerify2)
        Me.Controls.Add(Me.pnlVerify1)
        Me.Controls.Add(Me.pnlBrand)
        Me.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Name = "Form3"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form3"
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlBrand.PerformLayout()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pcbLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlVerify1.ResumeLayout(False)
        Me.pnlVerify1.PerformLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlVerify2.ResumeLayout(False)
        Me.pnlVerify2.PerformLayout()
        Me.pnlCode.ResumeLayout(False)
        Me.pnlCode.PerformLayout()
        CType(Me.pcbCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pcbShowEmail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlEmail.ResumeLayout(False)
        Me.pnlEmail.PerformLayout()
        CType(Me.pcbEmail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents pcbLogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents pcbClose As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents pnlVerify1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btnVerifyNow As Button
    Friend WithEvents btnSkip As Button
    Friend WithEvents pnlVerify2 As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents pnlEmail As Panel
    Friend WithEvents pcbEmail As PictureBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents pcbShowEmail As PictureBox
    Friend WithEvents Label8 As Label
    Friend WithEvents pnlCode As Panel
    Friend WithEvents pcbCode As PictureBox
    Friend WithEvents txtCode As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents lnkResend As LinkLabel
    Friend WithEvents btnVerifyCode As Button
    Friend WithEvents btnCancel As Button
End Class
