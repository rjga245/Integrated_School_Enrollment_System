Imports MySql.Data.MySqlClient

Partial Public Class StudentManagementForm
    Private ReadOnly fadeTimer As New Timer()

    Public Sub New()
        InitializeComponent()
        ConfigureGrid(dgvStudents)
        Opacity = 0.0R
        fadeTimer.Interval = 20
        AddHandler fadeTimer.Tick, AddressOf FadeInTick
    End Sub

    Private Sub StudentManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fadeTimer.Start()
        LoadCourses()
        LoadUsers()
        LoadStudents()
    End Sub

    Private Sub StudentManagementForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If fadeTimer IsNot Nothing Then
            fadeTimer.Stop()
        End If
    End Sub

    Private Sub FadeInTick(sender As Object, e As EventArgs)
        If IsDisposed OrElse Disposing Then
            fadeTimer.Stop()
            Return
        End If
        If Opacity >= 1.0R Then
            Opacity = 1.0R
            fadeTimer.Stop()
            Return
        End If
        Opacity += 0.08R
    End Sub

    Private Sub LoadCourses()
        BindComboBox(cboCourse, "SELECT course_id, CONCAT(course_code, ' - ', course_name) AS display_name FROM courses WHERE status = 'ACTIVE' ORDER BY course_code;", "display_name", "course_id")
        cboCourse.SelectedIndex = -1
    End Sub

    Private Sub LoadUsers()
        BindComboBox(cboUser, "SELECT user_id, CONCAT(username, ' [', account_status, ']') AS display_name FROM users WHERE role = 'STUDENT' ORDER BY username;", "display_name", "user_id")
        cboUser.SelectedIndex = -1
    End Sub

    Private Sub LoadStudents()
        dgvStudents.DataSource = ExecuteDataTable("SELECT s.student_id, s.user_id, s.student_number, s.course_id, s.year_level, s.student_status, s.first_name, s.last_name, s.middle_name, s.gender, s.birthdate, s.address, s.contact_number, s.email, u.username FROM students s LEFT JOIN users u ON s.user_id = u.user_id ORDER BY s.student_id DESC;")
        ResetGridSelection(dgvStudents)
    End Sub

    Private Sub dgvStudents_SelectionChanged(sender As Object, e As EventArgs) Handles dgvStudents.SelectionChanged
        If dgvStudents.CurrentRow Is Nothing Then Return
        txtStudentId.Text = dgvStudents.CurrentRow.Cells("student_id").Value.ToString()
        cboUser.SelectedValue = If(IsDBNull(dgvStudents.CurrentRow.Cells("user_id").Value), Nothing, dgvStudents.CurrentRow.Cells("user_id").Value)
        txtStudentNumber.Text = dgvStudents.CurrentRow.Cells("student_number").Value.ToString()
        cboCourse.SelectedValue = dgvStudents.CurrentRow.Cells("course_id").Value
        nudYearLevel.Value = Convert.ToDecimal(dgvStudents.CurrentRow.Cells("year_level").Value)
        cboStudentStatus.Text = dgvStudents.CurrentRow.Cells("student_status").Value.ToString()
        txtFirstName.Text = dgvStudents.CurrentRow.Cells("first_name").Value.ToString()
        txtLastName.Text = dgvStudents.CurrentRow.Cells("last_name").Value.ToString()
        txtMiddleName.Text = dgvStudents.CurrentRow.Cells("middle_name").Value.ToString()
        cboGender.Text = dgvStudents.CurrentRow.Cells("gender").Value.ToString()
        If Not IsDBNull(dgvStudents.CurrentRow.Cells("birthdate").Value) Then dtBirthdate.Value = Convert.ToDateTime(dgvStudents.CurrentRow.Cells("birthdate").Value)
        txtAddress.Text = dgvStudents.CurrentRow.Cells("address").Value.ToString()
        txtContact.Text = dgvStudents.CurrentRow.Cells("contact_number").Value.ToString()
        txtEmail.Text = dgvStudents.CurrentRow.Cells("email").Value.ToString()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearInputs()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadStudents()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtFirstName.Text) OrElse String.IsNullOrWhiteSpace(txtLastName.Text) Then
            ShowError("First name and last name are required.")
            Return
        End If
        If cboGender.SelectedIndex = -1 Then
            ShowError("Select a gender.")
            Return
        End If
        If cboCourse.SelectedValue Is Nothing Then
            ShowError("Select a course.")
            Return
        End If
        If String.IsNullOrWhiteSpace(cboStudentStatus.Text) Then
            ShowError("Select a student status.")
            Return
        End If
        If dtBirthdate.Value.Date > Date.Today Then
            ShowError("Birthdate cannot be in the future.")
            Return
        End If
        If Not String.IsNullOrWhiteSpace(txtEmail.Text) AndAlso Not IsValidEmailAddress(txtEmail.Text) Then
            ShowError("Enter a valid email address.")
            Return
        End If
        If Not String.IsNullOrWhiteSpace(txtContact.Text) AndAlso Not IsValidContactNumber(txtContact.Text) Then
            ShowError("Enter a valid contact number.")
            Return
        End If
        If Not ConfirmAction("Save this student record?", Text) Then
            Return
        End If
        Try
            Dim studentNumber = txtStudentNumber.Text.Trim()
            If String.IsNullOrWhiteSpace(txtStudentId.Text) AndAlso String.IsNullOrWhiteSpace(studentNumber) Then
                studentNumber = GenerateNextStudentNumber()
            End If

            Dim selectedUserId As Integer? = Nothing
            If cboUser.SelectedValue IsNot Nothing AndAlso Not IsDBNull(cboUser.SelectedValue) Then
                selectedUserId = Convert.ToInt32(cboUser.SelectedValue)
            End If

            Dim firstName = txtFirstName.Text.Trim()
            Dim lastName = txtLastName.Text.Trim()
            Dim middleName = txtMiddleName.Text.Trim()
            Dim fullName = BuildStudentFullName(firstName, middleName, lastName)

            Dim studentParameters As New List(Of MySqlParameter) From {
                New MySqlParameter("@user_id", NullableValue(selectedUserId)),
                New MySqlParameter("@student_number", studentNumber),
                New MySqlParameter("@course_id", Convert.ToInt32(cboCourse.SelectedValue)),
                New MySqlParameter("@year_level", Convert.ToInt32(nudYearLevel.Value)),
                New MySqlParameter("@first_name", firstName),
                New MySqlParameter("@last_name", lastName),
                New MySqlParameter("@middle_name", NullableValue(middleName)),
                New MySqlParameter("@gender", NullableValue(cboGender.Text)),
                New MySqlParameter("@birthdate", dtBirthdate.Value.Date),
                New MySqlParameter("@address", NullableValue(txtAddress.Text.Trim())),
                New MySqlParameter("@contact", NullableValue(txtContact.Text.Trim())),
                New MySqlParameter("@email", NullableValue(txtEmail.Text.Trim())),
                New MySqlParameter("@student_status", cboStudentStatus.Text)}

            Dim commands As New List(Of SqlCommandDefinition)
            If String.IsNullOrWhiteSpace(txtStudentId.Text) Then
                commands.Add(New SqlCommandDefinition With {
                    .Query = "INSERT INTO students (user_id, student_number, course_id, year_level, first_name, last_name, middle_name, gender, birthdate, address, contact_number, email, student_status) VALUES (@user_id, @student_number, @course_id, @year_level, @first_name, @last_name, @middle_name, @gender, @birthdate, @address, @contact, @email, @student_status);",
                    .Parameters = studentParameters
                })
            Else
                studentParameters.Add(New MySqlParameter("@student_id", Convert.ToInt32(txtStudentId.Text)))
                commands.Add(New SqlCommandDefinition With {
                    .Query = "UPDATE students SET user_id = @user_id, student_number = @student_number, course_id = @course_id, year_level = @year_level, first_name = @first_name, last_name = @last_name, middle_name = @middle_name, gender = @gender, birthdate = @birthdate, address = @address, contact_number = @contact, email = @email, student_status = @student_status WHERE student_id = @student_id;",
                    .Parameters = studentParameters
                })
            End If

            If selectedUserId.HasValue Then
                commands.Add(New SqlCommandDefinition With {
                    .Query = "UPDATE users SET full_name = @full_name WHERE user_id = @user_id AND role = 'STUDENT';",
                    .Parameters = New List(Of MySqlParameter) From {
                        New MySqlParameter("@full_name", fullName),
                        New MySqlParameter("@user_id", selectedUserId.Value)
                    }
                })
            End If

            ExecuteInTransaction(commands)
            LoadStudents()
            LoadUsers()
            ClearInputs()
            txtStudentNumber.Text = studentNumber
            ShowInfo("Student record saved.")
        Catch ex As Exception
            ShowDatabaseError(ex, "save the student record")
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrWhiteSpace(txtStudentId.Text) Then Return
        If Not ConfirmAction("Delete this student record?", Text) Then Return
        Try
            ExecuteNonQuery("DELETE FROM students WHERE student_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", Convert.ToInt32(txtStudentId.Text))})
            LoadStudents()
            ClearInputs()
            ShowInfo("Student record deleted.")
        Catch ex As Exception
            ShowDatabaseError(ex, "delete the student record")
        End Try
    End Sub

    Private Sub ClearInputs()
        txtStudentId.Clear()
        If cboUser.Items.Count > 0 Then cboUser.SelectedIndex = -1
        txtStudentNumber.Clear()
        If cboCourse.Items.Count > 0 Then cboCourse.SelectedIndex = -1
        nudYearLevel.Value = nudYearLevel.Minimum
        cboStudentStatus.SelectedIndex = -1
        txtFirstName.Clear()
        txtLastName.Clear()
        txtMiddleName.Clear()
        cboGender.SelectedIndex = -1
        SetDatePickerEmpty(dtBirthdate)
        txtAddress.Clear()
        txtContact.Clear()
        txtEmail.Clear()
    End Sub

    Private Sub dtBirthdate_ValueChanged(sender As Object, e As EventArgs) Handles dtBirthdate.ValueChanged
        dtBirthdate.Format = DateTimePickerFormat.Short
    End Sub

    Private Sub SetDatePickerEmpty(picker As DateTimePicker)
        picker.Value = Date.Today
        picker.Format = DateTimePickerFormat.Custom
        picker.CustomFormat = " "
    End Sub

    Private Function BuildStudentFullName(firstName As String, middleName As String, lastName As String) As String
        Dim parts As New List(Of String)

        If Not String.IsNullOrWhiteSpace(firstName) Then
            parts.Add(firstName.Trim())
        End If
        If Not String.IsNullOrWhiteSpace(middleName) Then
            parts.Add(middleName.Trim())
        End If
        If Not String.IsNullOrWhiteSpace(lastName) Then
            parts.Add(lastName.Trim())
        End If

        Return String.Join(" ", parts)
    End Function
End Class
