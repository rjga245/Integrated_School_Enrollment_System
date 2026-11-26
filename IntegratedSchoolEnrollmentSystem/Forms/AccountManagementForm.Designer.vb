<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class AccountManagementForm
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
    Friend WithEvents mainPanel As Panel
    Friend WithEvents dgvUsers As DataGridView
    Friend WithEvents txtUserId As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents chkIsActive As CheckBox
    Friend WithEvents lblUserId As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents lblStatusTitle As Label
    Friend WithEvents btnNew As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnVerify As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        topPanel = New Panel()
        lblStatusTitle = New Label()
        cboStatus = New ComboBox()
        chkIsActive = New CheckBox()
        lblRole = New Label()
        cboRole = New ComboBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblFullName = New Label()
        txtFullName = New TextBox()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblUserId = New Label()
        txtUserId = New TextBox()
        buttonPanel = New FlowLayoutPanel()
        btnNew = New Button()
        btnSave = New Button()
        btnDelete = New Button()
        btnRefresh = New Button()
        btnVerify = New Button()
        mainPanel = New Panel()
        dgvUsers = New DataGridView()
        topPanel.SuspendLayout()
        buttonPanel.SuspendLayout()
        mainPanel.SuspendLayout()
        CType(dgvUsers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        topPanel.Dock = DockStyle.Top
        topPanel.BackColor = Color.White
        topPanel.Height = 300
        topPanel.Padding = New Padding(20)
        lblUserId.AutoSize = True
        lblUserId.Location = New Point(20, 24)
        lblUserId.Text = "User ID"
        txtUserId.Location = New Point(20, 48)
        txtUserId.Size = New Size(300, 27)
        txtUserId.ReadOnly = True
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(360, 24)
        lblUsername.Text = "Username"
        txtUsername.Location = New Point(360, 48)
        txtUsername.Size = New Size(300, 27)
        lblFullName.AutoSize = True
        lblFullName.Location = New Point(700, 24)
        lblFullName.Text = "Full Name"
        txtFullName.Location = New Point(700, 48)
        txtFullName.Size = New Size(300, 27)
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(20, 100)
        lblPassword.Text = "Password"
        txtPassword.Location = New Point(20, 124)
        txtPassword.Size = New Size(300, 27)
        txtPassword.UseSystemPasswordChar = True
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(360, 100)
        lblEmail.Text = "Email"
        txtEmail.Location = New Point(360, 124)
        txtEmail.Size = New Size(300, 27)
        lblRole.AutoSize = True
        lblRole.Location = New Point(700, 100)
        lblRole.Text = "Role"
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList
        cboRole.Location = New Point(700, 124)
        cboRole.Size = New Size(300, 28)
        lblStatusTitle.AutoSize = True
        lblStatusTitle.Location = New Point(20, 176)
        lblStatusTitle.Text = "Account Status"
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboStatus.Items.AddRange(New Object() {"PENDING", "VERIFIED", "DISABLED"})
        cboStatus.Location = New Point(20, 200)
        cboStatus.Size = New Size(300, 28)
        chkIsActive.AutoSize = True
        chkIsActive.Location = New Point(360, 204)
        chkIsActive.Text = "Active Account"
        topPanel.Controls.AddRange(New Control() {lblUserId, txtUserId, lblUsername, txtUsername, lblFullName, txtFullName, lblPassword, txtPassword, lblEmail, txtEmail, lblRole, cboRole, lblStatusTitle, cboStatus, chkIsActive})
        buttonPanel.Controls.AddRange(New Control() {btnNew, btnSave, btnDelete, btnRefresh, btnVerify})
        buttonPanel.Dock = DockStyle.Top
        buttonPanel.BackColor = Color.FromArgb(247, 241, 232)
        buttonPanel.Height = 52
        buttonPanel.Padding = New Padding(20, 8, 20, 8)
        btnNew.Size = New Size(120, 32)
        btnNew.Text = "Clear"
        btnSave.Size = New Size(120, 32)
        btnSave.Text = "Save"
        btnDelete.Size = New Size(120, 32)
        btnDelete.Text = "Delete"
        btnRefresh.Size = New Size(120, 32)
        btnRefresh.Text = "Refresh"
        btnVerify.Size = New Size(140, 32)
        btnVerify.Text = "Verify Selected"
        mainPanel.Controls.Add(dgvUsers)
        mainPanel.Dock = DockStyle.Fill
        mainPanel.Padding = New Padding(12)
        dgvUsers.Dock = DockStyle.Fill
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        Font = New Font("Cambria", 10.5F)
        BackColor = Color.FromArgb(247, 241, 232)
        ClientSize = New Size(1080, 640)
        Controls.Add(mainPanel)
        Controls.Add(buttonPanel)
        Controls.Add(topPanel)
        StartPosition = FormStartPosition.CenterParent
        Text = "User and Account Management"
        topPanel.ResumeLayout(False)
        topPanel.PerformLayout()
        buttonPanel.ResumeLayout(False)
        mainPanel.ResumeLayout(False)
        CType(dgvUsers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        ConfigureGrid(dgvUsers)
    End Sub
End Class












