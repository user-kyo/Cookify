<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form6
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form6))
        Me.pnlBrand = New System.Windows.Forms.Panel()
        Me.pcbClose = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pcbBack = New System.Windows.Forms.PictureBox()
        Me.pnlRecipe = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.chkIta = New System.Windows.Forms.CheckBox()
        Me.chkAme = New System.Windows.Forms.CheckBox()
        Me.chkChn = New System.Windows.Forms.CheckBox()
        Me.chkFilo = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.chkSnacks = New System.Windows.Forms.CheckBox()
        Me.chkDinner = New System.Windows.Forms.CheckBox()
        Me.chkLunch = New System.Windows.Forms.CheckBox()
        Me.chkBFast = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.pnlInstructions = New System.Windows.Forms.Panel()
        Me.rchInstructions = New System.Windows.Forms.RichTextBox()
        Me.pcbInstructions = New System.Windows.Forms.PictureBox()
        Me.pnlIngredient = New System.Windows.Forms.Panel()
        Me.lstIngredient = New System.Windows.Forms.ListBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.txtQuantity = New System.Windows.Forms.TextBox()
        Me.txtIngredient = New System.Windows.Forms.TextBox()
        Me.pcbIngredient = New System.Windows.Forms.PictureBox()
        Me.pnlDescrip = New System.Windows.Forms.Panel()
        Me.rchDescrip = New System.Windows.Forms.RichTextBox()
        Me.pcbDescrip = New System.Windows.Forms.PictureBox()
        Me.pnlTime = New System.Windows.Forms.Panel()
        Me.txtTime = New System.Windows.Forms.TextBox()
        Me.pcbTime = New System.Windows.Forms.PictureBox()
        Me.pnlSize = New System.Windows.Forms.Panel()
        Me.txtSize = New System.Windows.Forms.TextBox()
        Me.pcbSize = New System.Windows.Forms.PictureBox()
        Me.pnlName = New System.Windows.Forms.Panel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.pcbName = New System.Windows.Forms.PictureBox()
        Me.pnlBrand.SuspendLayout()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pcbBack, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRecipe.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlInstructions.SuspendLayout()
        CType(Me.pcbInstructions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlIngredient.SuspendLayout()
        CType(Me.pcbIngredient, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDescrip.SuspendLayout()
        CType(Me.pcbDescrip, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTime.SuspendLayout()
        CType(Me.pcbTime, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlSize.SuspendLayout()
        CType(Me.pcbSize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlName.SuspendLayout()
        CType(Me.pcbName, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlBrand.Size = New System.Drawing.Size(500, 75)
        Me.pnlBrand.TabIndex = 1
        '
        'pcbClose
        '
        Me.pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), System.Drawing.Image)
        Me.pcbClose.Location = New System.Drawing.Point(448, 17)
        Me.pcbClose.Name = "pcbClose"
        Me.pcbClose.Size = New System.Drawing.Size(40, 40)
        Me.pcbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbClose.TabIndex = 20
        Me.pcbClose.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Poppins", 32.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(54, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(391, 76)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "ADD NEW RECIPE"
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
        'pnlRecipe
        '
        Me.pnlRecipe.AutoScroll = True
        Me.pnlRecipe.AutoScrollMinSize = New System.Drawing.Size(0, 1170)
        Me.pnlRecipe.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.pnlRecipe.Controls.Add(Me.Panel2)
        Me.pnlRecipe.Controls.Add(Me.Panel1)
        Me.pnlRecipe.Controls.Add(Me.btnSave)
        Me.pnlRecipe.Controls.Add(Me.btnDelete)
        Me.pnlRecipe.Controls.Add(Me.pnlInstructions)
        Me.pnlRecipe.Controls.Add(Me.pnlIngredient)
        Me.pnlRecipe.Controls.Add(Me.pnlDescrip)
        Me.pnlRecipe.Controls.Add(Me.pnlTime)
        Me.pnlRecipe.Controls.Add(Me.pnlSize)
        Me.pnlRecipe.Controls.Add(Me.pnlName)
        Me.pnlRecipe.Location = New System.Drawing.Point(0, 75)
        Me.pnlRecipe.Name = "pnlRecipe"
        Me.pnlRecipe.Size = New System.Drawing.Size(500, 525)
        Me.pnlRecipe.TabIndex = 2
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.chkIta)
        Me.Panel2.Controls.Add(Me.chkAme)
        Me.Panel2.Controls.Add(Me.chkChn)
        Me.Panel2.Controls.Add(Me.chkFilo)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.PictureBox2)
        Me.Panel2.Location = New System.Drawing.Point(40, 993)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(400, 96)
        Me.Panel2.TabIndex = 22
        '
        'chkIta
        '
        Me.chkIta.AutoSize = True
        Me.chkIta.Location = New System.Drawing.Point(313, 51)
        Me.chkIta.Name = "chkIta"
        Me.chkIta.Size = New System.Drawing.Size(81, 32)
        Me.chkIta.TabIndex = 7
        Me.chkIta.Text = "Italian"
        Me.chkIta.UseVisualStyleBackColor = True
        '
        'chkAme
        '
        Me.chkAme.AutoSize = True
        Me.chkAme.Location = New System.Drawing.Point(198, 51)
        Me.chkAme.Name = "chkAme"
        Me.chkAme.Size = New System.Drawing.Size(109, 32)
        Me.chkAme.TabIndex = 6
        Me.chkAme.Text = "American"
        Me.chkAme.UseVisualStyleBackColor = True
        '
        'chkChn
        '
        Me.chkChn.AutoSize = True
        Me.chkChn.Location = New System.Drawing.Point(97, 51)
        Me.chkChn.Name = "chkChn"
        Me.chkChn.Size = New System.Drawing.Size(95, 32)
        Me.chkChn.TabIndex = 5
        Me.chkChn.Text = "Chinese"
        Me.chkChn.UseVisualStyleBackColor = True
        '
        'chkFilo
        '
        Me.chkFilo.AutoSize = True
        Me.chkFilo.Location = New System.Drawing.Point(5, 51)
        Me.chkFilo.Name = "chkFilo"
        Me.chkFilo.Size = New System.Drawing.Size(86, 32)
        Me.chkFilo.TabIndex = 2
        Me.chkFilo.Text = "Filipino"
        Me.chkFilo.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.Label3.Location = New System.Drawing.Point(51, 8)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 34)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Cuisine"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(5, 5)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(40, 40)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 1
        Me.PictureBox2.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.chkSnacks)
        Me.Panel1.Controls.Add(Me.chkDinner)
        Me.Panel1.Controls.Add(Me.chkLunch)
        Me.Panel1.Controls.Add(Me.chkBFast)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(40, 891)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(400, 96)
        Me.Panel1.TabIndex = 21
        '
        'chkSnacks
        '
        Me.chkSnacks.AutoSize = True
        Me.chkSnacks.Location = New System.Drawing.Point(289, 51)
        Me.chkSnacks.Name = "chkSnacks"
        Me.chkSnacks.Size = New System.Drawing.Size(87, 32)
        Me.chkSnacks.TabIndex = 7
        Me.chkSnacks.Text = "Snacks"
        Me.chkSnacks.UseVisualStyleBackColor = True
        '
        'chkDinner
        '
        Me.chkDinner.AutoSize = True
        Me.chkDinner.Location = New System.Drawing.Point(201, 51)
        Me.chkDinner.Name = "chkDinner"
        Me.chkDinner.Size = New System.Drawing.Size(82, 32)
        Me.chkDinner.TabIndex = 6
        Me.chkDinner.Text = "Dinner"
        Me.chkDinner.UseVisualStyleBackColor = True
        '
        'chkLunch
        '
        Me.chkLunch.AutoSize = True
        Me.chkLunch.Location = New System.Drawing.Point(117, 51)
        Me.chkLunch.Name = "chkLunch"
        Me.chkLunch.Size = New System.Drawing.Size(78, 32)
        Me.chkLunch.TabIndex = 5
        Me.chkLunch.Text = "Lunch"
        Me.chkLunch.UseVisualStyleBackColor = True
        '
        'chkBFast
        '
        Me.chkBFast.AutoSize = True
        Me.chkBFast.Location = New System.Drawing.Point(5, 51)
        Me.chkBFast.Name = "chkBFast"
        Me.chkBFast.Size = New System.Drawing.Size(106, 32)
        Me.chkBFast.TabIndex = 2
        Me.chkBFast.Text = "Breakfast"
        Me.chkBFast.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Poppins", 14.0!)
        Me.Label2.Location = New System.Drawing.Point(51, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(112, 34)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Meal Type"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(5, 5)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(40, 40)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSave.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnSave.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSave.Location = New System.Drawing.Point(253, 1100)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(150, 40)
        Me.btnSave.TabIndex = 20
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnDelete.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnDelete.Location = New System.Drawing.Point(97, 1100)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(150, 40)
        Me.btnDelete.TabIndex = 19
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'pnlInstructions
        '
        Me.pnlInstructions.Controls.Add(Me.rchInstructions)
        Me.pnlInstructions.Controls.Add(Me.pcbInstructions)
        Me.pnlInstructions.Location = New System.Drawing.Point(40, 619)
        Me.pnlInstructions.Name = "pnlInstructions"
        Me.pnlInstructions.Size = New System.Drawing.Size(400, 266)
        Me.pnlInstructions.TabIndex = 5
        '
        'rchInstructions
        '
        Me.rchInstructions.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.rchInstructions.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rchInstructions.Location = New System.Drawing.Point(51, 13)
        Me.rchInstructions.Name = "rchInstructions"
        Me.rchInstructions.Size = New System.Drawing.Size(344, 240)
        Me.rchInstructions.TabIndex = 2
        Me.rchInstructions.Text = ""
        '
        'pcbInstructions
        '
        Me.pcbInstructions.Image = CType(resources.GetObject("pcbInstructions.Image"), System.Drawing.Image)
        Me.pcbInstructions.Location = New System.Drawing.Point(5, 5)
        Me.pcbInstructions.Name = "pcbInstructions"
        Me.pcbInstructions.Size = New System.Drawing.Size(40, 40)
        Me.pcbInstructions.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbInstructions.TabIndex = 1
        Me.pcbInstructions.TabStop = False
        '
        'pnlIngredient
        '
        Me.pnlIngredient.Controls.Add(Me.lstIngredient)
        Me.pnlIngredient.Controls.Add(Me.btnAdd)
        Me.pnlIngredient.Controls.Add(Me.txtQuantity)
        Me.pnlIngredient.Controls.Add(Me.txtIngredient)
        Me.pnlIngredient.Controls.Add(Me.pcbIngredient)
        Me.pnlIngredient.Location = New System.Drawing.Point(40, 302)
        Me.pnlIngredient.Name = "pnlIngredient"
        Me.pnlIngredient.Size = New System.Drawing.Size(400, 311)
        Me.pnlIngredient.TabIndex = 4
        '
        'lstIngredient
        '
        Me.lstIngredient.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.lstIngredient.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstIngredient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.lstIngredient.FormattingEnabled = True
        Me.lstIngredient.ItemHeight = 28
        Me.lstIngredient.Location = New System.Drawing.Point(51, 102)
        Me.lstIngredient.Name = "lstIngredient"
        Me.lstIngredient.Size = New System.Drawing.Size(344, 196)
        Me.lstIngredient.TabIndex = 15
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAdd.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.btnAdd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAdd.Location = New System.Drawing.Point(125, 50)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(150, 40)
        Me.btnAdd.TabIndex = 14
        Me.btnAdd.Text = "Add Ingredient"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'txtQuantity
        '
        Me.txtQuantity.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtQuantity.Location = New System.Drawing.Point(232, 13)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(163, 24)
        Me.txtQuantity.TabIndex = 4
        '
        'txtIngredient
        '
        Me.txtIngredient.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.txtIngredient.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtIngredient.Location = New System.Drawing.Point(51, 13)
        Me.txtIngredient.Name = "txtIngredient"
        Me.txtIngredient.Size = New System.Drawing.Size(175, 24)
        Me.txtIngredient.TabIndex = 3
        '
        'pcbIngredient
        '
        Me.pcbIngredient.Image = CType(resources.GetObject("pcbIngredient.Image"), System.Drawing.Image)
        Me.pcbIngredient.Location = New System.Drawing.Point(5, 5)
        Me.pcbIngredient.Name = "pcbIngredient"
        Me.pcbIngredient.Size = New System.Drawing.Size(40, 40)
        Me.pcbIngredient.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbIngredient.TabIndex = 1
        Me.pcbIngredient.TabStop = False
        '
        'pnlDescrip
        '
        Me.pnlDescrip.Controls.Add(Me.rchDescrip)
        Me.pnlDescrip.Controls.Add(Me.pcbDescrip)
        Me.pnlDescrip.Location = New System.Drawing.Point(40, 198)
        Me.pnlDescrip.Name = "pnlDescrip"
        Me.pnlDescrip.Size = New System.Drawing.Size(400, 98)
        Me.pnlDescrip.TabIndex = 3
        '
        'rchDescrip
        '
        Me.rchDescrip.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.rchDescrip.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rchDescrip.Location = New System.Drawing.Point(51, 13)
        Me.rchDescrip.Name = "rchDescrip"
        Me.rchDescrip.Size = New System.Drawing.Size(344, 72)
        Me.rchDescrip.TabIndex = 2
        Me.rchDescrip.Text = ""
        '
        'pcbDescrip
        '
        Me.pcbDescrip.Image = CType(resources.GetObject("pcbDescrip.Image"), System.Drawing.Image)
        Me.pcbDescrip.Location = New System.Drawing.Point(5, 5)
        Me.pcbDescrip.Name = "pcbDescrip"
        Me.pcbDescrip.Size = New System.Drawing.Size(40, 40)
        Me.pcbDescrip.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbDescrip.TabIndex = 1
        Me.pcbDescrip.TabStop = False
        '
        'pnlTime
        '
        Me.pnlTime.Controls.Add(Me.txtTime)
        Me.pnlTime.Controls.Add(Me.pcbTime)
        Me.pnlTime.Location = New System.Drawing.Point(40, 142)
        Me.pnlTime.Name = "pnlTime"
        Me.pnlTime.Size = New System.Drawing.Size(400, 50)
        Me.pnlTime.TabIndex = 2
        '
        'txtTime
        '
        Me.txtTime.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.txtTime.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTime.Location = New System.Drawing.Point(51, 13)
        Me.txtTime.Name = "txtTime"
        Me.txtTime.Size = New System.Drawing.Size(344, 24)
        Me.txtTime.TabIndex = 2
        '
        'pcbTime
        '
        Me.pcbTime.Image = CType(resources.GetObject("pcbTime.Image"), System.Drawing.Image)
        Me.pcbTime.Location = New System.Drawing.Point(5, 5)
        Me.pcbTime.Name = "pcbTime"
        Me.pcbTime.Size = New System.Drawing.Size(40, 40)
        Me.pcbTime.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbTime.TabIndex = 1
        Me.pcbTime.TabStop = False
        '
        'pnlSize
        '
        Me.pnlSize.Controls.Add(Me.txtSize)
        Me.pnlSize.Controls.Add(Me.pcbSize)
        Me.pnlSize.Location = New System.Drawing.Point(40, 86)
        Me.pnlSize.Name = "pnlSize"
        Me.pnlSize.Size = New System.Drawing.Size(400, 50)
        Me.pnlSize.TabIndex = 1
        '
        'txtSize
        '
        Me.txtSize.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.txtSize.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSize.Location = New System.Drawing.Point(51, 13)
        Me.txtSize.Name = "txtSize"
        Me.txtSize.Size = New System.Drawing.Size(344, 24)
        Me.txtSize.TabIndex = 2
        '
        'pcbSize
        '
        Me.pcbSize.Image = CType(resources.GetObject("pcbSize.Image"), System.Drawing.Image)
        Me.pcbSize.Location = New System.Drawing.Point(5, 5)
        Me.pcbSize.Name = "pcbSize"
        Me.pcbSize.Size = New System.Drawing.Size(40, 40)
        Me.pcbSize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbSize.TabIndex = 1
        Me.pcbSize.TabStop = False
        '
        'pnlName
        '
        Me.pnlName.Controls.Add(Me.txtName)
        Me.pnlName.Controls.Add(Me.pcbName)
        Me.pnlName.Location = New System.Drawing.Point(40, 30)
        Me.pnlName.Name = "pnlName"
        Me.pnlName.Size = New System.Drawing.Size(400, 50)
        Me.pnlName.TabIndex = 0
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtName.Location = New System.Drawing.Point(51, 13)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(344, 24)
        Me.txtName.TabIndex = 2
        '
        'pcbName
        '
        Me.pcbName.Image = CType(resources.GetObject("pcbName.Image"), System.Drawing.Image)
        Me.pcbName.Location = New System.Drawing.Point(5, 5)
        Me.pcbName.Name = "pcbName"
        Me.pcbName.Size = New System.Drawing.Size(40, 40)
        Me.pcbName.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbName.TabIndex = 1
        Me.pcbName.TabStop = False
        '
        'Form6
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(500, 600)
        Me.Controls.Add(Me.pnlRecipe)
        Me.Controls.Add(Me.pnlBrand)
        Me.Font = New System.Drawing.Font("Poppins", 12.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Name = "Form6"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form6"
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlBrand.PerformLayout()
        CType(Me.pcbClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pcbBack, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRecipe.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlInstructions.ResumeLayout(False)
        CType(Me.pcbInstructions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlIngredient.ResumeLayout(False)
        Me.pnlIngredient.PerformLayout()
        CType(Me.pcbIngredient, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDescrip.ResumeLayout(False)
        CType(Me.pcbDescrip, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTime.ResumeLayout(False)
        Me.pnlTime.PerformLayout()
        CType(Me.pcbTime, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlSize.ResumeLayout(False)
        Me.pnlSize.PerformLayout()
        CType(Me.pcbSize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlName.ResumeLayout(False)
        Me.pnlName.PerformLayout()
        CType(Me.pcbName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents pcbClose As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents pcbBack As PictureBox
    Friend WithEvents pnlRecipe As Panel
    Friend WithEvents pnlName As Panel
    Friend WithEvents pcbName As PictureBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents pnlDescrip As Panel
    Friend WithEvents rchDescrip As RichTextBox
    Friend WithEvents pcbDescrip As PictureBox
    Friend WithEvents pnlTime As Panel
    Friend WithEvents txtTime As TextBox
    Friend WithEvents pcbTime As PictureBox
    Friend WithEvents pnlSize As Panel
    Friend WithEvents txtSize As TextBox
    Friend WithEvents pcbSize As PictureBox
    Friend WithEvents pnlIngredient As Panel
    Friend WithEvents pcbIngredient As PictureBox
    Friend WithEvents txtIngredient As TextBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents lstIngredient As ListBox
    Friend WithEvents pnlInstructions As Panel
    Friend WithEvents rchInstructions As RichTextBox
    Friend WithEvents pcbInstructions As PictureBox
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents chkIta As CheckBox
    Friend WithEvents chkAme As CheckBox
    Friend WithEvents chkChn As CheckBox
    Friend WithEvents chkFilo As CheckBox
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents chkSnacks As CheckBox
    Friend WithEvents chkDinner As CheckBox
    Friend WithEvents chkLunch As CheckBox
    Friend WithEvents chkBFast As CheckBox
    Friend WithEvents Label2 As Label
End Class
