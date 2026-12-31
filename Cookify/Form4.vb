Public Class Form4
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTitle.Select()
        Dashboard.InitForm()
    End Sub

    Private Sub Logo_Click(sender As Object, e As EventArgs) Handles pcbLogo.Click, lblTitle.Click
        Dashboard.ToggleDash()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub NavDash_Click(sender As Object, e As EventArgs) Handles pnlNavDash.Click, pcbNavDash.Click, lblNavDash.Click
        Dashboard.ToggleDash()
    End Sub

    Private Sub btnSetPref_Click(sender As Object, e As EventArgs) Handles btnSetPref.Click
        Form5.ShowDialog()
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        Form3.ShowDialog()
    End Sub

    Private Sub NavRecipe_Click(sender As Object, e As EventArgs) Handles pnlNavRecipe.Click, pcbNavRecipe.Click, lblNavRecipe.Click
        Dashboard.ToggleRecipe()
    End Sub

    Private Sub NavPlanner_Click(sender As Object, e As EventArgs) Handles pnlNavPlan.Click, pcbNavPlan.Click, lblNavPlan.Click
        Dashboard.TogglePlanner()
    End Sub

    Private Sub btnAddMeal_Click(sender As Object, e As EventArgs) Handles btnAddMeal.Click
        Dim day As String = InputBox("Enter Day (e.g., Monday):")
        If String.IsNullOrWhiteSpace(day) Then
            MessageBox.Show("Day cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim mealType As String = InputBox("Enter Meal Type (e.g., Breakfast, Lunch, Dinner, Snacks):")
        If String.IsNullOrWhiteSpace(mealType) Then
            MessageBox.Show("Meal type cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim recipeName As String = InputBox("Enter Recipe Name:")
        If String.IsNullOrWhiteSpace(recipeName) Then
            MessageBox.Show("Recipe name cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not Database.IsRecNameValid(recipeName) Then
            MessageBox.Show("Recipe not found. Please enter a valid recipe name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim mealPlans As List(Of MealPlan) = LoadPlan()
        Dim newPlan As New MealPlan(day, mealType, recipeName)

        mealPlans.Add(newPlan)
        Database.SavePlan(mealPlans)

        Dashboard.UpdateUI()

        MessageBox.Show("Meal added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnEditMeal_Click(sender As Object, e As EventArgs) Handles btnEditMeal.Click
        Dim mealPlans As List(Of MealPlan) = LoadPlan()

        If mealPlans.Count = 0 Then
            MessageBox.Show("No meal plans available to edit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim day As String = InputBox("Enter the Day of the meal to edit (e.g., Monday):")
        Dim mealType As String = InputBox("Enter the Meal Type to edit (e.g., Breakfast):")

        Dim mealToEdit = mealPlans.FirstOrDefault(Function(m) m.Day.Equals(day, StringComparison.OrdinalIgnoreCase) AndAlso m.MealType.Equals(mealType, StringComparison.OrdinalIgnoreCase))

        If mealToEdit Is Nothing Then
            MessageBox.Show("Meal plan entry not found for the given Day and Meal Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim newRecipeName As String = InputBox($"Enter the new Recipe Name (current: {mealToEdit.RecipeName}):")

        If String.IsNullOrWhiteSpace(newRecipeName) Then
            MessageBox.Show("Recipe name cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not Database.IsRecNameValid(newRecipeName) Then
            MessageBox.Show("Recipe not found. Please enter a valid recipe name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        mealToEdit.RecipeName = newRecipeName

        SavePlan(mealPlans)

        Dashboard.UpdateUI()

        MessageBox.Show("Meal plan updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnDeleteMeal_Click(sender As Object, e As EventArgs) Handles btnDeleteMeal.Click
        Dim mealPlans As List(Of MealPlan) = LoadPlan()

        If mealPlans.Count = 0 Then
            MessageBox.Show("No meal plans available to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim day As String = InputBox("Enter the Day of the meal to delete (e.g., Monday):")
        Dim mealType As String = InputBox("Enter the Meal Type to delete (e.g., Breakfast):")

        Dim mealToDelete = mealPlans.FirstOrDefault(Function(m) m.Day.Equals(day, StringComparison.OrdinalIgnoreCase) AndAlso m.MealType.Equals(mealType, StringComparison.OrdinalIgnoreCase))

        If mealToDelete Is Nothing Then
            MessageBox.Show("Meal plan entry not found for the given Day and Meal Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim result = MessageBox.Show($"Are you sure you want to delete the meal plan for {day} - {mealType}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            mealPlans.Remove(mealToDelete)
            SavePlan(mealPlans)

            Dashboard.UpdateUI()

            MessageBox.Show("Meal plan deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Delete canceled.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub NavList_Click(sender As Object, e As EventArgs) Handles pnlNavList.Click, pcbNavList.Click, lblNavList.Click
        Dashboard.ToggleList()
    End Sub

    Private Sub btnListLoad_Click(sender As Object, e As EventArgs) Handles btnListLoad.Click
        If Not Dashboard.IsInputValid() Then
            MessageBox.Show("Please enter a recipe name.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim name = txtListRecipe.Text

        Dim recipes = LoadRecipe()

        Dim recipe = recipes.FirstOrDefault(Function(r) r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))

        If recipe Is Nothing Then
            MessageBox.Show($"Recipe '{name}' not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim recipToAdd = Database.GetIngredientsByRecName(name)

        Database.AddNewList(recipToAdd)

        Dashboard.UpdateUI()

        MessageBox.Show($"Ingredients for '{name}' added to grocery list.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnListClear_Click(sender As Object, e As EventArgs) Handles btnListClear.Click
        Dim confirm = MessageBox.Show("Are you sure you want to delete all grocery list entries?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirm = DialogResult.Yes Then
            Database.DeleteList()

            Dashboard.UpdateUI()

            MessageBox.Show("Grocery list has been cleared.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub NavSettings_Click(sender As Object, e As EventArgs) Handles pnlNavSet.Click, pcbNavSet.Click, lblNavSet.Click
        Dashboard.ToggleSettings()
    End Sub

    Private Sub Update_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click, lnkUpdatePref.LinkClicked
        Dim handler As New UserHandler()

        If Not handler.IsEmailVerified(UserLog.curEmail) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Form3.ShowDialog()
            Exit Sub
        End If

        SetPref.InitForm()
        Form5.ShowDialog()
    End Sub

    Private Sub btnChange_Click(sender As Object, e As EventArgs) Handles btnChange.Click
        Dim handler As New UserHandler()

        If Not handler.IsEmailVerified(UserLog.curEmail) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Form3.ShowDialog()
            Exit Sub
        End If

        Forgot.InitForm()
        Form2.Show() : Me.Hide()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim handler As New UserHandler()

        If Not handler.IsEmailVerified(UserLog.curEmail) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Form3.ShowDialog()
            Exit Sub
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete your account?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            handler.Delete(UserLog.curUser)

            MessageBox.Show("Account deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dashboard.InitForm()
            Form1.Show() : Me.Hide()
        End If
    End Sub

    Private Sub NavProfile_Click(sender As Object, e As EventArgs) Handles pnlNavProf.Click, pcbNavProf.Click, lblNavProf.Click
        Dashboard.ToggleProfile()
    End Sub

    Private Sub pcbProfShowMail_Click(sender As Object, e As EventArgs) Handles pcbProfShowMail.Click
        Dashboard.ToggleShowMail()
    End Sub

    Private Sub NavLogOut_Click(sender As Object, e As EventArgs) Handles pnlNavLog.Click, pcbNavLog.Click, lblNavLog.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Form1.Show() : Me.Hide()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAddRecipe.Click
        Form6.ShowDialog()
    End Sub
End Class