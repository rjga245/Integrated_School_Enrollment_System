Imports System.Drawing.Printing
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Text

Partial Public Class ReportsForm
    Private Class ReportDefinition
        Public Property Name As String
        Public Property Query As String
        Public Property Description As String
    End Class

    Private availableReports As List(Of String)
    Private reportDefinitions As Dictionary(Of String, ReportDefinition)
    Private currentReportName As String
    Private printDocument As PrintDocument
    Private printRows As List(Of String())
    Private printColumnHeaders As List(Of String)
    Private printColumnCount As Integer
    Private printRowIndex As Integer
    Private printPageNumber As Integer

    Public Sub New()
        InitializeComponent()
        reportDefinitions = BuildReportDefinitions()
        availableReports = New List(Of String)(reportDefinitions.Keys)
        currentReportName = String.Empty
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        AddHandler dgvReport.CellFormatting, AddressOf dgvReport_CellFormatting
        ApplyAvailableReports()
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        If String.IsNullOrWhiteSpace(cboReport.Text) Then
            ShowError("Select a report.")
            Return
        End If

        Dim reportName = cboReport.Text.Trim()
        If Not reportDefinitions.ContainsKey(reportName) Then
            ShowError("Selected report is not available for this user.")
            Return
        End If

        Dim table = ExecuteDataTable(reportDefinitions(reportName).Query)
        dgvReport.DataSource = table
        currentReportName = reportName
        ApplyReportFormatting()
        ResetGridSelection(dgvReport)
        UpdateSummary(table.Rows.Count)
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If String.IsNullOrWhiteSpace(currentReportName) Then
            ShowError("Select and load a report before printing.")
            Return
        End If

        If dgvReport.DataSource Is Nothing OrElse dgvReport.Rows.Count = 0 Then
            ShowError("No report data to print. Load a report first.")
            Return
        End If

        If printDocument Is Nothing Then
            printDocument = New PrintDocument()
            AddHandler printDocument.PrintPage, AddressOf ReportPrintDocument_PrintPage
        End If

        PreparePrintData()

        If printRows.Count = 0 Then
            ShowError("No report data to print. Load a report first.")
            Return
        End If

        Using preview As New PrintPreviewDialog()
            preview.Document = printDocument
            preview.Width = 1100
            preview.Height = 800
            preview.StartPosition = FormStartPosition.CenterParent
            preview.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
        If String.IsNullOrWhiteSpace(currentReportName) Then
            ShowError("Select and load a report before exporting.")
            Return
        End If

        If dgvReport.DataSource Is Nothing OrElse dgvReport.Rows.Count = 0 Then
            ShowError("No report data to export. Load a report first.")
            Return
        End If

        Dim exportFolder = EnsureReportExportFolder()
        Dim fileName = $"{SanitizeFileName(currentReportName)}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        Dim filePath = Path.Combine(exportFolder, fileName)

        Try
            ExportGridToExcel(filePath)
            ShowInfo($"Report exported successfully.{Environment.NewLine}{filePath}")
        Catch ex As Exception
            Try
                Dim fallbackPath = Path.Combine(exportFolder, $"{SanitizeFileName(currentReportName)}_{DateTime.Now:yyyyMMdd_HHmmss}.csv")
                ExportGridToCsv(fallbackPath)
                ShowInfo($"Excel export failed so CSV was generated instead.{Environment.NewLine}{fallbackPath}")
            Catch fallbackEx As Exception
                ShowError($"Unable to export report. {ex.Message}{Environment.NewLine}{fallbackEx.Message}")
            End Try
        End Try
    End Sub

    Private Sub PreparePrintData()
        printRows = New List(Of String())
        printColumnHeaders = New List(Of String)
        printRowIndex = 0
        printPageNumber = 0

        For Each column As DataGridViewColumn In dgvReport.Columns
            If column.Visible Then
                printColumnHeaders.Add(column.HeaderText)
            End If
        Next

        printColumnCount = printColumnHeaders.Count

        If printColumnCount = 0 Then
            Return
        End If

        For Each row As DataGridViewRow In dgvReport.Rows
            If row.IsNewRow Then
                Continue For
            End If

            Dim values(printColumnCount - 1) As String
            Dim visibleColumnIndex = 0

            For Each column As DataGridViewColumn In dgvReport.Columns
                If Not column.Visible Then
                    Continue For
                End If

                Dim cellValue = row.Cells(column.Index).Value
                values(visibleColumnIndex) = If(cellValue Is Nothing OrElse IsDBNull(cellValue), String.Empty, Convert.ToString(cellValue))
                visibleColumnIndex += 1
            Next

            printRows.Add(values)
        Next
    End Sub

    Private Sub ReportPrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim titleFont As New Font("Cambria", 14, FontStyle.Bold)
        Dim headerFont As New Font("Cambria", 10, FontStyle.Bold)
        Dim bodyFont As New Font("Cambria", 9)
        Dim left = e.MarginBounds.Left
        Dim top = e.MarginBounds.Top
        Dim availableWidth = e.MarginBounds.Width
        Dim y = top

        printPageNumber += 1

        e.Graphics.DrawString(currentReportName, titleFont, Brushes.Black, left, y)
        y += titleFont.Height + 6
        e.Graphics.DrawString($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}", bodyFont, Brushes.Black, left, y)
        y += bodyFont.Height + 2
        e.Graphics.DrawString($"Generated by: {CurrentUsername}", bodyFont, Brushes.Black, left, y)
        y += bodyFont.Height + 10

        If printColumnCount <= 0 Then
            e.HasMorePages = False
            Return
        End If

        Dim columnWidth = CInt(Math.Floor(availableWidth / CDbl(printColumnCount)))
        Dim headerHeight = headerFont.Height + 8
        Dim rowHeight = bodyFont.Height + 8

        For i = 0 To printColumnCount - 1
            Dim x = left + (i * columnWidth)
            Dim rect = New Rectangle(x, y, columnWidth, headerHeight)
            e.Graphics.FillRectangle(Brushes.Gainsboro, rect)
            e.Graphics.DrawRectangle(Pens.Black, rect)
            e.Graphics.DrawString(printColumnHeaders(i), headerFont, Brushes.Black, New RectangleF(rect.X + 3, rect.Y + 3, rect.Width - 6, rect.Height - 6))
        Next

        y += headerHeight

        While printRowIndex < printRows.Count
            If y + rowHeight > e.MarginBounds.Bottom - 25 Then
                e.Graphics.DrawString($"Page {printPageNumber}", bodyFont, Brushes.Black, left, e.MarginBounds.Bottom + 5)
                e.HasMorePages = True
                Return
            End If

            Dim rowValues = printRows(printRowIndex)

            For i = 0 To printColumnCount - 1
                Dim x = left + (i * columnWidth)
                Dim rect = New Rectangle(x, y, columnWidth, rowHeight)
                e.Graphics.DrawRectangle(Pens.Black, rect)
                e.Graphics.DrawString(rowValues(i), bodyFont, Brushes.Black, New RectangleF(rect.X + 3, rect.Y + 3, rect.Width - 6, rect.Height - 6))
            Next

            y += rowHeight
            printRowIndex += 1
        End While

        e.Graphics.DrawString($"Page {printPageNumber}", bodyFont, Brushes.Black, left, e.MarginBounds.Bottom + 5)
        e.HasMorePages = False
    End Sub

    Public Sub SetAvailableReports(reportNames As IEnumerable(Of String))
        availableReports = reportNames.
            Where(Function(name) reportDefinitions.ContainsKey(name)).
            Distinct().
            ToList()
        ApplyAvailableReports()
    End Sub

    Private Sub ApplyAvailableReports()
        If cboReport Is Nothing Then
            Return
        End If

        cboReport.Items.Clear()
        currentReportName = String.Empty
        dgvReport.DataSource = Nothing

        For Each reportName In availableReports
            cboReport.Items.Add(reportName)
        Next

        cboReport.SelectedIndex = -1
        lblSummary.Text = "No report loaded."
    End Sub

    Private Sub ApplyReportFormatting()
        For Each column As DataGridViewColumn In dgvReport.Columns
            Dim lowerName = column.Name.ToLowerInvariant()
            If lowerName.Contains("amount") OrElse lowerName.Contains("balance") OrElse lowerName.Contains("total") OrElse lowerName.Contains("average") Then
                column.DefaultCellStyle.Format = "N2"
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            ElseIf lowerName.Contains("date") Then
                column.DefaultCellStyle.Format = "yyyy-MM-dd"
            End If
        Next
    End Sub

    Private Sub dgvReport_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then
            Return
        End If

        If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
            Return
        End If

        Dim column = dgvReport.Columns(e.ColumnIndex)
        If column Is Nothing Then
            Return
        End If

        Dim isStatusColumn = column.Name.Equals("Status", StringComparison.OrdinalIgnoreCase) OrElse
                             column.HeaderText.Equals("Status", StringComparison.OrdinalIgnoreCase)
        If Not isStatusColumn Then
            Return
        End If

        Dim normalizedStatus = NormalizeStatusLabel(e.Value.ToString())
        Select Case normalizedStatus
            Case "ENROLLED"
                e.CellStyle.BackColor = Color.FromArgb(44, 132, 95)
                e.CellStyle.ForeColor = Color.White
                e.CellStyle.SelectionBackColor = Color.FromArgb(35, 108, 78)
                e.CellStyle.SelectionForeColor = Color.White
            Case "PENDING"
                e.CellStyle.BackColor = Color.FromArgb(204, 133, 34)
                e.CellStyle.ForeColor = Color.White
                e.CellStyle.SelectionBackColor = Color.FromArgb(171, 108, 26)
                e.CellStyle.SelectionForeColor = Color.White
            Case "PARTIAL"
                e.CellStyle.BackColor = Color.FromArgb(165, 73, 28)
                e.CellStyle.ForeColor = Color.White
                e.CellStyle.SelectionBackColor = Color.FromArgb(133, 58, 22)
                e.CellStyle.SelectionForeColor = Color.White
            Case "FULLY PAID"
                e.CellStyle.BackColor = Color.FromArgb(35, 120, 55)
                e.CellStyle.ForeColor = Color.White
                e.CellStyle.SelectionBackColor = Color.FromArgb(29, 98, 45)
                e.CellStyle.SelectionForeColor = Color.White
        End Select
    End Sub

    Private Sub UpdateSummary(rowCount As Integer)
        Dim description = reportDefinitions(currentReportName).Description
        lblSummary.Text = $"{description} | Rows: {rowCount} | Generated by: {CurrentUsername} | Generated at: {DateTime.Now:yyyy-MM-dd HH:mm}"
    End Sub

    Private Function NormalizeStatusLabel(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return String.Empty
        End If

        Dim normalized = value.Trim().ToUpperInvariant()
        If normalized = "PAID" Then
            Return "FULLY PAID"
        End If

        Return normalized
    End Function

    Private Function BuildReportDefinitions() As Dictionary(Of String, ReportDefinition)
        Dim list = New List(Of ReportDefinition) From {
            New ReportDefinition With {
                .Name = "Official Enrollment List",
                .Description = "All enrollment records per term.",
                .Query = "SELECT e.enrollment_id AS `Enrollment ID`, e.enrollment_no AS `Enrollment No`, s.student_number AS `Student No`, CONCAT(s.last_name, ', ', s.first_name) AS `Student Name`, t.school_year AS `School Year`, t.semester AS `Semester`, e.status AS `Status` FROM enrollments e INNER JOIN students s ON e.student_id = s.student_id INNER JOIN academic_terms t ON e.term_id = t.term_id ORDER BY e.enrollment_id DESC;"
            },
            New ReportDefinition With {
                .Name = "Subject Enrollment Summary",
                .Description = "Total students enrolled in each subject.",
                .Query = "SELECT sub.subject_code AS `Subject Code`, sub.subject_name AS `Subject Name`, COUNT(ed.enrollment_detail_id) AS `Enrolled Students` FROM enrollment_details ed INNER JOIN schedules sch ON ed.schedule_id = sch.schedule_id INNER JOIN subjects sub ON sch.subject_id = sub.subject_id GROUP BY sub.subject_id, sub.subject_code, sub.subject_name ORDER BY sub.subject_code;"
            },
            New ReportDefinition With {
                .Name = "Student Billing Statement",
                .Description = "Billing totals and payment status per student enrollment.",
                .Query = "SELECT b.billing_id AS `Billing ID`, e.enrollment_id AS `Enrollment ID`, s.student_number AS `Student No`, CONCAT(s.last_name, ', ', s.first_name) AS `Student Name`, b.total_amount AS `Total Amount`, b.amount_paid AS `Amount Paid`, b.balance AS `Balance`, CASE WHEN b.status = 'PAID' THEN 'FULLY PAID' ELSE b.status END AS `Status` FROM billing b INNER JOIN enrollments e ON b.enrollment_id = e.enrollment_id INNER JOIN students s ON e.student_id = s.student_id ORDER BY b.billing_id DESC;"
            },
            New ReportDefinition With {
                .Name = "Daily Payment Collection Report",
                .Description = "Daily collection totals and transaction count.",
                .Query = "SELECT payment_date AS `Payment Date`, COUNT(*) AS `Transactions`, SUM(amount) AS `Total Collection`, AVG(amount) AS `Average Payment` FROM payments GROUP BY payment_date ORDER BY payment_date DESC;"
            },
            New ReportDefinition With {
                .Name = "Class List per Subject",
                .Description = "Class list grouped by subject and section.",
                .Query = "SELECT sub.subject_code AS `Subject Code`, sub.subject_name AS `Subject Name`, sch.section AS `Section`, s.student_number AS `Student No`, CONCAT(s.last_name, ', ', s.first_name) AS `Student Name` FROM enrollment_details ed INNER JOIN enrollments e ON ed.enrollment_id = e.enrollment_id INNER JOIN students s ON e.student_id = s.student_id INNER JOIN schedules sch ON ed.schedule_id = sch.schedule_id INNER JOIN subjects sub ON sch.subject_id = sub.subject_id ORDER BY sub.subject_code, sch.section, s.last_name;"
            },
            New ReportDefinition With {
                .Name = "Grade Submission Summary",
                .Description = "Submitted grades with average and pass/fail totals per subject.",
                .Query = "SELECT sub.subject_code AS `Subject Code`, sub.subject_name AS `Subject Name`, COUNT(g.grade_id) AS `Submitted Grades`, AVG(g.final_grade) AS `Average Final Grade`, SUM(CASE WHEN g.final_grade >= 75 THEN 1 ELSE 0 END) AS `Passed`, SUM(CASE WHEN g.final_grade < 75 THEN 1 ELSE 0 END) AS `Failed` FROM grades g INNER JOIN enrollment_details ed ON g.enrollment_detail_id = ed.enrollment_detail_id INNER JOIN schedules sch ON ed.schedule_id = sch.schedule_id INNER JOIN subjects sub ON sch.subject_id = sub.subject_id GROUP BY sub.subject_id, sub.subject_code, sub.subject_name ORDER BY sub.subject_code;"
            },
            New ReportDefinition With {
                .Name = "Enrollment Statistics Report",
                .Description = "Enrollment count by term and status.",
                .Query = "SELECT t.school_year AS `School Year`, t.semester AS `Semester`, e.status AS `Status`, COUNT(*) AS `Total Enrollments` FROM enrollments e INNER JOIN academic_terms t ON e.term_id = t.term_id GROUP BY t.school_year, t.semester, e.status ORDER BY t.school_year DESC, t.semester;"
            },
            New ReportDefinition With {
                .Name = "Financial Summary Report",
                .Description = "Overall billing and collections summary.",
                .Query = "SELECT (SELECT COUNT(*) FROM billing) AS `Billing Records`, (SELECT IFNULL(SUM(total_amount), 0) FROM billing) AS `Assessed Amount`, (SELECT IFNULL(SUM(amount), 0) FROM payments) AS `Collected Amount`, (SELECT IFNULL(SUM(balance), 0) FROM billing) AS `Outstanding Balance`, (SELECT COUNT(*) FROM billing WHERE UPPER(status) IN ('PAID', 'FULLY PAID')) AS `Fully Paid Accounts`, (SELECT COUNT(*) FROM billing WHERE UPPER(status) = 'PARTIAL') AS `Partial Accounts`, (SELECT COUNT(*) FROM billing WHERE UPPER(status) = 'UNPAID') AS `Unpaid Accounts`;"
            }
        }

        Return list.ToDictionary(Function(item) item.Name, Function(item) item)
    End Function

    Private Sub ExportGridToCsv(filePath As String)
        Dim csvBuilder As New StringBuilder()
        Dim visibleColumns = dgvReport.Columns.Cast(Of DataGridViewColumn)().
            Where(Function(c) c.Visible).
            OrderBy(Function(c) c.DisplayIndex).
            ToList()

        csvBuilder.AppendLine(String.Join(",", visibleColumns.Select(Function(c) EscapeCsvValue(c.HeaderText))))

        For Each row As DataGridViewRow In dgvReport.Rows
            If row.IsNewRow Then
                Continue For
            End If

            Dim values = visibleColumns.Select(Function(c)
                                                   Dim value = row.Cells(c.Index).Value
                                                   Return EscapeCsvValue(If(value Is Nothing OrElse IsDBNull(value), String.Empty, value.ToString()))
                                               End Function)
            csvBuilder.AppendLine(String.Join(",", values))
        Next

        File.WriteAllText(filePath, csvBuilder.ToString(), Encoding.UTF8)
    End Sub

    Private Sub ExportGridToExcel(filePath As String)
        Dim excelApp As Object = Nothing
        Dim workbooks As Object = Nothing
        Dim workbook As Object = Nothing
        Dim worksheet As Object = Nothing
        Dim usedRange As Object = Nothing
        Dim titleRange As Object = Nothing
        Dim headerRange As Object = Nothing
        Dim dataRange As Object = Nothing
        Dim freezeCell As Object = Nothing
        Dim visibleColumns As List(Of DataGridViewColumn) = Nothing

        Try
            visibleColumns = dgvReport.Columns.Cast(Of DataGridViewColumn)().
                Where(Function(c) c.Visible).
                OrderBy(Function(c) c.DisplayIndex).
                ToList()

            If visibleColumns.Count = 0 Then
                Throw New InvalidOperationException("No visible columns to export.")
            End If

            excelApp = CreateObject("Excel.Application")
            excelApp.DisplayAlerts = False
            excelApp.Visible = False

            workbooks = excelApp.Workbooks
            workbook = workbooks.Add()
            worksheet = workbook.Worksheets(1)
            worksheet.Name = "Report"

            Dim colCount = visibleColumns.Count
            Dim titleRow = 1
            Dim metaRow = 2
            Dim headerRow = 4
            Dim dataStartRow = 5
            Dim currentRow = dataStartRow

            worksheet.Cells(titleRow, 1).Value = "Integrated School Enrollment System"
            worksheet.Cells(metaRow, 1).Value = $"{currentReportName} | Generated by: {CurrentUsername} ({CurrentRole}) | Generated at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}"

            titleRange = worksheet.Range(worksheet.Cells(titleRow, 1), worksheet.Cells(titleRow, colCount))
            titleRange.Merge()
            titleRange.Font.Bold = True
            titleRange.Font.Size = 15
            titleRange.Font.Color = RGB(255, 255, 255)
            titleRange.Interior.Color = RGB(121, 15, 40)
            titleRange.HorizontalAlignment = -4108 ' xlCenter

            Dim metaRange = worksheet.Range(worksheet.Cells(metaRow, 1), worksheet.Cells(metaRow, colCount))
            metaRange.Merge()
            metaRange.Font.Italic = True
            metaRange.Font.Size = 10
            metaRange.Font.Color = RGB(68, 68, 68)

            For i = 0 To colCount - 1
                worksheet.Cells(headerRow, i + 1).Value = visibleColumns(i).HeaderText
            Next

            headerRange = worksheet.Range(worksheet.Cells(headerRow, 1), worksheet.Cells(headerRow, colCount))
            headerRange.Font.Bold = True
            headerRange.Font.Color = RGB(255, 255, 255)
            headerRange.Interior.Color = RGB(141, 28, 53)
            headerRange.HorizontalAlignment = -4108 ' xlCenter
            headerRange.WrapText = True
            headerRange.Borders.LineStyle = 1

            For Each row As DataGridViewRow In dgvReport.Rows
                If row.IsNewRow Then
                    Continue For
                End If

                For i = 0 To colCount - 1
                    Dim column = visibleColumns(i)
                    Dim value = row.Cells(column.Index).Value
                    worksheet.Cells(currentRow, i + 1).Value = If(value Is Nothing OrElse IsDBNull(value), String.Empty, value)
                Next

                currentRow += 1
            Next

            If currentRow > dataStartRow Then
                dataRange = worksheet.Range(worksheet.Cells(dataStartRow, 1), worksheet.Cells(currentRow - 1, colCount))
                dataRange.Borders.LineStyle = 1
                dataRange.VerticalAlignment = -4160 ' xlTop
            End If

            Dim statusIndex = visibleColumns.FindIndex(Function(c) c.HeaderText.Equals("Status", StringComparison.OrdinalIgnoreCase))
            If statusIndex >= 0 AndAlso currentRow > dataStartRow Then
                Dim statusRange = worksheet.Range(worksheet.Cells(dataStartRow, statusIndex + 1), worksheet.Cells(currentRow - 1, statusIndex + 1))
                statusRange.HorizontalAlignment = -4108 ' xlCenter
            End If

            For i = 0 To colCount - 1
                Dim lowerHeader = visibleColumns(i).HeaderText.ToLowerInvariant()
                If lowerHeader.Contains("amount") OrElse lowerHeader.Contains("balance") OrElse lowerHeader.Contains("total") OrElse lowerHeader.Contains("average") Then
                    Dim columnRange = worksheet.Range(worksheet.Cells(dataStartRow, i + 1), worksheet.Cells(Math.Max(dataStartRow, currentRow - 1), i + 1))
                    columnRange.NumberFormat = "#,##0.00"
                    columnRange.HorizontalAlignment = -4152 ' xlRight
                ElseIf lowerHeader.Contains("date") Then
                    Dim columnRange = worksheet.Range(worksheet.Cells(dataStartRow, i + 1), worksheet.Cells(Math.Max(dataStartRow, currentRow - 1), i + 1))
                    columnRange.NumberFormat = "yyyy-mm-dd"
                End If
            Next

            usedRange = worksheet.Range(worksheet.Cells(headerRow, 1), worksheet.Cells(Math.Max(headerRow, currentRow - 1), colCount))
            usedRange.Columns.AutoFit()

            For i = 1 To colCount
                Dim currentWidth = CDbl(worksheet.Columns(i).ColumnWidth)
                worksheet.Columns(i).ColumnWidth = Math.Min(42, Math.Max(12, currentWidth + 2))
            Next

            If currentRow > dataStartRow Then
                usedRange.AutoFilter()
            End If

            excelApp.ActiveWindow.SplitRow = headerRow
            excelApp.ActiveWindow.SplitColumn = 0
            excelApp.ActiveWindow.FreezePanes = True

            worksheet.Cells(1, 1).Select()

            workbook.SaveAs(filePath, 51) ' xlOpenXMLWorkbook (.xlsx)
            workbook.Close(False)
            excelApp.Quit()
        Finally
            ReleaseComObject(freezeCell)
            ReleaseComObject(dataRange)
            ReleaseComObject(headerRange)
            ReleaseComObject(titleRange)
            ReleaseComObject(usedRange)
            ReleaseComObject(worksheet)
            ReleaseComObject(workbook)
            ReleaseComObject(workbooks)
            If excelApp IsNot Nothing Then
                Try
                    excelApp.Quit()
                Catch
                End Try
            End If
            ReleaseComObject(excelApp)
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    Private Sub ReleaseComObject(obj As Object)
        If obj Is Nothing Then
            Return
        End If

        Try
            Marshal.FinalReleaseComObject(obj)
        Catch
        End Try
    End Sub

    Private Function EscapeCsvValue(value As String) As String
        If value Is Nothing Then
            Return """"""
        End If

        Dim escaped = value.Replace("""", """""")
        Return $"""{escaped}"""
    End Function

    Private Function SanitizeFileName(value As String) As String
        Dim cleaned = value
        For Each ch In Path.GetInvalidFileNameChars()
            cleaned = cleaned.Replace(ch, "_"c)
        Next
        Return cleaned.Replace(" "c, "_"c)
    End Function

    Private Function EnsureReportExportFolder() As String
        Dim roleFolder = If(String.IsNullOrWhiteSpace(CurrentRole), "UnknownRole", SanitizeFileName(CurrentRole))
        Dim userFolder = If(String.IsNullOrWhiteSpace(CurrentUsername), "UnknownUser", SanitizeFileName(CurrentUsername))
        Dim folderPath = Path.Combine(Application.StartupPath, "Report Exports", roleFolder, userFolder)
        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If
        Return folderPath
    End Function
End Class
