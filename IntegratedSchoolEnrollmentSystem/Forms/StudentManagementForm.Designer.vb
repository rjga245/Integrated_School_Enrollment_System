<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class StudentManagementForm
    Inherits Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeaderTitle As Label
    Friend WithEvents lblHeaderSub As Label
    Friend WithEvents topPanel As Panel
    Friend WithEvents buttonPanel As FlowLayoutPanel
    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents txtStudentId As TextBox
    Friend WithEvents cboUser As ComboBox
    Friend WithEvents txtStudentNumber As TextBox
    Friend WithEvents cboCourse As ComboBox
    Friend WithEvents nudYearLevel As NumericUpDown
    Friend WithEvents cboStudentStatus As ComboBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents cboGender As ComboBox
    Friend WithEvents dtBirthdate As DateTimePicker
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtContact As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnNew As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblStudentId As Label
    Friend WithEvents lblLinkedUser As Label
    Friend WithEvents lblStudentNumber As Label
    Friend WithEvents lblCourse As Label
    Friend WithEvents lblYearLevel As Label
    Friend WithEvents lblStudentStatus As Label
    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblMiddleName As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents lblBirthdate As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents lblContact As Label
    Friend WithEvents lblEmail As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblHeaderTitle = New Label()
        lblHeaderSub = New Label()
        topPanel = New Panel()
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblContact = New Label()
        txtContact = New TextBox()
        lblAddress = New Label()
        txtAddress = New TextBox()
        lblBirthdate = New Label()
        dtBirthdate = New DateTimePicker()
        lblGender = New Label()
        cboGender = New ComboBox()
        lblMiddleName = New Label()
        txtMiddleName = New TextBox()
        lblLastName = New Label()
        txtLastName = New TextBox()
        lblFirstName = New Label()
        txtFirstName = New TextBox()
        lblStudentNumber = New Label()
        txtStudentNumber = New TextBox()
        lblCourse = New Label()
        cboCourse = New ComboBox()
        lblYearLevel = New Label()
        nudYearLevel = New NumericUpDown()
        lblStudentStatus = New Label()
        cboStudentStatus = New ComboBox()
        lblLinkedUser = New Label()
        cboUser = New ComboBox()
        lblStudentId = New Label()
        txtStudentId = New TextBox()
        buttonPanel = New FlowLayoutPanel()
        btnNew = New Button()
        btnSave = New Button()
        btnDelete = New Button()
        btnRefresh = New Button()
        dgvStudents = New DataGridView()
        pnlHeader.SuspendLayout()
        topPanel.SuspendLayout()
        buttonPanel.SuspendLayout()
        CType(nudYearLevel, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvStudents, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(122, 28, 43)
        pnlHeader.Controls.Add(lblHeaderSub)
        pnlHeader.Controls.Add(lblHeaderTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(20, 16, 20, 12)
        pnlHeader.Size = New Size(1180, 88)
        pnlHeader.TabIndex = 0
        '
        ' lblHeaderTitle
        '
        lblHeaderTitle.AutoSize = True
        lblHeaderTitle.Font = New Font("Cambria", 18.0F, FontStyle.Bold)
        lblHeaderTitle.ForeColor = Color.White
        lblHeaderTitle.Location = New Point(20, 18)
        lblHeaderTitle.Name = "lblHeaderTitle"
        lblHeaderTitle.Size = New Size(312, 36)
        lblHeaderTitle.TabIndex = 0
        lblHeaderTitle.Text = "Student Management"
        '
        ' lblHeaderSub
        '
        lblHeaderSub.AutoSize = True
        lblHeaderSub.Font = New Font("Cambria", 10.5F, FontStyle.Regular)
        lblHeaderSub.ForeColor = Color.FromArgb(255, 239, 222)
        lblHeaderSub.Location = New Point(22, 54)
        lblHeaderSub.Name = "lblHeaderSub"
        lblHeaderSub.Size = New Size(358, 20)
        lblHeaderSub.TabIndex = 1
        lblHeaderSub.Text = "Maintain student profiles, enrollment, and status"
        ' 
        ' topPanel
        ' 
        topPanel.Controls.Add(lblStudentStatus)
        topPanel.Controls.Add(cboStudentStatus)
        topPanel.Controls.Add(lblYearLevel)
        topPanel.Controls.Add(nudYearLevel)
        topPanel.Controls.Add(lblCourse)
        topPanel.Controls.Add(cboCourse)
        topPanel.Controls.Add(lblEmail)
        topPanel.Controls.Add(txtEmail)
        topPanel.Controls.Add(lblContact)
        topPanel.Controls.Add(txtContact)
        topPanel.Controls.Add(lblAddress)
        topPanel.Controls.Add(txtAddress)
        topPanel.Controls.Add(lblBirthdate)
        topPanel.Controls.Add(dtBirthdate)
        topPanel.Controls.Add(lblGender)
        topPanel.Controls.Add(cboGender)
        topPanel.Controls.Add(lblMiddleName)
        topPanel.Controls.Add(txtMiddleName)
        topPanel.Controls.Add(lblLastName)
        topPanel.Controls.Add(txtLastName)
        topPanel.Controls.Add(lblFirstName)
        topPanel.Controls.Add(txtFirstName)
        topPanel.Controls.Add(lblStudentNumber)
        topPanel.Controls.Add(txtStudentNumber)
        topPanel.Controls.Add(lblLinkedUser)
        topPanel.Controls.Add(cboUser)
        topPanel.Controls.Add(lblStudentId)
        topPanel.Controls.Add(txtStudentId)
        topPanel.Dock = DockStyle.Top
        topPanel.BackColor = Color.White
        topPanel.Location = New Point(0, 88)
        topPanel.Name = "topPanel"
        topPanel.Padding = New Padding(16, 12, 16, 12)
        topPanel.Size = New Size(1180, 360)
        topPanel.TabIndex = 1
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(752, 152)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(46, 20)
        lblEmail.TabIndex = 20
        lblEmail.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(752, 176)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(320, 27)
        txtEmail.TabIndex = 21
        ' 
        ' lblContact
        ' 
        lblContact.AutoSize = True
        lblContact.Location = New Point(382, 152)
        lblContact.Name = "lblContact"
        lblContact.Size = New Size(118, 20)
        lblContact.TabIndex = 18
        lblContact.Text = "Contact Number"
        ' 
        ' txtContact
        ' 
        txtContact.Location = New Point(382, 176)
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(320, 27)
        txtContact.TabIndex = 19
        ' 
        ' lblAddress
        ' 
        lblAddress.AutoSize = True
        lblAddress.Location = New Point(12, 152)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(62, 20)
        lblAddress.TabIndex = 16
        lblAddress.Text = "Address"
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(12, 176)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(320, 60)
        txtAddress.TabIndex = 17
        ' 
        ' lblBirthdate
        ' 
        lblBirthdate.AutoSize = True
        lblBirthdate.Location = New Point(752, 82)
        lblBirthdate.Name = "lblBirthdate"
        lblBirthdate.Size = New Size(70, 20)
        lblBirthdate.TabIndex = 14
        lblBirthdate.Text = "Birthdate"
        ' 
        ' dtBirthdate
        ' 
        dtBirthdate.Format = DateTimePickerFormat.Short
        dtBirthdate.Location = New Point(752, 106)
        dtBirthdate.Name = "dtBirthdate"
        dtBirthdate.Size = New Size(320, 27)
        dtBirthdate.TabIndex = 15
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Location = New Point(382, 82)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(57, 20)
        lblGender.TabIndex = 12
        lblGender.Text = "Gender"
        ' 
        ' cboGender
        ' 
        cboGender.DropDownStyle = ComboBoxStyle.DropDownList
        cboGender.FormattingEnabled = True
        cboGender.Items.AddRange(New Object() {"MALE", "FEMALE", "OTHER"})
        cboGender.Location = New Point(382, 106)
        cboGender.Name = "cboGender"
        cboGender.Size = New Size(320, 28)
        cboGender.TabIndex = 13
        ' 
        ' lblMiddleName
        ' 
        lblMiddleName.AutoSize = True
        lblMiddleName.Location = New Point(12, 82)
        lblMiddleName.Name = "lblMiddleName"
        lblMiddleName.Size = New Size(100, 20)
        lblMiddleName.TabIndex = 10
        lblMiddleName.Text = "Middle Name"
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Location = New Point(12, 106)
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.Size = New Size(320, 27)
        txtMiddleName.TabIndex = 11
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Location = New Point(752, 12)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(79, 20)
        lblLastName.TabIndex = 8
        lblLastName.Text = "Last Name"
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(752, 36)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(320, 27)
        txtLastName.TabIndex = 9
        ' 
        ' lblFirstName
        ' 
        lblFirstName.AutoSize = True
        lblFirstName.Location = New Point(382, 12)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(80, 20)
        lblFirstName.TabIndex = 6
        lblFirstName.Text = "First Name"
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(382, 36)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(320, 27)
        txtFirstName.TabIndex = 7
        ' 
        ' lblStudentNumber
        ' 
        lblStudentNumber.AutoSize = True
        lblStudentNumber.Location = New Point(12, 12)
        lblStudentNumber.Name = "lblStudentNumber"
        lblStudentNumber.Size = New Size(118, 20)
        lblStudentNumber.TabIndex = 4
        lblStudentNumber.Text = "Student Number"
        ' 
        ' txtStudentNumber
        ' 
        txtStudentNumber.Location = New Point(12, 36)
        txtStudentNumber.Name = "txtStudentNumber"
        txtStudentNumber.Size = New Size(320, 27)
        txtStudentNumber.TabIndex = 5
        ' 
        lblStudentStatus.AutoSize = True
        lblStudentStatus.Location = New Point(752, 242)
        lblStudentStatus.Name = "lblStudentStatus"
        lblStudentStatus.Size = New Size(97, 20)
        lblStudentStatus.TabIndex = 26
        lblStudentStatus.Text = "Student Status"
        ' 
        ' cboStudentStatus
        ' 
        cboStudentStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboStudentStatus.FormattingEnabled = True
        cboStudentStatus.Items.AddRange(New Object() {"REGULAR", "IRREGULAR", "INACTIVE", "GRADUATED"})
        cboStudentStatus.Location = New Point(752, 266)
        cboStudentStatus.Name = "cboStudentStatus"
        cboStudentStatus.Size = New Size(320, 28)
        cboStudentStatus.TabIndex = 27
        ' 
        ' lblYearLevel
        ' 
        lblYearLevel.AutoSize = True
        lblYearLevel.Location = New Point(382, 242)
        lblYearLevel.Name = "lblYearLevel"
        lblYearLevel.Size = New Size(77, 20)
        lblYearLevel.TabIndex = 24
        lblYearLevel.Text = "Year Level"
        ' 
        ' nudYearLevel
        ' 
        nudYearLevel.Location = New Point(382, 266)
        nudYearLevel.Maximum = New Decimal(New Integer() {8, 0, 0, 0})
        nudYearLevel.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudYearLevel.Name = "nudYearLevel"
        nudYearLevel.Size = New Size(320, 27)
        nudYearLevel.TabIndex = 25
        nudYearLevel.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' lblCourse
        ' 
        lblCourse.AutoSize = True
        lblCourse.Location = New Point(12, 242)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New Size(54, 20)
        lblCourse.TabIndex = 22
        lblCourse.Text = "Course"
        ' 
        ' cboCourse
        ' 
        cboCourse.DropDownStyle = ComboBoxStyle.DropDownList
        cboCourse.FormattingEnabled = True
        cboCourse.Location = New Point(12, 266)
        cboCourse.Name = "cboCourse"
        cboCourse.Size = New Size(320, 28)
        cboCourse.TabIndex = 23
        ' 
        ' lblLinkedUser
        ' 
        lblLinkedUser.AutoSize = True
        lblLinkedUser.Location = New Point(12, 302)
        lblLinkedUser.Name = "lblLinkedUser"
        lblLinkedUser.Size = New Size(85, 20)
        lblLinkedUser.TabIndex = 2
        lblLinkedUser.Text = "Linked User"
        ' 
        ' cboUser
        ' 
        cboUser.DropDownStyle = ComboBoxStyle.DropDownList
        cboUser.FormattingEnabled = True
        cboUser.Location = New Point(12, 326)
        cboUser.Name = "cboUser"
        cboUser.Size = New Size(320, 28)
        cboUser.TabIndex = 3
        ' 
        ' lblStudentId
        ' 
        lblStudentId.AutoSize = True
        lblStudentId.Location = New Point(382, 302)
        lblStudentId.Name = "lblStudentId"
        lblStudentId.Size = New Size(79, 20)
        lblStudentId.TabIndex = 0
        lblStudentId.Text = "Student ID"
        ' 
        ' txtStudentId
        ' 
        txtStudentId.Location = New Point(382, 326)
        txtStudentId.Name = "txtStudentId"
        txtStudentId.ReadOnly = True
        txtStudentId.Size = New Size(320, 27)
        txtStudentId.TabIndex = 1
        ' 
        ' buttonPanel
        ' 
        buttonPanel.Controls.Add(btnNew)
        buttonPanel.Controls.Add(btnSave)
        buttonPanel.Controls.Add(btnDelete)
        buttonPanel.Controls.Add(btnRefresh)
        buttonPanel.Dock = DockStyle.Right
        buttonPanel.FlowDirection = FlowDirection.TopDown
        buttonPanel.BackColor = Color.FromArgb(247, 241, 232)
        buttonPanel.Location = New Point(960, 448)
        buttonPanel.Name = "buttonPanel"
        buttonPanel.Padding = New Padding(16, 18, 16, 16)
        buttonPanel.Size = New Size(220, 252)
        buttonPanel.TabIndex = 2
        buttonPanel.WrapContents = False
        ' 
        ' btnNew
        ' 
        btnNew.Location = New Point(19, 21)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(180, 40)
        btnNew.TabIndex = 0
        btnNew.Text = "Clear"
        btnNew.BackColor = Color.FromArgb(122, 28, 43)
        btnNew.FlatStyle = FlatStyle.Flat
        btnNew.FlatAppearance.BorderSize = 0
        btnNew.ForeColor = Color.White
        btnNew.UseVisualStyleBackColor = False
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(19, 67)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(180, 40)
        btnSave.TabIndex = 1
        btnSave.Text = "Save"
        btnSave.BackColor = Color.FromArgb(122, 28, 43)
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.ForeColor = Color.White
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(19, 113)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(180, 40)
        btnDelete.TabIndex = 2
        btnDelete.Text = "Delete"
        btnDelete.BackColor = Color.FromArgb(122, 28, 43)
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.FlatAppearance.BorderSize = 0
        btnDelete.ForeColor = Color.White
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Location = New Point(19, 159)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(180, 40)
        btnRefresh.TabIndex = 3
        btnRefresh.Text = "Refresh"
        btnRefresh.BackColor = Color.FromArgb(122, 28, 43)
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.ForeColor = Color.White
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' dgvStudents
        ' 
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudents.EnableHeadersVisualStyles = False
        dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(122, 28, 43)
        dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvStudents.ColumnHeadersDefaultCellStyle.Font = New Font("Cambria", 10.5F, FontStyle.Bold)
        dgvStudents.DefaultCellStyle.BackColor = Color.White
        dgvStudents.DefaultCellStyle.ForeColor = Color.FromArgb(51, 35, 28)
        dgvStudents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 167, 86)
        dgvStudents.DefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 35, 28)
        dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 241, 232)
        dgvStudents.GridColor = Color.FromArgb(222, 210, 196)
        dgvStudents.BackgroundColor = Color.White
        dgvStudents.BorderStyle = BorderStyle.None
        dgvStudents.GridColor = Color.FromArgb(231, 223, 212)
        dgvStudents.Dock = DockStyle.Fill
        dgvStudents.Location = New Point(0, 448)
        dgvStudents.Name = "dgvStudents"
        dgvStudents.RowHeadersWidth = 51
        dgvStudents.Size = New Size(960, 252)
        dgvStudents.TabIndex = 3
        ' 
        ' StudentManagementForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        Font = New Font("Cambria", 10.5F)
        ClientSize = New Size(1180, 700)
        Controls.Add(dgvStudents)
        Controls.Add(buttonPanel)
        Controls.Add(topPanel)
        Controls.Add(pnlHeader)
        Name = "StudentManagementForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "S"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        topPanel.ResumeLayout(False)
        topPanel.PerformLayout()
        buttonPanel.ResumeLayout(False)
        CType(nudYearLevel, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvStudents, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class














