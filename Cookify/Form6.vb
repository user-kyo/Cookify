Public Class Form6
    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        AddRecipe.InitForm()
    End Sub

    Private Sub pcbBack_Click(sender As Object, e As EventArgs) Handles pcbBack.Click
        Me.Close()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not AddRecipe.IsIngredientValid() Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim name As String = txtIngredient.Text
        Dim qty As String = txtQuantity.Text

        lstIngredient.Items.Add($"{UI.Capitalize(name)} - {UI.Capitalize(qty)}")

        txtIngredient.Clear()
        txtQuantity.Clear()
        txtIngredient.Focus()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim recipeName As String = txtName.Text

        If String.IsNullOrEmpty(recipeName) Then
            MessageBox.Show("Please enter a recipe name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        DeleteRecipe(recipeName)

        MessageBox.Show("Recipe deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        AddRecipe.InitForm()
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not AddRecipe.IsInputValid() Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim name As String = UI.Capitalize(txtName.Text)

        If Database.IsRecipeNameTaken(name) Then
            MessageBox.Show("This recipe name is already taken. Please choose a different name.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim size As String = UI.Capitalize(txtSize.Text)
        Dim time As String = UI.Capitalize(txtTime.Text)
        Dim descrip As String = UI.Capitalize(rchDescrip.Text)

        Dim ingredients As New List(Of RecipeIngredients)
        For Each item As String In lstIngredient.Items
            Dim parts = item.Split("-"c)
            If parts.Length = 2 Then
                ingredients.Add(New RecipeIngredients(parts(0).Trim(), parts(1).Trim()))
            End If
        Next

        If ingredients.Count = 0 Then
            MessageBox.Show("Please add at least one valid ingredient.", "Missing Ingredients", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim rawInstruc As String() = rchInstructions.Lines
        If rawInstruc.Length = 0 OrElse rawInstruc.All(Function(line) String.IsNullOrWhiteSpace(line)) Then
            MessageBox.Show("Please enter at least one instruction step.", "Missing Instructions", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim instruc As String() = rawInstruc.Select(Function(line) UI.Capitalize(line)).ToArray()

        If Not AddRecipe.IsMealValid() Then
            MessageBox.Show("Please select at least one meal type.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not AddRecipe.IsCuisineValid() Then
            MessageBox.Show("Please select at least one cuisine type.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim factor As Double = Database.GetFactor(size)
        Dim mealType As String() = AddRecipe.GetMealType
        Dim cuisineType As String() = AddRecipe.GetCuisineType

        Dim newRecipe As New Recipe(UI.Capitalize(name), size, UI.Capitalize(time), UI.Capitalize(descrip), ingredients, instruc, factor, mealType, cuisineType, True)
        Database.AddNewRecipe(newRecipe)

        MessageBox.Show("Recipe saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Me.Close()
    End Sub
End Class