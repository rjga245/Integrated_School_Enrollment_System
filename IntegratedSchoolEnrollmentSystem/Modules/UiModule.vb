Imports System.Data
Imports MySql.Data.MySqlClient

Public Module UiModule
    Public Sub ConfigureGrid(grid As DataGridView)
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.ReadOnly = True
        grid.MultiSelect = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.BackgroundColor = Color.White
        grid.RowHeadersVisible = False
        RemoveHandler grid.DataBindingComplete, AddressOf Grid_DataBindingComplete
        AddHandler grid.DataBindingComplete, AddressOf Grid_DataBindingComplete
    End Sub

    Public Sub ResetGridSelection(grid As DataGridView)
        If grid Is Nothing Then
            Return
        End If

        grid.ClearSelection()
        grid.CurrentCell = Nothing
    End Sub

    Private Sub Grid_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        Dim grid = TryCast(sender, DataGridView)
        If grid Is Nothing Then
            Return
        End If

        ResetGridSelection(grid)
    End Sub

    Public Sub BindComboBox(combo As ComboBox, query As String, displayMember As String, valueMember As String)
        Dim table = ExecuteDataTable(query)
        combo.DataSource = table
        combo.DisplayMember = displayMember
        combo.ValueMember = valueMember
    End Sub

    Public Sub ShowError(message As String)
        MessageBox.Show(message, "Integrated School Enrollment System", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Sub ShowInfo(message As String)
        MessageBox.Show(message, "Integrated School Enrollment System", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Function ConfirmAction(message As String, Optional title As String = "Integrated School Enrollment System") As Boolean
        Return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

    Public Function TryParseRequiredDecimal(input As String, fieldName As String, ByRef value As Decimal) As Boolean
        If String.IsNullOrWhiteSpace(input) Then
            ShowError($"{fieldName} is required.")
            Return False
        End If

        If Not Decimal.TryParse(input.Trim(), value) Then
            ShowError($"{fieldName} must be a valid number.")
            Return False
        End If

        Return True
    End Function

    Public Function IsValidEmailAddress(input As String) As Boolean
        If String.IsNullOrWhiteSpace(input) Then
            Return False
        End If

        Try
            Dim ignored = New Net.Mail.MailAddress(input.Trim())
            Return True
        Catch
            Return False
        End Try
    End Function

    Public Function IsValidContactNumber(input As String) As Boolean
        If String.IsNullOrWhiteSpace(input) Then
            Return False
        End If

        Dim normalized = input.Trim()

        For Each ch In normalized
            If Not Char.IsDigit(ch) AndAlso ch <> "+"c AndAlso ch <> "-"c AndAlso ch <> " "c AndAlso ch <> "("c AndAlso ch <> ")"c Then
                Return False
            End If
        Next

        Dim digitCount = 0
        For Each ch In normalized
            If Char.IsDigit(ch) Then
                digitCount += 1
            End If
        Next
        Return digitCount >= 7 AndAlso digitCount <= 15
    End Function

    Public Sub ShowDatabaseError(ex As Exception, actionText As String)
        If TypeOf ex Is MySqlException Then
            ShowError($"Database error while trying to {actionText}. Please check the record values and database connection.")
            Return
        End If

        ShowError($"Unable to {actionText}. {ex.Message}")
    End Sub

    Public Sub ShowFormInPanel(hostPanel As Panel, moduleForm As Form)
        moduleForm.TopLevel = False
        moduleForm.FormBorderStyle = FormBorderStyle.None
        moduleForm.Dock = DockStyle.Fill
        moduleForm.StartPosition = FormStartPosition.Manual
        hostPanel.Controls.Clear()
        hostPanel.Controls.Add(moduleForm)
        moduleForm.Show()
    End Sub
End Module
