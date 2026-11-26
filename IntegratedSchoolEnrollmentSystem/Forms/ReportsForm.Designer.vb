<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class ReportsForm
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
    Friend WithEvents lblReport As Label
    Friend WithEvents cboReport As ComboBox
    Friend WithEvents btnLoad As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExportCsv As Button
    Friend WithEvents lblSummary As Label
    Friend WithEvents dgvReport As DataGridView

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        topPanel = New Panel()
        lblReport = New Label()
        cboReport = New ComboBox()
        btnLoad = New Button()
        btnPrint = New Button()
        btnExportCsv = New Button()
        lblSummary = New Label()
        dgvReport = New DataGridView()
        CType(dgvReport, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        topPanel.Dock = DockStyle.Top
        topPanel.BackColor = Color.White
        topPanel.Height = 110
        topPanel.Padding = New Padding(12)
        lblReport.AutoSize = True
        lblReport.Location = New Point(12, 16)
        lblReport.Text = "Report"
        cboReport.DropDownStyle = ComboBoxStyle.DropDownList
        cboReport.Location = New Point(12, 40)
        cboReport.Size = New Size(460, 28)
        cboReport.Items.AddRange(New Object() {"Official Enrollment List", "Subject Enrollment Summary", "Student Billing Statement", "Daily Payment Collection Report", "Class List per Subject", "Grade Submission Summary", "Enrollment Statistics Report", "Financial Summary Report"})
        btnLoad.Location = New Point(490, 38)
        btnLoad.Size = New Size(120, 32)
        btnLoad.Text = "Load Report"
        btnPrint.Location = New Point(620, 38)
        btnPrint.Size = New Size(120, 32)
        btnPrint.Text = "Print Report"
        btnExportCsv.Location = New Point(750, 38)
        btnExportCsv.Size = New Size(120, 32)
        btnExportCsv.Text = "Export Excel"
        lblSummary.AutoSize = True
        lblSummary.Location = New Point(12, 78)
        lblSummary.Text = "No report loaded."
        topPanel.Controls.AddRange(New Control() {lblReport, cboReport, btnLoad, btnPrint, btnExportCsv, lblSummary})
        dgvReport.Dock = DockStyle.Fill
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        Font = New Font("Cambria", 10.5F)
        BackColor = Color.FromArgb(247, 241, 232)
        ClientSize = New Size(1180, 700)
        Controls.Add(dgvReport)
        Controls.Add(topPanel)
        StartPosition = FormStartPosition.CenterParent
        Text = "Integrated Reports"
        CType(dgvReport, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        ConfigureGrid(dgvReport)
    End Sub
End Class












