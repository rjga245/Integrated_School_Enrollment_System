Imports MySql.Data.MySqlClient
Imports System.IO

Partial Public Class LoginForm
    Private Shared ReadOnly DesktopRoles As String() = {"ADMIN", "REGISTRAR", "CASHIER", "FACULTY"}

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnLogin
        LoadRightLogo()
        Try
            DatabaseModule.InitializeDatabase()
            lblStatus.ForeColor = Color.FromArgb(18, 92, 53)
            lblStatus.Text = "Ready"
        Catch ex As Exception
            lblStatus.ForeColor = Color.FromArgb(132, 32, 32)
            lblStatus.Text = ex.Message
            btnLogin.Enabled = False
        End Try
    End Sub

    Private Sub LoadRightLogo()
        Try
            Dim baseDir = AppDomain.CurrentDomain.BaseDirectory
            Dim logoPath = Path.GetFullPath(Path.Combine(baseDir, "..\..\..\Assets\LOGO.png"))
            If File.Exists(logoPath) Then
                Using fs As New FileStream(logoPath, FileMode.Open, FileAccess.Read)
                    picRightLogo.Image = Image.FromStream(fs)
                End Using
            End If
        Catch
            ' Ignore logo load failures in case the asset is missing.
        End Try
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If CurrentUserId > 0 Then
            ShowError("An account is already logged in. Please log out first before signing in to another account.")
            Return
        End If

        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            ShowError("Enter both username and password.")
            Return
        End If

        Const query As String = "SELECT user_id, username, password_hash, role, account_status FROM users WHERE username = @username LIMIT 1;"
        Dim table = ExecuteDataTable(query, New List(Of MySqlParameter) From {
            New MySqlParameter("@username", txtUsername.Text.Trim())
        })

        If table.Rows.Count = 0 Then
            ShowError("User not found.")
            Return
        End If

        Dim row = table.Rows(0)
        Dim status = row("account_status").ToString()

        If Not PasswordMatches(txtPassword.Text, row("password_hash").ToString()) Then
            ShowError("Incorrect password.")
            Return
        End If

        If String.Equals(status, "PENDING", StringComparison.OrdinalIgnoreCase) Then
            ShowError("This account is still pending admin verification.")
            Return
        End If

        If String.Equals(status, "DISABLED", StringComparison.OrdinalIgnoreCase) Then
            ShowError("This account is disabled.")
            Return
        End If

        CurrentUserId = Convert.ToInt32(row("user_id"))
        CurrentUsername = row("username").ToString()
        CurrentRole = row("role").ToString()
        CurrentStatus = status

        If Not IsDesktopRole(CurrentRole) Then
            Dim accessMessage = If(String.Equals(CurrentRole, "STUDENT", StringComparison.OrdinalIgnoreCase),
                "Student access is available through the web portal only.",
                "This account is not assigned to a VB.NET desktop role.")
            SessionModule.Clear()
            txtPassword.Clear()
            ShowInfo(accessMessage)
            Return
        End If

        ShowInfo("Login successful.")
        Hide()

        OpenRoleForm()

        SessionModule.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        Show()
    End Sub

    Private Function IsDesktopRole(role As String) As Boolean
        For Each allowedRole In DesktopRoles
            If String.Equals(role, allowedRole, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next

        Return False
    End Function

    Private Sub OpenRoleForm()
        Select Case CurrentRole.ToUpperInvariant()
            Case "ADMIN"
                Using frm As New AdminDashboardForm()
                    frm.ShowDialog()
                End Using
            Case "REGISTRAR"
                Using frm As New RegistrarDashboardForm()
                    frm.ShowDialog()
                End Using
            Case "CASHIER"
                Using frm As New CashierDashboardForm()
                    frm.ShowDialog()
                End Using
            Case "FACULTY"
                Using frm As New FacultyDashboardForm()
                    frm.ShowDialog()
                End Using
            Case Else
                ShowError("This account is not assigned to a VB.NET desktop role.")
        End Select
    End Sub

    Private Sub lblRightSubtitle_Click(sender As Object, e As EventArgs) Handles lblRightSubtitle.Click

    End Sub
End Class
