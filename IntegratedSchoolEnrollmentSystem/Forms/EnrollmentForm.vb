Imports MySql.Data.MySqlClient

Partial Public Class EnrollmentForm
    Private ReadOnly selectedScheduleIds As New List(Of Integer)()

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub EnrollmentForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReloadAll()
    End Sub

    Private Sub ReloadAll()
        BindComboBox(cboStudent, "SELECT student_id, CONCAT(student_number, ' - ', last_name, ', ', first_name) AS display_name FROM students ORDER BY last_name, first_name;", "display_name", "student_id")
        BindComboBox(cboTerm, "SELECT term_id, CONCAT(school_year, ' ', semester) AS display_name FROM academic_terms ORDER BY term_id DESC;", "display_name", "term_id")
        dgvEnrollments.DataSource = ExecuteDataTable("SELECT e.enrollment_id, e.enrollment_no, e.student_id, CONCAT(s.student_number, ' - ', s.last_name, ', ', s.first_name) AS student_name, e.term_id, CONCAT(t.school_year, ' ', t.semester) AS term_name, e.enrollment_date, e.status FROM enrollments e INNER JOIN students s ON e.student_id = s.student_id INNER JOIN academic_terms t ON e.term_id = t.term_id ORDER BY e.enrollment_id DESC;")
        dgvSchedules.DataSource = ExecuteDataTable("SELECT sch.schedule_id, sch.term_id, sub.subject_code, sub.subject_name, CONCAT(f.last_name, ', ', f.first_name) AS faculty_name, sch.section, sch.day_of_week, sch.time_start, sch.time_end, sch.available_slots FROM schedules sch INNER JOIN subjects sub ON sch.subject_id = sub.subject_id LEFT JOIN faculty f ON sch.faculty_id = f.faculty_id ORDER BY sch.schedule_id DESC;")
        ResetGridSelection(dgvEnrollments)
        ResetGridSelection(dgvSchedules)
        RefreshDetailsGrid()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearForm()
    End Sub
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        ReloadAll()
    End Sub
    Private Sub btnAddSchedule_Click(sender As Object, e As EventArgs) Handles btnAddSchedule.Click
        If dgvSchedules.CurrentRow Is Nothing Then Return
        Dim scheduleId = Convert.ToInt32(dgvSchedules.CurrentRow.Cells("schedule_id").Value)
        Dim scheduleTermId = Convert.ToInt32(dgvSchedules.CurrentRow.Cells("term_id").Value)
        If cboTerm.SelectedValue Is Nothing Then
            ShowError("Select a term before adding schedules.")
            Return
        End If
        If Convert.ToInt32(cboTerm.SelectedValue) <> scheduleTermId Then
            ShowError("Only schedules from the selected term can be added.")
            Return
        End If
        If selectedScheduleIds.Contains(scheduleId) Then
            ShowInfo("That schedule is already included.")
            Return
        End If
        selectedScheduleIds.Add(scheduleId)
        RefreshDetailsGrid()
    End Sub
    Private Sub btnRemoveSchedule_Click(sender As Object, e As EventArgs) Handles btnRemoveSchedule.Click
        If dgvDetails.CurrentRow Is Nothing Then Return
        selectedScheduleIds.Remove(Convert.ToInt32(dgvDetails.CurrentRow.Cells("schedule_id").Value))
        RefreshDetailsGrid()
    End Sub
    Private Sub dgvEnrollments_SelectionChanged(sender As Object, e As EventArgs) Handles dgvEnrollments.SelectionChanged
        If dgvEnrollments.CurrentRow Is Nothing Then Return
        txtEnrollmentId.Text = dgvEnrollments.CurrentRow.Cells("enrollment_id").Value.ToString()
        cboStudent.SelectedValue = dgvEnrollments.CurrentRow.Cells("student_id").Value
        cboTerm.SelectedValue = dgvEnrollments.CurrentRow.Cells("term_id").Value
        cboStatus.Text = dgvEnrollments.CurrentRow.Cells("status").Value.ToString()
        dtEnrollmentDate.Value = Convert.ToDateTime(dgvEnrollments.CurrentRow.Cells("enrollment_date").Value)
        LoadEnrollmentDetails(Convert.ToInt32(txtEnrollmentId.Text))
    End Sub

    Private Sub RefreshDetailsGrid()
        If selectedScheduleIds.Count = 0 Then
            dgvDetails.DataSource = Nothing
            ResetGridSelection(dgvDetails)
            Return
        End If
        Dim idList = String.Join(",", selectedScheduleIds)
        dgvDetails.DataSource = ExecuteDataTable("SELECT sch.schedule_id, sub.subject_code, sub.subject_name, sch.section, sch.day_of_week, sch.time_start, sch.time_end FROM schedules sch INNER JOIN subjects sub ON sch.subject_id = sub.subject_id WHERE sch.schedule_id IN (" & idList & ") ORDER BY sch.schedule_id;")
        ResetGridSelection(dgvDetails)
    End Sub

    Private Sub LoadEnrollmentDetails(enrollmentId As Integer)
        selectedScheduleIds.Clear()
        Dim table = ExecuteDataTable("SELECT schedule_id FROM enrollment_details WHERE enrollment_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", enrollmentId)})
        For Each row As DataRow In table.Rows
            selectedScheduleIds.Add(Convert.ToInt32(row("schedule_id")))
        Next
        RefreshDetailsGrid()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim isNewRecord = String.IsNullOrWhiteSpace(txtEnrollmentId.Text)
        If cboStudent.SelectedValue Is Nothing OrElse cboTerm.SelectedValue Is Nothing Then ShowError("Student and term are required.") : Return
        If Not isNewRecord AndAlso String.IsNullOrWhiteSpace(cboStatus.Text) Then ShowError("Status is required.") : Return
        If selectedScheduleIds.Count = 0 Then ShowError("Add at least one schedule to the enrollment details.") : Return
        If Not ConfirmAction("Save this enrollment record?", Text) Then Return
        Using connection = OpenConnection()
            Using transaction = connection.BeginTransaction()
                Try
                    If HasConflictingEnrollment(connection, transaction) Then
                        ShowError("This student already has an enrollment for the selected term.")
                        Return
                    End If

                    Dim enrollmentId As Integer
                    Dim enrollmentNo = If(isNewRecord, GenerateNextEnrollmentNumber(), dgvEnrollments.CurrentRow.Cells("enrollment_no").Value.ToString())
                    Dim statusToSave = If(isNewRecord, "PENDING", cboStatus.Text.Trim().ToUpperInvariant())
                    Dim approvedBy As Object = DBNull.Value
                    Dim approvedAt As Object = DBNull.Value

                    If String.Equals(statusToSave, "ENROLLED", StringComparison.OrdinalIgnoreCase) Then
                        If Not IsBillingFullyPaid(connection, transaction, Convert.ToInt32(txtEnrollmentId.Text)) Then
                            ShowError("Enrollment cannot be set to ENROLLED until billing is fully paid.")
                            Return
                        End If
                        approvedBy = CurrentUserId
                        approvedAt = DateTime.Now
                    End If

                    If isNewRecord Then
                        Using command As New MySqlCommand("INSERT INTO enrollments (enrollment_no, student_id, term_id, enrollment_date, status, approved_by, approved_at) VALUES (@enrollment_no, @student_id, @term_id, @enrollment_date, @status, @approved_by, @approved_at); SELECT LAST_INSERT_ID();", connection, transaction)
                            command.Parameters.AddWithValue("@enrollment_no", enrollmentNo)
                            command.Parameters.AddWithValue("@student_id", Convert.ToInt32(cboStudent.SelectedValue))
                            command.Parameters.AddWithValue("@term_id", Convert.ToInt32(cboTerm.SelectedValue))
                            command.Parameters.AddWithValue("@enrollment_date", dtEnrollmentDate.Value.Date)
                            command.Parameters.AddWithValue("@status", statusToSave)
                            command.Parameters.AddWithValue("@approved_by", approvedBy)
                            command.Parameters.AddWithValue("@approved_at", approvedAt)
                            enrollmentId = Convert.ToInt32(command.ExecuteScalar())
                        End Using
                    Else
                        enrollmentId = Convert.ToInt32(txtEnrollmentId.Text)
                        Using command As New MySqlCommand("UPDATE enrollments SET enrollment_no = @enrollment_no, student_id = @student_id, term_id = @term_id, enrollment_date = @enrollment_date, status = @status, approved_by = @approved_by, approved_at = @approved_at WHERE enrollment_id = @id;", connection, transaction)
                            command.Parameters.AddWithValue("@enrollment_no", enrollmentNo)
                            command.Parameters.AddWithValue("@student_id", Convert.ToInt32(cboStudent.SelectedValue))
                            command.Parameters.AddWithValue("@term_id", Convert.ToInt32(cboTerm.SelectedValue))
                            command.Parameters.AddWithValue("@enrollment_date", dtEnrollmentDate.Value.Date)
                            command.Parameters.AddWithValue("@status", statusToSave)
                            command.Parameters.AddWithValue("@approved_by", approvedBy)
                            command.Parameters.AddWithValue("@approved_at", approvedAt)
                            command.Parameters.AddWithValue("@id", enrollmentId)
                            command.ExecuteNonQuery()
                        End Using
                        Using deleteCommand As New MySqlCommand("DELETE FROM enrollment_details WHERE enrollment_id = @id;", connection, transaction)
                            deleteCommand.Parameters.AddWithValue("@id", enrollmentId)
                            deleteCommand.ExecuteNonQuery()
                        End Using
                    End If
                    For Each scheduleId In selectedScheduleIds
                        Using detailCommand As New MySqlCommand("INSERT INTO enrollment_details (enrollment_id, schedule_id, subject_id, units, status) SELECT @enrollment_id, s.schedule_id, s.subject_id, sub.units, @detail_status FROM schedules s INNER JOIN subjects sub ON s.subject_id = sub.subject_id WHERE s.schedule_id = @schedule_id;", connection, transaction)
                            detailCommand.Parameters.AddWithValue("@enrollment_id", enrollmentId)
                            detailCommand.Parameters.AddWithValue("@schedule_id", scheduleId)
                            detailCommand.Parameters.AddWithValue("@detail_status", statusToSave)
                            detailCommand.ExecuteNonQuery()
                        End Using
                    Next
                    EnsureBillingStatement(connection, transaction, enrollmentId)
                    transaction.Commit()
                    ReloadAll()
                    ClearForm()
                    If isNewRecord Then
                        ShowInfo("Enrollment saved as PENDING. Billing statement has been added for cashier processing.")
                    Else
                        ShowInfo("Enrollment saved.")
                    End If
                Catch ex As Exception
                    transaction.Rollback()
                    ShowDatabaseError(ex, "save the enrollment")
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrWhiteSpace(txtEnrollmentId.Text) Then Return
        If Not ConfirmAction("Delete this enrollment and its related records?", Text) Then Return
        Using connection = OpenConnection()
            Using transaction = connection.BeginTransaction()
                Try
                    For Each deleteSql In {"DELETE FROM grades WHERE enrollment_detail_id IN (SELECT enrollment_detail_id FROM enrollment_details WHERE enrollment_id = @id);", "DELETE FROM enrollment_details WHERE enrollment_id = @id;", "DELETE FROM billing WHERE enrollment_id = @id;", "DELETE FROM enrollments WHERE enrollment_id = @id;"}
                        Using command As New MySqlCommand(deleteSql, connection, transaction)
                            command.Parameters.AddWithValue("@id", Convert.ToInt32(txtEnrollmentId.Text))
                            command.ExecuteNonQuery()
                        End Using
                    Next
                    transaction.Commit()
                    ReloadAll()
                    ClearForm()
                    ShowInfo("Enrollment deleted.")
                Catch ex As Exception
                    transaction.Rollback()
                    ShowDatabaseError(ex, "delete the enrollment")
                End Try
            End Using
        End Using
    End Sub

    Private Function HasConflictingEnrollment(connection As MySqlConnection, transaction As MySqlTransaction) As Boolean
        Const query As String = "SELECT COUNT(*) FROM enrollments WHERE student_id = @student_id AND term_id = @term_id AND enrollment_id <> @enrollment_id;"
        Using command As New MySqlCommand(query, connection, transaction)
            command.Parameters.AddWithValue("@student_id", Convert.ToInt32(cboStudent.SelectedValue))
            command.Parameters.AddWithValue("@term_id", Convert.ToInt32(cboTerm.SelectedValue))
            command.Parameters.AddWithValue("@enrollment_id", If(String.IsNullOrWhiteSpace(txtEnrollmentId.Text), 0, Convert.ToInt32(txtEnrollmentId.Text)))
            Return Convert.ToInt32(command.ExecuteScalar()) > 0
        End Using
    End Function

    Private Function IsBillingFullyPaid(connection As MySqlConnection, transaction As MySqlTransaction, enrollmentId As Integer) As Boolean
        Const query As String = "SELECT status FROM billing WHERE enrollment_id = @enrollment_id ORDER BY billing_id DESC LIMIT 1;"
        Using command As New MySqlCommand(query, connection, transaction)
            command.Parameters.AddWithValue("@enrollment_id", enrollmentId)
            Dim statusValue = command.ExecuteScalar()
            If statusValue Is Nothing OrElse statusValue Is DBNull.Value Then
                Return False
            End If

            Return String.Equals(statusValue.ToString(), "PAID", StringComparison.OrdinalIgnoreCase)
        End Using
    End Function

    Private Sub EnsureBillingStatement(connection As MySqlConnection, transaction As MySqlTransaction, enrollmentId As Integer)
        Const countQuery As String = "SELECT COUNT(*) FROM billing WHERE enrollment_id = @enrollment_id;"
        Using countCommand As New MySqlCommand(countQuery, connection, transaction)
            countCommand.Parameters.AddWithValue("@enrollment_id", enrollmentId)
            If Convert.ToInt32(countCommand.ExecuteScalar()) > 0 Then
                Return
            End If
        End Using

        Const insertQuery As String =
            "INSERT INTO billing (enrollment_id, tuition_fee, miscellaneous_fee, other_fee, installment_fee, total_amount, amount_paid, balance, status, assessed_by, remarks) " &
            "VALUES (@enrollment_id, 0, 0, 0, 0, 0, 0, 0, 'UNPAID', NULL, @remarks);"
        Using insertCommand As New MySqlCommand(insertQuery, connection, transaction)
            insertCommand.Parameters.AddWithValue("@enrollment_id", enrollmentId)
            insertCommand.Parameters.AddWithValue("@remarks", "Auto-created from enrollment processing.")
            insertCommand.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub ClearForm()
        txtEnrollmentId.Clear()
        If cboStudent.Items.Count > 0 Then cboStudent.SelectedIndex = -1
        If cboTerm.Items.Count > 0 Then cboTerm.SelectedIndex = -1
        cboStatus.SelectedIndex = -1
        SetDatePickerEmpty(dtEnrollmentDate)
        selectedScheduleIds.Clear()
        RefreshDetailsGrid()
    End Sub

    Private Sub dtEnrollmentDate_ValueChanged(sender As Object, e As EventArgs) Handles dtEnrollmentDate.ValueChanged
        dtEnrollmentDate.Format = DateTimePickerFormat.Short
    End Sub

    Private Sub SetDatePickerEmpty(picker As DateTimePicker)
        picker.Value = Date.Today
        picker.Format = DateTimePickerFormat.Custom
        picker.CustomFormat = " "
    End Sub
End Class
