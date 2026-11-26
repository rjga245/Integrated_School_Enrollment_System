Imports MySql.Data.MySqlClient

Partial Public Class AcademicManagementForm
    Private ReadOnly tabs As New TabControl()
    Private currentCourseCode As String = String.Empty
    Private currentFacultyUserId As Integer?
    Private currentFacultyEmployeeNumber As String = String.Empty
    Private currentFacultyMiddleName As String = String.Empty
    Private currentFacultyDepartment As String = String.Empty
    Private currentFacultyStatus As String = "ACTIVE"
    Private currentScheduleCourseId As Integer?
    Private currentScheduleStatus As String = "OPEN"

    Private ReadOnly dgvCourses As New DataGridView()
    Private ReadOnly txtCourseId As New TextBox()
    Private ReadOnly txtCourseCode As New TextBox()
    Private ReadOnly txtCourseName As New TextBox()
    Private ReadOnly txtCourseDescription As New TextBox()
    Private ReadOnly nudCourseYears As New NumericUpDown()
    Private ReadOnly cboCourseStatus As New ComboBox()

    Private ReadOnly dgvSubjects As New DataGridView()
    Private ReadOnly txtSubjectId As New TextBox()
    Private ReadOnly cboSubjectCourse As New ComboBox()
    Private ReadOnly txtSubjectCode As New TextBox()
    Private ReadOnly txtSubjectName As New TextBox()
    Private ReadOnly txtSubjectDescription As New TextBox()
    Private ReadOnly nudUnits As New NumericUpDown()
    Private ReadOnly nudSubjectYear As New NumericUpDown()
    Private ReadOnly cboSubjectSemester As New ComboBox()
    Private ReadOnly nudLectureHours As New NumericUpDown()
    Private ReadOnly nudLabHours As New NumericUpDown()
    Private ReadOnly cboSubjectStatus As New ComboBox()

    Private ReadOnly dgvFaculty As New DataGridView()
    Private ReadOnly txtFacultyId As New TextBox()
    Private ReadOnly cboFacultyUser As New ComboBox()
    Private ReadOnly txtEmployeeNumber As New TextBox()
    Private ReadOnly txtFacultyFirst As New TextBox()
    Private ReadOnly txtFacultyLast As New TextBox()
    Private ReadOnly txtFacultyMiddle As New TextBox()
    Private ReadOnly txtFacultyEmail As New TextBox()
    Private ReadOnly txtFacultyContact As New TextBox()
    Private ReadOnly txtFacultyDepartment As New TextBox()
    Private ReadOnly cboFacultyStatus As New ComboBox()

    Private ReadOnly dgvTerms As New DataGridView()
    Private ReadOnly txtTermId As New TextBox()
    Private ReadOnly txtSchoolYear As New TextBox()
    Private ReadOnly cboSemester As New ComboBox()
    Private ReadOnly dtTermStart As New DateTimePicker()
    Private ReadOnly dtTermEnd As New DateTimePicker()
    Private ReadOnly chkTermActive As New CheckBox()

    Private ReadOnly dgvSchedules As New DataGridView()
    Private ReadOnly txtScheduleId As New TextBox()
    Private ReadOnly cboScheduleSubject As New ComboBox()
    Private ReadOnly cboScheduleFaculty As New ComboBox()
    Private ReadOnly cboScheduleTerm As New ComboBox()
    Private ReadOnly cboScheduleCourse As New ComboBox()
    Private ReadOnly txtSection As New TextBox()
    Private ReadOnly txtRoom As New TextBox()
    Private ReadOnly txtDay As New TextBox()
    Private ReadOnly dtStart As New DateTimePicker()
    Private ReadOnly dtEnd As New DateTimePicker()
    Private ReadOnly nudMaxSlots As New NumericUpDown()
    Private ReadOnly nudAvailableSlots As New NumericUpDown()
    Private ReadOnly cboScheduleStatus As New ComboBox()

    Public Sub New()
        InitializeComponent()
        ConfigureGrid(dgvCourses)
        ConfigureGrid(dgvSubjects)
        ConfigureGrid(dgvFaculty)
        ConfigureGrid(dgvTerms)
        ConfigureGrid(dgvSchedules)

        txtCourseDescription.Multiline = True
        txtCourseDescription.Height = 60
        txtSubjectDescription.Multiline = True
        txtSubjectDescription.Height = 60
        txtEmployeeNumber.ReadOnly = True
        cboSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cboSemester.Items.AddRange({"1ST", "2ND", "SUMMER"})
        cboCourseStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboCourseStatus.Items.AddRange({"ACTIVE", "INACTIVE"})
        cboSubjectCourse.DropDownStyle = ComboBoxStyle.DropDownList
        cboSubjectSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cboSubjectSemester.Items.AddRange({"1ST", "2ND", "SUMMER"})
        cboSubjectStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboSubjectStatus.Items.AddRange({"ACTIVE", "INACTIVE"})
        cboFacultyUser.DropDownStyle = ComboBoxStyle.DropDownList
        cboFacultyStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboFacultyStatus.Items.AddRange({"ACTIVE", "INACTIVE"})
        dtTermStart.Format = DateTimePickerFormat.Short
        dtTermEnd.Format = DateTimePickerFormat.Short
        dtStart.Format = DateTimePickerFormat.Time
        dtEnd.Format = DateTimePickerFormat.Time
        dtStart.ShowUpDown = True
        dtEnd.ShowUpDown = True
        nudUnits.Minimum = 1
        nudUnits.Maximum = 10
        nudCourseYears.Minimum = 1
        nudCourseYears.Maximum = 8
        nudCourseYears.Value = 4
        nudSubjectYear.Minimum = 1
        nudSubjectYear.Maximum = 8
        nudLectureHours.DecimalPlaces = 1
        nudLectureHours.Maximum = 20
        nudLabHours.DecimalPlaces = 1
        nudLabHours.Maximum = 20
        nudMaxSlots.Maximum = 200
        nudAvailableSlots.Maximum = 200
        cboScheduleSubject.DropDownStyle = ComboBoxStyle.DropDownList
        cboScheduleFaculty.DropDownStyle = ComboBoxStyle.DropDownList
        cboScheduleTerm.DropDownStyle = ComboBoxStyle.DropDownList
        cboScheduleCourse.DropDownStyle = ComboBoxStyle.DropDownList
        cboScheduleStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboScheduleStatus.Items.AddRange({"OPEN", "CLOSED", "CANCELLED"})

    End Sub

    Private Sub AcademicManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCourses()
        LoadSubjects()
        LoadFaculty()
        LoadTerms()
        LoadLookups()
        LoadSchedules()
    End Sub

    Private Function CreateCoursesPage() As TabPage
        Dim page As New TabPage("Courses")
        Dim top = CreateEditorPanel({
            ("Course ID", txtCourseId),
            ("Course Code", txtCourseCode),
            ("Course Name", txtCourseName),
            ("Description", txtCourseDescription),
            ("Total Years", nudCourseYears),
            ("Status", cboCourseStatus)
        })
        txtCourseId.ReadOnly = True
        Dim buttons = CreateCrudPanel(AddressOf SaveCourse, AddressOf DeleteCourse, Sub() ClearCourse())
        AddHandler dgvCourses.SelectionChanged, AddressOf DgvCourses_SelectionChanged
        page.Controls.Add(dgvCourses)
        page.Controls.Add(buttons)
        page.Controls.Add(top)
        dgvCourses.Dock = DockStyle.Fill
        Return page
    End Function

    Private Function CreateSubjectsPage() As TabPage
        Dim page As New TabPage("Subjects")
        Dim top = CreateEditorPanel({
            ("Subject ID", txtSubjectId),
            ("Course", cboSubjectCourse),
            ("Subject Code", txtSubjectCode),
            ("Subject Name", txtSubjectName),
            ("Description", txtSubjectDescription),
            ("Units", nudUnits),
            ("Year Level", nudSubjectYear),
            ("Semester", cboSubjectSemester),
            ("Lecture Hours", nudLectureHours),
            ("Lab Hours", nudLabHours),
            ("Status", cboSubjectStatus)
        }, 4)
        txtSubjectId.ReadOnly = True
        Dim buttons = CreateCrudPanel(AddressOf SaveSubject, AddressOf DeleteSubject, Sub() ClearSubject())
        AddHandler dgvSubjects.SelectionChanged, AddressOf DgvSubjects_SelectionChanged
        page.Controls.Add(dgvSubjects)
        page.Controls.Add(buttons)
        page.Controls.Add(top)
        dgvSubjects.Dock = DockStyle.Fill
        Return page
    End Function

    Private Function CreateFacultyPage() As TabPage
        Dim page As New TabPage("Faculty")
        Dim top = CreateEditorPanel({
            ("Faculty ID", txtFacultyId),
            ("Linked User", cboFacultyUser),
            ("Employee Number", txtEmployeeNumber),
            ("First Name", txtFacultyFirst),
            ("Last Name", txtFacultyLast),
            ("Middle Name", txtFacultyMiddle),
            ("Email", txtFacultyEmail),
            ("Contact Number", txtFacultyContact),
            ("Department", txtFacultyDepartment),
            ("Status", cboFacultyStatus)
        }, 4)
        txtFacultyId.ReadOnly = True
        Dim buttons = CreateCrudPanel(AddressOf SaveFaculty, AddressOf DeleteFaculty, Sub() ClearFaculty())
        AddHandler dgvFaculty.SelectionChanged, AddressOf DgvFaculty_SelectionChanged
        page.Controls.Add(dgvFaculty)
        page.Controls.Add(buttons)
        page.Controls.Add(top)
        dgvFaculty.Dock = DockStyle.Fill
        Return page
    End Function

    Private Function CreateTermsPage() As TabPage
        Dim page As New TabPage("Terms")
        Dim top = CreateEditorPanel({
            ("Term ID", txtTermId),
            ("School Year", txtSchoolYear),
            ("Semester", cboSemester),
            ("Start Date", dtTermStart),
            ("End Date", dtTermEnd),
            ("Active", chkTermActive)
        })
        txtTermId.ReadOnly = True
        Dim buttons = CreateCrudPanel(AddressOf SaveTerm, AddressOf DeleteTerm, Sub() ClearTerm())
        AddHandler dgvTerms.SelectionChanged, AddressOf DgvTerms_SelectionChanged
        page.Controls.Add(dgvTerms)
        page.Controls.Add(buttons)
        page.Controls.Add(top)
        dgvTerms.Dock = DockStyle.Fill
        Return page
    End Function

    Private Function CreateSchedulesPage() As TabPage
        Dim page As New TabPage("Schedules")
        Dim top = CreateEditorPanel({
            ("Schedule ID", txtScheduleId),
            ("Subject", cboScheduleSubject),
            ("Faculty", cboScheduleFaculty),
            ("Term", cboScheduleTerm),
            ("Course", cboScheduleCourse),
            ("Section", txtSection),
            ("Room", txtRoom),
            ("Day", txtDay),
            ("Time Start", dtStart),
            ("Time End", dtEnd),
            ("Max Slots", nudMaxSlots),
            ("Available Slots", nudAvailableSlots),
            ("Status", cboScheduleStatus)
        }, 4)
        txtScheduleId.ReadOnly = True
        Dim buttons = CreateCrudPanel(AddressOf SaveSchedule, AddressOf DeleteSchedule, Sub() ClearSchedule())
        AddHandler dgvSchedules.SelectionChanged, AddressOf DgvSchedules_SelectionChanged
        page.Controls.Add(dgvSchedules)
        page.Controls.Add(buttons)
        page.Controls.Add(top)
        dgvSchedules.Dock = DockStyle.Fill
        Return page
    End Function

    Private Function CreateEditorPanel(fields As (String, Control)(), Optional columns As Integer = 3) As Panel
        Dim totalRows = CInt(Math.Ceiling(fields.Length / CDbl(columns)))
        Dim panelHeight = 24 + (totalRows * 68) + 24
        Dim panel As New Panel With {.Dock = DockStyle.Top, .Height = panelHeight, .Padding = New Padding(12)}
        Dim columnWidth = 300

        For index = 0 To fields.Length - 1
            Dim column = index Mod columns
            Dim row = index \ columns
            Dim label As New Label With {.Text = fields(index).Item1, .Location = New Point(12 + (column * columnWidth), 12 + (row * 68)), .AutoSize = True}
            Dim control = fields(index).Item2
            control.Location = New Point(label.Left, label.Top + 22)
            If TypeOf control Is CheckBox Then
                control.Location = New Point(label.Left, label.Top + 26)
                control.Size = New Size(250, 24)
            Else
                control.Size = New Size(250, If(TypeOf control Is TextBox AndAlso CType(control, TextBox).Multiline, 60, 27))
            End If
            panel.Controls.Add(label)
            panel.Controls.Add(control)
        Next

        Return panel
    End Function

    Private Function CreateCrudPanel(saveHandler As EventHandler, deleteHandler As EventHandler, clearHandler As Action) As FlowLayoutPanel
        Dim panel As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44, .Padding = New Padding(12, 4, 12, 4)}
        Dim btnNew As New Button With {.Text = "New", .Width = 100}
        Dim btnSave As New Button With {.Text = "Save", .Width = 100}
        Dim btnDelete As New Button With {.Text = "Delete", .Width = 100}
        Dim btnRefresh As New Button With {.Text = "Refresh", .Width = 100}

        AddHandler btnNew.Click, Sub() clearHandler()
        AddHandler btnSave.Click, saveHandler
        AddHandler btnDelete.Click, deleteHandler
        AddHandler btnRefresh.Click, Sub() AcademicManagementForm_Load(Nothing, EventArgs.Empty)

        panel.Controls.AddRange({btnNew, btnSave, btnDelete, btnRefresh})
        Return panel
    End Function

    Private Sub LoadLookups()
        BindComboBox(cboSubjectCourse, "SELECT course_id, CONCAT(course_code, ' - ', course_name) AS display_name FROM courses ORDER BY course_code;", "display_name", "course_id")
        BindComboBox(cboScheduleSubject, "SELECT subject_id, CONCAT(subject_code, ' - ', subject_name) AS display_name FROM subjects ORDER BY subject_code;", "display_name", "subject_id")
        BindComboBox(cboScheduleFaculty, "SELECT faculty_id, CONCAT(last_name, ', ', first_name) AS display_name FROM faculty ORDER BY last_name, first_name;", "display_name", "faculty_id")
        BindComboBox(cboScheduleTerm, "SELECT term_id, CONCAT(school_year, ' ', semester) AS display_name FROM academic_terms ORDER BY term_id DESC;", "display_name", "term_id")
        BindComboBox(cboScheduleCourse, "SELECT course_id, CONCAT(course_code, ' - ', course_name) AS display_name FROM courses ORDER BY course_code;", "display_name", "course_id")
        BindComboBox(cboFacultyUser, "SELECT user_id, CONCAT(username, ' - ', full_name) AS display_name FROM users WHERE role = 'FACULTY' ORDER BY username;", "display_name", "user_id")
        cboSubjectCourse.SelectedIndex = -1
        cboScheduleSubject.SelectedIndex = -1
        cboScheduleFaculty.SelectedIndex = -1
        cboScheduleTerm.SelectedIndex = -1
        cboScheduleCourse.SelectedIndex = -1
        cboFacultyUser.SelectedIndex = -1
    End Sub

    Private Sub LoadCourses()
        dgvCourses.DataSource = ExecuteDataTable("SELECT course_id, course_code, course_name, description, total_years, status FROM courses ORDER BY course_id DESC;")
        ResetGridSelection(dgvCourses)
    End Sub

    Private Sub LoadSubjects()
        dgvSubjects.DataSource = ExecuteDataTable("SELECT subject_id, course_id, subject_code, subject_name, description, units, year_level, semester, lecture_hours, lab_hours, status FROM subjects ORDER BY subject_code;")
        ResetGridSelection(dgvSubjects)
    End Sub

    Private Sub LoadFaculty()
        dgvFaculty.DataSource = ExecuteDataTable("SELECT faculty_id, user_id, employee_number, first_name, last_name, middle_name, email, contact_number, department, status FROM faculty ORDER BY last_name, first_name;")
        ResetGridSelection(dgvFaculty)
    End Sub

    Private Sub LoadTerms()
        dgvTerms.DataSource = ExecuteDataTable("SELECT term_id, school_year, semester, start_date, end_date, is_active FROM academic_terms ORDER BY term_id DESC;")
        ResetGridSelection(dgvTerms)
    End Sub

    Private Sub LoadSchedules()
        dgvSchedules.DataSource = ExecuteDataTable(
            "SELECT s.schedule_id, s.subject_id, sub.subject_code, sub.subject_name, s.faculty_id, CONCAT(f.last_name, ', ', f.first_name) AS faculty_name, " &
            "s.term_id, CONCAT(t.school_year, ' ', t.semester) AS term_name, s.course_id, s.section, s.room, s.day_of_week, s.time_start, s.time_end, s.max_slots, s.available_slots, s.status " &
            "FROM schedules s " &
            "LEFT JOIN subjects sub ON s.subject_id = sub.subject_id " &
            "LEFT JOIN faculty f ON s.faculty_id = f.faculty_id " &
            "LEFT JOIN academic_terms t ON s.term_id = t.term_id ORDER BY s.schedule_id DESC;")
        ResetGridSelection(dgvSchedules)
    End Sub

    Private Sub SaveCourse(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtCourseCode.Text) OrElse String.IsNullOrWhiteSpace(txtCourseName.Text) Then
            ShowError("Course code and course name are required.")
            Return
        End If
        If String.IsNullOrWhiteSpace(cboCourseStatus.Text) Then
            ShowError("Select a course status.")
            Return
        End If
        If Not ConfirmAction("Save this course record?", Text) Then
            Return
        End If

        Dim parameters = New List(Of MySqlParameter) From {
            New MySqlParameter("@course_code", txtCourseCode.Text.Trim()),
            New MySqlParameter("@course_name", txtCourseName.Text.Trim()),
            New MySqlParameter("@description", NullableValue(txtCourseDescription.Text.Trim())),
            New MySqlParameter("@total_years", Convert.ToInt32(nudCourseYears.Value)),
            New MySqlParameter("@status", cboCourseStatus.Text)
        }

        If String.IsNullOrWhiteSpace(txtCourseId.Text) Then
            ExecuteNonQuery("INSERT INTO courses (course_code, course_name, description, total_years, status) VALUES (@course_code, @course_name, @description, @total_years, @status);", parameters)
        Else
            parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtCourseId.Text)))
            ExecuteNonQuery("UPDATE courses SET course_code = @course_code, course_name = @course_name, description = @description, total_years = @total_years, status = @status WHERE course_id = @id;", parameters)
        End If

        LoadCourses()
        ClearCourse()
    End Sub

    Private Sub DeleteCourse(sender As Object, e As EventArgs)
        DeleteSimple("courses", "course_id", txtCourseId, AddressOf LoadCourses, AddressOf ClearCourse)
    End Sub

    Private Sub SaveSubject(sender As Object, e As EventArgs)
        If cboSubjectCourse.SelectedValue Is Nothing OrElse String.IsNullOrWhiteSpace(txtSubjectCode.Text) OrElse String.IsNullOrWhiteSpace(txtSubjectName.Text) OrElse String.IsNullOrWhiteSpace(cboSubjectSemester.Text) OrElse String.IsNullOrWhiteSpace(cboSubjectStatus.Text) Then
            ShowError("Course, subject code, subject name, semester, and status are required.")
            Return
        End If
        If Not ConfirmAction("Save this subject record?", Text) Then
            Return
        End If

        Dim parameters = New List(Of MySqlParameter) From {
            New MySqlParameter("@course_id", Convert.ToInt32(cboSubjectCourse.SelectedValue)),
            New MySqlParameter("@code", txtSubjectCode.Text.Trim()),
            New MySqlParameter("@name", txtSubjectName.Text.Trim()),
            New MySqlParameter("@description", NullableValue(txtSubjectDescription.Text.Trim())),
            New MySqlParameter("@units", Convert.ToInt32(nudUnits.Value)),
            New MySqlParameter("@year_level", Convert.ToInt32(nudSubjectYear.Value)),
            New MySqlParameter("@semester", cboSubjectSemester.Text),
            New MySqlParameter("@lecture_hours", nudLectureHours.Value),
            New MySqlParameter("@lab_hours", nudLabHours.Value),
            New MySqlParameter("@status", cboSubjectStatus.Text)
        }

        If String.IsNullOrWhiteSpace(txtSubjectId.Text) Then
            ExecuteNonQuery("INSERT INTO subjects (course_id, subject_code, subject_name, description, units, year_level, semester, lecture_hours, lab_hours, status) VALUES (@course_id, @code, @name, @description, @units, @year_level, @semester, @lecture_hours, @lab_hours, @status);", parameters)
        Else
            parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtSubjectId.Text)))
            ExecuteNonQuery("UPDATE subjects SET course_id = @course_id, subject_code = @code, subject_name = @name, description = @description, units = @units, year_level = @year_level, semester = @semester, lecture_hours = @lecture_hours, lab_hours = @lab_hours, status = @status WHERE subject_id = @id;", parameters)
        End If

        LoadSubjects()
        LoadLookups()
        ClearSubject()
    End Sub

    Private Sub DeleteSubject(sender As Object, e As EventArgs)
        DeleteSimple("subjects", "subject_id", txtSubjectId, AddressOf ReloadSubjectsAndLookups, AddressOf ClearSubject)
    End Sub

    Private Sub SaveFaculty(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtFacultyFirst.Text) OrElse String.IsNullOrWhiteSpace(txtFacultyLast.Text) Then
            ShowError("Faculty first name and last name are required.")
            Return
        End If
        If Not ConfirmAction("Save this faculty record?", Text) Then
            Return
        End If

        If Not String.IsNullOrWhiteSpace(txtFacultyId.Text) AndAlso Not currentFacultyUserId.HasValue Then
            ShowError("The linked faculty user could not be determined for this record.")
            Return
        End If

        If cboFacultyUser.SelectedValue Is Nothing Then
            ShowError("Select a faculty user account.")
            Return
        End If

        currentFacultyUserId = Convert.ToInt32(cboFacultyUser.SelectedValue)

        If String.IsNullOrWhiteSpace(txtFacultyId.Text) AndAlso String.IsNullOrWhiteSpace(txtEmployeeNumber.Text) Then
            txtEmployeeNumber.Text = GenerateNextEmployeeNumber()
        End If
        If String.IsNullOrWhiteSpace(cboFacultyStatus.Text) Then
            ShowError("Select a faculty status.")
            Return
        End If
        currentFacultyEmployeeNumber = txtEmployeeNumber.Text.Trim()
        currentFacultyMiddleName = txtFacultyMiddle.Text.Trim()
        currentFacultyDepartment = txtFacultyDepartment.Text.Trim()
        currentFacultyStatus = cboFacultyStatus.Text

        Dim parameters = New List(Of MySqlParameter) From {
            New MySqlParameter("@user_id", currentFacultyUserId.Value),
            New MySqlParameter("@employee_number", currentFacultyEmployeeNumber),
            New MySqlParameter("@first_name", txtFacultyFirst.Text.Trim()),
            New MySqlParameter("@last_name", txtFacultyLast.Text.Trim()),
            New MySqlParameter("@middle_name", NullableValue(currentFacultyMiddleName)),
            New MySqlParameter("@email", NullableValue(txtFacultyEmail.Text.Trim())),
            New MySqlParameter("@contact", NullableValue(txtFacultyContact.Text.Trim())),
            New MySqlParameter("@department", NullableValue(currentFacultyDepartment)),
            New MySqlParameter("@status", currentFacultyStatus)
        }

        If String.IsNullOrWhiteSpace(txtFacultyId.Text) Then
            ExecuteNonQuery("INSERT INTO faculty (user_id, employee_number, first_name, last_name, middle_name, email, contact_number, department, status) VALUES (@user_id, @employee_number, @first_name, @last_name, @middle_name, @email, @contact, @department, @status);", parameters)
        Else
            parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtFacultyId.Text)))
            ExecuteNonQuery("UPDATE faculty SET user_id = @user_id, employee_number = @employee_number, first_name = @first_name, last_name = @last_name, middle_name = @middle_name, email = @email, contact_number = @contact, department = @department, status = @status WHERE faculty_id = @id;", parameters)
        End If

        LoadFaculty()
        LoadLookups()
        ClearFaculty()
    End Sub

    Private Sub DeleteFaculty(sender As Object, e As EventArgs)
        DeleteSimple("faculty", "faculty_id", txtFacultyId, AddressOf ReloadFacultyAndLookups, AddressOf ClearFaculty)
    End Sub

    Private Sub SaveTerm(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtSchoolYear.Text) OrElse String.IsNullOrWhiteSpace(cboSemester.Text) Then
            ShowError("School year and semester are required.")
            Return
        End If
        If dtTermEnd.Value.Date < dtTermStart.Value.Date Then
            ShowError("End date cannot be earlier than the start date.")
            Return
        End If
        If Not ConfirmAction("Save this academic term?", Text) Then
            Return
        End If

        Dim parameters = New List(Of MySqlParameter) From {
            New MySqlParameter("@school_year", txtSchoolYear.Text.Trim()),
            New MySqlParameter("@semester", cboSemester.Text),
            New MySqlParameter("@start_date", dtTermStart.Value.Date),
            New MySqlParameter("@end_date", dtTermEnd.Value.Date),
            New MySqlParameter("@is_active", chkTermActive.Checked)
        }

        If String.IsNullOrWhiteSpace(txtTermId.Text) Then
            ExecuteNonQuery("INSERT INTO academic_terms (school_year, semester, start_date, end_date, is_active) VALUES (@school_year, @semester, @start_date, @end_date, @is_active);", parameters)
        Else
            parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtTermId.Text)))
            ExecuteNonQuery("UPDATE academic_terms SET school_year = @school_year, semester = @semester, start_date = @start_date, end_date = @end_date, is_active = @is_active WHERE term_id = @id;", parameters)
        End If

        LoadTerms()
        LoadLookups()
        ClearTerm()
    End Sub

    Private Sub DeleteTerm(sender As Object, e As EventArgs)
        DeleteSimple("academic_terms", "term_id", txtTermId, AddressOf ReloadTermsAndLookups, AddressOf ClearTerm)
    End Sub

    Private Sub SaveSchedule(sender As Object, e As EventArgs)
        If cboScheduleSubject.SelectedValue Is Nothing OrElse cboScheduleFaculty.SelectedValue Is Nothing OrElse cboScheduleTerm.SelectedValue Is Nothing OrElse cboScheduleCourse.SelectedValue Is Nothing OrElse String.IsNullOrWhiteSpace(cboScheduleStatus.Text) Then
            ShowError("Subject, faculty, term, course, and status are required.")
            Return
        End If
        If Not ConfirmAction("Save this schedule record?", Text) Then
            Return
        End If
        If dtEnd.Value <= dtStart.Value Then
            ShowError("Time end must be later than time start.")
            Return
        End If

        Dim parameters = New List(Of MySqlParameter) From {
            New MySqlParameter("@subject_id", Convert.ToInt32(cboScheduleSubject.SelectedValue)),
            New MySqlParameter("@faculty_id", Convert.ToInt32(cboScheduleFaculty.SelectedValue)),
            New MySqlParameter("@term_id", Convert.ToInt32(cboScheduleTerm.SelectedValue)),
            New MySqlParameter("@course_id", Convert.ToInt32(cboScheduleCourse.SelectedValue)),
            New MySqlParameter("@section", NullableValue(txtSection.Text.Trim())),
            New MySqlParameter("@room", NullableValue(txtRoom.Text.Trim())),
            New MySqlParameter("@day_of_week", txtDay.Text.Trim()),
            New MySqlParameter("@time_start", dtStart.Value.ToString("HH:mm:ss")),
            New MySqlParameter("@time_end", dtEnd.Value.ToString("HH:mm:ss")),
            New MySqlParameter("@max_slots", Convert.ToInt32(nudMaxSlots.Value)),
            New MySqlParameter("@available_slots", Convert.ToInt32(nudAvailableSlots.Value)),
            New MySqlParameter("@status", cboScheduleStatus.Text)
        }

        If String.IsNullOrWhiteSpace(txtDay.Text) Then
            ShowError("Day of week is required.")
            Return
        End If

        If String.IsNullOrWhiteSpace(txtScheduleId.Text) Then
            ExecuteNonQuery(
                "INSERT INTO schedules (subject_id, faculty_id, term_id, course_id, section, room, day_of_week, time_start, time_end, max_slots, available_slots, status) " &
                "VALUES (@subject_id, @faculty_id, @term_id, @course_id, @section, @room, @day_of_week, @time_start, @time_end, @max_slots, @available_slots, @status);",
                parameters)
        Else
            parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtScheduleId.Text)))
            ExecuteNonQuery(
                "UPDATE schedules SET subject_id = @subject_id, faculty_id = @faculty_id, term_id = @term_id, course_id = @course_id, section = @section, room = @room, day_of_week = @day_of_week, " &
                "time_start = @time_start, time_end = @time_end, max_slots = @max_slots, available_slots = @available_slots, status = @status WHERE schedule_id = @id;",
                parameters)
        End If

        LoadSchedules()
        ClearSchedule()
    End Sub

    Private Sub DeleteSchedule(sender As Object, e As EventArgs)
        DeleteSimple("schedules", "schedule_id", txtScheduleId, AddressOf LoadSchedules, AddressOf ClearSchedule)
    End Sub

    Private Sub DeleteSimple(tableName As String, keyName As String, keyTextBox As TextBox, reload As Action, clear As Action)
        If String.IsNullOrWhiteSpace(keyTextBox.Text) Then
            Return
        End If
        If Not ConfirmAction($"Delete this {tableName} record?", Text) Then
            Return
        End If

        ExecuteNonQuery($"DELETE FROM {tableName} WHERE {keyName} = @id;", New List(Of MySqlParameter) From {
            New MySqlParameter("@id", Convert.ToInt32(keyTextBox.Text))
        })
        reload()
        clear()
    End Sub

    Private Sub DgvCourses_SelectionChanged(sender As Object, e As EventArgs)
        If dgvCourses.CurrentRow Is Nothing Then Return
        txtCourseId.Text = dgvCourses.CurrentRow.Cells("course_id").Value.ToString()
        currentCourseCode = dgvCourses.CurrentRow.Cells("course_code").Value.ToString()
        txtCourseCode.Text = currentCourseCode
        txtCourseName.Text = dgvCourses.CurrentRow.Cells("course_name").Value.ToString()
        txtCourseDescription.Text = dgvCourses.CurrentRow.Cells("description").Value.ToString()
        nudCourseYears.Value = Convert.ToDecimal(dgvCourses.CurrentRow.Cells("total_years").Value)
        cboCourseStatus.Text = dgvCourses.CurrentRow.Cells("status").Value.ToString()
    End Sub

    Private Sub DgvSubjects_SelectionChanged(sender As Object, e As EventArgs)
        If dgvSubjects.CurrentRow Is Nothing Then Return
        txtSubjectId.Text = dgvSubjects.CurrentRow.Cells("subject_id").Value.ToString()
        If Not IsDBNull(dgvSubjects.CurrentRow.Cells("course_id").Value) Then cboSubjectCourse.SelectedValue = dgvSubjects.CurrentRow.Cells("course_id").Value Else cboSubjectCourse.SelectedIndex = -1
        txtSubjectCode.Text = dgvSubjects.CurrentRow.Cells("subject_code").Value.ToString()
        txtSubjectName.Text = dgvSubjects.CurrentRow.Cells("subject_name").Value.ToString()
        txtSubjectDescription.Text = dgvSubjects.CurrentRow.Cells("description").Value.ToString()
        nudUnits.Value = Convert.ToDecimal(dgvSubjects.CurrentRow.Cells("units").Value)
        nudSubjectYear.Value = If(IsDBNull(dgvSubjects.CurrentRow.Cells("year_level").Value), nudSubjectYear.Minimum, Convert.ToDecimal(dgvSubjects.CurrentRow.Cells("year_level").Value))
        cboSubjectSemester.Text = dgvSubjects.CurrentRow.Cells("semester").Value.ToString()
        nudLectureHours.Value = If(IsDBNull(dgvSubjects.CurrentRow.Cells("lecture_hours").Value), 0D, Convert.ToDecimal(dgvSubjects.CurrentRow.Cells("lecture_hours").Value))
        nudLabHours.Value = If(IsDBNull(dgvSubjects.CurrentRow.Cells("lab_hours").Value), 0D, Convert.ToDecimal(dgvSubjects.CurrentRow.Cells("lab_hours").Value))
        cboSubjectStatus.Text = dgvSubjects.CurrentRow.Cells("status").Value.ToString()
    End Sub

    Private Sub DgvFaculty_SelectionChanged(sender As Object, e As EventArgs)
        If dgvFaculty.CurrentRow Is Nothing Then Return
        txtFacultyId.Text = dgvFaculty.CurrentRow.Cells("faculty_id").Value.ToString()
        currentFacultyUserId = Convert.ToInt32(dgvFaculty.CurrentRow.Cells("user_id").Value)
        cboFacultyUser.SelectedValue = currentFacultyUserId.Value
        currentFacultyEmployeeNumber = dgvFaculty.CurrentRow.Cells("employee_number").Value.ToString()
        txtEmployeeNumber.Text = currentFacultyEmployeeNumber
        currentFacultyMiddleName = dgvFaculty.CurrentRow.Cells("middle_name").Value.ToString()
        txtFacultyMiddle.Text = currentFacultyMiddleName
        currentFacultyDepartment = dgvFaculty.CurrentRow.Cells("department").Value.ToString()
        txtFacultyDepartment.Text = currentFacultyDepartment
        currentFacultyStatus = dgvFaculty.CurrentRow.Cells("status").Value.ToString()
        cboFacultyStatus.Text = currentFacultyStatus
        txtFacultyFirst.Text = dgvFaculty.CurrentRow.Cells("first_name").Value.ToString()
        txtFacultyLast.Text = dgvFaculty.CurrentRow.Cells("last_name").Value.ToString()
        txtFacultyEmail.Text = dgvFaculty.CurrentRow.Cells("email").Value.ToString()
        txtFacultyContact.Text = dgvFaculty.CurrentRow.Cells("contact_number").Value.ToString()
    End Sub

    Private Sub DgvTerms_SelectionChanged(sender As Object, e As EventArgs)
        If dgvTerms.CurrentRow Is Nothing Then Return
        txtTermId.Text = dgvTerms.CurrentRow.Cells("term_id").Value.ToString()
        txtSchoolYear.Text = dgvTerms.CurrentRow.Cells("school_year").Value.ToString()
        cboSemester.Text = dgvTerms.CurrentRow.Cells("semester").Value.ToString()
        If Not IsDBNull(dgvTerms.CurrentRow.Cells("start_date").Value) Then dtTermStart.Value = Convert.ToDateTime(dgvTerms.CurrentRow.Cells("start_date").Value)
        If Not IsDBNull(dgvTerms.CurrentRow.Cells("end_date").Value) Then dtTermEnd.Value = Convert.ToDateTime(dgvTerms.CurrentRow.Cells("end_date").Value)
        chkTermActive.Checked = Convert.ToBoolean(dgvTerms.CurrentRow.Cells("is_active").Value)
    End Sub

    Private Sub DgvSchedules_SelectionChanged(sender As Object, e As EventArgs)
        If dgvSchedules.CurrentRow Is Nothing Then Return
        txtScheduleId.Text = dgvSchedules.CurrentRow.Cells("schedule_id").Value.ToString()
        cboScheduleSubject.SelectedValue = dgvSchedules.CurrentRow.Cells("subject_id").Value
        cboScheduleFaculty.SelectedValue = dgvSchedules.CurrentRow.Cells("faculty_id").Value
        cboScheduleTerm.SelectedValue = dgvSchedules.CurrentRow.Cells("term_id").Value
        currentScheduleCourseId = If(IsDBNull(dgvSchedules.CurrentRow.Cells("course_id").Value), CType(Nothing, Integer?), Convert.ToInt32(dgvSchedules.CurrentRow.Cells("course_id").Value))
        If currentScheduleCourseId.HasValue Then cboScheduleCourse.SelectedValue = currentScheduleCourseId.Value
        currentScheduleStatus = dgvSchedules.CurrentRow.Cells("status").Value.ToString()
        cboScheduleStatus.Text = currentScheduleStatus
        txtSection.Text = dgvSchedules.CurrentRow.Cells("section").Value.ToString()
        txtRoom.Text = dgvSchedules.CurrentRow.Cells("room").Value.ToString()
        txtDay.Text = dgvSchedules.CurrentRow.Cells("day_of_week").Value.ToString()
        dtStart.Value = Date.Today.Add(TimeSpan.Parse(dgvSchedules.CurrentRow.Cells("time_start").Value.ToString()))
        dtEnd.Value = Date.Today.Add(TimeSpan.Parse(dgvSchedules.CurrentRow.Cells("time_end").Value.ToString()))
        nudMaxSlots.Value = Convert.ToDecimal(dgvSchedules.CurrentRow.Cells("max_slots").Value)
        nudAvailableSlots.Value = Convert.ToDecimal(dgvSchedules.CurrentRow.Cells("available_slots").Value)
    End Sub

    Private Sub ClearCourse()
        txtCourseId.Clear()
        currentCourseCode = String.Empty
        txtCourseCode.Text = GenerateNextCourseCode()
        txtCourseName.Clear()
        txtCourseDescription.Clear()
        nudCourseYears.Value = 4
        cboCourseStatus.SelectedIndex = 0
    End Sub

    Private Sub ClearSubject()
        txtSubjectId.Clear()
        If cboSubjectCourse.Items.Count > 0 Then cboSubjectCourse.SelectedIndex = -1
        txtSubjectCode.Clear()
        txtSubjectName.Clear()
        txtSubjectDescription.Clear()
        nudUnits.Value = 1
        nudSubjectYear.Value = 1
        cboSubjectSemester.SelectedIndex = -1
        nudLectureHours.Value = 0
        nudLabHours.Value = 0
        cboSubjectStatus.SelectedIndex = 0
    End Sub

    Private Sub ClearFaculty()
        txtFacultyId.Clear()
        currentFacultyUserId = Nothing
        currentFacultyEmployeeNumber = String.Empty
        currentFacultyMiddleName = String.Empty
        currentFacultyDepartment = String.Empty
        currentFacultyStatus = "ACTIVE"
        If cboFacultyUser.Items.Count > 0 Then cboFacultyUser.SelectedIndex = -1
        txtEmployeeNumber.Clear()
        txtFacultyFirst.Clear()
        txtFacultyLast.Clear()
        txtFacultyMiddle.Clear()
        txtFacultyEmail.Clear()
        txtFacultyContact.Clear()
        txtFacultyDepartment.Clear()
        cboFacultyStatus.SelectedIndex = 0
    End Sub

    Private Sub ClearTerm()
        txtTermId.Clear()
        txtSchoolYear.Clear()
        cboSemester.SelectedIndex = -1
        dtTermStart.Value = Date.Today
        dtTermEnd.Value = Date.Today
        chkTermActive.Checked = True
    End Sub

    Private Sub ClearSchedule()
        txtScheduleId.Clear()
        currentScheduleCourseId = Nothing
        currentScheduleStatus = "OPEN"
        cboScheduleSubject.SelectedIndex = -1
        cboScheduleFaculty.SelectedIndex = -1
        cboScheduleTerm.SelectedIndex = -1
        cboScheduleCourse.SelectedIndex = -1
        cboScheduleStatus.SelectedIndex = 0
        txtSection.Clear()
        txtRoom.Clear()
        txtDay.Clear()
        dtStart.Value = Date.Today.AddHours(8)
        dtEnd.Value = Date.Today.AddHours(9)
        nudMaxSlots.Value = 0
        nudAvailableSlots.Value = 0
    End Sub

    Private Sub ReloadSubjectsAndLookups()
        LoadSubjects()
        LoadLookups()
    End Sub

    Private Sub ReloadFacultyAndLookups()
        LoadFaculty()
        LoadLookups()
    End Sub

    Private Sub ReloadTermsAndLookups()
        LoadTerms()
        LoadLookups()
    End Sub

End Class
