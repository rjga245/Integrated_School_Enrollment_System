Imports MySql.Data.MySqlClient

Partial Public Class AccountManagementForm
    Private Shared ReadOnly DesktopRoles As String() = {"ADMIN", "REGISTRAR", "CASHIER", "FACULTY"}
    Private currentViewMode As AccountViewMode = AccountViewMode.StaffAccounts

    Private Enum AccountViewMode
        StaffAccounts
        StudentVerification
    End Enum

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub ShowStudentVerificationView()
        currentViewMode = AccountViewMode.StudentVerification
    End Sub

    Private Sub AccountManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PopulateRoleOptions()
        ConfigureViewMode()
        LoadUsers()
    End Sub

    Private Sub LoadUsers()
        Dim query As String

        If currentViewMode = AccountViewMode.StudentVerification Then
            query = "SELECT user_id, username, full_name, email, role, account_status, is_active, created_at FROM users WHERE role = 'STUDENT' ORDER BY CASE account_status WHEN 'PENDING' THEN 0 WHEN 'VERIFIED' THEN 1 ELSE 2 END, user_id DESC;"
        Else
            query = "SELECT user_id, username, full_name, email, role, account_status, is_active, created_at FROM users WHERE role <> 'STUDENT' ORDER BY user_id DESC;"
        End If

        dgvUsers.DataSource = ExecuteDataTable(query)
        ResetGridSelection(dgvUsers)
    End Sub

    Private Sub ConfigureViewMode()
        If currentViewMode = AccountViewMode.StudentVerification Then
            Text = "Student Verification"
            btnNew.Enabled = False
            btnDelete.Enabled = False
            cboRole.Enabled = False
        Else
            Text = "User and Account Management"
            btnNew.Enabled = True
            btnDelete.Enabled = True
            cboRole.Enabled = True
        End If
    End Sub

    Private Sub dgvUsers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsers.SelectionChanged
        If dgvUsers.CurrentRow Is Nothing Then Return
        txtUserId.Text = dgvUsers.CurrentRow.Cells("user_id").Value.ToString()
        txtUsername.Text = dgvUsers.CurrentRow.Cells("username").Value.ToString()
        txtFullName.Text = dgvUsers.CurrentRow.Cells("full_name").Value.ToString()
        txtEmail.Text = dgvUsers.CurrentRow.Cells("email").Value.ToString()
        txtPassword.Clear()
        Dim selectedRole = dgvUsers.CurrentRow.Cells("role").Value.ToString()
        PopulateRoleOptions(selectedRole)
        cboRole.Text = selectedRole
        cboRole.Enabled = currentViewMode <> AccountViewMode.StudentVerification AndAlso Not String.Equals(selectedRole, "STUDENT", StringComparison.OrdinalIgnoreCase)
        cboStatus.Text = dgvUsers.CurrentRow.Cells("account_status").Value.ToString()
        chkIsActive.Checked = Convert.ToBoolean(dgvUsers.CurrentRow.Cells("is_active").Value)
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        If currentViewMode = AccountViewMode.StudentVerification Then
            ShowInfo("Student accounts are created through the web portal.")
            Return
        End If
        ClearInputs()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadUsers()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtFullName.Text) OrElse String.IsNullOrWhiteSpace(cboRole.Text) OrElse String.IsNullOrWhiteSpace(cboStatus.Text) Then
            ShowError("Username, full name, role, and status are required.")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtUserId.Text) AndAlso String.IsNullOrWhiteSpace(txtPassword.Text) Then
            ShowError("Password is required for new accounts.")
            Return
        End If
        If Not String.IsNullOrWhiteSpace(txtEmail.Text) AndAlso Not IsValidEmailAddress(txtEmail.Text) Then
            ShowError("Enter a valid email address.")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtUserId.Text) AndAlso String.Equals(cboRole.Text, "STUDENT", StringComparison.OrdinalIgnoreCase) Then
            ShowError("Student accounts must be registered through the web portal.")
            Return
        End If
        If currentViewMode = AccountViewMode.StudentVerification AndAlso String.IsNullOrWhiteSpace(txtUserId.Text) Then
            ShowError("Student accounts must be registered through the web portal.")
            Return
        End If
        If Not ConfirmAction("Save this account record?", Text) Then
            Return
        End If
        Try
            Dim fullName = txtFullName.Text.Trim()
            Dim emailValue As Object = NullableValue(txtEmail.Text.Trim())
            Dim roleValue = If(currentViewMode = AccountViewMode.StudentVerification, "STUDENT", cboRole.Text)

            If String.IsNullOrWhiteSpace(txtUserId.Text) Then
                ExecuteNonQuery("INSERT INTO users (username, password_hash, full_name, email, role, account_status, is_active) VALUES (@username, @password, @full_name, @email, @role, @status, @is_active);",
                    New List(Of MySqlParameter) From {
                        New MySqlParameter("@username", txtUsername.Text.Trim()),
                        New MySqlParameter("@password", HashPassword(txtPassword.Text)),
                        New MySqlParameter("@full_name", fullName),
                        New MySqlParameter("@email", emailValue),
                        New MySqlParameter("@role", roleValue),
                        New MySqlParameter("@status", cboStatus.Text),
                        New MySqlParameter("@is_active", chkIsActive.Checked)})
            Else
                Dim parameters As New List(Of MySqlParameter) From {
                    New MySqlParameter("@username", txtUsername.Text.Trim()),
                    New MySqlParameter("@full_name", fullName),
                    New MySqlParameter("@email", emailValue),
                    New MySqlParameter("@role", roleValue),
                    New MySqlParameter("@status", cboStatus.Text),
                    New MySqlParameter("@is_active", chkIsActive.Checked),
                    New MySqlParameter("@id", Convert.ToInt32(txtUserId.Text))}
                Dim query As String = "UPDATE users SET username = @username, full_name = @full_name, email = @email, role = @role, account_status = @status, is_active = @is_active"
                If Not String.IsNullOrWhiteSpace(txtPassword.Text) Then
                    query &= ", password_hash = @password"
                    parameters.Add(New MySqlParameter("@password", HashPassword(txtPassword.Text)))
                End If
                query &= " WHERE user_id = @id;"
                ExecuteNonQuery(query, parameters)
            End If
            LoadUsers()
            ClearInputs()
            ShowInfo("Account saved.")
        Catch ex As Exception
            ShowError(ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If currentViewMode = AccountViewMode.StudentVerification Then
            ShowInfo("Student verification is handled here without deleting accounts.")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtUserId.Text) Then Return
        If Not ConfirmAction("Delete this account?", Text) Then Return
        Try
            ExecuteNonQuery("DELETE FROM users WHERE user_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", Convert.ToInt32(txtUserId.Text))})
            LoadUsers()
            ClearInputs()
        Catch ex As Exception
            ShowError(ex.Message)
        End Try
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        If String.IsNullOrWhiteSpace(txtUserId.Text) Then Return
        If Not ConfirmAction("Verify this account and allow login access?", Text) Then Return
        Try
            ExecuteNonQuery("UPDATE users SET account_status = 'VERIFIED', verified_by = @verified_by, verified_at = NOW() WHERE user_id = @id;", New List(Of MySqlParameter) From {
                New MySqlParameter("@id", Convert.ToInt32(txtUserId.Text)),
                New MySqlParameter("@verified_by", CurrentUserId)})
            LoadUsers()
            cboStatus.Text = "VERIFIED"
        Catch ex As Exception
            ShowError(ex.Message)
        End Try
    End Sub

    Private Sub ClearInputs()
        txtUserId.Clear()
        txtUsername.Clear()
        txtFullName.Clear()
        txtEmail.Clear()
        txtPassword.Clear()
        PopulateRoleOptions()
        If currentViewMode = AccountViewMode.StudentVerification Then
            cboRole.SelectedIndex = -1
            cboRole.Enabled = False
        Else
            cboRole.SelectedIndex = -1
            cboRole.Enabled = True
        End If
        cboStatus.SelectedIndex = -1
        chkIsActive.Checked = False
    End Sub

    Private Sub PopulateRoleOptions(Optional selectedRole As String = Nothing)
        cboRole.Items.Clear()

        For Each role In DesktopRoles
            cboRole.Items.Add(role)
        Next

        If Not String.IsNullOrWhiteSpace(selectedRole) AndAlso Not cboRole.Items.Contains(selectedRole) Then
            cboRole.Items.Add(selectedRole)
        End If
    End Sub
End Class
