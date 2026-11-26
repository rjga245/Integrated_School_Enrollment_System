<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class EnrollmentForm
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
    Friend WithEvents topPanel As Panel
    Friend WithEvents buttonPanel As FlowLayoutPanel
    Friend WithEvents splitMain As SplitContainer
    Friend WithEvents rightSplit As SplitContainer
    Friend WithEvents dgvEnrollments As DataGridView
    Friend WithEvents dgvSchedules As DataGridView
    Friend WithEvents dgvDetails As DataGridView
    Friend WithEvents txtEnrollmentId As TextBox
    Friend WithEvents cboStudent As ComboBox
    Friend WithEvents cboTerm As ComboBox
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents dtEnrollmentDate As DateTimePicker
    Friend WithEvents btnNew As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnAddSchedule As Button
    Friend WithEvents btnRemoveSchedule As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblEnrollmentId As Label
    Friend WithEvents lblStudent As Label
    Friend WithEvents lblTerm As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblDate As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        topPanel = New Panel()
        lblDate = New Label()
        dtEnrollmentDate = New DateTimePicker()
        lblStatus = New Label()
        cboStatus = New ComboBox()
        lblTerm = New Label()
        cboTerm = New ComboBox()
        lblStudent = New Label()
        cboStudent = New ComboBox()
        lblEnrollmentId = New Label()
        txtEnrollmentId = New TextBox()
        buttonPanel = New FlowLayoutPanel()
        btnNew = New Button()
        btnSave = New Button()
        btnDelete = New Button()
        btnAddSchedule = New Button()
        btnRemoveSchedule = New Button()
        btnRefresh = New Button()
        splitMain = New SplitContainer()
        dgvEnrollments = New DataGridView()
        rightSplit = New SplitContainer()
        dgvSchedules = New DataGridView()
        dgvDetails = New DataGridView()
        topPanel.SuspendLayout()
        buttonPanel.SuspendLayout()
        CType(splitMain, ComponentModel.ISupportInitialize).BeginInit()
        splitMain.Panel1.SuspendLayout()
        splitMain.Panel2.SuspendLayout()
        splitMain.SuspendLayout()
        CType(rightSplit, ComponentModel.ISupportInitialize).BeginInit()
        rightSplit.Panel1.SuspendLayout()
        rightSplit.Panel2.SuspendLayout()
        rightSplit.SuspendLayout()
        CType(dgvEnrollments, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvSchedules, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvDetails, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        'topPanel
        '
        topPanel.Controls.Add(lblDate)
        topPanel.Controls.Add(dtEnrollmentDate)
        topPanel.Controls.Add(lblStatus)
        topPanel.Controls.Add(cboStatus)
        topPanel.Controls.Add(lblTerm)
        topPanel.Controls.Add(cboTerm)
        topPanel.Controls.Add(lblStudent)
        topPanel.Controls.Add(cboStudent)
        topPanel.Controls.Add(lblEnrollmentId)
        topPanel.Controls.Add(txtEnrollmentId)
        topPanel.Dock = DockStyle.Top
        topPanel.BackColor = Color.White
        topPanel.Location = New Point(0, 0)
        topPanel.Name = "topPanel"
        topPanel.Padding = New Padding(12)
        topPanel.Size = New Size(1300, 130)
        topPanel.TabIndex = 0
        '
        'lblDate
        '
        lblDate.AutoSize = True
        lblDate.Location = New Point(972, 10)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(41, 20)
        lblDate.TabIndex = 8
        lblDate.Text = "Date"
        '
        'dtEnrollmentDate
        '
        dtEnrollmentDate.Format = DateTimePickerFormat.Short
        dtEnrollmentDate.Location = New Point(972, 34)
        dtEnrollmentDate.Name = "dtEnrollmentDate"
        dtEnrollmentDate.Size = New Size(210, 27)
        dtEnrollmentDate.TabIndex = 9
        '
        'lblStatus
        '
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(732, 10)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(49, 20)
        lblStatus.TabIndex = 6
        lblStatus.Text = "Status"
        '
        'cboStatus
        '
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboStatus.FormattingEnabled = True
        cboStatus.Items.AddRange(New Object() {"PENDING", "ENROLLED", "CANCELLED"})
        cboStatus.Location = New Point(732, 34)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(210, 28)
        cboStatus.TabIndex = 7
        '
        'lblTerm
        '
        lblTerm.AutoSize = True
        lblTerm.Location = New Point(492, 10)
        lblTerm.Name = "lblTerm"
        lblTerm.Size = New Size(42, 20)
        lblTerm.TabIndex = 4
        lblTerm.Text = "Term"
        '
        'cboTerm
        '
        cboTerm.DropDownStyle = ComboBoxStyle.DropDownList
        cboTerm.FormattingEnabled = True
        cboTerm.Location = New Point(492, 34)
        cboTerm.Name = "cboTerm"
        cboTerm.Size = New Size(210, 28)
        cboTerm.TabIndex = 5
        '
        'lblStudent
        '
        lblStudent.AutoSize = True
        lblStudent.Location = New Point(252, 10)
        lblStudent.Name = "lblStudent"
        lblStudent.Size = New Size(57, 20)
        lblStudent.TabIndex = 2
        lblStudent.Text = "Student"
        '
        'cboStudent
        '
        cboStudent.DropDownStyle = ComboBoxStyle.DropDownList
        cboStudent.FormattingEnabled = True
        cboStudent.Location = New Point(252, 34)
        cboStudent.Name = "cboStudent"
        cboStudent.Size = New Size(210, 28)
        cboStudent.TabIndex = 3
        '
        'lblEnrollmentId
        '
        lblEnrollmentId.AutoSize = True
        lblEnrollmentId.Location = New Point(12, 10)
        lblEnrollmentId.Name = "lblEnrollmentId"
        lblEnrollmentId.Size = New Size(93, 20)
        lblEnrollmentId.TabIndex = 0
        lblEnrollmentId.Text = "Enrollment ID"
        '
        'txtEnrollmentId
        '
        txtEnrollmentId.Location = New Point(12, 34)
        txtEnrollmentId.Name = "txtEnrollmentId"
        txtEnrollmentId.ReadOnly = True
        txtEnrollmentId.Size = New Size(210, 27)
        txtEnrollmentId.TabIndex = 1
        '
        'buttonPanel
        '
        buttonPanel.Controls.Add(btnNew)
        buttonPanel.Controls.Add(btnSave)
        buttonPanel.Controls.Add(btnDelete)
        buttonPanel.Controls.Add(btnAddSchedule)
        buttonPanel.Controls.Add(btnRemoveSchedule)
        buttonPanel.Controls.Add(btnRefresh)
        buttonPanel.Dock = DockStyle.Top
        buttonPanel.BackColor = Color.FromArgb(247, 241, 232)
        buttonPanel.Location = New Point(0, 130)
        buttonPanel.Name = "buttonPanel"
        buttonPanel.Padding = New Padding(12, 8, 12, 8)
        buttonPanel.Size = New Size(1300, 52)
        buttonPanel.TabIndex = 1
        '
        'btnNew
        '
        btnNew.Location = New Point(15, 11)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(100, 32)
        btnNew.TabIndex = 0
        btnNew.Text = "Clear"
        btnNew.BackColor = Color.FromArgb(122, 28, 43)
        btnNew.FlatStyle = FlatStyle.Flat
        btnNew.FlatAppearance.BorderSize = 0
        btnNew.ForeColor = Color.White
        btnNew.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        btnSave.Location = New Point(121, 11)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(100, 32)
        btnSave.TabIndex = 1
        btnSave.Text = "Save"
        btnSave.BackColor = Color.FromArgb(122, 28, 43)
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.ForeColor = Color.White
        btnSave.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        btnDelete.Location = New Point(227, 11)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(100, 32)
        btnDelete.TabIndex = 2
        btnDelete.Text = "Delete"
        btnDelete.BackColor = Color.FromArgb(122, 28, 43)
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.FlatAppearance.BorderSize = 0
        btnDelete.ForeColor = Color.White
        btnDelete.UseVisualStyleBackColor = False
        '
        'btnAddSchedule
        '
        btnAddSchedule.Location = New Point(333, 11)
        btnAddSchedule.Name = "btnAddSchedule"
        btnAddSchedule.Size = New Size(170, 32)
        btnAddSchedule.TabIndex = 3
        btnAddSchedule.Text = "Add Selected Schedule"
        btnAddSchedule.BackColor = Color.FromArgb(122, 28, 43)
        btnAddSchedule.FlatStyle = FlatStyle.Flat
        btnAddSchedule.FlatAppearance.BorderSize = 0
        btnAddSchedule.ForeColor = Color.White
        btnAddSchedule.UseVisualStyleBackColor = False
        '
        'btnRemoveSchedule
        '
        btnRemoveSchedule.Location = New Point(509, 11)
        btnRemoveSchedule.Name = "btnRemoveSchedule"
        btnRemoveSchedule.Size = New Size(130, 32)
        btnRemoveSchedule.TabIndex = 4
        btnRemoveSchedule.Text = "Remove Detail"
        btnRemoveSchedule.BackColor = Color.FromArgb(122, 28, 43)
        btnRemoveSchedule.FlatStyle = FlatStyle.Flat
        btnRemoveSchedule.FlatAppearance.BorderSize = 0
        btnRemoveSchedule.ForeColor = Color.White
        btnRemoveSchedule.UseVisualStyleBackColor = False
        '
        'btnRefresh
        '
        btnRefresh.Location = New Point(645, 11)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(100, 32)
        btnRefresh.TabIndex = 5
        btnRefresh.Text = "Refresh"
        btnRefresh.BackColor = Color.FromArgb(122, 28, 43)
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.ForeColor = Color.White
        btnRefresh.UseVisualStyleBackColor = False
        '
        'splitMain
        '
        splitMain.Dock = DockStyle.Fill
        splitMain.Location = New Point(0, 182)
        splitMain.Name = "splitMain"
        '
        'splitMain.Panel1
        '
        splitMain.Panel1.Controls.Add(dgvEnrollments)
        '
        'splitMain.Panel2
        '
        splitMain.Panel2.Controls.Add(rightSplit)
        splitMain.Size = New Size(1300, 578)
        splitMain.SplitterDistance = 420
        splitMain.TabIndex = 2
        '
        'rightSplit
        '
        rightSplit.Dock = DockStyle.Fill
        rightSplit.Location = New Point(0, 0)
        rightSplit.Name = "rightSplit"
        rightSplit.Orientation = Orientation.Horizontal
        '
        'rightSplit.Panel1
        '
        rightSplit.Panel1.Controls.Add(dgvSchedules)
        '
        'rightSplit.Panel2
        '
        rightSplit.Panel2.Controls.Add(dgvDetails)
        rightSplit.Size = New Size(876, 578)
        rightSplit.SplitterDistance = 280
        rightSplit.TabIndex = 0
        '
        'dgvEnrollments
        '
        dgvEnrollments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEnrollments.EnableHeadersVisualStyles = False
        dgvEnrollments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(122, 28, 43)
        dgvEnrollments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvEnrollments.ColumnHeadersDefaultCellStyle.Font = New Font("Cambria", 10.5F, FontStyle.Bold)
        dgvEnrollments.DefaultCellStyle.BackColor = Color.White
        dgvEnrollments.DefaultCellStyle.ForeColor = Color.FromArgb(51, 35, 28)
        dgvEnrollments.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 167, 86)
        dgvEnrollments.DefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 35, 28)
        dgvEnrollments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 241, 232)
        dgvEnrollments.GridColor = Color.FromArgb(222, 210, 196)
        dgvEnrollments.BackgroundColor = Color.White
        dgvEnrollments.BorderStyle = BorderStyle.None
        dgvEnrollments.GridColor = Color.FromArgb(231, 223, 212)
        dgvEnrollments.Dock = DockStyle.Fill
        dgvEnrollments.Location = New Point(0, 0)
        dgvEnrollments.Name = "dgvEnrollments"
        dgvEnrollments.RowHeadersWidth = 51
        dgvEnrollments.Size = New Size(420, 578)
        dgvEnrollments.TabIndex = 0
        '
        'dgvSchedules
        '
        dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSchedules.EnableHeadersVisualStyles = False
        dgvSchedules.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(122, 28, 43)
        dgvSchedules.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvSchedules.ColumnHeadersDefaultCellStyle.Font = New Font("Cambria", 10.5F, FontStyle.Bold)
        dgvSchedules.DefaultCellStyle.BackColor = Color.White
        dgvSchedules.DefaultCellStyle.ForeColor = Color.FromArgb(51, 35, 28)
        dgvSchedules.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 167, 86)
        dgvSchedules.DefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 35, 28)
        dgvSchedules.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 241, 232)
        dgvSchedules.GridColor = Color.FromArgb(222, 210, 196)
        dgvSchedules.BackgroundColor = Color.White
        dgvSchedules.BorderStyle = BorderStyle.None
        dgvSchedules.GridColor = Color.FromArgb(231, 223, 212)
        dgvSchedules.Dock = DockStyle.Fill
        dgvSchedules.Location = New Point(0, 0)
        dgvSchedules.Name = "dgvSchedules"
        dgvSchedules.RowHeadersWidth = 51
        dgvSchedules.Size = New Size(876, 280)
        dgvSchedules.TabIndex = 0
        '
        'dgvDetails
        '
        dgvDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetails.EnableHeadersVisualStyles = False
        dgvDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(122, 28, 43)
        dgvDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvDetails.ColumnHeadersDefaultCellStyle.Font = New Font("Cambria", 10.5F, FontStyle.Bold)
        dgvDetails.DefaultCellStyle.BackColor = Color.White
        dgvDetails.DefaultCellStyle.ForeColor = Color.FromArgb(51, 35, 28)
        dgvDetails.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 167, 86)
        dgvDetails.DefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 35, 28)
        dgvDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 241, 232)
        dgvDetails.GridColor = Color.FromArgb(222, 210, 196)
        dgvDetails.BackgroundColor = Color.White
        dgvDetails.BorderStyle = BorderStyle.None
        dgvDetails.GridColor = Color.FromArgb(231, 223, 212)
        dgvDetails.Dock = DockStyle.Fill
        dgvDetails.Location = New Point(0, 0)
        dgvDetails.Name = "dgvDetails"
        dgvDetails.RowHeadersWidth = 51
        dgvDetails.Size = New Size(876, 294)
        dgvDetails.TabIndex = 0
        '
        'EnrollmentForm
        '
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        Font = New Font("Cambria", 10.5F)
        ClientSize = New Size(1300, 760)
        Controls.Add(splitMain)
        Controls.Add(buttonPanel)
        Controls.Add(topPanel)
        Name = "EnrollmentForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "Enrollment Processing"
        topPanel.ResumeLayout(False)
        topPanel.PerformLayout()
        buttonPanel.ResumeLayout(False)
        splitMain.Panel1.ResumeLayout(False)
        splitMain.Panel2.ResumeLayout(False)
        CType(splitMain, ComponentModel.ISupportInitialize).EndInit()
        splitMain.ResumeLayout(False)
        rightSplit.Panel1.ResumeLayout(False)
        rightSplit.Panel2.ResumeLayout(False)
        CType(rightSplit, ComponentModel.ISupportInitialize).EndInit()
        rightSplit.ResumeLayout(False)
        CType(dgvEnrollments, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvSchedules, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvDetails, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        ConfigureGrid(dgvEnrollments)
        ConfigureGrid(dgvSchedules)
        ConfigureGrid(dgvDetails)
    End Sub
End Class














