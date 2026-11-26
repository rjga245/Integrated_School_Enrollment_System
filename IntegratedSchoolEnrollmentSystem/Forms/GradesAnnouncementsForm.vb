Imports MySql.Data.MySqlClient

Partial Public Class GradesAnnouncementsForm
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub GradesAnnouncementsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BindComboBox(cboEnrollmentDetail, "SELECT ed.enrollment_detail_id, CONCAT(s.student_number, ' - ', sub.subject_code, ' / Enrollment #', e.enrollment_id) AS display_name FROM enrollment_details ed INNER JOIN enrollments e ON ed.enrollment_id = e.enrollment_id INNER JOIN students s ON e.student_id = s.student_id INNER JOIN schedules sch ON ed.schedule_id = sch.schedule_id INNER JOIN subjects sub ON sch.subject_id = sub.subject_id ORDER BY ed.enrollment_detail_id DESC;", "display_name", "enrollment_detail_id")
        cboEnrollmentDetail.SelectedIndex = -1
        dgvGrades.DataSource = ExecuteDataTable("SELECT grade_id, enrollment_detail_id, prelim, midterm, prefinals, finals, final_grade, remarks FROM grades ORDER BY grade_id DESC;")
        dgvAnnouncements.DataSource = ExecuteDataTable("SELECT announcement_id, title, content, created_at FROM announcements ORDER BY announcement_id DESC;")
        ResetGridSelection(dgvGrades)
        ResetGridSelection(dgvAnnouncements)
    End Sub

    Private Sub btnGradeNew_Click(sender As Object, e As EventArgs) Handles btnGradeNew.Click
        ClearGrade()
    End Sub
    Private Sub btnGradeRefresh_Click(sender As Object, e As EventArgs) Handles btnGradeRefresh.Click
        GradesAnnouncementsForm_Load(Nothing, EventArgs.Empty)
    End Sub
    Private Sub btnAnnouncementNew_Click(sender As Object, e As EventArgs) Handles btnAnnouncementNew.Click
        ClearAnnouncement()
    End Sub
    Private Sub btnAnnouncementRefresh_Click(sender As Object, e As EventArgs) Handles btnAnnouncementRefresh.Click
        GradesAnnouncementsForm_Load(Nothing, EventArgs.Empty)
    End Sub

    Private Sub btnGradeSave_Click(sender As Object, e As EventArgs) Handles btnGradeSave.Click
        If cboEnrollmentDetail.SelectedValue Is Nothing Then ShowError("Select an enrollment detail.") : Return
        Dim prelim As Decimal
        Dim midterm As Decimal
        Dim prefinals As Decimal
        Dim finals As Decimal
        Dim finalGrade As Decimal
        If Not TryCalculateFinalGrade(prelim, midterm, prefinals, finals, finalGrade) Then Return
        If Not ConfirmAction("Save this grade record?", Text) Then Return
        Try
            Dim encodedBy = CType(Nothing, Integer?)

            If CurrentUserId > 0 Then
                encodedBy = GetFacultyIdByUserId(CurrentUserId)
            End If

            Dim parameters = New List(Of MySqlParameter) From {
                New MySqlParameter("@enrollment_detail_id", Convert.ToInt32(cboEnrollmentDetail.SelectedValue)),
                New MySqlParameter("@prelim", prelim),
                New MySqlParameter("@midterm", midterm),
                New MySqlParameter("@prefinals", prefinals),
                New MySqlParameter("@finals", finals),
                New MySqlParameter("@final_grade", finalGrade),
                New MySqlParameter("@remarks", txtRemarks.Text.Trim()),
                New MySqlParameter("@encoded_by", NullableValue(If(encodedBy.HasValue, encodedBy.Value, Nothing))),
                New MySqlParameter("@encoded_at", DateTime.Now)}
            If String.IsNullOrWhiteSpace(txtGradeId.Text) Then
                ExecuteNonQuery("INSERT INTO grades (enrollment_detail_id, prelim, midterm, prefinals, finals, final_grade, remarks, encoded_by, encoded_at) VALUES (@enrollment_detail_id, @prelim, @midterm, @prefinals, @finals, @final_grade, @remarks, @encoded_by, @encoded_at);", parameters)
            Else
                parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtGradeId.Text)))
                ExecuteNonQuery("UPDATE grades SET enrollment_detail_id = @enrollment_detail_id, prelim = @prelim, midterm = @midterm, prefinals = @prefinals, finals = @finals, final_grade = @final_grade, remarks = @remarks, encoded_by = @encoded_by, encoded_at = @encoded_at WHERE grade_id = @id;", parameters)
            End If
            GradesAnnouncementsForm_Load(Nothing, EventArgs.Empty)
            ClearGrade()
            ShowInfo("Grade record saved.")
        Catch ex As Exception
            ShowDatabaseError(ex, "save the grade record")
        End Try
    End Sub

    Private Sub btnCalculateFinal_Click(sender As Object, e As EventArgs) Handles btnCalculateFinal.Click
        If cboEnrollmentDetail.SelectedValue Is Nothing Then
            ShowError("Select an enrollment detail before calculating the final grade.")
            Return
        End If

        Dim prelim As Decimal
        Dim midterm As Decimal
        Dim prefinals As Decimal
        Dim finals As Decimal
        Dim finalGrade As Decimal
        If Not TryCalculateFinalGrade(prelim, midterm, prefinals, finals, finalGrade) Then
            Return
        End If

        ShowInfo($"Final grade calculated: {finalGrade:0.00} ({txtRemarks.Text}).")
    End Sub

    Private Sub btnGradeDelete_Click(sender As Object, e As EventArgs) Handles btnGradeDelete.Click
        If String.IsNullOrWhiteSpace(txtGradeId.Text) Then Return
        If Not ConfirmAction("Delete this grade record?", Text) Then Return
        Try
            ExecuteNonQuery("DELETE FROM grades WHERE grade_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", Convert.ToInt32(txtGradeId.Text))})
            GradesAnnouncementsForm_Load(Nothing, EventArgs.Empty)
            ClearGrade()
            ShowInfo("Grade record deleted.")
        Catch ex As Exception
            ShowDatabaseError(ex, "delete the grade record")
        End Try
    End Sub

    Private Sub btnAnnouncementSave_Click(sender As Object, e As EventArgs) Handles btnAnnouncementSave.Click
        If String.IsNullOrWhiteSpace(txtAnnouncementTitle.Text) OrElse String.IsNullOrWhiteSpace(txtAnnouncementContent.Text) Then ShowError("Title and content are required.") : Return
        If Not ConfirmAction("Publish or update this announcement?", Text) Then Return
        Try
            Dim parameters = New List(Of MySqlParameter) From {
                New MySqlParameter("@title", txtAnnouncementTitle.Text.Trim()),
                New MySqlParameter("@content", txtAnnouncementContent.Text.Trim()),
                New MySqlParameter("@posted_by", NullableValue(If(CurrentUserId > 0, CurrentUserId, Nothing)))}
            If String.IsNullOrWhiteSpace(txtAnnouncementId.Text) Then
                ExecuteNonQuery("INSERT INTO announcements (title, content, posted_by, audience, is_active) VALUES (@title, @content, @posted_by, 'STUDENTS', 1);", parameters)
            Else
                parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtAnnouncementId.Text)))
                ExecuteNonQuery("UPDATE announcements SET title = @title, content = @content, posted_by = @posted_by WHERE announcement_id = @id;", parameters)
            End If
            GradesAnnouncementsForm_Load(Nothing, EventArgs.Empty)
            ClearAnnouncement()
            ShowInfo("Announcement saved.")
        Catch ex As Exception
            ShowDatabaseError(ex, "save the announcement")
        End Try
    End Sub

    Private Sub btnAnnouncementDelete_Click(sender As Object, e As EventArgs) Handles btnAnnouncementDelete.Click
        If String.IsNullOrWhiteSpace(txtAnnouncementId.Text) Then Return
        If Not ConfirmAction("Delete this announcement?", Text) Then Return
        Try
            ExecuteNonQuery("DELETE FROM announcements WHERE announcement_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", Convert.ToInt32(txtAnnouncementId.Text))})
            GradesAnnouncementsForm_Load(Nothing, EventArgs.Empty)
            ClearAnnouncement()
            ShowInfo("Announcement deleted.")
        Catch ex As Exception
            ShowDatabaseError(ex, "delete the announcement")
        End Try
    End Sub

    Private Sub dgvGrades_SelectionChanged(sender As Object, e As EventArgs) Handles dgvGrades.SelectionChanged
        If dgvGrades.CurrentRow Is Nothing Then Return
        txtGradeId.Text = dgvGrades.CurrentRow.Cells("grade_id").Value.ToString()
        cboEnrollmentDetail.SelectedValue = dgvGrades.CurrentRow.Cells("enrollment_detail_id").Value
        txtPrelim.Text = dgvGrades.CurrentRow.Cells("prelim").Value.ToString()
        txtMidterm.Text = dgvGrades.CurrentRow.Cells("midterm").Value.ToString()
        txtPrefinals.Text = dgvGrades.CurrentRow.Cells("prefinals").Value.ToString()
        txtFinals.Text = dgvGrades.CurrentRow.Cells("finals").Value.ToString()
        txtFinalGrade.Text = dgvGrades.CurrentRow.Cells("final_grade").Value.ToString()
        txtRemarks.Text = dgvGrades.CurrentRow.Cells("remarks").Value.ToString()
    End Sub

    Private Sub dgvAnnouncements_SelectionChanged(sender As Object, e As EventArgs) Handles dgvAnnouncements.SelectionChanged
        If dgvAnnouncements.CurrentRow Is Nothing Then Return
        txtAnnouncementId.Text = dgvAnnouncements.CurrentRow.Cells("announcement_id").Value.ToString()
        txtAnnouncementTitle.Text = dgvAnnouncements.CurrentRow.Cells("title").Value.ToString()
        txtAnnouncementContent.Text = dgvAnnouncements.CurrentRow.Cells("content").Value.ToString()
    End Sub

    Private Sub ClearGrade()
        txtGradeId.Clear()
        If cboEnrollmentDetail.Items.Count > 0 Then cboEnrollmentDetail.SelectedIndex = -1
        txtPrelim.Clear() : txtMidterm.Clear() : txtPrefinals.Clear() : txtFinals.Clear() : txtFinalGrade.Clear() : txtRemarks.Clear()
    End Sub

    Private Sub ClearAnnouncement()
        txtAnnouncementId.Clear() : txtAnnouncementTitle.Clear() : txtAnnouncementContent.Clear()
    End Sub

    Private Function TryCalculateFinalGrade(ByRef prelim As Decimal, ByRef midterm As Decimal, ByRef prefinals As Decimal, ByRef finals As Decimal, ByRef finalGrade As Decimal) As Boolean
        If Not TryParseRequiredDecimal(txtPrelim.Text, "Prelim grade", prelim) Then Return False
        If Not TryParseRequiredDecimal(txtMidterm.Text, "Midterm grade", midterm) Then Return False
        If Not TryParseRequiredDecimal(txtPrefinals.Text, "Prefinals grade", prefinals) Then Return False
        If Not TryParseRequiredDecimal(txtFinals.Text, "Finals grade", finals) Then Return False

        If prelim < 0D OrElse prelim > 100D OrElse
           midterm < 0D OrElse midterm > 100D OrElse
           prefinals < 0D OrElse prefinals > 100D OrElse
           finals < 0D OrElse finals > 100D Then
            ShowError("Grades must be between 0 and 100.")
            Return False
        End If

        finalGrade = Math.Round((prelim + midterm + prefinals + finals) / 4D, 2)
        txtFinalGrade.Text = finalGrade.ToString("0.00")
        txtRemarks.Text = If(finalGrade >= 75D, "PASSED", "FAILED")
        Return True
    End Function

End Class
