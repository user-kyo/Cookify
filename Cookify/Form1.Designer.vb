<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.pcbLogo = New System.Windows.Forms.PictureBox()
        Me.btnStart = New System.Windows.Forms.Button()
        Me.pcbClose = New System.Windows.Forms.PictureBox()
        CType(Me.pcbLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pcbLogo
        '
        Me.pcbLogo.Image = CType(resources.GetObject("pcbLogo.Image"), System.Drawing.Image)
        Me.pcbLogo.Location = New System.Drawing.Point(262, 50)
        Me.pcbLogo.Name = "pcbLogo"
        Me.pcbLogo.Size = New System.Drawing.Size(500, 500)
        Me.pcbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pcbLogo.TabIndex = 0
        Me.pcbLogo.TabStop = False
        '
        'btnStart
        '
        Me.btnStart.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnStart.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.btnStart.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnStart.Location = New System.Drawing.Point(412, 525)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(200, 50)
        Me.btnStart.TabIndex = 3
        Me.btnStart.Text = "Start Cooking"
        Me.btnStart.UseVisualStyleBackColor = False
        '
        'pcbClose
        '
        Me.pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), System.Drawing.Image)
        Me.pcbClose.Location = New System.Drawing.Point(972, 12)
        Me.pcbClose.Name = "pcbClose"
        Me.pcbClose.Size = New System.Drawing.Size(40, 40)
        Me.pcbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbClose.TabIndex = 4
        Me.pcbClose.TabStop = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1024, 720)
        Me.Controls.Add(Me.btnStart)
        Me.Controls.Add(Me.pcbLogo)
        Me.Controls.Add(Me.pcbClose)
        Me.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LAUNCH SCREEN"
        CType(Me.pcbLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pcbLogo As PictureBox
    Friend WithEvents btnStart As Button
    Friend WithEvents pcbClose As PictureBox
End Class
