Imports System.IO
Imports System.Text.Json
Imports Microsoft.VisualBasic.ApplicationServices

Public Class UserLog
    Public Shared curUser As String
    Public Shared curEmail As String
    Public Shared isCurEmailVer As Boolean
    Public Shared isCurPrefSet As Boolean
    Public Shared curFamSize As String
    Public Shared curMealType As String()
    Public Shared curCuisineType As String()
End Class

Module UI
    Public Sub HoverEnter(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        ctrl.Cursor = Cursors.Hand
    End Sub

    Public Sub HoverLeave(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        ctrl.Cursor = Cursors.Default
    End Sub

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

    Public Function Capitalize(input As String) As String
        Return Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower())
    End Function
End Module

Module Launch
    Private ctrl As Control() = {Form1.pcbClose, Form1.btnStart}

    Public Sub InitForm()
        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub
End Module

Module Login
    Public ctrl As Control() = {Form2.pcbClose1, Form2.pcbLogShowPass, Form2.btnLogin}

    Private pnl As Panel() = {Form2.pnlLogin, Form2.pnlRegister, Form2.pnlTnC, Form2.pnlPP, Form2.pnlForgot, Form2.pnlFor1, Form2.pnlFor2, Form2.pnlFor3}
    Private txtBox As TextBox() = {Form2.txtLogUser, Form2.txtLogPass}
    Private text As String() = {"Username", "Password"}

    Private showPass As Boolean = False
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitForm()
        ResetForm()

        For Each e As Control In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        For i As Integer = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        For Each txt As TextBox In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next

        txtBox(1).PasswordChar = ControlChars.NullChar

        ToggleLogin()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White

        If text(i) = "Password" AndAlso Not showPass Then
            txt.PasswordChar = "•"c
        End If
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray

        If text(i) = "Password" Then
            txt.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Public Sub ToggleShowPass(txt As TextBox, pcb As PictureBox)
        showPass = Not showPass

        Dim mask = If(showPass, ControlChars.NullChar, "•"c)
        txt.PasswordChar = If(txt.Text = "Password", ControlChars.NullChar, mask)

        pcb.Image = If(showPass, icon(1), icon(0))
    End Sub

    Public Sub ToggleLogin()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Function IsAccValid() As Boolean
        For Each txt As TextBox In txtBox
            If String.IsNullOrWhiteSpace(txt.Text) OrElse text.Contains(txt.Text) Then
                Return False
            End If
        Next

        Return True
    End Function
End Module

Module Register
    Public ctrl As Control() = {Form2.pcbClose2, Form2.pcbRegShowPass, Form2.pcbTnCBack, Form2.pcbPPBack, Form2.btnRegister}

    Private pnl As Panel() = {Form2.pnlLogin, Form2.pnlRegister, Form2.pnlTnC, Form2.pnlPP, Form2.pnlForgot, Form2.pnlFor1, Form2.pnlFor2, Form2.pnlFor3}
    Private txtBox As TextBox() = {Form2.txtRegUser, Form2.txtRegEmail, Form2.txtRegPass, Form2.txtRegConPass}
    Private text As String() = {"Username", "Email", "Password", "Confirm Password"}

    Private showPass As Boolean = False
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitForm()
        ResetForm()

        For Each e As Control In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        For i As Integer = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        For Each txt As TextBox In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next

        For i As Integer = 2 To 3
            txtBox(i).PasswordChar = ControlChars.NullChar

        Next

        ToggleRegister()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White

        If (text(i) = "Password" OrElse text(i) = "Confirm Password") AndAlso Not showPass Then
            txt.PasswordChar = "•"c
        End If
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray

        If text(i) = "Password" OrElse text(i) = "Confirm Password" Then
            txt.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Public Sub ToggleShowPass(txt As TextBox, txt2 As TextBox, pcb As PictureBox)
        showPass = Not showPass

        Dim mask = If(showPass, ControlChars.NullChar, "•"c)
        txt.PasswordChar = If(txt.Text = "Password", ControlChars.NullChar, mask)
        txt2.PasswordChar = If(txt2.Text = "Confirm Password", ControlChars.NullChar, mask)

        pcb.Image = If(showPass, icon(1), icon(0))
    End Sub

    Public Sub ToggleRegister()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Sub ToggleTnC()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 2)
        Next
    End Sub

    Public Sub TogglePP()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 3)
        Next
    End Sub

    Public Function IsAccValid() As Boolean
        For Each txt As TextBox In txtBox
            If String.IsNullOrWhiteSpace(txt.Text) OrElse text.Contains(txt.Text) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function IsAgree(chk As CheckBox) As Boolean
        Return chk.Checked
    End Function
End Module

Module Forgot
    Public ctrl As Control() = {Form2.pcbClose3, Form2.btnSend, Form2.pcbClose4, Form2.btnVerify, Form2.pcbClose5, Form2.pcbForShowPass, Form2.btnReset}

    Private pnl As Panel() = {Form2.pnlLogin, Form2.pnlRegister, Form2.pnlTnC, Form2.pnlPP, Form2.pnlForgot, Form2.pnlFor1, Form2.pnlFor2, Form2.pnlFor3}
    Private txtBox As TextBox() = {Form2.txtForEmail, Form2.txtForCode, Form2.txtForPass, Form2.txtForConPass}
    Private text As String() = {"Email", "One-Time Password", "New Password", "Confirm New Password"}

    Private showPass As Boolean = False
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitForm()
        ResetForm()

        For Each e As Control In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        For i As Integer = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        For Each txt As TextBox In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next

        For i As Integer = 2 To 3
            txtBox(i).PasswordChar = ControlChars.NullChar

        Next

        ToggleForEmail()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White

        If (text(i) = "New Password" OrElse text(i) = "Confirm New Password") AndAlso Not showPass Then
            txt.PasswordChar = "•"c
        End If
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray

        If text(i) = "New Password" OrElse text(i) = "Confirm New Password" Then
            txt.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Public Sub ToggleShowPass(txt As TextBox, txt2 As TextBox, pcb As PictureBox)
        showPass = Not showPass

        Dim mask = If(showPass, ControlChars.NullChar, "•"c)
        txt.PasswordChar = If(txt.Text = "New Password", ControlChars.NullChar, mask)
        txt2.PasswordChar = If(txt2.Text = "Confirm New Password", ControlChars.NullChar, mask)

        pcb.Image = If(showPass, icon(1), icon(0))
    End Sub

    Public Sub ToggleForEmail()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 4 Or i = 5)
        Next
    End Sub

    Public Sub ToggleForCode()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 4 Or i = 6)
        Next
    End Sub

    Public Sub ToggleForPass()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 4 Or i = 7)
        Next
    End Sub

    Public Function IsEmailValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(0).Text) OrElse text.Contains(txtBox(0).Text) Then
            Return False
        End If

        Return True
    End Function

    Public Function IsCodeValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(1).Text) OrElse text.Contains(txtBox(1).Text) Then
            Return False
        End If

        Return True
    End Function

    Public Function IsPassValid() As Boolean
        For i As Integer = 2 To 3
            If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text.Contains(txtBox(i).Text) Then
                Return False
            End If
        Next

        Return True
    End Function
End Module

Module Verify
    Private ctrl As Control() = {Form3.pcbClose, Form3.btnSkip, Form3.btnVerifyNow, Form3.pcbShowEmail, Form3.btnCancel, Form3.btnVerifyCode}

    Private pnl As Panel() = {Form3.pnlVerify1, Form3.pnlVerify2}
    Private txtBox As TextBox() = {Form3.txtCode}
    Private text As String() = {"One-Time Password"}

    Private showMail As Boolean = False
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitForm()
        ResetForm()

        For Each e As Control In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        Form3.lblEmail.Text = MaskMail(UserLog.curEmail)

        For i As Integer = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        For Each txt As TextBox In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next

        ToggleNotVerify()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray
    End Sub

    Public Sub ToggleShowMail(lbl As Label, pcb As PictureBox)
        showMail = Not showMail

        lbl.Text = If(showMail, UserLog.curEmail, UI.MaskMail(UserLog.curEmail))
        pcb.Image = If(showMail, icon(1), icon(0))
    End Sub

    Public Sub ToggleNotVerify()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Sub ToggleVerify()
        For i As Integer = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Function IsCodeValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(0).Text) OrElse text.Contains(txtBox(0).Text) Then
            Return False
        End If

        Return True
    End Function
End Module

Module Dashboard
    Private ctrl As Control() = {Form4.pcbLogo, Form4.lblTitle, Form4.pcbClose, Form4.pnlNavDash, Form4.pcbNavDash, Form4.lblNavDash, Form4.btnAddRecipe, Form4.btnSetPref, Form4.btnVerify, Form4.pnlNavRecipe, Form4.pcbNavRecipe, Form4.lblNavRecipe, Form4.pnlNavPlan, Form4.pcbNavPlan, Form4.lblNavPlan, Form4.btnAddMeal, Form4.btnEditMeal, Form4.btnDeleteMeal, Form4.pnlNavList, Form4.pcbNavList, Form4.lblNavList, Form4.btnListLoad, Form4.btnListClear, Form4.pnlNavSet, Form4.pcbNavSet, Form4.lblNavSet, Form4.btnUpdate, Form4.btnChange, Form4.btnDelete, Form4.pnlNavProf, Form4.pcbNavProf, Form4.lblNavProf, Form4.pcbProfShowMail, Form4.pnlNavLog, Form4.pcbNavLog, Form4.lblNavLog}

    Private pnlNav As Panel() = {Form4.pnlNavDash, Form4.pnlNavRecipe, Form4.pnlNavPlan, Form4.pnlNavList, Form4.pnlNavSet, Form4.pnlNavProf}
    Private pnlScreen As Panel() = {Form4.pnlDashboard, Form4.pnlRecipe, Form4.pnlPlanner, Form4.pnlList, Form4.pnlSettings, Form4.pnlProfile}

    Private lbl As Label() = {Form4.lblUser, Form4.lblTag}

    Private pnlDash As Panel() = {Form4.pnlNotifPref, Form4.pnlNotifEmail, Form4.pnlDash}
    Private btnDash As Button() = {Form4.btnAddRecipe}

    Private tblPlan As TableLayoutPanel = Form4.tblPlan
    Private tblList As TableLayoutPanel = Form4.tblList
    Private tblProf As TableLayoutPanel() = {Form4.tblProfAccInfo, Form4.tblProfUserPref}

    Private txtBox As TextBox = Form4.txtListRecipe
    Private text As String = "Recipe Name"

    Private showMail As Boolean = False
    Private pcb As PictureBox = Form4.pcbProfShowMail
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitForm()
        ResetForm()

        For Each e As Control In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        ToggleDash()

        lbl(0).Text = $"Hello, {UserLog.curUser}! 👋"

        txtBox.Text = text
        txtBox.ForeColor = Color.DarkGray


        AddHandler txtBox.GotFocus, AddressOf GotFocus
        AddHandler txtBox.LostFocus, AddressOf LostFocus

        UpdateUI()

        LoadFilteredRecipePanels(pnlDash(2))
        LoadRecipePanels(pnlScreen(1))
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)

        If txt.Text <> text Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text
        txt.ForeColor = Color.DarkGray
    End Sub

    Public Sub ToggleShowMail()
        showMail = Not showMail
        lbl(2).Text = If(showMail, UserLog.curEmail, UI.MaskMail(UserLog.curEmail))
        pcb.Image = If(showMail, icon(1), icon(0))
    End Sub

    Public Function IsInputValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox.Text) OrElse text.Contains(txtBox.Text) Then
            Return False
        End If

        Return True
    End Function

    Public Sub ToggleDash()
        For i As Integer = 0 To pnlScreen.Length - 1
            pnlNav(i).BackColor = If(i = 0, Color.FromArgb(36, 48, 77), Color.FromArgb(28, 38, 58))
            pnlScreen(i).Visible = (i = 0)
            lbl(0).Visible = True
            lbl(1).Visible = True
            btnDash(0).Visible = True
        Next
    End Sub

    Public Property showNoticePref As Boolean
    Public Property showNoticeEmail As Boolean

    Private Sub ToggleNoticePref()
        showNoticePref = Not UserLog.isCurPrefSet
        pnlDash(0).Visible = showNoticePref
    End Sub

    Private Sub ToggleNoticeEmail()
        showNoticeEmail = Not UserLog.isCurEmailVer
        pnlDash(1).Visible = showNoticeEmail
    End Sub

    Public Sub UpdateUI()
        Database.FetchData(UserLog.curUser)

        ToggleNoticePref()
        ToggleNoticeEmail()

        Select Case True
            Case Not showNoticePref AndAlso showNoticeEmail
                pnlDash(1).Location = New Point(26, 0)
            Case showNoticePref AndAlso Not showNoticeEmail

            Case Not showNoticePref AndAlso Not showNoticeEmail
                pnlDash(2).Location = New Point(0, 0)
                pnlDash(2).Size = New Size(1250, 701)
        End Select

        AddMealPlan(tblPlan)
        AddGroceryList(tblList)

        ProfAddAccInfo(tblProf(0))
        ProfAddUserPref(tblProf(1))
    End Sub

    Private Function GetSizeCategory(size As String) As String
        Select Case size
            Case "Small (1-3 pax)"
                Return "Small"
            Case "Medium (4-7 pax)"
                Return "Medium"
            Case "Big (8+ pax)"
                Return "Big"
        End Select
    End Function


    Private Function MultiplyQuantity(qty As String, factor As Double) As String
        If qty.Contains("Based On User's Preference") Then
            Return qty
        End If

        Dim match = System.Text.RegularExpressions.Regex.Match(qty, "^\s*(\d+(\.\d+)?)\s*(.*)$")
        If match.Success Then
            Dim numPart As String = match.Groups(1).Value
            Dim unitPart As String = match.Groups(3).Value

            Dim numberValue As Double
            If Double.TryParse(numPart, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, numberValue) Then
                Dim newValue As Double = numberValue * factor
                Dim formattedValue As String = If(newValue = Math.Floor(newValue),
                newValue.ToString("F0", Globalization.CultureInfo.InvariantCulture),
                newValue.ToString("F2", Globalization.CultureInfo.InvariantCulture))
                Return formattedValue & If(String.IsNullOrWhiteSpace(unitPart), "", " " & unitPart)
            End If
        End If

        Return qty
    End Function

    Private Function ArraysIntersect(arr1 As String(), arr2 As String()) As Boolean
        If arr1 Is Nothing OrElse arr2 Is Nothing Then Return False
        Return arr1.Any(Function(a) arr2.Any(Function(b) a.Trim().ToLower() = b.Trim().ToLower()))
    End Function


    Public Sub LoadFilteredRecipePanels(pnl As Panel)
        pnl.Controls.Clear()

        Dim recipes = Database.LoadRecipe

        Dim xOffset As Integer = 26
        Dim yOffset As Integer = 0

        Dim pnlWidth As Integer = 1199
        Dim yGap As Integer = 25

        For Each recipe In recipes
            Dim mealMatch As Boolean = ArraysIntersect(recipe.MealType, UserLog.curMealType)
            Dim cuisineMatch As Boolean = ArraysIntersect(recipe.CuisineType, UserLog.curCuisineType)

            If mealMatch AndAlso cuisineMatch Then
                Dim sizeMatch = (GetSizeCategory(recipe.ServingSize) = GetSizeCategory(UserLog.curFamSize))

                Dim adjustedRecipe As New Recipe With {
                    .Name = recipe.Name,
                    .ServingSize = UserLog.curFamSize,
                    .TotalTime = recipe.TotalTime,
                    .Description = recipe.Description,
                    .Instructions = recipe.Instructions,
                    .ScalingFactor = recipe.ScalingFactor,
                    .MealType = recipe.MealType,
                    .CuisineType = recipe.CuisineType,
                    .IsDeletable = recipe.IsDeletable,
                    .Ingredients = New List(Of RecipeIngredients)
                }

                For Each ing In recipe.Ingredients
                    Dim adjustedQuantity As String = ing.Quantity
                    If Not sizeMatch AndAlso recipe.ScalingFactor > 0 Then
                        adjustedQuantity = MultiplyQuantity(ing.Quantity, recipe.ScalingFactor)
                    End If
                    adjustedRecipe.Ingredients.Add(New RecipeIngredients(ing.Name, adjustedQuantity))
                Next

                Dim pnlRecipe As New Panel With {
                    .Width = pnlWidth,
                    .BackColor = Color.FromArgb(28, 38, 58),
                    .BorderStyle = BorderStyle.None,
                    .Location = New Point(xOffset, yOffset),
                    .AutoScroll = True,
                    .Padding = New Padding(10)
                }

                Dim currentY As Integer = 10
                currentY = AddRecipeLabels(pnlRecipe, adjustedRecipe, pnlWidth, currentY)

                pnlRecipe.Height = currentY + 10
                pnl.Controls.Add(pnlRecipe)

                yOffset += pnlRecipe.Height + yGap
            End If
        Next

        pnl.AutoScroll = True
    End Sub

    Public Sub ToggleRecipe()
        For i As Integer = 0 To pnlScreen.Length - 1
            pnlNav(i).BackColor = If(i = 1, Color.FromArgb(36, 48, 77), Color.FromArgb(28, 38, 58))
            pnlScreen(i).Visible = (i = 1)
            lbl(0).Visible = True
            lbl(1).Visible = True
            btnDash(0).Visible = True
        Next
    End Sub

    Public Sub LoadRecipePanels(pnl As Panel)
        pnl.Controls.Clear()

        Dim recipes = Database.LoadRecipe

        Dim xOffset As Integer = 26
        Dim yOffset As Integer = 0

        Dim pnlWidth As Integer = 1199
        Dim pnlHeight As Integer = 1000

        Dim yGap As Integer = 25

        For Each recipe In recipes
            Dim pnlRecipe As New Panel With {
            .Width = pnlWidth,
            .BackColor = Color.FromArgb(28, 38, 58),
            .BorderStyle = BorderStyle.None,
            .Location = New Point(xOffset, yOffset),
            .AutoScroll = True,
            .Padding = New Padding(10)
        }

            Dim currentY As Integer = 10
            currentY = AddRecipeLabels(pnlRecipe, recipe, pnlWidth, currentY)

            pnlRecipe.Height = currentY + 10

            pnl.Controls.Add(pnlRecipe)

            yOffset += pnlRecipe.Height + yGap
        Next

        pnl.AutoScroll = True
    End Sub

    Private Function AddRecipeLabels(panel As Panel, recipe As Recipe, panelWidth As Integer, startY As Integer) As Integer
        Dim currentY As Integer = startY
        Dim textColor As Color = Color.FromArgb(235, 235, 245)

        Dim AddLabelBold = Sub(text As String)
                               Dim lbl As New Label()
                               lbl.Text = text
                               lbl.AutoSize = True
                               lbl.Location = New Point(10, currentY)
                               lbl.MaximumSize = New Size(panelWidth - 40, 0)
                               lbl.ForeColor = textColor
                               lbl.Font = New Font("Poppins", 14, FontStyle.Bold)
                               panel.Controls.Add(lbl)
                               currentY += lbl.Height + 4
                           End Sub

        Dim AddLabel = Sub(text As String)
                           Dim lbl As New Label()
                           lbl.Text = text
                           lbl.AutoSize = True
                           lbl.Location = New Point(10, currentY)
                           lbl.MaximumSize = New Size(panelWidth - 40, 0)
                           lbl.ForeColor = textColor
                           lbl.Font = New Font("Poppins", 14, FontStyle.Regular)
                           panel.Controls.Add(lbl)
                           currentY += lbl.Height + 4
                       End Sub

        AddLabelBold("Name: " & recipe.Name)
        AddLabel("Serving Size: " & recipe.ServingSize)
        AddLabel("Total Time: " & recipe.TotalTime)
        AddLabel("Description: " & recipe.Description)
        AddLabel("Meal Type: " & String.Join(", ", recipe.MealType))
        AddLabel("Cuisine Type: " & String.Join(", ", recipe.CuisineType))

        AddLabelBold("Ingredients:")
        For Each ing In recipe.Ingredients
            AddLabel("  • " & ing.Name & ": " & ing.Quantity)
        Next

        AddLabelBold("Instructions:")
        For i As Integer = 0 To recipe.Instructions.Length - 1
            AddLabel($"{i + 1}. {recipe.Instructions(i)}")
        Next

        Return currentY
    End Function

    Public Sub TogglePlanner()
        For i As Integer = 0 To pnlScreen.Length - 1
            pnlNav(i).BackColor = If(i = 2, Color.FromArgb(36, 48, 77), Color.FromArgb(28, 38, 58))
            pnlScreen(i).Visible = (i = 2)
            lbl(0).Visible = True
            btnDash(0).Visible = False
        Next
    End Sub

    Private Sub AddMealPlan(tbl As TableLayoutPanel)
        Dim plans = LoadPlan()

        Dim days = New String() {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"}
        Dim meals = New String() {"Breakfast", "Lunch", "Dinner", "Snacks"}

        tbl.Controls.Clear()
        tbl.ColumnCount = 8
        tbl.RowCount = 5
        tbl.ColumnStyles.Clear()
        tbl.RowStyles.Clear()

        For i = 0 To 7
            tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.5F))
        Next

        For i = 0 To 4
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        Next


        If plans Is Nothing OrElse plans.Count = 0 Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
            .Text = "No plan yet",
            .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
            .ForeColor = Color.White,
            .Dock = DockStyle.Fill,
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleCenter
        }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 8)
            Return
        End If

        Dim headerFont As New Font("Poppins", 14, FontStyle.Bold)
        Dim cellFont As New Font("Poppins", 12, FontStyle.Regular)
        Dim white As Color = Color.White

        tbl.Controls.Add(New Label With {
            .Text = "",
            .Dock = DockStyle.Fill
        }, 0, 0)

        For i = 0 To days.Length - 1
            tbl.Controls.Add(New Label With {
            .Text = days(i),
            .Font = headerFont,
            .ForeColor = white,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Dock = DockStyle.Fill
        }, i + 1, 0)
        Next

        For mealRow = 0 To meals.Length - 1
            Dim meal = meals(mealRow)

            ' Add meal type label at start of row
            tbl.Controls.Add(New Label With {
            .Text = meal,
            .Font = headerFont,
            .ForeColor = white,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Dock = DockStyle.Fill
        }, 0, mealRow + 1)

            For dayCol = 0 To days.Length - 1
                Dim day = days(dayCol)

                Dim plan = plans.FirstOrDefault(Function(p) p.Day = day AndAlso p.MealType = meal)
                Dim recipeName As String = If(plan IsNot Nothing, plan.RecipeName, "-")

                tbl.Controls.Add(New Label With {
                    .Text = recipeName,
                    .Font = cellFont,
                    .ForeColor = white,
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Dock = DockStyle.Fill
                }, dayCol + 1, mealRow + 1)
            Next
        Next
    End Sub

    Public Sub ToggleList()
        For i As Integer = 0 To pnlScreen.Length - 1
            pnlNav(i).BackColor = If(i = 3, Color.FromArgb(36, 48, 77), Color.FromArgb(28, 38, 58))
            pnlScreen(i).Visible = (i = 3)
            lbl(0).Visible = True
            btnDash(0).Visible = False
        Next
    End Sub

    Private Sub AddGroceryList(tbl As TableLayoutPanel)
        Dim list = Loadlist()

        tbl.Controls.Clear()
        tbl.ColumnCount = 3
        tbl.RowCount = 1
        tbl.ColumnStyles.Clear()
        tbl.RowStyles.Clear()
        tbl.AutoScroll = True

        For i = 0 To 2
            tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        Next

        tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        If list Is Nothing OrElse list.Count = 0 Then
            Dim lblNoData As New Label() With {
            .Text = "No grocery list yet",
            .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
            .ForeColor = Color.White,
            .Dock = DockStyle.Fill,
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleCenter
        }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 3)
            Return
        End If

        Dim headerFont As New Font("Poppins", 14, FontStyle.Bold)
        Dim cellFont As New Font("Poppins", 12, FontStyle.Regular)
        Dim white As Color = Color.White

        tbl.Controls.Add(New Label With {
        .Text = "Recipe Name",
        .Font = headerFont,
        .ForeColor = white,
        .TextAlign = ContentAlignment.MiddleCenter,
        .Dock = DockStyle.Fill,
        .AutoSize = True
    }, 0, 0)

        tbl.Controls.Add(New Label With {
        .Text = "Ingredient",
        .Font = headerFont,
        .ForeColor = white,
        .TextAlign = ContentAlignment.MiddleCenter,
        .Dock = DockStyle.Fill,
        .AutoSize = True
    }, 1, 0)

        tbl.Controls.Add(New Label With {
        .Text = "Quantity",
        .Font = headerFont,
        .ForeColor = white,
        .TextAlign = ContentAlignment.MiddleCenter,
        .Dock = DockStyle.Fill,
        .AutoSize = True
    }, 2, 0)

        Dim currentRow As Integer = 1

        For Each grocery In list
            If grocery.Ingredients Is Nothing OrElse grocery.Ingredients.Count = 0 Then
                tbl.RowCount += 1
                tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))

                tbl.Controls.Add(New Label With {
                .Text = grocery.RecipeName,
                .Font = cellFont,
                .ForeColor = white,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Dock = DockStyle.Fill,
                .AutoSize = True
            }, 0, currentRow)

                tbl.Controls.Add(New Label With {
                .Text = "(No ingredients)",
                .Font = cellFont,
                .ForeColor = Color.Gray,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Dock = DockStyle.Fill,
                .AutoSize = True
            }, 1, currentRow)

                tbl.Controls.Add(New Label With {
                .Text = "",
                .Dock = DockStyle.Fill,
                .AutoSize = True
            }, 2, currentRow)

                currentRow += 1
            Else
                Dim firstIngredient As Boolean = True

                For Each ingredient In grocery.Ingredients
                    tbl.RowCount += 1
                    tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))

                    tbl.Controls.Add(New Label With {
                    .Text = If(firstIngredient, grocery.RecipeName, ""),
                    .Font = cellFont,
                    .ForeColor = white,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Dock = DockStyle.Fill,
                    .AutoSize = True
                }, 0, currentRow)

                    tbl.Controls.Add(New Label With {
                    .Text = ingredient.Name,
                    .Font = cellFont,
                    .ForeColor = white,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Dock = DockStyle.Fill,
                    .AutoSize = True
                }, 1, currentRow)

                    tbl.Controls.Add(New Label With {
                    .Text = ingredient.Quantity,
                    .Font = cellFont,
                    .ForeColor = white,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Dock = DockStyle.Fill,
                    .AutoSize = True
                }, 2, currentRow)

                    firstIngredient = False
                    currentRow += 1
                Next
            End If
        Next
    End Sub

    Public Sub ToggleSettings()
        For i As Integer = 0 To pnlScreen.Length - 1
            pnlNav(i).BackColor = If(i = 4, Color.FromArgb(36, 48, 77), Color.FromArgb(28, 38, 58))
            pnlScreen(i).Visible = (i = 4)
            lbl(0).Visible = True
            btnDash(0).Visible = False
        Next
    End Sub

    Public Sub ToggleProfile()
        For i As Integer = 0 To pnlScreen.Length - 1
            pnlNav(i).BackColor = If(i = 5, Color.FromArgb(36, 48, 77), Color.FromArgb(28, 38, 58))
            pnlScreen(i).Visible = (i = 5)
            lbl(0).Visible = True
            btnDash(0).Visible = False
        Next
    End Sub

    Private Sub ProfAddAccInfo(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim info As New Dictionary(Of String, String) From {
            {"Username", UserLog.curUser},
            {"Email", UI.MaskMail(UserLog.curEmail)}
        }

        For Each kvp In info
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblKey As New Label() With {
                .Text = kvp.Key,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            Dim lblValue As New Label() With {
                .Text = kvp.Value,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            If kvp.Key = "Email" Then
                Dim lblList As New List(Of Label)(lbl)
                lblList.Add(lblValue)
                lbl = lblList.ToArray
            End If

            tbl.Controls.Add(lblKey, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblValue, 1, tbl.RowCount - 1)
        Next
    End Sub

    Private Sub ProfAddUserPref(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim info As New Dictionary(Of String, String) From {
            {"Family Size", UserLog.curFamSize},
            {"Meal Type", String.Join(", ", UserLog.curMealType)},
            {"Cuisine Type", String.Join(", ", UserLog.curCuisineType)}
        }

        Dim hasData As Boolean = UserLog.isCurPrefSet

        If Not hasData Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
                .Text = "No data yet",
                .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 2)
            Return
        End If

        For Each kvp In info
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblKey As New Label() With {
                .Text = kvp.Key,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            Dim lblValue As New Label() With {
                .Text = kvp.Value,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            tbl.Controls.Add(lblKey, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblValue, 1, tbl.RowCount - 1)
        Next
    End Sub
End Module

Module SetPref
    Private ctrl As Control() = {Form5.pcbBack, Form5.pcbClose, Form5.rdbSmall, Form5.rdbMedium, Form5.rdbBig, Form5.chkBFast, Form5.chkLunch, Form5.chkDinner, Form5.chkSnacks, Form5.chkFilo, Form5.chkChn, Form5.chkAme, Form5.chkIta, Form5.btnSave}

    Private rdb As RadioButton() = {Form5.rdbSmall, Form5.rdbMedium, Form5.rdbBig}
    Private chk As CheckBox() = {Form5.chkBFast, Form5.chkLunch, Form5.chkDinner, Form5.chkSnacks, Form5.chkFilo, Form5.chkChn, Form5.chkAme, Form5.chkIta}

    Public Sub InitForm()
        ResetForm()

        For Each e As Control In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        For Each rad As RadioButton In rdb
            rad.Checked = False
        Next

        For Each che As CheckBox In chk
            che.Checked = False
        Next
    End Sub

    Public Function IsSizeValid() As Boolean
        Return rdb.Any(Function(rb) rb.Checked)
    End Function

    Public Function IsMealValid() As Boolean
        For i As Integer = 0 To 3
            If chk(i).Checked Then Return True
        Next
        Return False
    End Function

    Public Function IsCuisineValid() As Boolean
        For i As Integer = 4 To 7
            If chk(i).Checked Then Return True
        Next
        Return False
    End Function

    Public Function GetFamSize() As String
        For Each rad As RadioButton In rdb
            If rad.Checked Then
                Return rad.Text
            End If
        Next
    End Function

    Public Function GetMealType() As String()
        Dim selected As New List(Of String)

        For i As Integer = 0 To 3
            If chk(i).Checked Then
                selected.Add(chk(i).Text)
            End If
        Next

        Return selected.ToArray()
    End Function

    Public Function GetCuisineType() As String()
        Dim selected As New List(Of String)

        For i As Integer = 4 To 7
            If chk(i).Checked Then
                selected.Add(chk(i).Text)
            End If
        Next

        Return selected.ToArray()
    End Function
End Module

Module AddRecipe
    Private ctrl As Control() = {Form6.pcbBack, Form6.pcbClose, Form6.btnAdd, Form6.btnDelete, Form6.btnSave}

    Private txtBox As TextBox() = {Form6.txtName, Form6.txtSize, Form6.txtTime, Form6.txtIngredient, Form6.txtQuantity}
    Private text1 As String() = {"Recipe Name", "Serving Size", "Total Preparation Time (in minutes)", "Ingredient Name", "Quantity"}

    Private rchBox As RichTextBox() = {Form6.rchDescrip, Form6.rchInstructions}
    Private text2 As String() = {"Recipe Description", "Recipe Instructions"}

    Private chk As CheckBox() = {Form6.chkBFast, Form6.chkLunch, Form6.chkDinner, Form6.chkSnacks, Form6.chkFilo, Form6.chkChn, Form6.chkAme, Form6.chkIta}

    Public Sub InitForm()
        ResetForm()

        For Each e As Control In ctrl
            AddHandler e.MouseEnter, AddressOf UI.HoverEnter
            AddHandler e.MouseLeave, AddressOf UI.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        For i As Integer = 0 To txtBox.Length - 1
            txtBox(i).Text = text1(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        For Each txt As TextBox In txtBox
            AddHandler txt.GotFocus, AddressOf TextGotFocus
            AddHandler txt.LostFocus, AddressOf TextLostFocus
        Next

        For i As Integer = 0 To rchBox.Length - 1
            rchBox(i).Text = text2(i)
            rchBox(i).ForeColor = Color.DarkGray
        Next

        For Each rch As RichTextBox In rchBox
            AddHandler rch.GotFocus, AddressOf RichtGotFocus
            AddHandler rch.LostFocus, AddressOf RichLostFocus
        Next

        txtBox(1).Text = UserLog.curFamSize
        txtBox(1).ForeColor = Color.White

        Form6.lstIngredient.Items.Clear()
    End Sub

    Private Sub TextGotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text1(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White
    End Sub

    Private Sub TextLostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text1(i)
        txt.ForeColor = Color.DarkGray
    End Sub

    Private Sub RichtGotFocus(sender As Object, e As EventArgs)
        Dim rch As RichTextBox = DirectCast(sender, RichTextBox)
        Dim i As Integer = Array.IndexOf(rchBox, rch)

        If rch.Text <> text2(i) Then Exit Sub

        rch.Clear()
        rch.ForeColor = Color.White
    End Sub

    Private Sub RichLostFocus(sender As Object, e As EventArgs)
        Dim rch As RichTextBox = DirectCast(sender, RichTextBox)
        Dim i As Integer = Array.IndexOf(rchBox, rch)

        If Not String.IsNullOrWhiteSpace(rch.Text) Then Exit Sub

        rch.Text = text2(i)
        rch.ForeColor = Color.DarkGray
    End Sub

    Public Function IsIngredientValid() As Boolean
        For i As Integer = 3 To 4
            If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text1.Contains(txtBox(i).Text) Then
                Return False
            End If
        Next
        Return True
    End Function

    Public Function IsMealValid() As Boolean
        For i As Integer = 0 To 3
            If chk(i).Checked Then Return True
        Next
        Return False
    End Function

    Public Function IsCuisineValid() As Boolean
        For i As Integer = 4 To 7
            If chk(i).Checked Then Return True
        Next
        Return False
    End Function

    Public Function IsInputValid() As Boolean
        For i As Integer = 0 To txtBox.Length - 1
            If i <> 3 AndAlso i <> 4 Then
                If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text1.Contains(txtBox(i).Text) Then
                    Return False
                End If
            End If
        Next
        Return True

        For Each rch As RichTextBox In rchBox
            If String.IsNullOrWhiteSpace(rch.Text) OrElse text2.Contains(rch.Text) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function GetMealType() As String()
        Dim selected As New List(Of String)

        For i As Integer = 0 To 3
            If chk(i).Checked Then
                selected.Add(chk(i).Text)
            End If
        Next

        Return selected.ToArray()
    End Function

    Public Function GetCuisineType() As String()
        Dim selected As New List(Of String)

        For i As Integer = 4 To 7
            If chk(i).Checked Then
                selected.Add(chk(i).Text)
            End If
        Next

        Return selected.ToArray()
    End Function
End Module

Public Class UserProfile
    Public Property Username As String
    Public Property IsPrefSet As Boolean
    Public Property UserPref As UserPref

    Public Sub New(user As String, Optional isPrefSet As Boolean = False)
        Me.Username = user
        Me.IsPrefSet = isPrefSet
        Me.UserPref = New UserPref("", New String() {}, New String() {})
    End Sub

    Public Sub New()
        Me.UserPref = New UserPref("", New String() {}, New String() {})
    End Sub
End Class

Public Class UserPref
    Public Property FamilySize As String
    Public Property MealType As String()
    Public Property CuisineType As String()

    Public Sub New(famSize As String, mealType As String(), cuisineType As String())
        Me.FamilySize = famSize
        Me.MealType = mealType
        Me.CuisineType = cuisineType
    End Sub

    Public Sub New()
        Me.FamilySize = ""
        Me.MealType = New String() {}
        Me.CuisineType = New String() {}
    End Sub
End Class

Public Class Recipe
    Public Property Name As String
    Public Property ServingSize As String
    Public Property TotalTime As String
    Public Property Description As String
    Public Property Ingredients As List(Of RecipeIngredients)
    Public Property Instructions As String()
    Public Property ScalingFactor As Double
    Public Property MealType As String()
    Public Property CuisineType As String()
    Public Property IsDeletable As Boolean

    Public Sub New(name As String, size As String, time As String, descrip As String, ingredients As List(Of RecipeIngredients), instruc As String(), factor As Double, meal As String(), cuisine As String(), Optional isDeletable As Boolean = False)
        Me.Name = name
        Me.ServingSize = size
        Me.TotalTime = time
        Me.Description = descrip
        Me.Ingredients = ingredients
        Me.Instructions = instruc
        Me.ScalingFactor = factor
        Me.MealType = meal
        Me.CuisineType = cuisine
        Me.IsDeletable = isDeletable
    End Sub

    Public Sub New()
        Ingredients = New List(Of RecipeIngredients)()
        Instructions = New String() {}
    End Sub
End Class

Public Class RecipeIngredients
    Public Property Name As String
    Public Property Quantity As String

    Public Sub New(name As String, quantity As String)
        Me.Name = name
        Me.Quantity = quantity
    End Sub

    Public Sub New()
    End Sub
End Class

Public Class MealPlan
    Public Property Day As String
    Public Property MealType As String
    Public Property RecipeName As String

    Public Sub New(day As String, type As String, name As String)
        Me.Day = day
        Me.MealType = type
        Me.RecipeName = name
    End Sub

    Public Sub New()

    End Sub
End Class

Public Class GroceryList
    Public Property RecipeName As String
    Public Property Ingredients As List(Of RecipeIngredients)

    Public Sub New(recipeName As String, ingredients As List(Of RecipeIngredients))
        Me.RecipeName = recipeName
        Me.Ingredients = ingredients
    End Sub

    Public Sub New()
        Ingredients = New List(Of RecipeIngredients)()
    End Sub
End Class

Module Database
    Private accPath As String = "user_data.json"
    Private recipePath As String = "recipe_list.json"
    Private plannerPath As String = "meal_planner.json"
    Private listPath As String = "grocery_list.json"
    Private jsonOpt As New JsonSerializerOptions With {.WriteIndented = True}

    Private Sub CreateAccFile()
        If Not File.Exists(accPath) OrElse New FileInfo(accPath).Length = 0 Then
            File.WriteAllText(accPath, "[]")
        End If
    End Sub

    Private Function LoadUsers() As List(Of UserProfile)
        CreateAccFile()

        Return JsonSerializer.Deserialize(Of List(Of UserProfile))(File.ReadAllText(accPath), jsonOpt)
    End Function

    Private Sub SaveUser(users As List(Of UserProfile))
        File.WriteAllText(accPath, JsonSerializer.Serialize(users, jsonOpt))
    End Sub

    Public Function GetUserInfo(user As String) As UserProfile
        Dim users = LoadUsers()

        Return users.FirstOrDefault(Function(u) u.Username.Equals(user, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Sub FetchData(user As String)
        Dim users = LoadUsers()

        Dim userToFetch = users.FirstOrDefault(Function(u) u.Username.Equals(user, StringComparison.OrdinalIgnoreCase))

        UserLog.isCurPrefSet = userToFetch.IsPrefSet
        UserLog.curFamSize = userToFetch.UserPref.FamilySize
        UserLog.curMealType = userToFetch.UserPref.MealType
        UserLog.curCuisineType = userToFetch.UserPref.CuisineType
    End Sub

    Public Sub AddNewUser(newUser As UserProfile)
        Dim users = LoadUsers()

        users.Add(newUser)

        SaveUser(users)
    End Sub

    Public Sub SetUserPref(user As String, famSize As String, mealType As String(), cuisineType As String())
        Dim users = LoadUsers()

        Dim userToSet = users.FirstOrDefault(Function(u) u.Username.Equals(user, StringComparison.OrdinalIgnoreCase))

        userToSet.IsPrefSet = True
        userToSet.UserPref = New UserPref(famSize, mealType, cuisineType)

        SaveUser(users)
    End Sub

    Public Sub DeleteUser(user As String)
        Dim users = LoadUsers()

        Dim userToRemove = users.FirstOrDefault(Function(u) u.Username.Equals(user, StringComparison.OrdinalIgnoreCase))

        users.Remove(userToRemove)
        SaveUser(users)
    End Sub

    Private Sub CreateRecipeFile()
        If Not File.Exists(recipePath) OrElse New FileInfo(recipePath).Length = 0 Then
            File.WriteAllText(recipePath, "[]")
        End If
    End Sub

    Public Function LoadRecipe() As List(Of Recipe)
        CreateRecipeFile()

        Return JsonSerializer.Deserialize(Of List(Of Recipe))(File.ReadAllText(recipePath), jsonOpt)
    End Function

    Private Sub SaveRecipe(recipe As List(Of Recipe))
        File.WriteAllText(recipePath, JsonSerializer.Serialize(recipe, jsonOpt))
    End Sub

    Public Sub AddNewRecipe(newRecipe As Recipe)
        Dim recipes = LoadRecipe()

        recipes.Add(newRecipe)

        SaveRecipe(recipes)
    End Sub

    Public Sub EditRecipe(name As String, updatedRecipe As Recipe)
        Dim recipes = LoadRecipe()

        Dim recipeToEdit = recipes.FirstOrDefault(Function(r) r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))

        recipes.Remove(recipeToEdit)
        recipes.Add(updatedRecipe)

        SaveRecipe(recipes)
    End Sub

    Public Sub DeleteRecipe(name As String)
        Dim recipes = LoadRecipe()

        Dim recipeToDelete = recipes.FirstOrDefault(Function(r) r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))

        If recipeToDelete Is Nothing Then
            MessageBox.Show("Recipe not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not recipeToDelete.IsDeletable Then
            MessageBox.Show("This recipe cannot be deleted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        recipes.Remove(recipeToDelete)
        SaveRecipe(recipes)
    End Sub

    Public Function IsRecipeNameTaken(name As String) As Boolean
        Dim recipes = LoadRecipe()

        Return recipes.Any(Function(r) r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Function GetFactor(size) As Double
        Select Case size
            Case "Small (1-3 pax)"
                Return 0.5
            Case "Medium (4-7 pax)"
                Return 1.0
            Case "Big (8+ pax)"
                Return 1.5
        End Select
    End Function

    Public Function IsRecNameValid(name As String) As Boolean
        Dim recipes = LoadRecipe()

        Dim recipeFound = recipes.Any(Function(r) r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))

        Return recipeFound
    End Function

    Private Sub CreatePlanFile()
        If Not File.Exists(plannerPath) OrElse New FileInfo(plannerPath).Length = 0 Then
            File.WriteAllText(plannerPath, "[]")
        End If
    End Sub

    Public Function LoadPlan() As List(Of MealPlan)
        CreatePlanFile()

        Return JsonSerializer.Deserialize(Of List(Of MealPlan))(File.ReadAllText(plannerPath), jsonOpt)
    End Function

    Public Sub SavePlan(planList As List(Of MealPlan))
        File.WriteAllText(plannerPath, JsonSerializer.Serialize(planList, jsonOpt))
    End Sub

    Public Sub AddNewPlan(newPlan As MealPlan)
        Dim plans = LoadPlan()

        plans.Add(newPlan)

        SavePlan(plans)
    End Sub

    Public Sub EditPlan(day As String, type As String, newName As String)
        Dim plans = LoadPlan()

        Dim plan = plans.FirstOrDefault(Function(p) p.Day = day AndAlso p.MealType = type)

        If plan IsNot Nothing Then
            plan.RecipeName = newName
            SavePlan(plans)
        End If
    End Sub

    Public Sub DeletePlan(day As String, type As String)
        Dim plans = LoadPlan()

        Dim plan = plans.FirstOrDefault(Function(p) p.Day = day AndAlso p.MealType = type)

        If plan IsNot Nothing Then
            plans.Remove(plan)
            SavePlan(plans)
        End If
    End Sub

    Private Sub CreateListFile()
        If Not File.Exists(listPath) OrElse New FileInfo(listPath).Length = 0 Then
            File.WriteAllText(listPath, "[]")
        End If
    End Sub

    Public Function Loadlist() As List(Of GroceryList)
        CreateListFile()

        Return JsonSerializer.Deserialize(Of List(Of GroceryList))(File.ReadAllText(listPath), jsonOpt)
    End Function

    Private Sub SaveList(list As List(Of GroceryList))
        File.WriteAllText(listPath, JsonSerializer.Serialize(list, jsonOpt))
    End Sub

    Public Function GetIngredientsByRecName(name As String) As GroceryList
        Dim recipes = LoadRecipe()

        Dim recipe = recipes.FirstOrDefault(Function(r) r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))

        If recipe Is Nothing Then Return Nothing

        Return New GroceryList(recipe.Name, recipe.Ingredients)
    End Function

    Public Sub AddNewList(newList As GroceryList)
        Dim list = Loadlist()

        list.Add(newList)

        SaveList(list)
    End Sub

    Public Sub DeleteList()
        File.WriteAllText(listPath, "[]")
    End Sub
End Module