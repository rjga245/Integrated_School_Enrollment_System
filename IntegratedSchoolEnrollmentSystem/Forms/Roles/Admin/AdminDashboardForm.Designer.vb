<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class AdminDashboardForm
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
    Friend WithEvents btnAccounts As Button
    Friend WithEvents btnStudentVerification As Button
    Friend WithEvents btnStudents As Button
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
        btnStudents = New Button()
        btnStudentVerification = New Button()
        btnAccounts = New Button()
        btnOverview = New Button()
        lblSidebarRole = New Label()
        lblSidebarTitle = New Label()
        pnlHeader = New Panel()
        btnClearFilters = New Button()
        cboFilter = New ComboBox()
        lblFilter = New Label()
        txtSearch = New TextBox()
        lblSearch = New Label()
        lblWelcome = New Label()
        lblHeader = New Label()
        pnlHost = New Panel()
        pnlHome = New Panel()
        lblHomeBody = New Label()
        lblHomeTitle = New Label()
        pnlSidebar.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlHost.SuspendLayout()
        pnlHome.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(92), CByte(20), CByte(36))
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnReports)
        pnlSidebar.Controls.Add(btnStudents)
        pnlSidebar.Controls.Add(btnStudentVerification)
        pnlSidebar.Controls.Add(btnAccounts)
        pnlSidebar.Controls.Add(btnOverview)
        pnlSidebar.Controls.Add(lblSidebarRole)
        pnlSidebar.Controls.Add(lblSidebarTitle)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(320, 900)
        pnlSidebar.TabIndex = 2
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(214), CByte(167), CByte(86))
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(20, 800)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(270, 44)
        btnLogout.TabIndex = 0
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.FromArgb(CByte(122), CByte(28), CByte(43))
        btnReports.FlatAppearance.BorderSize = 0
        btnReports.FlatStyle = FlatStyle.Flat
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(20, 404)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(270, 44)
        btnReports.TabIndex = 1
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' btnStudents
        ' 
        btnStudents.BackColor = Color.FromArgb(CByte(122), CByte(28), CByte(43))
        btnStudents.FlatAppearance.BorderSize = 0
        btnStudents.FlatStyle = FlatStyle.Flat
        btnStudents.ForeColor = Color.White
        btnStudents.Location = New Point(20, 348)
        btnStudents.Name = "btnStudents"
        btnStudents.Size = New Size(270, 44)
        btnStudents.TabIndex = 2
        btnStudents.Text = "Student Records"
        btnStudents.UseVisualStyleBackColor = False
        ' 
        ' btnStudentVerification
        ' 
        btnStudentVerification.BackColor = Color.FromArgb(CByte(122), CByte(28), CByte(43))
        btnStudentVerification.FlatAppearance.BorderSize = 0
        btnStudentVerification.FlatStyle = FlatStyle.Flat
        btnStudentVerification.ForeColor = Color.White
        btnStudentVerification.Location = New Point(20, 292)
        btnStudentVerification.Name = "btnStudentVerification"
        btnStudentVerification.Size = New Size(270, 44)
        btnStudentVerification.TabIndex = 3
        btnStudentVerification.Text = "Student Verification"
        btnStudentVerification.UseVisualStyleBackColor = False
        ' 
        ' btnAccounts
        ' 
        btnAccounts.BackColor = Color.FromArgb(CByte(122), CByte(28), CByte(43))
        btnAccounts.FlatAppearance.BorderSize = 0
        btnAccounts.FlatStyle = FlatStyle.Flat
        btnAccounts.ForeColor = Color.White
        btnAccounts.Location = New Point(20, 236)
        btnAccounts.Name = "btnAccounts"
        btnAccounts.Size = New Size(270, 44)
        btnAccounts.TabIndex = 4
        btnAccounts.Text = "Account Management"
        btnAccounts.UseVisualStyleBackColor = False
        ' 
        ' btnOverview
        ' 
        btnOverview.BackColor = Color.FromArgb(CByte(122), CByte(28), CByte(43))
        btnOverview.FlatAppearance.BorderSize = 0
        btnOverview.FlatStyle = FlatStyle.Flat
        btnOverview.ForeColor = Color.White
        btnOverview.Location = New Point(20, 180)
        btnOverview.Name = "btnOverview"
        btnOverview.Size = New Size(270, 44)
        btnOverview.TabIndex = 5
        btnOverview.Text = "Overview"
        btnOverview.UseVisualStyleBackColor = False
        ' 
        ' lblSidebarRole
        ' 
        lblSidebarRole.ForeColor = Color.Gainsboro
        lblSidebarRole.Location = New Point(20, 124)
        lblSidebarRole.Name = "lblSidebarRole"
        lblSidebarRole.Size = New Size(270, 32)
        lblSidebarRole.TabIndex = 6
        lblSidebarRole.Text = "Admin Dashboard"
        ' 
        ' lblSidebarTitle
        ' 
        lblSidebarTitle.Font = New Font("Cambria", 15F, FontStyle.Bold)
        lblSidebarTitle.ForeColor = Color.White
        lblSidebarTitle.Location = New Point(20, 24)
        lblSidebarTitle.Name = "lblSidebarTitle"
        lblSidebarTitle.Size = New Size(270, 104)
        lblSidebarTitle.TabIndex = 7
        lblSidebarTitle.Text = "Integrated School Enrollment System"
        ' 
        ' pnlHeader
        ' 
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
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1280, 96)
        pnlHeader.TabIndex = 1
        ' 
        ' btnClearFilters
        ' 
        btnClearFilters.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClearFilters.BackColor = Color.FromArgb(CByte(122), CByte(28), CByte(43))
        btnClearFilters.FlatAppearance.BorderSize = 0
        btnClearFilters.FlatStyle = FlatStyle.Flat
        btnClearFilters.ForeColor = Color.White
        btnClearFilters.Location = New Point(1200, 54)
        btnClearFilters.Name = "btnClearFilters"
        btnClearFilters.Size = New Size(70, 28)
        btnClearFilters.TabIndex = 0
        btnClearFilters.Text = "Clear"
        btnClearFilters.UseVisualStyleBackColor = False
        ' 
        ' cboFilter
        ' 
        cboFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cboFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilter.Location = New Point(1020, 54)
        cboFilter.Name = "cboFilter"
        cboFilter.Size = New Size(170, 28)
        cboFilter.TabIndex = 1
        ' 
        ' lblFilter
        ' 
        lblFilter.AutoSize = True
        lblFilter.Location = New Point(1020, 20)
        lblFilter.Name = "lblFilter"
        lblFilter.Size = New Size(62, 20)
        lblFilter.TabIndex = 2
        lblFilter.Text = "Filter By"
        ' 
        ' txtSearch
        ' 
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtSearch.Location = New Point(790, 54)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(220, 27)
        txtSearch.TabIndex = 3
        ' 
        ' lblSearch
        ' 
        lblSearch.AutoSize = True
        lblSearch.Location = New Point(790, 20)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(53, 20)
        lblSearch.TabIndex = 4
        lblSearch.Text = "Search"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Location = New Point(30, 62)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(71, 20)
        lblWelcome.TabIndex = 5
        lblWelcome.Text = "Welcome"
        ' 
        ' lblHeader
        ' 
        lblHeader.AutoSize = True
        lblHeader.Font = New Font("Cambria", 18F, FontStyle.Bold)
        lblHeader.Location = New Point(28, 18)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(266, 36)
        lblHeader.TabIndex = 6
        lblHeader.Text = "Admin Dashboard"
        ' 
        ' pnlHost
        ' 
        pnlHost.BackColor = Color.FromArgb(CByte(247), CByte(241), CByte(232))
        pnlHost.Controls.Add(pnlHome)
        pnlHost.Dock = DockStyle.Fill
        pnlHost.Location = New Point(320, 96)
        pnlHost.Name = "pnlHost"
        pnlHost.Padding = New Padding(24)
        pnlHost.Size = New Size(1280, 804)
        pnlHost.TabIndex = 0
        ' 
        ' pnlHome
        ' 
        pnlHome.BackColor = Color.White
        pnlHome.Controls.Add(lblHomeBody)
        pnlHome.Controls.Add(lblHomeTitle)
        pnlHome.Dock = DockStyle.Fill
        pnlHome.Location = New Point(24, 24)
        pnlHome.Name = "pnlHome"
        pnlHome.Size = New Size(1232, 756)
        pnlHome.TabIndex = 0
        ' 
        ' lblHomeBody
        ' 
        lblHomeBody.Location = New Point(40, 98)
        lblHomeBody.Name = "lblHomeBody"
        lblHomeBody.Size = New Size(1174, 626)
        lblHomeBody.TabIndex = 0
        ' 
        ' lblHomeTitle
        ' 
        lblHomeTitle.AutoSize = True
        lblHomeTitle.Font = New Font("Cambria", 22F, FontStyle.Bold)
        lblHomeTitle.Location = New Point(36, 34)
        lblHomeTitle.Name = "lblHomeTitle"
        lblHomeTitle.Size = New Size(330, 43)
        lblHomeTitle.TabIndex = 1
        lblHomeTitle.Text = "Admin Workspace"
        ' 
        ' AdminDashboardForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(247), CByte(241), CByte(232))
        ClientSize = New Size(1600, 900)
        Controls.Add(pnlHost)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        MinimumSize = New Size(1280, 760)
        Name = "AdminDashboardForm"
        Text = "Admin Dashboard"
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












