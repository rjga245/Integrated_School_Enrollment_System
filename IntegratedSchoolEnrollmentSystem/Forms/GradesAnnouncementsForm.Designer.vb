<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class GradesAnnouncementsForm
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
    Friend WithEvents tabs As TabControl
    Friend WithEvents tabGrades As TabPage
    Friend WithEvents tabAnnouncements As TabPage
    Friend WithEvents dgvGrades As DataGridView
    Friend WithEvents txtGradeId As TextBox
    Friend WithEvents cboEnrollmentDetail As ComboBox
    Friend WithEvents txtPrelim As TextBox
    Friend WithEvents txtMidterm As TextBox
    Friend WithEvents txtPrefinals As TextBox
    Friend WithEvents txtFinals As TextBox
    Friend WithEvents txtFinalGrade As TextBox
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents dgvAnnouncements As DataGridView
    Friend WithEvents txtAnnouncementId As TextBox
    Friend WithEvents txtAnnouncementTitle As TextBox
    Friend WithEvents txtAnnouncementContent As TextBox
    Friend WithEvents btnGradeNew As Button
    Friend WithEvents btnCalculateFinal As Button
    Friend WithEvents btnGradeSave As Button
    Friend WithEvents btnGradeDelete As Button
    Friend WithEvents btnGradeRefresh As Button
    Friend WithEvents btnAnnouncementNew As Button
    Friend WithEvents btnAnnouncementSave As Button
    Friend WithEvents btnAnnouncementDelete As Button
    Friend WithEvents btnAnnouncementRefresh As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        tabs = New TabControl()
        tabGrades = New TabPage()
        tabAnnouncements = New TabPage()
        dgvGrades = New DataGridView()
        txtGradeId = New TextBox()
        cboEnrollmentDetail = New ComboBox()
        txtPrelim = New TextBox()
        txtMidterm = New TextBox()
        txtPrefinals = New TextBox()
        txtFinals = New TextBox()
        txtFinalGrade = New TextBox()
        txtRemarks = New TextBox()
        dgvAnnouncements = New DataGridView()
        txtAnnouncementId = New TextBox()
        txtAnnouncementTitle = New TextBox()
        txtAnnouncementContent = New TextBox()
        btnGradeNew = New Button()
        btnCalculateFinal = New Button()
        btnGradeSave = New Button()
        btnGradeDelete = New Button()
        btnGradeRefresh = New Button()
        btnAnnouncementNew = New Button()
        btnAnnouncementSave = New Button()
        btnAnnouncementDelete = New Button()
        btnAnnouncementRefresh = New Button()
        CType(dgvGrades, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvAnnouncements, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        tabs.Dock = DockStyle.Fill
        tabs.TabPages.AddRange(New TabPage() {tabGrades, tabAnnouncements})
        BuildGradesPage()
        BuildAnnouncementsPage()
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        Font = New Font("Cambria", 10.5F)
        BackColor = Color.FromArgb(247, 241, 232)
        ClientSize = New Size(1180, 720)
        Controls.Add(tabs)
        StartPosition = FormStartPosition.CenterParent
        Text = "Grades and Announcements"
        CType(dgvGrades, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvAnnouncements, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Private Sub BuildGradesPage()
        tabGrades.Text = "Grades"
        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 230, .Padding = New Padding(12)}
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44, .Padding = New Padding(12, 4, 12, 4)}
        dgvGrades.Dock = DockStyle.Fill
        Dim fields As (String, Control)() = {("Grade ID", txtGradeId), ("Enrollment Detail", cboEnrollmentDetail), ("Prelim", txtPrelim), ("Midterm", txtMidterm), ("Prefinals", txtPrefinals), ("Finals", txtFinals), ("Final Grade", txtFinalGrade), ("Remarks", txtRemarks)}
        txtGradeId.ReadOnly = True : txtFinalGrade.ReadOnly = True : txtRemarks.ReadOnly = True
        cboEnrollmentDetail.DropDownStyle = ComboBoxStyle.DropDownList
        For i = 0 To fields.Length - 1
            Dim col = i Mod 3
            Dim row = i \ 3
            Dim lbl As New Label With {.Text = fields(i).Item1, .Location = New Point(12 + (col * 350), 12 + (row * 68)), .AutoSize = True}
            fields(i).Item2.Location = New Point(lbl.Left, lbl.Top + 22)
            fields(i).Item2.Size = New Size(290, 27)
            top.Controls.Add(lbl)
            top.Controls.Add(fields(i).Item2)
        Next
        For Each btn In New Button() {btnGradeNew, btnCalculateFinal, btnGradeSave, btnGradeDelete, btnGradeRefresh}
            btn.Size = New Size(100, 32)
        Next
        btnGradeNew.Text = "Clear" : btnCalculateFinal.Text = "Calculate Final Grade" : btnGradeSave.Text = "Save" : btnGradeDelete.Text = "Delete" : btnGradeRefresh.Text = "Refresh"
        buttons.Controls.AddRange(New Control() {btnGradeNew, btnCalculateFinal, btnGradeSave, btnGradeDelete, btnGradeRefresh})
        tabGrades.Controls.Add(dgvGrades)
        tabGrades.Controls.Add(buttons)
        tabGrades.Controls.Add(top)
        ConfigureGrid(dgvGrades)
    End Sub

    Private Sub BuildAnnouncementsPage()
        tabAnnouncements.Text = "Announcements"
        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 190, .Padding = New Padding(12)}
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44, .Padding = New Padding(12, 4, 12, 4)}
        dgvAnnouncements.Dock = DockStyle.Fill
        Dim fields As (String, Control)() = {("Announcement ID", txtAnnouncementId), ("Title", txtAnnouncementTitle), ("Content", txtAnnouncementContent)}
        txtAnnouncementId.ReadOnly = True
        txtAnnouncementContent.Multiline = True
        For i = 0 To fields.Length - 1
            Dim lbl As New Label With {.Text = fields(i).Item1, .Location = New Point(12, 12 + (i * 62)), .AutoSize = True}
            fields(i).Item2.Location = New Point(12, lbl.Top + 22)
            fields(i).Item2.Size = New Size(600, If(i = 2, 80, 27))
            top.Controls.Add(lbl)
            top.Controls.Add(fields(i).Item2)
        Next
        For Each btn In New Button() {btnAnnouncementNew, btnAnnouncementSave, btnAnnouncementDelete, btnAnnouncementRefresh}
            btn.Size = New Size(100, 32)
        Next
        btnAnnouncementNew.Text = "Clear" : btnAnnouncementSave.Text = "Save" : btnAnnouncementDelete.Text = "Delete" : btnAnnouncementRefresh.Text = "Refresh"
        buttons.Controls.AddRange(New Control() {btnAnnouncementNew, btnAnnouncementSave, btnAnnouncementDelete, btnAnnouncementRefresh})
        tabAnnouncements.Controls.Add(dgvAnnouncements)
        tabAnnouncements.Controls.Add(buttons)
        tabAnnouncements.Controls.Add(top)
        ConfigureGrid(dgvAnnouncements)
    End Sub
End Class












