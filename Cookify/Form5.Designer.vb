<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form5))
        Me.pnlBrand = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnlPreference = New System.Windows.Forms.Panel()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.chkIta = New System.Windows.Forms.CheckBox()
        Me.chkAme = New System.Windows.Forms.CheckBox()
        Me.chkChn = New System.Windows.Forms.CheckBox()
        Me.chkFilo = New System.Windows.Forms.CheckBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.chkSnacks = New System.Windows.Forms.CheckBox()
        Me.chkDinner = New System.Windows.Forms.CheckBox()
        Me.chkLunch = New System.Windows.Forms.CheckBox()
        Me.chkBFast = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.rdbBig = New System.Windows.Forms.RadioButton()
        Me.rdbMedium = New System.Windows.Forms.RadioButton()
        Me.rdbSmall = New System.Windows.Forms.RadioButton()
        Me.pcbClose = New System.Windows.Forms.PictureBox()
        Me.pcbBack = New System.Windows.Forms.PictureBox()
        Me.pnlBrand.SuspendLayout()
        Me.pnlPreference.SuspendLayout()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pcbBack, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlBrand
        '
        Me.pnlBrand.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.pnlBrand.Controls.Add(Me.pcbClose)
        Me.pnlBrand.Controls.Add(Me.Label1)
        Me.pnlBrand.Controls.Add(Me.pcbBack)
        Me.pnlBrand.Location = New System.Drawing.Point(0, 0)
        Me.pnlBrand.Name = "pnlBrand"
        Me.pnlBrand.Size = New System.Drawing.Size(700, 75)
        Me.pnlBrand.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Poppins", 32.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(114, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(471, 76)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Cookify Preferences"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label2.Location = New System.Drawing.Point(20, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(603, 39)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "1. How many people do you usually cook for at home?"
        '
        'pnlPreference
        '
        Me.pnlPreference.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.pnlPreference.Controls.Add(Me.btnSave)
        Me.pnlPreference.Controls.Add(Me.chkIta)
        Me.pnlPreference.Controls.Add(Me.chkAme)
        Me.pnlPreference.Controls.Add(Me.chkChn)
        Me.pnlPreference.Controls.Add(Me.chkFilo)
        Me.pnlPreference.Controls.Add(Me.Label4)
        Me.pnlPreference.Controls.Add(Me.chkSnacks)
        Me.pnlPreference.Controls.Add(Me.chkDinner)
        Me.pnlPreference.Controls.Add(Me.chkLunch)
        Me.pnlPreference.Controls.Add(Me.chkBFast)
        Me.pnlPreference.Controls.Add(Me.Label3)
        Me.pnlPreference.Controls.Add(Me.rdbBig)
        Me.pnlPreference.Controls.Add(Me.rdbMedium)
        Me.pnlPreference.Controls.Add(Me.rdbSmall)
        Me.pnlPreference.Controls.Add(Me.Label2)
        Me.pnlPreference.Location = New System.Drawing.Point(0, 75)
        Me.pnlPreference.Name = "pnlPreference"
        Me.pnlPreference.Size = New System.Drawing.Size(700, 425)
        Me.pnlPreference.TabIndex = 5
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSave.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnSave.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSave.Location = New System.Drawing.Point(488, 373)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(200, 40)
        Me.btnSave.TabIndex = 22
        Me.btnSave.Text = "Save Preferences"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'chkIta
        '
        Me.chkIta.AutoSize = True
        Me.chkIta.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkIta.Location = New System.Drawing.Point(409, 320)
        Me.chkIta.Name = "chkIta"
        Me.chkIta.Size = New System.Drawing.Size(94, 38)
        Me.chkIta.TabIndex = 17
        Me.chkIta.Text = "Italian"
        Me.chkIta.UseVisualStyleBackColor = True
        '
        'chkAme
        '
        Me.chkAme.AutoSize = True
        Me.chkAme.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkAme.Location = New System.Drawing.Point(275, 320)
        Me.chkAme.Name = "chkAme"
        Me.chkAme.Size = New System.Drawing.Size(128, 38)
        Me.chkAme.TabIndex = 16
        Me.chkAme.Text = "American"
        Me.chkAme.UseVisualStyleBackColor = True
        '
        'chkChn
        '
        Me.chkChn.AutoSize = True
        Me.chkChn.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkChn.Location = New System.Drawing.Point(157, 320)
        Me.chkChn.Name = "chkChn"
        Me.chkChn.Size = New System.Drawing.Size(112, 38)
        Me.chkChn.TabIndex = 15
        Me.chkChn.Text = "Chinese"
        Me.chkChn.UseVisualStyleBackColor = True
        '
        'chkFilo
        '
        Me.chkFilo.AutoSize = True
        Me.chkFilo.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkFilo.Location = New System.Drawing.Point(50, 320)
        Me.chkFilo.Name = "chkFilo"
        Me.chkFilo.Size = New System.Drawing.Size(101, 38)
        Me.chkFilo.TabIndex = 14
        Me.chkFilo.Text = "Filipino"
        Me.chkFilo.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label4.Location = New System.Drawing.Point(20, 270)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(443, 39)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "3. What cuisine do you enjoy the most?"
        '
        'chkSnacks
        '
        Me.chkSnacks.AutoSize = True
        Me.chkSnacks.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkSnacks.Location = New System.Drawing.Point(377, 200)
        Me.chkSnacks.Name = "chkSnacks"
        Me.chkSnacks.Size = New System.Drawing.Size(102, 38)
        Me.chkSnacks.TabIndex = 13
        Me.chkSnacks.Text = "Snacks"
        Me.chkSnacks.UseVisualStyleBackColor = True
        '
        'chkDinner
        '
        Me.chkDinner.AutoSize = True
        Me.chkDinner.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkDinner.Location = New System.Drawing.Point(276, 200)
        Me.chkDinner.Name = "chkDinner"
        Me.chkDinner.Size = New System.Drawing.Size(95, 38)
        Me.chkDinner.TabIndex = 12
        Me.chkDinner.Text = "Dinner"
        Me.chkDinner.UseVisualStyleBackColor = True
        '
        'chkLunch
        '
        Me.chkLunch.AutoSize = True
        Me.chkLunch.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkLunch.Location = New System.Drawing.Point(180, 200)
        Me.chkLunch.Name = "chkLunch"
        Me.chkLunch.Size = New System.Drawing.Size(90, 38)
        Me.chkLunch.TabIndex = 11
        Me.chkLunch.Text = "Lunch"
        Me.chkLunch.UseVisualStyleBackColor = True
        '
        'chkBFast
        '
        Me.chkBFast.AutoSize = True
        Me.chkBFast.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.chkBFast.Location = New System.Drawing.Point(50, 200)
        Me.chkBFast.Name = "chkBFast"
        Me.chkBFast.Size = New System.Drawing.Size(124, 38)
        Me.chkBFast.TabIndex = 10
        Me.chkBFast.Text = "Breakfast"
        Me.chkBFast.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Poppins", 16.0!)
        Me.Label3.Location = New System.Drawing.Point(20, 150)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(506, 39)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "2. What type of meals do you often prepare?"
        '
        'rdbBig
        '
        Me.rdbBig.AutoSize = True
        Me.rdbBig.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.rdbBig.Location = New System.Drawing.Point(445, 80)
        Me.rdbBig.Name = "rdbBig"
        Me.rdbBig.Size = New System.Drawing.Size(151, 38)
        Me.rdbBig.TabIndex = 20
        Me.rdbBig.TabStop = True
        Me.rdbBig.Text = "Big (8+ pax)"
        Me.rdbBig.UseVisualStyleBackColor = True
        '
        'rdbMedium
        '
        Me.rdbMedium.AutoSize = True
        Me.rdbMedium.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.rdbMedium.Location = New System.Drawing.Point(233, 80)
        Me.rdbMedium.Name = "rdbMedium"
        Me.rdbMedium.Size = New System.Drawing.Size(206, 38)
        Me.rdbMedium.TabIndex = 19
        Me.rdbMedium.TabStop = True
        Me.rdbMedium.Text = "Medium (4-7 pax)"
        Me.rdbMedium.UseVisualStyleBackColor = True
        '
        'rdbSmall
        '
        Me.rdbSmall.AutoSize = True
        Me.rdbSmall.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.rdbSmall.Location = New System.Drawing.Point(50, 80)
        Me.rdbSmall.Name = "rdbSmall"
        Me.rdbSmall.Size = New System.Drawing.Size(177, 38)
        Me.rdbSmall.TabIndex = 18
        Me.rdbSmall.TabStop = True
        Me.rdbSmall.Text = "Small (1-3 pax)"
        Me.rdbSmall.UseVisualStyleBackColor = True
        '
        'pcbClose
        '
        Me.pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), System.Drawing.Image)
        Me.pcbClose.Location = New System.Drawing.Point(648, 17)
        Me.pcbClose.Name = "pcbClose"
        Me.pcbClose.Size = New System.Drawing.Size(40, 40)
        Me.pcbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbClose.TabIndex = 20
        Me.pcbClose.TabStop = False
        '
        'pcbBack
        '
        Me.pcbBack.Image = CType(resources.GetObject("pcbBack.Image"), System.Drawing.Image)
        Me.pcbBack.Location = New System.Drawing.Point(12, 17)
        Me.pcbBack.Name = "pcbBack"
        Me.pcbBack.Size = New System.Drawing.Size(40, 40)
        Me.pcbBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbBack.TabIndex = 21
        Me.pcbBack.TabStop = False
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(700, 500)
        Me.Controls.Add(Me.pnlPreference)
        Me.Controls.Add(Me.pnlBrand)
        Me.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Name = "Form5"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form5"
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlBrand.PerformLayout()
        Me.pnlPreference.ResumeLayout(False)
        Me.pnlPreference.PerformLayout()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pcbBack, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents pcbClose As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents pnlPreference As Panel
    Friend WithEvents chkFilo As CheckBox
    Friend WithEvents chkSnacks As CheckBox
    Friend WithEvents chkDinner As CheckBox
    Friend WithEvents chkLunch As CheckBox
    Friend WithEvents chkBFast As CheckBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents rdbBig As RadioButton
    Friend WithEvents rdbMedium As RadioButton
    Friend WithEvents rdbSmall As RadioButton
    Friend WithEvents chkIta As CheckBox
    Friend WithEvents chkAme As CheckBox
    Friend WithEvents chkChn As CheckBox
    Friend WithEvents btnSave As Button
    Friend WithEvents pcbBack As PictureBox
End Class
