<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class RegistrarDashboardForm
    Inherits Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing Then
                If activeModuleForm IsNot Nothing Then activeModuleForm.Dispose()
                If components IsNot Nothing Then components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents lblSidebarTitle As Label
    Friend WithEvents lblSidebarRole As Label
    Friend WithEvents btnOverview As Button
    Friend WithEvents btnStudents As Button
    Friend WithEvents btnAcademics As Button
    Friend WithEvents btnEnrollment As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblFilter As Label
    Friend WithEvents cboFilter As ComboBox
    Friend WithEvents btnClearFilters As Button
    Friend WithEvents pnlHost As Panel
    Friend WithEvents pnlHome As Panel
    Friend WithEvents lblHomeTitle As Label
    Friend WithEvents lblHomeBody As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlSidebar = New Panel()
        btnLogout = New Button()
        btnReports = New Button()
        btnEnrollment = New Button()
        btnAcademics = New Button()
        btnStudents = New Button()
        btnOverview = New Button()
        lblSidebarRole = New Label()
        lblSidebarTitle = New Label()
        pnlHeader = New Panel()
        lblWelcome = New Label()
        lblHeader = New Label()
        lblSearch = New Label()
        txtSearch = New TextBox()
        lblFilter = New Label()
        cboFilter = New ComboBox()
        btnClearFilters = New Button()
        pnlHost = New Panel()
        pnlHome = New Panel()
        lblHomeBody = New Label()
        lblHomeTitle = New Label()
        pnlSidebar.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlHost.SuspendLayout()
        pnlHome.SuspendLayout()
        SuspendLayout()
        pnlSidebar.BackColor = Color.FromArgb(92, 20, 36)
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnReports)
        pnlSidebar.Controls.Add(btnEnrollment)
        pnlSidebar.Controls.Add(btnAcademics)
        pnlSidebar.Controls.Add(btnStudents)
        pnlSidebar.Controls.Add(btnOverview)
        pnlSidebar.Controls.Add(lblSidebarRole)
        pnlSidebar.Controls.Add(lblSidebarTitle)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Size = New Size(320, 900)
        lblSidebarTitle.Font = New Font("Cambria", 15.0F, FontStyle.Bold)
        lblSidebarTitle.ForeColor = Color.White
        lblSidebarTitle.Location = New Point(20, 24)
        lblSidebarTitle.Size = New Size(270, 104)
        lblSidebarTitle.Text = "Integrated School Enrollment System"
        lblSidebarRole.ForeColor = Color.Gainsboro
        lblSidebarRole.Location = New Point(20, 124)
        lblSidebarRole.Size = New Size(270, 32)
        lblSidebarRole.Text = "Registrar Dashboard"
        btnOverview.BackColor = Color.FromArgb(122, 28, 43)
        btnOverview.FlatStyle = FlatStyle.Flat
        btnOverview.FlatAppearance.BorderSize = 0
        btnOverview.ForeColor = Color.White
        btnOverview.Location = New Point(20, 180)
        btnOverview.Size = New Size(270, 44)
        btnOverview.Text = "Overview"
        btnStudents.BackColor = Color.FromArgb(122, 28, 43)
        btnStudents.FlatStyle = FlatStyle.Flat
        btnStudents.FlatAppearance.BorderSize = 0
        btnStudents.ForeColor = Color.White
        btnStudents.Location = New Point(20, 236)
        btnStudents.Size = New Size(270, 44)
        btnStudents.Text = "Student Records"
        btnAcademics.BackColor = Color.FromArgb(122, 28, 43)
        btnAcademics.FlatStyle = FlatStyle.Flat
        btnAcademics.FlatAppearance.BorderSize = 0
        btnAcademics.ForeColor = Color.White
        btnAcademics.Location = New Point(20, 292)
        btnAcademics.Size = New Size(270, 44)
        btnAcademics.Text = "Academic Setup"
        btnEnrollment.BackColor = Color.FromArgb(122, 28, 43)
        btnEnrollment.FlatStyle = FlatStyle.Flat
        btnEnrollment.FlatAppearance.BorderSize = 0
        btnEnrollment.ForeColor = Color.White
        btnEnrollment.Location = New Point(20, 348)
        btnEnrollment.Size = New Size(270, 44)
        btnEnrollment.Text = "Enrollment"
        btnReports.BackColor = Color.FromArgb(122, 28, 43)
        btnReports.FlatStyle = FlatStyle.Flat
        btnReports.FlatAppearance.BorderSize = 0
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(20, 404)
        btnReports.Size = New Size(270, 44)
        btnReports.Text = "Reports"
        btnLogout.BackColor = Color.FromArgb(214, 167, 86)
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(20, 800)
        btnLogout.Size = New Size(270, 44)
        btnLogout.Text = "Logout"
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(btnClearFilters)
        pnlHeader.Controls.Add(cboFilter)
        pnlHeader.Controls.Add(lblFilter)
        pnlHeader.Controls.Add(txtSearch)
        pnlHeader.Controls.Add(lblSearch)
        pnlHeader.Controls.Add(lblWelcome)
        pnlHeader.Controls.Add(lblHeader)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(320, 0)
        pnlHeader.Size = New Size(1280, 96)
        lblHeader.AutoSize = True
        lblHeader.Font = New Font("Cambria", 18.0F, FontStyle.Bold)
        lblHeader.Location = New Point(28, 18)
        lblHeader.Text = "Registrar Dashboard"
        lblWelcome.AutoSize = True
        lblWelcome.Location = New Point(30, 62)
        lblWelcome.Text = "Welcome"
        lblSearch.AutoSize = True
        lblSearch.Location = New Point(790, 20)
        lblSearch.Text = "Search"
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtSearch.Location = New Point(790, 54)
        txtSearch.Size = New Size(220, 28)
        lblFilter.AutoSize = True
        lblFilter.Location = New Point(1020, 20)
        lblFilter.Text = "Filter By"
        cboFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cboFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilter.Location = New Point(1020, 54)
        cboFilter.Size = New Size(170, 28)
        btnClearFilters.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClearFilters.BackColor = Color.FromArgb(122, 28, 43)
        btnClearFilters.FlatStyle = FlatStyle.Flat
        btnClearFilters.FlatAppearance.BorderSize = 0
        btnClearFilters.ForeColor = Color.White
        btnClearFilters.Location = New Point(1200, 54)
        btnClearFilters.Size = New Size(70, 28)
        btnClearFilters.Text = "Clear"
        pnlHost.BackColor = Color.FromArgb(247, 241, 232)
        pnlHost.Controls.Add(pnlHome)
        pnlHost.Dock = DockStyle.Fill
        pnlHost.Location = New Point(320, 96)
        pnlHost.Padding = New Padding(24)
        pnlHost.Size = New Size(1280, 804)
        pnlHome.BackColor = Color.White
        pnlHome.Controls.Add(lblHomeBody)
        pnlHome.Controls.Add(lblHomeTitle)
        pnlHome.Dock = DockStyle.Fill
        lblHomeTitle.AutoSize = True
        lblHomeTitle.Font = New Font("Cambria", 22.0F, FontStyle.Bold)
        lblHomeTitle.Location = New Point(36, 34)
        lblHomeTitle.Text = "Registrar Workspace"
        lblHomeBody.Location = New Point(40, 98)
        lblHomeBody.Size = New Size(760, 140)
        lblHomeBody.Text = ""
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(247, 241, 232)
        ClientSize = New Size(1600, 900)
        Controls.Add(pnlHost)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        MinimumSize = New Size(1280, 760)
        Name = "RegistrarDashboardForm"
        Text = "Registrar Dashboard"
        WindowState = FormWindowState.Maximized
        pnlSidebar.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlHost.ResumeLayout(False)
        pnlHome.ResumeLayout(False)
        pnlHome.PerformLayout()
        ResumeLayout(False)
    End Sub
End Class












