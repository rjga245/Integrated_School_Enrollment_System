<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class BillingPaymentsForm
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
    Friend WithEvents tabBilling As TabPage
    Friend WithEvents tabPayments As TabPage
    Friend WithEvents dgvBilling As DataGridView
    Friend WithEvents dgvTermSummary As DataGridView
    Friend WithEvents dgvPayments As DataGridView
    Friend WithEvents txtBillingId As TextBox
    Friend WithEvents cboBillingEnrollment As ComboBox
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents txtTuitionFee As TextBox
    Friend WithEvents txtMiscFee As TextBox
    Friend WithEvents txtOtherFee As TextBox
    Friend WithEvents txtInstallmentFee As TextBox
    Friend WithEvents cboFeeType As ComboBox
    Friend WithEvents cboFeeBasis As ComboBox
    Friend WithEvents txtUnits As TextBox
    Friend WithEvents txtRatePerUnit As TextBox
    Friend WithEvents txtFeeBasisSummary As TextBox
    Friend WithEvents txtBillingRemarks As TextBox
    Friend WithEvents txtAmountPaid As TextBox
    Friend WithEvents txtBalance As TextBox
    Friend WithEvents cboBillingStatus As ComboBox
    Friend WithEvents txtPaymentId As TextBox
    Friend WithEvents cboPaymentBilling As ComboBox
    Friend WithEvents dtPaymentDate As DateTimePicker
    Friend WithEvents txtPaymentAmount As TextBox
    Friend WithEvents cboPaymentTerm As ComboBox
    Friend WithEvents cboPaymentMethod As ComboBox
    Friend WithEvents txtReceiptNumber As TextBox
    Friend WithEvents txtPaymentRemarks As TextBox
    Friend WithEvents btnBillingNew As Button
    Friend WithEvents btnBillingSave As Button
    Friend WithEvents btnBillingDelete As Button
    Friend WithEvents btnBillingRefresh As Button
    Friend WithEvents btnPaymentNew As Button
    Friend WithEvents btnPaymentSave As Button
    Friend WithEvents btnPaymentDelete As Button
    Friend WithEvents btnPaymentRefresh As Button
    Friend WithEvents btnGenerateReceipt As Button
    Friend WithEvents btnExportReceipt As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        tabs = New TabControl()
        tabBilling = New TabPage()
        tabPayments = New TabPage()
        dgvBilling = New DataGridView()
        dgvTermSummary = New DataGridView()
        dgvPayments = New DataGridView()
        txtBillingId = New TextBox()
        cboBillingEnrollment = New ComboBox()
        txtTotalAmount = New TextBox()
        txtTuitionFee = New TextBox()
        txtMiscFee = New TextBox()
        txtOtherFee = New TextBox()
        txtInstallmentFee = New TextBox()
        cboFeeType = New ComboBox()
        cboFeeBasis = New ComboBox()
        txtUnits = New TextBox()
        txtRatePerUnit = New TextBox()
        txtFeeBasisSummary = New TextBox()
        txtBillingRemarks = New TextBox()
        txtAmountPaid = New TextBox()
        txtBalance = New TextBox()
        cboBillingStatus = New ComboBox()
        txtPaymentId = New TextBox()
        cboPaymentBilling = New ComboBox()
        dtPaymentDate = New DateTimePicker()
        txtPaymentAmount = New TextBox()
        cboPaymentTerm = New ComboBox()
        cboPaymentMethod = New ComboBox()
        txtReceiptNumber = New TextBox()
        txtPaymentRemarks = New TextBox()
        btnBillingNew = New Button()
        btnBillingSave = New Button()
        btnBillingDelete = New Button()
        btnBillingRefresh = New Button()
        btnPaymentNew = New Button()
        btnPaymentSave = New Button()
        btnPaymentDelete = New Button()
        btnPaymentRefresh = New Button()
        btnGenerateReceipt = New Button()
        btnExportReceipt = New Button()
        CType(dgvBilling, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvTermSummary, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvPayments, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        tabs.Dock = DockStyle.Fill
        tabs.TabPages.AddRange(New TabPage() {tabBilling, tabPayments})
        BuildBillingPage()
        BuildPaymentsPage()
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        Font = New Font("Cambria", 10.5F)
        BackColor = Color.FromArgb(247, 241, 232)
        ClientSize = New Size(1220, 720)
        Controls.Add(tabs)
        StartPosition = FormStartPosition.CenterParent
        Text = "Billing and Payment / Cashiering"
        CType(dgvBilling, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvTermSummary, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvPayments, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Private Sub BuildBillingPage()
        tabBilling.Text = "Billing"
        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 310, .Padding = New Padding(12)}
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44, .Padding = New Padding(12, 4, 12, 4)}
        Dim bottom As New Panel With {.Dock = DockStyle.Bottom, .Height = 210, .Padding = New Padding(12, 8, 12, 12)}
        Dim lblSummary As New Label With {.Dock = DockStyle.Top, .Height = 26, .Text = "Billing Term Summary", .Font = New Font("Cambria", 11.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(79, 15, 27)}
        dgvBilling.Dock = DockStyle.Fill
        dgvTermSummary.Dock = DockStyle.Fill
        bottom.Controls.Add(dgvTermSummary)
        bottom.Controls.Add(lblSummary)
        Dim fields As (String, Control)() = {
            ("Billing ID", txtBillingId),
            ("Enrollment", cboBillingEnrollment),
            ("Fee Type", cboFeeType),
            ("Fee Basis", cboFeeBasis),
            ("Units", txtUnits),
            ("Rate Per Unit", txtRatePerUnit),
            ("Tuition Fee", txtTuitionFee),
            ("Miscellaneous Fee", txtMiscFee),
            ("Other Fee", txtOtherFee),
            ("Installment Fee", txtInstallmentFee),
            ("Total Amount", txtTotalAmount),
            ("Amount Paid", txtAmountPaid),
            ("Balance", txtBalance),
            ("Status", cboBillingStatus),
            ("Basis Summary", txtFeeBasisSummary),
            ("Billing Notes", txtBillingRemarks)
        }
        txtBillingId.ReadOnly = True
        txtUnits.ReadOnly = True
        txtTotalAmount.ReadOnly = True
        txtBalance.ReadOnly = True
        txtInstallmentFee.ReadOnly = True
        txtFeeBasisSummary.ReadOnly = True
        txtFeeBasisSummary.Multiline = True
        txtBillingRemarks.Multiline = True
        cboBillingEnrollment.DropDownStyle = ComboBoxStyle.DropDownList
        cboFeeType.DropDownStyle = ComboBoxStyle.DropDownList
        cboFeeType.Items.AddRange(New Object() {"STANDARD (TUITION + MISC + OTHER)", "TUITION + MISC", "TUITION ONLY", "CUSTOM"})
        cboFeeBasis.DropDownStyle = ComboBoxStyle.DropDownList
        cboFeeBasis.Items.AddRange(New Object() {"PER UNIT", "FLAT RATE"})
        cboBillingStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboBillingStatus.Items.AddRange(New Object() {"UNPAID", "PARTIAL", "FULLY PAID"})
        For i = 0 To fields.Length - 1
            Dim col = i Mod 4
            Dim row = i \ 4
            Dim lbl As New Label With {.Text = fields(i).Item1, .Location = New Point(12 + (col * 290), 12 + (row * 68)), .AutoSize = True}
            fields(i).Item2.Location = New Point(lbl.Left, lbl.Top + 22)
            fields(i).Item2.Size = New Size(250, If(TypeOf fields(i).Item2 Is TextBox AndAlso CType(fields(i).Item2, TextBox).Multiline, 62, 27))
            top.Controls.Add(lbl)
            top.Controls.Add(fields(i).Item2)
        Next
        For Each btn In New Button() {btnBillingNew, btnBillingSave, btnBillingDelete, btnBillingRefresh}
            btn.Size = New Size(120, 32)
            btn.BackColor = Color.FromArgb(122, 28, 43)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.ForeColor = Color.White
        Next
        btnBillingNew.Text = "Clear" : btnBillingSave.Text = "Save" : btnBillingDelete.Text = "Delete" : btnBillingRefresh.Text = "Refresh"
        buttons.Controls.AddRange(New Control() {btnBillingNew, btnBillingSave, btnBillingDelete, btnBillingRefresh})
        tabBilling.Controls.Add(dgvBilling)
        tabBilling.Controls.Add(bottom)
        tabBilling.Controls.Add(buttons)
        tabBilling.Controls.Add(top)
        ConfigureGrid(dgvBilling)
        ConfigureGrid(dgvTermSummary)
    End Sub

    Private Sub BuildPaymentsPage()
        tabPayments.Text = "Payments"
        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 250, .Padding = New Padding(12)}
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44, .Padding = New Padding(12, 4, 12, 4)}
        dgvPayments.Dock = DockStyle.Fill
        Dim fields As (String, Control)() = {
            ("Payment ID", txtPaymentId),
            ("Billing", cboPaymentBilling),
            ("Payment Date", dtPaymentDate),
            ("Amount", txtPaymentAmount),
            ("Term To Pay", cboPaymentTerm),
            ("Payment Method", cboPaymentMethod),
            ("Receipt Number", txtReceiptNumber),
            ("Remarks", txtPaymentRemarks)
        }
        txtPaymentId.ReadOnly = True
        cboPaymentBilling.DropDownStyle = ComboBoxStyle.DropDownList
        cboPaymentTerm.DropDownStyle = ComboBoxStyle.DropDownList
        cboPaymentTerm.Items.AddRange(New Object() {"AUTO", "PRELIM", "MIDTERM", "PREFINALS", "FINALS"})
        cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList
        cboPaymentMethod.Items.AddRange(New Object() {"CASH", "GCASH", "BANK", "CHECK", "OTHER"})
        dtPaymentDate.Format = DateTimePickerFormat.Short
        txtPaymentRemarks.Multiline = True
        For i = 0 To fields.Length - 1
            Dim col = i Mod 4
            Dim row = i \ 4
            Dim lbl As New Label With {.Text = fields(i).Item1, .Location = New Point(12 + (col * 290), 12 + (row * 68)), .AutoSize = True}
            fields(i).Item2.Location = New Point(lbl.Left, lbl.Top + 22)
            fields(i).Item2.Size = New Size(250, If(TypeOf fields(i).Item2 Is TextBox AndAlso CType(fields(i).Item2, TextBox).Multiline, 62, 27))
            top.Controls.Add(lbl)
            top.Controls.Add(fields(i).Item2)
        Next
        For Each btn In New Button() {btnPaymentNew, btnPaymentSave, btnPaymentDelete, btnPaymentRefresh, btnGenerateReceipt, btnExportReceipt}
            btn.Size = New Size(120, 32)
            btn.BackColor = Color.FromArgb(122, 28, 43)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.ForeColor = Color.White
        Next
        btnPaymentNew.Text = "Clear" : btnPaymentSave.Text = "Save" : btnPaymentDelete.Text = "Delete" : btnPaymentRefresh.Text = "Refresh"
        btnGenerateReceipt.Text = "Generate Receipt"
        btnGenerateReceipt.Width = 155
        btnExportReceipt.Text = "Export Receipt"
        btnExportReceipt.Width = 130
        buttons.Controls.AddRange(New Control() {btnPaymentNew, btnPaymentSave, btnPaymentDelete, btnPaymentRefresh, btnGenerateReceipt, btnExportReceipt})
        tabPayments.Controls.Add(dgvPayments)
        tabPayments.Controls.Add(buttons)
        tabPayments.Controls.Add(top)
        ConfigureGrid(dgvPayments)
    End Sub
End Class












