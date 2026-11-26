Imports System.Windows.Forms.DataVisualization.Charting

Partial Public Class AdminDashboardForm
    Private allowClose As Boolean
    Private activeModuleForm As Form
    Private activeSearchGrid As DataGridView
    Private activeSearchTable As DataTable
    Private overviewValueLabels As Dictionary(Of String, Label)
    Private demographicsBarChart As Chart
    Private demographicsLineChart As Chart
    Private demographicChartPoints As List(Of KeyValuePair(Of String, Decimal))

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub AdminDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not HasAnyRole("ADMIN") Then
            ShowError("Only Admin accounts can open this form.")
            Close()
            Return
        End If
        lblWelcome.Text = $"Welcome, {CurrentUsername}"
        lblHomeTitle.Visible = False
        lblHomeBody.Visible = False
        InitializeOverviewCards()
        LoadOverviewCounters()
        AlignHeaderSearchControls()
        ShowHome("Admin Dashboard")
    End Sub

    Private Sub btnAccounts_Click(sender As Object, e As EventArgs) Handles btnAccounts.Click
        OpenModule(New AccountManagementForm(), "Account Management")
    End Sub

    Private Sub btnOverview_Click(sender As Object, e As EventArgs) Handles btnOverview.Click
        ShowHome("Admin Dashboard")
    End Sub

    Private Sub btnStudentVerification_Click(sender As Object, e As EventArgs) Handles btnStudentVerification.Click
        Dim form As New AccountManagementForm()
        form.ShowStudentVerificationView()
        OpenModule(form, "Student Verification")
    End Sub

    Private Sub btnStudents_Click(sender As Object, e As EventArgs) Handles btnStudents.Click
        OpenModule(New StudentManagementForm(), "Student Records")
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        Dim form As New ReportsForm()
        form.SetAvailableReports({
            "Official Enrollment List",
            "Enrollment Statistics Report",
            "Daily Payment Collection Report",
            "Financial Summary Report"
        })
        OpenModule(form, "Reports")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If Not ConfirmAction("Log out from this admin account?", Text) Then
            Return
        End If
        ShowInfo("Logged out successfully.")
        allowClose = True
        Close()
    End Sub

    Private Sub AdminDashboardForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso Not allowClose Then
            If Not ConfirmAction("Log out from this admin account?", Text) Then
                e.Cancel = True
                Return
            End If

            ShowInfo("Logged out successfully.")
            allowClose = True
        End If
    End Sub

    Private Sub ShowHome(title As String)
        lblHeader.Text = title
        If activeModuleForm IsNot Nothing Then
            activeModuleForm.Dispose()
            activeModuleForm = Nothing
        End If
        pnlHost.Controls.Clear()
        pnlHost.Controls.Add(pnlHome)
        LoadOverviewCounters()
    End Sub

    Private Sub OpenModule(moduleForm As Form, headerText As String)
        If activeModuleForm IsNot Nothing Then
            RemoveActiveGridHandler()
            activeModuleForm.Dispose()
            activeModuleForm = Nothing
        End If

        activeModuleForm = moduleForm
        lblHeader.Text = headerText
        ShowFormInPanel(pnlHost, moduleForm)
        InitializeDashboardFilter()
        LoadOverviewCounters()
    End Sub

    Private Sub InitializeOverviewCards()
        If overviewValueLabels IsNot Nothing Then
            Return
        End If

        overviewValueLabels = New Dictionary(Of String, Label)(StringComparer.OrdinalIgnoreCase)

        Dim overviewContainer As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 500,
            .Padding = New Padding(36, 0, 36, 12),
            .BackColor = Color.White
        }

        Dim cardLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 120,
            .ColumnCount = 4,
            .RowCount = 1,
            .Padding = New Padding(0, 0, 0, 12),
            .BackColor = Color.White
        }

        For i = 0 To 3
            cardLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next

        cardLayout.Controls.Add(CreateOverviewCard("Total Users", "users"), 0, 0)
        cardLayout.Controls.Add(CreateOverviewCard("Total Students", "students"), 1, 0)
        cardLayout.Controls.Add(CreateOverviewCard("Pending Verification", "pending"), 2, 0)
        cardLayout.Controls.Add(CreateOverviewCard("Enrolled Students", "enrolled"), 3, 0)

        Dim chartsLabel As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 35,
            .Text = "Demographics",
            .ForeColor = Color.FromArgb(99, 27, 43),
            .Font = New Font("Cambria", 12.0F, FontStyle.Bold)
        }

        Dim chartsLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 350,
            .ColumnCount = 2,
            .RowCount = 1,
            .Padding = New Padding(0, 0, 0, 8),
            .BackColor = Color.White
        }
        chartsLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        chartsLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))

        demographicsBarChart = CreateDemographicChart("Demographics Bar Graph", SeriesChartType.Bar)
        demographicsLineChart = CreateDemographicChart("Demographics Line Graph", SeriesChartType.Line)

        chartsLayout.Controls.Add(demographicsBarChart, 0, 0)
        chartsLayout.Controls.Add(demographicsLineChart, 1, 0)

        overviewContainer.Controls.Add(chartsLayout)
        overviewContainer.Controls.Add(chartsLabel)
        overviewContainer.Controls.Add(cardLayout)

        pnlHome.Controls.Add(overviewContainer)
        overviewContainer.BringToFront()
    End Sub

    Private Function CreateDemographicChart(chartTitle As String, chartType As SeriesChartType) As Chart
        Dim chart As New Chart() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Margin = New Padding(8),
            .BorderlineColor = Color.FromArgb(213, 201, 186),
            .BorderlineDashStyle = ChartDashStyle.Solid,
            .BorderlineWidth = 1
        }

        Dim chartArea As New ChartArea("MainArea") With {
            .BackColor = Color.White
        }
        chartArea.AxisX.Interval = 1
        chartArea.AxisX.MajorGrid.Enabled = False
        chartArea.AxisX.LineColor = Color.FromArgb(178, 165, 148)
        chartArea.AxisX.LabelStyle.Font = New Font("Cambria", 9.0F, FontStyle.Regular)
        chartArea.AxisY.Minimum = 0
        chartArea.AxisY.LineColor = Color.FromArgb(178, 165, 148)
        chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 229, 220)
        chartArea.AxisY.LabelStyle.Font = New Font("Cambria", 9.0F, FontStyle.Regular)
        chart.ChartAreas.Add(chartArea)

        Dim legend As New Legend("MainLegend") With {
            .Docking = Docking.Bottom,
            .Alignment = StringAlignment.Center,
            .BackColor = Color.White,
            .Font = New Font("Cambria", 8.5F, FontStyle.Regular)
        }
        chart.Legends.Add(legend)

        chart.Titles.Add(New Title(chartTitle) With {
            .Font = New Font("Cambria", 10.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(99, 27, 43)
        })

        Dim series As New Series("Demographics") With {
            .ChartType = chartType,
            .ChartArea = "MainArea",
            .Legend = "MainLegend",
            .IsValueShownAsLabel = True,
            .Font = New Font("Cambria", 8.0F, FontStyle.Bold)
        }
        If chartType = SeriesChartType.Line Then
            series.BorderWidth = 3
            series.MarkerStyle = MarkerStyle.Circle
            series.MarkerSize = 8
            series.Color = Color.FromArgb(99, 27, 43)
        End If
        chart.Series.Add(series)

        Return chart
    End Function

    Private Function CreateOverviewCard(title As String, key As String) As Panel
        Dim card As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(247, 241, 232),
            .Margin = New Padding(8),
            .Padding = New Padding(14, 10, 14, 8)
        }

        Dim lblTitle As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 24,
            .Text = title,
            .ForeColor = Color.FromArgb(99, 27, 43),
            .Font = New Font("Cambria", 10.0F, FontStyle.Bold)
        }

        Dim lblValue As New Label() With {
            .Dock = DockStyle.Fill,
            .Text = "0",
            .ForeColor = Color.FromArgb(79, 15, 27),
            .Font = New Font("Cambria", 22.0F, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft
        }

        overviewValueLabels(key) = lblValue
        card.Controls.Add(lblValue)
        card.Controls.Add(lblTitle)
        Return card
    End Function

    Private Sub LoadOverviewCounters()
        If overviewValueLabels Is Nothing Then
            Return
        End If

        Try
            Dim snapshot = ExecuteDataTable(
                "SELECT " &
                "   (SELECT COUNT(*) FROM users WHERE IFNULL(is_active, 1) = 1) AS total_users, " &
                "   (SELECT COUNT(*) FROM students) AS total_students, " &
                "   (SELECT COUNT(*) FROM users WHERE role = 'STUDENT' AND UPPER(account_status) = 'PENDING' AND IFNULL(is_active, 1) = 1) AS pending_verification, " &
                "   (SELECT COUNT(DISTINCT e.student_id) FROM enrollments e WHERE UPPER(e.status) = 'ENROLLED') AS enrolled_students;")

            If snapshot.Rows.Count > 0 Then
                overviewValueLabels("users").Text = ToWholeNumber(snapshot.Rows(0)("total_users"))
                overviewValueLabels("students").Text = ToWholeNumber(snapshot.Rows(0)("total_students"))
                overviewValueLabels("pending").Text = ToWholeNumber(snapshot.Rows(0)("pending_verification"))
                overviewValueLabels("enrolled").Text = ToWholeNumber(snapshot.Rows(0)("enrolled_students"))
            End If

            LoadDemographicChartData()
            RedrawOverviewCharts()
        Catch
            For Each lbl In overviewValueLabels.Values
                lbl.Text = "0"
            Next
            demographicChartPoints = New List(Of KeyValuePair(Of String, Decimal)) From {
                New KeyValuePair(Of String, Decimal)("Male", 0D),
                New KeyValuePair(Of String, Decimal)("Female", 0D),
                New KeyValuePair(Of String, Decimal)("Pending Verify", 0D),
                New KeyValuePair(Of String, Decimal)("Verified", 0D)
            }
            RedrawOverviewCharts()
        End Try
    End Sub

    Private Sub LoadDemographicChartData()
        Dim snapshot = ExecuteDataTable(
            "SELECT " &
            "   (SELECT COUNT(*) FROM students WHERE UPPER(gender) = 'MALE') AS male_count, " &
            "   (SELECT COUNT(*) FROM students WHERE UPPER(gender) = 'FEMALE') AS female_count, " &
            "   (SELECT COUNT(*) FROM users WHERE role = 'STUDENT' AND UPPER(account_status) = 'PENDING' AND IFNULL(is_active, 1) = 1) AS pending_count, " &
            "   (SELECT COUNT(*) FROM users WHERE role = 'STUDENT' AND UPPER(account_status) IN ('VERIFIED', 'ACTIVE') AND IFNULL(is_active, 1) = 1) AS verified_count;")

        Dim male = 0D
        Dim female = 0D
        Dim pendingVerify = 0D
        Dim verified = 0D

        If snapshot.Rows.Count > 0 Then
            male = ToDecimalValue(snapshot.Rows(0)("male_count"))
            female = ToDecimalValue(snapshot.Rows(0)("female_count"))
            pendingVerify = ToDecimalValue(snapshot.Rows(0)("pending_count"))
            verified = ToDecimalValue(snapshot.Rows(0)("verified_count"))
        End If

        demographicChartPoints = New List(Of KeyValuePair(Of String, Decimal)) From {
            New KeyValuePair(Of String, Decimal)("Male", male),
            New KeyValuePair(Of String, Decimal)("Female", female),
            New KeyValuePair(Of String, Decimal)("Pending Verify", pendingVerify),
            New KeyValuePair(Of String, Decimal)("Verified", verified)
        }
    End Sub

    Private Sub RedrawOverviewCharts()
        If demographicsBarChart Is Nothing OrElse demographicsLineChart Is Nothing Then
            Return
        End If

        If demographicChartPoints Is Nothing Then
            demographicChartPoints = New List(Of KeyValuePair(Of String, Decimal))()
        End If

        BindDemographicSeries(demographicsBarChart, SeriesChartType.Bar)
        BindDemographicSeries(demographicsLineChart, SeriesChartType.Line)
    End Sub

    Private Sub BindDemographicSeries(targetChart As Chart, chartType As SeriesChartType)
        If targetChart Is Nothing Then
            Return
        End If

        Dim series = targetChart.Series("Demographics")
        series.Points.Clear()
        series.ChartType = chartType

        For Each metric In demographicChartPoints
            Dim pointIndex = series.Points.AddXY(metric.Key, metric.Value)
            Dim point = series.Points(pointIndex)
            point.Label = metric.Value.ToString("N0")

            If chartType = SeriesChartType.Bar Then
                Dim palette = {
                    Color.FromArgb(79, 111, 224),
                    Color.FromArgb(216, 92, 132),
                    Color.FromArgb(67, 145, 88),
                    Color.FromArgb(188, 126, 60),
                    Color.FromArgb(95, 78, 160)
                }
                point.Color = palette(pointIndex Mod palette.Length)
            Else
                point.Color = Color.FromArgb(99, 27, 43)
            End If
        Next

        targetChart.ChartAreas("MainArea").RecalculateAxesScale()
    End Sub

    Private Function ToWholeNumber(value As Object) As String
        If value Is Nothing OrElse value Is DBNull.Value Then
            Return "0"
        End If

        Dim n As Decimal
        If Decimal.TryParse(value.ToString(), n) Then
            Return n.ToString("N0")
        End If

        Return "0"
    End Function

    Private Function ToDecimalValue(value As Object) As Decimal
        If value Is Nothing OrElse value Is DBNull.Value Then
            Return 0D
        End If

        Dim n As Decimal
        If Decimal.TryParse(value.ToString(), n) Then
            Return n
        End If

        Return 0D
    End Function

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplyDashboardFilter()
    End Sub

    Private Sub cboFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilter.SelectedIndexChanged
        ApplyDashboardFilter()
    End Sub

    Private Sub btnClearFilters_Click(sender As Object, e As EventArgs) Handles btnClearFilters.Click
        txtSearch.Clear()
        If cboFilter.Items.Count > 0 Then
            cboFilter.SelectedIndex = 0
        End If
    End Sub

    Private Sub AdminDashboardForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        AlignHeaderSearchControls()
    End Sub

    Private Sub InitializeDashboardFilter()
        RemoveActiveGridHandler()
        activeSearchGrid = FindPrimaryGrid(activeModuleForm)
        activeSearchTable = Nothing

        cboFilter.Items.Clear()
        cboFilter.Items.Add("All Fields")
        cboFilter.SelectedIndex = 0

        If activeSearchGrid Is Nothing Then
            Return
        End If

        AddHandler activeSearchGrid.DataBindingComplete, AddressOf ActiveGrid_DataBindingComplete
        BindFilterColumnsFromGrid()
        ApplyDashboardFilter()
    End Sub

    Private Sub ActiveGrid_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        BindFilterColumnsFromGrid()
        ApplyDashboardFilter()
    End Sub

    Private Sub BindFilterColumnsFromGrid()
        If activeSearchGrid Is Nothing Then
            Return
        End If

        Dim dt = TryCast(activeSearchGrid.DataSource, DataTable)
        If dt Is Nothing Then
            activeSearchTable = Nothing
            Return
        End If

        activeSearchTable = dt
        Dim selectedText = If(cboFilter.SelectedItem Is Nothing, "All Fields", cboFilter.SelectedItem.ToString())
        cboFilter.Items.Clear()
        cboFilter.Items.Add("All Fields")
        For Each col As DataColumn In dt.Columns
            cboFilter.Items.Add(col.ColumnName)
        Next

        Dim targetIndex = cboFilter.Items.IndexOf(selectedText)
        cboFilter.SelectedIndex = If(targetIndex >= 0, targetIndex, 0)
    End Sub

    Private Sub ApplyDashboardFilter()
        If activeSearchTable Is Nothing Then
            Return
        End If

        Dim keyword = txtSearch.Text.Trim()
        If keyword = "" Then
            activeSearchTable.DefaultView.RowFilter = String.Empty
            Return
        End If

        Dim safeKeyword = EscapeFilterText(keyword)
        Dim selectedColumn = If(cboFilter.SelectedItem Is Nothing, "All Fields", cboFilter.SelectedItem.ToString())

        If selectedColumn = "All Fields" Then
            Dim clauses As New List(Of String)
            For Each col As DataColumn In activeSearchTable.Columns
                clauses.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{safeKeyword}%'")
            Next
            activeSearchTable.DefaultView.RowFilter = String.Join(" OR ", clauses)
        Else
            activeSearchTable.DefaultView.RowFilter = $"CONVERT([{selectedColumn}], 'System.String') LIKE '%{safeKeyword}%'"
        End If
    End Sub

    Private Function EscapeFilterText(value As String) As String
        Return value.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
    End Function

    Private Function FindPrimaryGrid(container As Control) As DataGridView
        If container Is Nothing Then
            Return Nothing
        End If

        If TypeOf container Is DataGridView Then
            Return DirectCast(container, DataGridView)
        End If

        For Each child As Control In container.Controls
            Dim grid = FindPrimaryGrid(child)
            If grid IsNot Nothing Then
                Return grid
            End If
        Next

        Return Nothing
    End Function

    Private Sub RemoveActiveGridHandler()
        If activeSearchGrid IsNot Nothing Then
            RemoveHandler activeSearchGrid.DataBindingComplete, AddressOf ActiveGrid_DataBindingComplete
            activeSearchGrid = Nothing
        End If
    End Sub

    Private Sub AlignHeaderSearchControls()
        If pnlHeader Is Nothing OrElse txtSearch Is Nothing Then
            Return
        End If

        Dim headerHeight = 100
        If pnlHeader.Height <> headerHeight Then
            pnlHeader.Height = headerHeight
        End If

        Dim rightPadding = 14
        Dim gap = 10
        Dim clearWidth = 76
        Dim filterWidth = 150
        Dim searchWidth = 200
        Dim inputTop = 52
        Dim labelTop = 22

        btnClearFilters.Size = New Size(clearWidth, 28)
        cboFilter.Size = New Size(filterWidth, 28)
        txtSearch.Size = New Size(searchWidth, 28)

        btnClearFilters.Location = New Point(pnlHeader.ClientSize.Width - rightPadding - clearWidth, inputTop)
        cboFilter.Location = New Point(btnClearFilters.Left - gap - filterWidth, inputTop)
        txtSearch.Location = New Point(cboFilter.Left - gap - searchWidth, inputTop)

        lblFilter.AutoSize = True
        lblSearch.AutoSize = True
        lblFilter.Location = New Point(cboFilter.Left, labelTop)
        lblSearch.Location = New Point(txtSearch.Left, labelTop)
    End Sub

    Private Sub pnlHome_Paint(sender As Object, e As PaintEventArgs) Handles pnlHome.Paint

    End Sub
End Class
