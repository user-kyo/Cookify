Public Class Form5
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        SetPref.InitForm()
    End Sub

    Private Sub pcbBack_Click(sender As Object, e As EventArgs) Handles pcbBack.Click
        Me.Close()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not SetPref.IsSizeValid() Then
            MessageBox.Show("Please select a family size option.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not SetPref.IsMealValid() Then
            MessageBox.Show("Please select at least one meal type.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not SetPref.IsCuisineValid() Then
            MessageBox.Show("Please select at least one cuisine type.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim famSize As String = SetPref.GetFamSize()
        Dim mealType As String() = SetPref.GetMealType()
        Dim cuisineType As String() = SetPref.GetCuisineType()

        Database.SetUserPref(UserLog.curUser, famSize, mealType, cuisineType)
        Database.FetchData(UserLog.curUser)

        MessageBox.Show("Your preferences have been successfully saved!", "Preferences Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)

        SetPref.ResetForm()
        Dashboard.ResetForm()
        Me.Close()
    End Sub
End Class