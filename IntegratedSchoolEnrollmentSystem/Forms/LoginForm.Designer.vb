<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class LoginForm
    Inherits Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents pnlRight As Panel
    Friend WithEvents lblRightTitle As Label
    Friend WithEvents lblRightSubtitle As Label
    Friend WithEvents lblRightFooter As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPass As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblStatus As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlLeft = New Panel()
        lblStatus = New Label()
        btnLogin = New Button()
        chkShowPassword = New CheckBox()
        txtPassword = New TextBox()
        lblPass = New Label()
        txtUsername = New TextBox()
        lblUser = New Label()
        lblSubtitle = New Label()
        lblTitle = New Label()
        pnlRight = New Panel()
        lblRightFooter = New Label()
        pnlIllustration = New Panel()
        picRightLogo = New PictureBox()
        lblRightSubtitle = New Label()
        lblRightTitle = New Label()
        pnlLeft.SuspendLayout()
        pnlRight.SuspendLayout()
        pnlIllustration.SuspendLayout()
        CType(picRightLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlLeft
        ' 
        pnlLeft.BackColor = Color.FromArgb(CByte(79), CByte(15), CByte(27))
        pnlLeft.Controls.Add(lblStatus)
        pnlLeft.Controls.Add(btnLogin)
        pnlLeft.Controls.Add(chkShowPassword)
        pnlLeft.Controls.Add(txtPassword)
        pnlLeft.Controls.Add(lblPass)
        pnlLeft.Controls.Add(txtUsername)
        pnlLeft.Controls.Add(lblUser)
        pnlLeft.Controls.Add(lblSubtitle)
        pnlLeft.Controls.Add(lblTitle)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Location = New Point(0, 0)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Padding = New Padding(36, 42, 36, 36)
        pnlLeft.Size = New Size(360, 560)
        pnlLeft.TabIndex = 0
        ' 
        ' lblStatus
        ' 
        lblStatus.BackColor = Color.FromArgb(CByte(255), CByte(239), CByte(222))
        lblStatus.BorderStyle = BorderStyle.FixedSingle
        lblStatus.Font = New Font("Cambria", 9.5F)
        lblStatus.ForeColor = Color.FromArgb(CByte(99), CByte(27), CByte(43))
        lblStatus.Location = New Point(36, 381)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(95, 25)
        lblStatus.TabIndex = 8
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(214), CByte(167), CByte(86))
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Cambria", 11F, FontStyle.Bold)
        btnLogin.ForeColor = Color.FromArgb(CByte(79), CByte(15), CByte(27))
        btnLogin.Location = New Point(36, 338)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(288, 40)
        btnLogin.TabIndex = 7
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.BackColor = Color.FromArgb(CByte(79), CByte(15), CByte(27))
        chkShowPassword.ForeColor = Color.FromArgb(CByte(255), CByte(228), CByte(200))
        chkShowPassword.Location = New Point(36, 292)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(132, 24)
        chkShowPassword.TabIndex = 6
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = False
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Cambria", 12F)
        txtPassword.Location = New Point(36, 250)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(288, 31)
        txtPassword.TabIndex = 5
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPass
        ' 
        lblPass.AutoSize = True
        lblPass.Font = New Font("Cambria", 10F)
        lblPass.ForeColor = Color.FromArgb(CByte(255), CByte(228), CByte(200))
        lblPass.Location = New Point(36, 222)
        lblPass.Name = "lblPass"
        lblPass.Size = New Size(79, 20)
        lblPass.TabIndex = 4
        lblPass.Text = "Password"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Cambria", 12F)
        txtUsername.Location = New Point(36, 168)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(288, 31)
        txtUsername.TabIndex = 3
        ' 
        ' lblUser
        ' 
        lblUser.AutoSize = True
        lblUser.Font = New Font("Cambria", 10F)
        lblUser.ForeColor = Color.FromArgb(CByte(255), CByte(228), CByte(200))
        lblUser.Location = New Point(36, 140)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(81, 20)
        lblUser.TabIndex = 2
        lblUser.Text = "Username"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Font = New Font("Cambria", 10F)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(255), CByte(228), CByte(200))
        lblSubtitle.Location = New Point(36, 92)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(260, 24)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Enter your account details"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Cambria", 22F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(36, 42)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(113, 43)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Login"
        ' 
        ' pnlRight
        ' 
        pnlRight.BackColor = Color.FromArgb(CByte(214), CByte(167), CByte(86))
        pnlRight.Controls.Add(lblRightFooter)
        pnlRight.Controls.Add(pnlIllustration)
        pnlRight.Controls.Add(lblRightSubtitle)
        pnlRight.Controls.Add(lblRightTitle)
        pnlRight.Dock = DockStyle.Fill
        pnlRight.Location = New Point(360, 0)
        pnlRight.Name = "pnlRight"
        pnlRight.Padding = New Padding(40, 50, 40, 40)
        pnlRight.Size = New Size(520, 560)
        pnlRight.TabIndex = 1
        ' 
        ' lblRightFooter
        ' 
        lblRightFooter.AutoSize = True
        lblRightFooter.Font = New Font("Cambria", 9F, FontStyle.Italic)
        lblRightFooter.ForeColor = Color.FromArgb(CByte(99), CByte(27), CByte(43))
        lblRightFooter.Location = New Point(40, 494)
        lblRightFooter.Name = "lblRightFooter"
        lblRightFooter.Size = New Size(260, 17)
        lblRightFooter.TabIndex = 5
        lblRightFooter.Visible = False
        ' 
        ' pnlIllustration
        ' 
        pnlIllustration.BackColor = Color.FromArgb(CByte(247), CByte(241), CByte(232))
        pnlIllustration.Controls.Add(picRightLogo)
        pnlIllustration.Location = New Point(40, 190)
        pnlIllustration.Name = "pnlIllustration"
        pnlIllustration.Size = New Size(420, 210)
        pnlIllustration.TabIndex = 2
        ' 
        ' picRightLogo
        ' 
        picRightLogo.BackColor = Color.FromArgb(CByte(247), CByte(241), CByte(232))
        picRightLogo.Location = New Point(0, -3)
        picRightLogo.Name = "picRightLogo"
        picRightLogo.Size = New Size(420, 210)
        picRightLogo.SizeMode = PictureBoxSizeMode.Zoom
        picRightLogo.TabIndex = 6
        picRightLogo.TabStop = False
        ' 
        ' lblRightSubtitle
        ' 
        lblRightSubtitle.AutoSize = True
        lblRightSubtitle.Font = New Font("Cambria", 20F)
        lblRightSubtitle.ForeColor = Color.FromArgb(CByte(99), CByte(27), CByte(43))
        lblRightSubtitle.Location = New Point(52, 125)
        lblRightSubtitle.Name = "lblRightSubtitle"
        lblRightSubtitle.Size = New Size(228, 40)
        lblRightSubtitle.TabIndex = 1
        lblRightSubtitle.Visible = False
        ' 
        ' lblRightTitle
        ' 
        lblRightTitle.Font = New Font("Cambria", 22F, FontStyle.Bold)
        lblRightTitle.ForeColor = Color.FromArgb(CByte(79), CByte(15), CByte(27))
        lblRightTitle.Location = New Point(40, 63)
        lblRightTitle.Name = "lblRightTitle"
        lblRightTitle.Size = New Size(440, 104)
        lblRightTitle.TabIndex = 0
        lblRightTitle.Text = "Integrated School Enrollment System"
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(79), CByte(15), CByte(27))
        ClientSize = New Size(880, 560)
        Controls.Add(pnlRight)
        Controls.Add(pnlLeft)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        pnlLeft.ResumeLayout(False)
        pnlLeft.PerformLayout()
        pnlRight.ResumeLayout(False)
        pnlRight.PerformLayout()
        pnlIllustration.ResumeLayout(False)
        CType(picRightLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlIllustration As Panel
    Friend WithEvents picRightLogo As PictureBox
End Class












