Imports System.Linq
Imports System.Text
Imports System.IO
Imports MySql.Data.MySqlClient

Partial Public Class BillingPaymentsForm
    Private isUpdatingBillingInputs As Boolean
    Private isRefreshingPaymentsGrid As Boolean
    Private selectedBillingPlan As String = String.Empty
    Private Shared ReadOnly BillingTermOrder As String() = {"PRELIM", "MIDTERM", "PREFINALS", "FINALS"}
    Private Const InstallmentFeeAmount As Decimal = 1200D
    Private lastGeneratedReceiptText As String = String.Empty
    Private lastGeneratedReceiptNumber As String = String.Empty
    Private lastGeneratedPaymentId As Integer

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub BillingPaymentsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyInstallmentFeeToLegacyPartialBilling()
        LoadLookups()
        LoadBilling()
        LoadPayments()
        ClearBilling()
        ClearPayment()
    End Sub

    Private Sub LoadLookups()
        BindComboBox(cboBillingEnrollment, "SELECT e.enrollment_id, CONCAT(e.enrollment_no, ' - ', s.last_name, ', ', s.first_name, ' [', e.status, ']') AS display_name FROM enrollments e INNER JOIN students s ON e.student_id = s.student_id ORDER BY e.enrollment_id DESC;", "display_name", "enrollment_id")
        BindComboBox(cboPaymentBilling, "SELECT b.billing_id, CONCAT('Billing #', b.billing_id, ' - ', e.enrollment_no, ' [', CASE WHEN b.status = 'PAID' THEN 'FULLY PAID' ELSE b.status END, ']') AS display_name FROM billing b INNER JOIN enrollments e ON b.enrollment_id = e.enrollment_id ORDER BY b.billing_id DESC;", "display_name", "billing_id")
        cboBillingEnrollment.SelectedIndex = -1
        cboPaymentBilling.SelectedIndex = -1
    End Sub

    Private Sub LoadBilling()
        dgvBilling.DataSource = ExecuteDataTable("SELECT billing_id, enrollment_id, tuition_fee, miscellaneous_fee, other_fee, installment_fee, total_amount, amount_paid, balance, CASE WHEN status = 'PAID' THEN 'FULLY PAID' ELSE status END AS status, remarks FROM billing ORDER BY billing_id DESC;")
        dgvBilling.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        ResetGridSelection(dgvBilling)
        LoadBillingTermSummary(Nothing)
    End Sub

    Private Sub LoadPayments()
        isRefreshingPaymentsGrid = True
        dgvPayments.DataSource = ExecuteDataTable("SELECT payment_id, billing_id, payment_date, amount, payment_method, receipt_number, remarks FROM payments ORDER BY payment_id DESC;")
        dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        ResetGridSelection(dgvPayments)
        isRefreshingPaymentsGrid = False
    End Sub

    Private Sub btnBillingNew_Click(sender As Object, e As EventArgs) Handles btnBillingNew.Click
        ClearBilling()
    End Sub
    Private Sub btnBillingRefresh_Click(sender As Object, e As EventArgs) Handles btnBillingRefresh.Click
        BillingPaymentsForm_Load(Nothing, EventArgs.Empty)
    End Sub
    Private Sub btnPaymentNew_Click(sender As Object, e As EventArgs) Handles btnPaymentNew.Click
        ClearPayment()
    End Sub
    Private Sub btnPaymentRefresh_Click(sender As Object, e As EventArgs) Handles btnPaymentRefresh.Click
        BillingPaymentsForm_Load(Nothing, EventArgs.Empty)
    End Sub

    Private Sub btnBillingSave_Click(sender As Object, e As EventArgs) Handles btnBillingSave.Click
        Dim enrollmentId As Integer
        If Not TryGetComboIntValue(cboBillingEnrollment, enrollmentId) Then
            ShowError("Select a valid enrollment.")
            Return
        End If
        Dim currentBillingId = If(String.IsNullOrWhiteSpace(txtBillingId.Text), 0, Convert.ToInt32(txtBillingId.Text))
        If BillingStatementExists(enrollmentId, currentBillingId) Then
            ShowError("A billing statement already exists for this enrollment. Please update the existing billing record instead.")
            Return
        End If
        Dim tuitionFee As Decimal
        Dim miscFee As Decimal
        Dim otherFee As Decimal
        Dim paid As Decimal
        If String.IsNullOrWhiteSpace(txtBillingId.Text) AndAlso String.IsNullOrWhiteSpace(txtAmountPaid.Text) Then
            txtAmountPaid.Text = "0.00"
        End If
        If Not TryParseRequiredDecimal(txtTuitionFee.Text, "Tuition fee", tuitionFee) Then Return
        If Not TryParseRequiredDecimal(txtMiscFee.Text, "Miscellaneous fee", miscFee) Then Return
        If Not TryParseRequiredDecimal(txtOtherFee.Text, "Other fee", otherFee) Then Return
        If Not TryParseRequiredDecimal(txtAmountPaid.Text, "Amount paid", paid) Then Return
        If tuitionFee < 0D OrElse miscFee < 0D OrElse otherFee < 0D Then
            ShowError("Fee amounts cannot be negative.")
            Return
        End If
        If paid < 0D Then
            ShowError("Amount paid cannot be negative.")
            Return
        End If
        Dim installmentFee As Decimal
        Dim total As Decimal
        Dim computedPaid As Decimal
        Dim balance As Decimal
        Dim status As String = "UNPAID"
        ComputeBillingAmounts(tuitionFee, miscFee, otherFee, paid, cboBillingStatus.Text, installmentFee, total, computedPaid, balance, status)

        If computedPaid > total Then
            ShowError("Amount paid cannot be greater than the total amount.")
            Return
        End If
        If String.Equals(status, "PARTIAL", StringComparison.OrdinalIgnoreCase) Then
            If computedPaid <= 0D Then
                ShowError("For PARTIAL billing, amount paid must be greater than zero.")
                Return
            End If
            If computedPaid >= total Then
                ShowError("For PARTIAL billing, amount paid must be less than the total amount.")
                Return
            End If
        End If
        If Not ConfirmAction("Save this billing record?", Text) Then Return

        paid = computedPaid
        txtAmountPaid.Text = paid.ToString("0.00")
        txtInstallmentFee.Text = installmentFee.ToString("0.00")
        txtTotalAmount.Text = total.ToString("0.00")
        txtBalance.Text = balance.ToString("0.00")
        cboBillingStatus.Text = FormatBillingStatusForDisplay(status)
        RecomputeBillingPreview()
        Try
            Dim remarksText = ComposeBillingRemarks(txtBillingRemarks.Text.Trim(), txtFeeBasisSummary.Text.Trim())
            Dim parameters = New List(Of MySqlParameter) From {
                New MySqlParameter("@enrollment_id", enrollmentId),
                New MySqlParameter("@tuition_fee", tuitionFee),
                New MySqlParameter("@miscellaneous_fee", miscFee),
                New MySqlParameter("@other_fee", otherFee),
                New MySqlParameter("@installment_fee", installmentFee),
                New MySqlParameter("@total_amount", total),
                New MySqlParameter("@amount_paid", paid),
                New MySqlParameter("@balance", balance),
                New MySqlParameter("@status", status),
                New MySqlParameter("@assessed_by", NullableValue(If(CurrentUserId > 0, CurrentUserId, Nothing))),
                New MySqlParameter("@remarks", NullableValue(remarksText))}
            If String.IsNullOrWhiteSpace(txtBillingId.Text) Then
                ExecuteNonQuery("INSERT INTO billing (enrollment_id, tuition_fee, miscellaneous_fee, other_fee, installment_fee, total_amount, amount_paid, balance, status, assessed_by, remarks) VALUES (@enrollment_id, @tuition_fee, @miscellaneous_fee, @other_fee, @installment_fee, @total_amount, @amount_paid, @balance, @status, @assessed_by, @remarks);", parameters)
            Else
                parameters.Add(New MySqlParameter("@id", Convert.ToInt32(txtBillingId.Text)))
                ExecuteNonQuery("UPDATE billing SET enrollment_id = @enrollment_id, tuition_fee = @tuition_fee, miscellaneous_fee = @miscellaneous_fee, other_fee = @other_fee, installment_fee = @installment_fee, total_amount = @total_amount, amount_paid = @amount_paid, balance = @balance, status = @status, assessed_by = @assessed_by, remarks = @remarks WHERE billing_id = @id;", parameters)
            End If

            Dim billingId = If(String.IsNullOrWhiteSpace(txtBillingId.Text),
                Convert.ToInt32(ExecuteScalarValue("SELECT billing_id FROM billing WHERE enrollment_id = @enrollment_id LIMIT 1;",
                    New List(Of MySqlParameter) From {New MySqlParameter("@enrollment_id", enrollmentId)})),
                Convert.ToInt32(txtBillingId.Text))
            SyncBillingTermSummary(billingId)
            LoadBillingTermSummary(billingId)

            BillingPaymentsForm_Load(Nothing, EventArgs.Empty)
            ClearBilling()
            ShowInfo("Billing record saved.")
        Catch ex As Exception
            ShowDatabaseError(ex, "save the billing record")
        End Try
    End Sub

    Private Sub btnBillingDelete_Click(sender As Object, e As EventArgs) Handles btnBillingDelete.Click
        If String.IsNullOrWhiteSpace(txtBillingId.Text) Then Return
        If Not ConfirmAction("Delete this billing record?", Text) Then Return
        Try
            ExecuteNonQuery("DELETE FROM billing WHERE billing_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", Convert.ToInt32(txtBillingId.Text))})
            LoadBillingTermSummary(Nothing)
            BillingPaymentsForm_Load(Nothing, EventArgs.Empty)
            ClearBilling()
            ShowInfo("Billing record deleted.")
        Catch ex As Exception
            ShowDatabaseError(ex, "delete the billing record")
        End Try
    End Sub

    Private Sub btnPaymentSave_Click(sender As Object, e As EventArgs) Handles btnPaymentSave.Click
        Dim billingId As Integer
        If Not TryGetComboIntValue(cboPaymentBilling, billingId) Then
            ShowError("Select a valid billing record.")
            Return
        End If
        Dim amount As Decimal
        If Not TryParseRequiredDecimal(txtPaymentAmount.Text, "Payment amount", amount) Then Return
        If amount <= 0D Then
            ShowError("Payment amount must be greater than zero.")
            Return
        End If

        Dim paymentId = If(String.IsNullOrWhiteSpace(txtPaymentId.Text), 0, Convert.ToInt32(txtPaymentId.Text))
        Dim oldBillingId = GetPaymentBillingId(paymentId)
        Dim selectedTerm = NormalizePaymentTerm(cboPaymentTerm.Text)

        Dim billingTotal As Decimal
        Dim paidExcludingCurrent As Decimal
        Dim installmentFee As Decimal
        If Not TryGetBillingTotalsForPaymentValidation(billingId, paymentId, billingTotal, paidExcludingCurrent, installmentFee) Then
            ShowError("Unable to validate billing totals for this payment.")
            Return
        End If

        Dim maxAllowed = Math.Max(0D, billingTotal - paidExcludingCurrent)
        If maxAllowed <= 0D Then
            ShowError("This billing record is already fully paid.")
            Return
        End If
        If amount > maxAllowed Then
            ShowError($"Payment amount exceeds remaining balance ({maxAllowed:0.00}).")
            Return
        End If

        Dim isFullPaymentPlan = installmentFee <= 0D
        If isFullPaymentPlan Then
            If selectedTerm <> "AUTO" Then
                ShowError("Term payments are not allowed for full-payment billing.")
                Return
            End If

            If paymentId = 0 AndAlso paidExcludingCurrent > 0D Then
                ShowError("An initial payment already exists for this full-payment billing. Edit the existing payment instead of creating another entry.")
                Return
            End If

            If Math.Abs(amount - maxAllowed) > 0.01D Then
                ShowError($"Full-payment billing requires exact payment of the full remaining amount ({maxAllowed:0.00}) upon enrollment.")
                Return
            End If
        End If

        If selectedTerm <> "AUTO" Then
            Dim initialPaid = GetInitialPaidTotal(billingId, paymentId)
            If initialPaid <= 0D Then
                ShowError("Record the initial payment first before accepting term payments.")
                Return
            End If

            Dim termRemaining = GetRemainingBalanceForTerm(billingId, paymentId, selectedTerm)
            If termRemaining <= 0D Then
                ShowError($"The selected term ({selectedTerm}) is already fully paid.")
                Return
            End If
            If amount > termRemaining Then
                ShowError($"Payment amount exceeds remaining balance for {selectedTerm} ({termRemaining:0.00}).")
                Return
            End If
        Else
            If Not isFullPaymentPlan Then
                Dim existingInitialPaid = GetInitialPaidTotal(billingId, paymentId)
                Dim isEditingInitialPayment = paymentId > 0 AndAlso IsExistingPaymentInitial(paymentId)

                If existingInitialPaid > 0D AndAlso Not isEditingInitialPayment Then
                    Dim autoAllocations = ComputeAutoTermAllocations(billingId, paymentId, amount)
                    If autoAllocations.Count = 0 Then
                        ShowError("AUTO term allocation could not find any unpaid term balance. Select a specific term payment.")
                        Return
                    End If
                End If
            End If
        End If

        If PaymentEntryExists(billingId, txtReceiptNumber.Text.Trim(), paymentId) Then
            ShowError("A payment entry with this billing and receipt number already exists.")
            Return
        End If

        If String.IsNullOrWhiteSpace(txtReceiptNumber.Text) Then
            txtReceiptNumber.Text = SafeGenerateReceiptNumber()
        End If

        If ReceiptNumberExists(txtReceiptNumber.Text.Trim(), paymentId) Then
            ShowError("Receipt number already exists. Please use a different number.")
            Return
        End If
        If Not ConfirmAction("Save this payment record?", Text) Then Return
        Try
            Dim receiptNumber = txtReceiptNumber.Text.Trim()
            Dim paymentMethod = cboPaymentMethod.Text.Trim().ToUpperInvariant()

            If paymentMethod = "" Then
                paymentMethod = "CASH"
            End If

            If Array.IndexOf({"CASH", "GCASH", "BANK", "CHECK", "OTHER"}, paymentMethod) = -1 Then
                paymentMethod = "OTHER"
            End If

            Dim effectiveRemarks = ComposePaymentRemarks(selectedTerm, txtPaymentRemarks.Text.Trim(), billingId, paymentId, amount)
            Dim parameters = New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId),
                New MySqlParameter("@payment_date", dtPaymentDate.Value),
                New MySqlParameter("@amount", amount),
                New MySqlParameter("@payment_method", paymentMethod),
                New MySqlParameter("@receipt_number", receiptNumber),
                New MySqlParameter("@received_by", NullableValue(If(CurrentUserId > 0, CurrentUserId, Nothing))),
                New MySqlParameter("@remarks", NullableValue(effectiveRemarks))}
            Dim savedPaymentId = paymentId
            If paymentId = 0 Then
                ExecuteNonQuery("INSERT INTO payments (billing_id, payment_date, amount, payment_method, receipt_number, received_by, remarks) VALUES (@billing_id, @payment_date, @amount, @payment_method, @receipt_number, @received_by, @remarks);", parameters)
                savedPaymentId = GetPaymentIdByReceipt(billingId, receiptNumber)
            Else
                parameters.Add(New MySqlParameter("@id", paymentId))
                ExecuteNonQuery("UPDATE payments SET billing_id = @billing_id, payment_date = @payment_date, amount = @amount, payment_method = @payment_method, receipt_number = @receipt_number, received_by = @received_by, remarks = @remarks WHERE payment_id = @id;", parameters)
            End If
            RecalculateBilling(billingId)
            If oldBillingId.HasValue AndAlso oldBillingId.Value <> billingId Then
                RecalculateBilling(oldBillingId.Value)
            End If
            ClearPayment()
            RefreshBillingViews(billingId)

            If savedPaymentId > 0 Then
                GenerateReceiptForPayment(savedPaymentId, True)
            End If

            If String.IsNullOrWhiteSpace(lastGeneratedReceiptText) Then
                ShowInfo("Payment saved.")
            Else
                ShowInfo($"Payment saved. Receipt generated ({lastGeneratedReceiptNumber}).")
            End If
        Catch ex As Exception
            ShowDatabaseError(ex, "save the payment")
        End Try
    End Sub

    Private Sub btnPaymentDelete_Click(sender As Object, e As EventArgs) Handles btnPaymentDelete.Click
        If String.IsNullOrWhiteSpace(txtPaymentId.Text) Then Return
        Dim billingId As Integer
        If Not TryGetComboIntValue(cboPaymentBilling, billingId) Then
            ShowError("Select a valid billing record first.")
            Return
        End If
        If Not ConfirmAction("Delete this payment record?", Text) Then Return
        Try
            ExecuteNonQuery("DELETE FROM payments WHERE payment_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", Convert.ToInt32(txtPaymentId.Text))})
            RecalculateBilling(billingId)
            ClearPayment()
            RefreshBillingViews(billingId)
            ShowInfo("Payment deleted.")
        Catch ex As Exception
            ShowDatabaseError(ex, "delete the payment")
        End Try
    End Sub

    Private Sub RecalculateBilling(billingId As Integer)
        Dim totals = ExecuteDataTable("SELECT total_amount, IFNULL((SELECT SUM(amount) FROM payments WHERE billing_id = b.billing_id), 0) AS paid_total FROM billing b WHERE billing_id = @id;", New List(Of MySqlParameter) From {New MySqlParameter("@id", billingId)})
        If totals.Rows.Count = 0 Then Return
        Dim total = Convert.ToDecimal(totals.Rows(0)("total_amount"))
        Dim paid = Convert.ToDecimal(totals.Rows(0)("paid_total"))
        Dim balance = total - paid
        Dim status = If(balance <= 0D, "PAID", If(paid > 0D, "PARTIAL", "UNPAID"))
        ExecuteNonQuery("UPDATE billing SET amount_paid = @paid, balance = @balance, status = @status WHERE billing_id = @id;", New List(Of MySqlParameter) From {
            New MySqlParameter("@paid", paid), New MySqlParameter("@balance", balance), New MySqlParameter("@status", status), New MySqlParameter("@id", billingId)})
        SyncBillingTermSummary(billingId, total, paid)
        LoadBillingTermSummary(billingId)

        If String.Equals(status, "PAID", StringComparison.OrdinalIgnoreCase) OrElse
           String.Equals(status, "PARTIAL", StringComparison.OrdinalIgnoreCase) Then
            MarkEnrollmentAsEnrolled(billingId)
        End If
    End Sub

    Private Sub dgvBilling_SelectionChanged(sender As Object, e As EventArgs) Handles dgvBilling.SelectionChanged
        If dgvBilling.CurrentRow Is Nothing Then
            LoadBillingTermSummary(Nothing)
            Return
        End If
        isUpdatingBillingInputs = True
        txtBillingId.Text = dgvBilling.CurrentRow.Cells("billing_id").Value.ToString()
        cboBillingEnrollment.SelectedValue = dgvBilling.CurrentRow.Cells("enrollment_id").Value
        cboFeeType.Text = "CUSTOM"
        cboFeeBasis.Text = "FLAT RATE"
        txtTuitionFee.Text = dgvBilling.CurrentRow.Cells("tuition_fee").Value.ToString()
        txtMiscFee.Text = dgvBilling.CurrentRow.Cells("miscellaneous_fee").Value.ToString()
        txtOtherFee.Text = dgvBilling.CurrentRow.Cells("other_fee").Value.ToString()
        If dgvBilling.Columns.Contains("installment_fee") Then
            txtInstallmentFee.Text = dgvBilling.CurrentRow.Cells("installment_fee").Value.ToString()
            selectedBillingPlan = If(ParseDecimalOrZero(txtInstallmentFee.Text) > 0D, "PARTIAL", "PAID")
        Else
            txtInstallmentFee.Text = "0.00"
            selectedBillingPlan = NormalizeBillingStatusValue(cboBillingStatus.Text)
        End If
        txtTotalAmount.Text = dgvBilling.CurrentRow.Cells("total_amount").Value.ToString()
        txtAmountPaid.Text = dgvBilling.CurrentRow.Cells("amount_paid").Value.ToString()
        txtBalance.Text = dgvBilling.CurrentRow.Cells("balance").Value.ToString()
        cboBillingStatus.Text = dgvBilling.CurrentRow.Cells("status").Value.ToString()
        txtBillingRemarks.Text = StripFeeBasisPrefix(If(IsDBNull(dgvBilling.CurrentRow.Cells("remarks").Value), String.Empty, dgvBilling.CurrentRow.Cells("remarks").Value.ToString()))
        isUpdatingBillingInputs = False
        LoadBillingTermSummary(Convert.ToInt32(txtBillingId.Text))
        UpdateEnrollmentUnits()
        RecomputeBillingPreview()
    End Sub

    Private Sub dgvPayments_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPayments.SelectionChanged
        If isRefreshingPaymentsGrid Then Return
        If dgvPayments.CurrentRow Is Nothing OrElse dgvPayments.CurrentRow.IsNewRow Then Return
        txtPaymentId.Text = dgvPayments.CurrentRow.Cells("payment_id").Value.ToString()
        cboPaymentBilling.SelectedValue = dgvPayments.CurrentRow.Cells("billing_id").Value
        dtPaymentDate.Value = Convert.ToDateTime(dgvPayments.CurrentRow.Cells("payment_date").Value)
        txtPaymentAmount.Text = dgvPayments.CurrentRow.Cells("amount").Value.ToString()
        cboPaymentMethod.Text = dgvPayments.CurrentRow.Cells("payment_method").Value.ToString()
        txtReceiptNumber.Text = dgvPayments.CurrentRow.Cells("receipt_number").Value.ToString()
        Dim rawRemarks = If(IsDBNull(dgvPayments.CurrentRow.Cells("remarks").Value), String.Empty, dgvPayments.CurrentRow.Cells("remarks").Value.ToString())
        cboPaymentTerm.Text = ExtractPaymentTerm(rawRemarks)
        txtPaymentRemarks.Text = StripPaymentTermTag(rawRemarks)
    End Sub

    Private Sub ClearBilling()
        isUpdatingBillingInputs = True
        txtBillingId.Clear()
        If cboBillingEnrollment.Items.Count > 0 Then cboBillingEnrollment.SelectedIndex = -1
        cboFeeType.SelectedIndex = -1
        cboFeeBasis.SelectedIndex = -1
        txtUnits.Clear()
        txtRatePerUnit.Clear()
        txtTuitionFee.Clear()
        txtMiscFee.Clear()
        txtOtherFee.Clear()
        txtInstallmentFee.Clear()
        txtTotalAmount.Clear()
        txtAmountPaid.Clear()
        txtBalance.Clear()
        cboBillingStatus.SelectedIndex = -1
        selectedBillingPlan = String.Empty
        txtFeeBasisSummary.Clear()
        txtBillingRemarks.Clear()
        isUpdatingBillingInputs = False
        LoadBillingTermSummary(Nothing)
    End Sub

    Private Sub ClearPayment()
        txtPaymentId.Clear()
        If cboPaymentBilling.Items.Count > 0 Then cboPaymentBilling.SelectedIndex = -1
        SetDatePickerEmpty(dtPaymentDate)
        txtPaymentAmount.Clear()
        cboPaymentTerm.SelectedIndex = -1
        cboPaymentMethod.SelectedIndex = -1
        txtReceiptNumber.Clear()
        txtPaymentRemarks.Clear()
    End Sub

    Private Sub cboBillingEnrollment_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboBillingEnrollment.SelectedValueChanged
        If isUpdatingBillingInputs Then Return
        Dim enrollmentId As Integer
        If cboBillingEnrollment.Focused AndAlso String.IsNullOrWhiteSpace(txtBillingId.Text) AndAlso TryGetComboIntValue(cboBillingEnrollment, enrollmentId) Then
            If BillingStatementExists(enrollmentId, 0) Then
                isUpdatingBillingInputs = True
                cboBillingEnrollment.SelectedIndex = -1
                isUpdatingBillingInputs = False
                ShowError("A billing statement already exists for this enrollment. Select another enrollment or edit the existing billing.")
                Return
            End If
        End If
        UpdateEnrollmentUnits()
        RecomputeBillingPreview()
    End Sub

    Private Sub cboFeeBasis_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFeeBasis.SelectedIndexChanged
        If isUpdatingBillingInputs Then Return
        RecomputeBillingPreview()
    End Sub

    Private Sub cboFeeType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFeeType.SelectedIndexChanged
        If isUpdatingBillingInputs Then Return
        ApplyFeeTypeDefaults()
        RecomputeBillingPreview()
    End Sub

    Private Sub cboBillingStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboBillingStatus.SelectedIndexChanged
        If isUpdatingBillingInputs Then Return
        selectedBillingPlan = NormalizeBillingStatusValue(cboBillingStatus.Text)
        RecomputeBillingPreview()
    End Sub

    Private Sub txtRatePerUnit_TextChanged(sender As Object, e As EventArgs) Handles txtRatePerUnit.TextChanged
        If isUpdatingBillingInputs Then Return
        RecomputeBillingPreview()
    End Sub

    Private Sub txtTuitionFee_TextChanged(sender As Object, e As EventArgs) Handles txtTuitionFee.TextChanged
        If isUpdatingBillingInputs Then Return
        RecomputeBillingPreview()
    End Sub

    Private Sub txtMiscFee_TextChanged(sender As Object, e As EventArgs) Handles txtMiscFee.TextChanged
        If isUpdatingBillingInputs Then Return
        RecomputeBillingPreview()
    End Sub

    Private Sub txtOtherFee_TextChanged(sender As Object, e As EventArgs) Handles txtOtherFee.TextChanged
        If isUpdatingBillingInputs Then Return
        RecomputeBillingPreview()
    End Sub

    Private Sub txtAmountPaid_TextChanged(sender As Object, e As EventArgs) Handles txtAmountPaid.TextChanged
        If isUpdatingBillingInputs Then Return
        RecomputeBillingPreview()
    End Sub

    Private Sub UpdateEnrollmentUnits()
        Dim units As Decimal = 0D
        Dim enrollmentId As Integer
        If TryGetComboIntValue(cboBillingEnrollment, enrollmentId) Then
            Dim unitValue = ExecuteScalarValue(
                "SELECT IFNULL(SUM(units), 0) FROM enrollment_details WHERE enrollment_id = @id;",
                New List(Of MySqlParameter) From {New MySqlParameter("@id", enrollmentId)})
            units = If(unitValue Is Nothing OrElse unitValue Is DBNull.Value, 0D, Convert.ToDecimal(unitValue))
        End If

        isUpdatingBillingInputs = True
        txtUnits.Text = units.ToString("0.00")
        isUpdatingBillingInputs = False
    End Sub

    Private Function TryGetComboIntValue(combo As ComboBox, ByRef value As Integer) As Boolean
        value = 0
        If combo Is Nothing OrElse combo.SelectedValue Is Nothing OrElse IsDBNull(combo.SelectedValue) Then
            Return False
        End If

        If TypeOf combo.SelectedValue Is DataRowView Then
            Return False
        End If

        Try
            value = Convert.ToInt32(combo.SelectedValue)
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Sub RecomputeBillingPreview()
        isUpdatingBillingInputs = True

        Dim units = ParseDecimalOrZero(txtUnits.Text)
        Dim ratePerUnit = ParseDecimalOrZero(txtRatePerUnit.Text)
        Dim tuition = ParseDecimalOrZero(txtTuitionFee.Text)
        Dim misc = ParseDecimalOrZero(txtMiscFee.Text)
        Dim other = ParseDecimalOrZero(txtOtherFee.Text)
        Dim paid = ParseDecimalOrZero(txtAmountPaid.Text)

        Dim usePerUnit = String.Equals(cboFeeBasis.Text, "PER UNIT", StringComparison.OrdinalIgnoreCase)
        txtTuitionFee.ReadOnly = usePerUnit

        If usePerUnit Then
            tuition = Math.Round(units * ratePerUnit, 2)
            txtTuitionFee.Text = tuition.ToString("0.00")
        End If

        Dim installmentFee As Decimal
        Dim total As Decimal
        Dim computedPaid As Decimal
        Dim balance As Decimal
        Dim status As String = "UNPAID"
        ComputeBillingAmounts(tuition, misc, other, paid, cboBillingStatus.Text, installmentFee, total, computedPaid, balance, status)

        txtAmountPaid.Text = computedPaid.ToString("0.00")
        txtInstallmentFee.Text = installmentFee.ToString("0.00")
        txtTotalAmount.Text = total.ToString("0.00")
        txtBalance.Text = balance.ToString("0.00")
        cboBillingStatus.Text = FormatBillingStatusForDisplay(status)
        txtFeeBasisSummary.Text = If(
            usePerUnit,
            $"Type: {cboFeeType.Text}{Environment.NewLine}Units ({units:0.00}) x Rate ({ratePerUnit:0.00}) = Tuition ({tuition:0.00}){If(installmentFee > 0D, $"{Environment.NewLine}Installment Fee ({installmentFee:0.00})", String.Empty)}",
            $"Type: {cboFeeType.Text}{Environment.NewLine}Flat Tuition ({tuition:0.00}) + Misc ({misc:0.00}) + Other ({other:0.00}){If(installmentFee > 0D, $" + Installment ({installmentFee:0.00})", String.Empty)}") &
            $"{Environment.NewLine}Billing Status: {FormatBillingStatusForDisplay(status)}"

        isUpdatingBillingInputs = False
    End Sub

    Private Sub ApplyFeeTypeDefaults()
        isUpdatingBillingInputs = True

        Select Case cboFeeType.Text.Trim().ToUpperInvariant()
            Case "STANDARD (TUITION + MISC + OTHER)"
                If ParseDecimalOrZero(txtMiscFee.Text) = 0D Then
                    txtMiscFee.Text = "1500.00"
                End If
                If ParseDecimalOrZero(txtOtherFee.Text) = 0D Then
                    txtOtherFee.Text = "500.00"
                End If
            Case "TUITION + MISC"
                If ParseDecimalOrZero(txtMiscFee.Text) = 0D Then
                    txtMiscFee.Text = "1500.00"
                End If
                txtOtherFee.Text = "0.00"
            Case "TUITION ONLY"
                txtMiscFee.Text = "0.00"
                txtOtherFee.Text = "0.00"
            Case "CUSTOM"
                ' Leave values as entered by cashier.
        End Select

        isUpdatingBillingInputs = False
    End Sub

    Private Function ParseDecimalOrZero(value As String) As Decimal
        Dim parsed As Decimal
        If Decimal.TryParse(value, parsed) Then
            Return parsed
        End If

        Return 0D
    End Function

    Private Function GetInstallmentFee() As Decimal
        Dim normalizedStatus = If(
            String.IsNullOrWhiteSpace(selectedBillingPlan),
            NormalizeBillingStatusValue(cboBillingStatus.Text),
            selectedBillingPlan)
        If String.Equals(normalizedStatus, "PARTIAL", StringComparison.OrdinalIgnoreCase) Then
            Return InstallmentFeeAmount
        End If

        Return 0D
    End Function

    Private Sub ApplyInstallmentFeeToLegacyPartialBilling()
        Dim legacyRows = ExecuteDataTable(
            "SELECT billing_id, tuition_fee, miscellaneous_fee, other_fee, amount_paid " &
            "FROM billing " &
            "WHERE UPPER(status) = 'PARTIAL' AND IFNULL(installment_fee, 0) = 0;")

        If legacyRows.Rows.Count = 0 Then
            Return
        End If

        For Each row As DataRow In legacyRows.Rows
            Dim billingId = Convert.ToInt32(row("billing_id"))
            Dim tuition = Convert.ToDecimal(row("tuition_fee"))
            Dim misc = Convert.ToDecimal(row("miscellaneous_fee"))
            Dim other = Convert.ToDecimal(row("other_fee"))
            Dim paid = Math.Max(0D, Convert.ToDecimal(row("amount_paid")))

            Dim total = Math.Round(tuition + misc + other + InstallmentFeeAmount, 2)
            If paid > total Then
                paid = total
            End If

            Dim balance = Math.Max(0D, Math.Round(total - paid, 2))
            Dim status = If(balance <= 0D AndAlso total > 0D, "PAID", If(paid > 0D, "PARTIAL", "UNPAID"))

            ExecuteNonQuery(
                "UPDATE billing " &
                "SET installment_fee = @installment_fee, total_amount = @total_amount, amount_paid = @amount_paid, balance = @balance, status = @status " &
                "WHERE billing_id = @billing_id;",
                New List(Of MySqlParameter) From {
                    New MySqlParameter("@installment_fee", InstallmentFeeAmount),
                    New MySqlParameter("@total_amount", total),
                    New MySqlParameter("@amount_paid", paid),
                    New MySqlParameter("@balance", balance),
                    New MySqlParameter("@status", status),
                    New MySqlParameter("@billing_id", billingId)
                })

            SyncBillingTermSummary(billingId, total, paid)
        Next
    End Sub

    Private Sub ComputeBillingAmounts(tuition As Decimal,
                                      misc As Decimal,
                                      other As Decimal,
                                      paidInput As Decimal,
                                      statusText As String,
                                      ByRef installmentFee As Decimal,
                                      ByRef total As Decimal,
                                      ByRef paid As Decimal,
                                      ByRef balance As Decimal,
                                      ByRef status As String)
        Dim baseTotal = Math.Round(tuition + misc + other, 2)
        Dim normalizedStatus = If(
            String.IsNullOrWhiteSpace(selectedBillingPlan),
            NormalizeBillingStatusValue(statusText),
            selectedBillingPlan)

        If String.Equals(normalizedStatus, "PARTIAL", StringComparison.OrdinalIgnoreCase) Then
            installmentFee = InstallmentFeeAmount
        ElseIf normalizedStatus = String.Empty Then
            Dim baseBalance = Math.Round(baseTotal - paidInput, 2)
            Dim derivedFromBase = If(baseBalance <= 0D AndAlso baseTotal > 0D, "PAID", If(paidInput > 0D, "PARTIAL", "UNPAID"))
            installmentFee = If(String.Equals(derivedFromBase, "PARTIAL", StringComparison.OrdinalIgnoreCase), InstallmentFeeAmount, 0D)
        Else
            installmentFee = 0D
        End If

        total = Math.Round(baseTotal + installmentFee, 2)
        paid = Math.Max(0D, Math.Min(paidInput, total))

        balance = Math.Round(total - paid, 2)
        status = If(balance <= 0D AndAlso total > 0D, "PAID", If(paid > 0D, "PARTIAL", "UNPAID"))
    End Sub

    Private Function TryGetBillingTotalsForPaymentValidation(billingId As Integer, currentPaymentId As Integer, ByRef total As Decimal, ByRef paidExcludingCurrent As Decimal, ByRef installmentFee As Decimal) As Boolean
        total = 0D
        paidExcludingCurrent = 0D
        installmentFee = 0D

        Dim table = ExecuteDataTable(
            "SELECT b.total_amount, IFNULL(b.installment_fee, 0) AS installment_fee, " &
            "IFNULL((SELECT SUM(p.amount) FROM payments p WHERE p.billing_id = b.billing_id AND p.payment_id <> @payment_id), 0) AS paid_excluding " &
            "FROM billing b WHERE b.billing_id = @billing_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@payment_id", currentPaymentId),
                New MySqlParameter("@billing_id", billingId)
            })

        If table.Rows.Count = 0 Then
            Return False
        End If

        total = Convert.ToDecimal(table.Rows(0)("total_amount"))
        installmentFee = Convert.ToDecimal(table.Rows(0)("installment_fee"))
        paidExcludingCurrent = Convert.ToDecimal(table.Rows(0)("paid_excluding"))
        Return True
    End Function

    Private Function NormalizeBillingStatusValue(statusText As String) As String
        Dim normalized = statusText.Trim().ToUpperInvariant()

        If normalized = "FULLY PAID" Then
            Return "PAID"
        End If

        If normalized = "PAID" OrElse normalized = "PARTIAL" OrElse normalized = "UNPAID" Then
            Return normalized
        End If

        Return String.Empty
    End Function

    Private Function ComposeBillingRemarks(userRemarks As String, basisSummary As String) As String
        Dim cleanRemarks = StripFeeBasisPrefix(userRemarks).Trim()

        If String.IsNullOrWhiteSpace(basisSummary) Then
            Return cleanRemarks
        End If

        If String.IsNullOrWhiteSpace(cleanRemarks) Then
            Return $"Fee Basis: {basisSummary}"
        End If

        Return $"Fee Basis: {basisSummary}{Environment.NewLine}{cleanRemarks}"
    End Function

    Private Function StripFeeBasisPrefix(remarks As String) As String
        If String.IsNullOrWhiteSpace(remarks) Then
            Return String.Empty
        End If

        Dim lines = remarks.Split({Environment.NewLine, vbLf}, StringSplitOptions.None)
        Dim filteredLines = lines.Where(Function(line) Not line.TrimStart().StartsWith("Fee Basis:", StringComparison.OrdinalIgnoreCase)).ToArray()
        Return String.Join(Environment.NewLine, filteredLines).Trim()
    End Function

    Private Function GenerateNextReceiptNumber() As String
        Dim today = Date.Today
        Dim prefix = $"RCP-{today:yyyyMMdd}-"
        Dim countResult = ExecuteScalarValue(
            "SELECT COUNT(*) FROM payments WHERE DATE(payment_date) = @payment_date AND receipt_number LIKE @prefix;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@payment_date", today),
                New MySqlParameter("@prefix", $"{prefix}%")
            })
        Dim nextSequence = Convert.ToInt32(countResult) + 1
        Return $"{prefix}{nextSequence:0000}"
    End Function

    Private Function SafeGenerateReceiptNumber() As String
        Try
            Return GenerateNextReceiptNumber()
        Catch
            Return $"RCP-{Date.Now:yyyyMMdd-HHmmss}"
        End Try
    End Function

    Private Function ReceiptNumberExists(receiptNumber As String, currentPaymentId As Integer) As Boolean
        Dim existsResult = ExecuteScalarValue(
            "SELECT COUNT(*) FROM payments WHERE receipt_number = @receipt_number AND payment_id <> @payment_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@receipt_number", receiptNumber),
                New MySqlParameter("@payment_id", currentPaymentId)
            })
        Return Convert.ToInt32(existsResult) > 0
    End Function

    Private Function GetRemainingBalanceForPayment(billingId As Integer, currentPaymentId As Integer) As Decimal
        Dim table = ExecuteDataTable(
            "SELECT b.total_amount, IFNULL((SELECT SUM(p.amount) FROM payments p WHERE p.billing_id = b.billing_id AND p.payment_id <> @payment_id), 0) AS paid_excluding_current " &
            "FROM billing b WHERE b.billing_id = @billing_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@payment_id", currentPaymentId),
                New MySqlParameter("@billing_id", billingId)
            })

        If table.Rows.Count = 0 Then
            Return 0D
        End If

        Dim totalAmount = Convert.ToDecimal(table.Rows(0)("total_amount"))
        Dim paidExcludingCurrent = Convert.ToDecimal(table.Rows(0)("paid_excluding_current"))
        Return Math.Max(0D, totalAmount - paidExcludingCurrent)
    End Function

    Private Function GetPaymentBillingId(paymentId As Integer) As Integer?
        If paymentId <= 0 Then
            Return Nothing
        End If

        Dim result = ExecuteScalarValue(
            "SELECT billing_id FROM payments WHERE payment_id = @id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@id", paymentId)
            })

        If result Is Nothing OrElse result Is DBNull.Value Then
            Return Nothing
        End If

        Return Convert.ToInt32(result)
    End Function

    Private Function BillingStatementExists(enrollmentId As Integer, currentBillingId As Integer) As Boolean
        Dim result = ExecuteScalarValue(
            "SELECT COUNT(*) FROM billing WHERE enrollment_id = @enrollment_id AND billing_id <> @billing_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@enrollment_id", enrollmentId),
                New MySqlParameter("@billing_id", currentBillingId)
            })
        Return Convert.ToInt32(result) > 0
    End Function

    Private Function PaymentEntryExists(billingId As Integer, receiptNumber As String, currentPaymentId As Integer) As Boolean
        If String.IsNullOrWhiteSpace(receiptNumber) Then
            Return False
        End If

        Dim result = ExecuteScalarValue(
            "SELECT COUNT(*) FROM payments WHERE billing_id = @billing_id AND receipt_number = @receipt_number AND payment_id <> @payment_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId),
                New MySqlParameter("@receipt_number", receiptNumber),
                New MySqlParameter("@payment_id", currentPaymentId)
            })
        Return Convert.ToInt32(result) > 0
    End Function

    Private Sub SyncBillingTermSummary(billingId As Integer, Optional totalAmount As Decimal? = Nothing, Optional totalPaid As Decimal? = Nothing)
        Dim amountTotal As Decimal
        Dim overallPaid As Decimal

        If totalAmount.HasValue AndAlso totalPaid.HasValue Then
            amountTotal = totalAmount.Value
            overallPaid = Math.Max(0D, totalPaid.Value)
        Else
            Dim billingTable = ExecuteDataTable(
                "SELECT total_amount, amount_paid FROM billing WHERE billing_id = @id LIMIT 1;",
                New List(Of MySqlParameter) From {
                    New MySqlParameter("@id", billingId)
                })

            If billingTable.Rows.Count = 0 Then
                Return
            End If

            amountTotal = Convert.ToDecimal(billingTable.Rows(0)("total_amount"))
            overallPaid = Math.Max(0D, Convert.ToDecimal(billingTable.Rows(0)("amount_paid")))
        End If

        Dim initialPaid = GetInitialPaidTotal(billingId)
        Dim remainingForTerms = Math.Max(0D, amountTotal - initialPaid)
        Dim termDueMap = If(initialPaid > 0D, BuildTermDueMap(remainingForTerms), BuildZeroTermMap())
        Dim termPaidMap = BuildTermPaidMapFromPayments(billingId, termDueMap)
        Dim isFullyPaid = overallPaid >= amountTotal AndAlso amountTotal > 0D

        For i = 0 To BillingTermOrder.Length - 1
            Dim termPeriod = BillingTermOrder(i)
            Dim termDue = termDueMap(termPeriod)
            Dim termPaid = If(isFullyPaid, termDue, termPaidMap(termPeriod))
            Dim termBalance = If(isFullyPaid, 0D, Math.Max(0D, termDue - termPaid))
            Dim termStatus = If(isFullyPaid, "PAID", If(termBalance <= 0D AndAlso termDue > 0D, "PAID", If(termPaid > 0D, "PARTIAL", "UNPAID")))
            ExecuteNonQuery(
                "INSERT INTO billing_term_summary (billing_id, term_period, term_order, percentage, amount_due, amount_paid, balance, status) " &
                "VALUES (@billing_id, @term_period, @term_order, 25.00, @amount_due, @amount_paid, @balance, @status) " &
                "ON DUPLICATE KEY UPDATE term_order = VALUES(term_order), percentage = VALUES(percentage), amount_due = VALUES(amount_due), amount_paid = VALUES(amount_paid), balance = VALUES(balance), status = VALUES(status);",
                New List(Of MySqlParameter) From {
                    New MySqlParameter("@billing_id", billingId),
                    New MySqlParameter("@term_period", termPeriod),
                    New MySqlParameter("@term_order", i + 1),
                    New MySqlParameter("@amount_due", termDue),
                    New MySqlParameter("@amount_paid", termPaid),
                    New MySqlParameter("@balance", termBalance),
                    New MySqlParameter("@status", termStatus)
                })
        Next
    End Sub

    Private Sub LoadBillingTermSummary(billingId As Integer?)
        If Not billingId.HasValue Then
            dgvTermSummary.DataSource = Nothing
            Return
        End If

        Dim summaryTable = ExecuteDataTable(
            "SELECT summary.term_period, summary.percentage, summary.amount_due, summary.amount_paid, summary.balance, summary.status " &
            "FROM (" &
            "   SELECT 'UPON ENROLLMENT' AS term_period, " &
            "          NULL AS percentage, " &
            "          x.initial_due AS amount_due, " &
            "          x.initial_paid AS amount_paid, " &
            "          GREATEST(x.initial_due - x.initial_paid, 0) AS balance, " &
            "          CASE " &
            "              WHEN x.initial_due <= 0 THEN 'PAID' " &
            "              WHEN GREATEST(x.initial_due - x.initial_paid, 0) <= 0 THEN 'PAID' " &
            "              WHEN x.initial_paid > 0 THEN 'PARTIAL' " &
            "              ELSE 'UNPAID' " &
            "          END AS status, " &
            "          0 AS term_order " &
            "   FROM (" &
            "       SELECT b.billing_id, " &
            "              GREATEST(b.total_amount - IFNULL(ts.total_term_due, 0), 0) AS initial_due, " &
            "              LEAST(IFNULL(p.initial_paid, 0), GREATEST(b.total_amount - IFNULL(ts.total_term_due, 0), 0)) AS initial_paid " &
            "       FROM billing b " &
            "       LEFT JOIN (" &
            "           SELECT billing_id, SUM(amount_due) AS total_term_due " &
            "           FROM billing_term_summary " &
            "           GROUP BY billing_id" &
            "       ) ts ON ts.billing_id = b.billing_id " &
            "       LEFT JOIN (" &
            "           SELECT billing_id, SUM(amount) AS initial_paid " &
            "           FROM payments " &
            "           WHERE remarks IS NULL OR (remarks NOT LIKE '%[TERM:%]%' AND remarks NOT LIKE '%[AUTO_TERMS:%]%') " &
            "           GROUP BY billing_id" &
            "       ) p ON p.billing_id = b.billing_id " &
            "       WHERE b.billing_id = @billing_id" &
            "   ) x " &
            "   UNION ALL " &
            "   SELECT term_period, percentage, amount_due, amount_paid, balance, status, term_order " &
            "   FROM billing_term_summary " &
            "   WHERE billing_id = @billing_id " &
            ") AS summary " &
            "ORDER BY summary.term_order;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId.Value)
            })
        Dim initialPaid = GetInitialPaidTotal(billingId.Value)
        For Each row As DataRow In summaryTable.Rows
            If String.Equals(row("term_period").ToString(), "UPON ENROLLMENT", StringComparison.OrdinalIgnoreCase) Then
                Dim initialDue = Convert.ToDecimal(row("amount_due"))
                Dim cappedInitialPaid = Math.Min(initialDue, Math.Max(0D, initialPaid))
                Dim initialBalance = Math.Max(0D, initialDue - cappedInitialPaid)
                Dim initialStatus = If(initialDue <= 0D OrElse initialBalance <= 0D, "PAID", If(cappedInitialPaid > 0D, "PARTIAL", "UNPAID"))
                row("amount_paid") = cappedInitialPaid
                row("balance") = initialBalance
                row("status") = initialStatus
                Exit For
            End If
        Next
        dgvTermSummary.DataSource = summaryTable
        dgvTermSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        ResetGridSelection(dgvTermSummary)
    End Sub

    Private Sub RefreshBillingViews(Optional focusBillingId As Integer? = Nothing)
        LoadLookups()
        LoadBilling()
        LoadPayments()

        If focusBillingId.HasValue Then
            For Each row As DataGridViewRow In dgvBilling.Rows
                If row.IsNewRow Then
                    Continue For
                End If

                If Convert.ToInt32(row.Cells("billing_id").Value) = focusBillingId.Value Then
                    row.Selected = True
                    dgvBilling.CurrentCell = row.Cells("billing_id")
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Sub dtPaymentDate_ValueChanged(sender As Object, e As EventArgs) Handles dtPaymentDate.ValueChanged
        dtPaymentDate.Format = DateTimePickerFormat.Short
    End Sub

    Private Sub SetDatePickerEmpty(picker As DateTimePicker)
        picker.Value = Date.Today
        picker.Format = DateTimePickerFormat.Custom
        picker.CustomFormat = " "
    End Sub

    Private Sub MarkEnrollmentAsEnrolled(billingId As Integer)
        Dim enrollmentIdObj = ExecuteScalarValue(
            "SELECT enrollment_id FROM billing WHERE billing_id = @billing_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId)
            })

        If enrollmentIdObj Is Nothing OrElse enrollmentIdObj Is DBNull.Value Then
            Return
        End If

        Dim enrollmentId = Convert.ToInt32(enrollmentIdObj)
        Dim approvedByValue As Object = NullableValue(If(CurrentUserId > 0, CurrentUserId, Nothing))

        ExecuteNonQuery(
            "UPDATE enrollments " &
            "SET status = 'ENROLLED', approved_by = @approved_by, approved_at = NOW() " &
            "WHERE enrollment_id = @enrollment_id AND status <> 'ENROLLED';",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@approved_by", approvedByValue),
                New MySqlParameter("@enrollment_id", enrollmentId)
            })

        ExecuteNonQuery(
            "UPDATE enrollment_details SET status = 'ENROLLED' WHERE enrollment_id = @enrollment_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@enrollment_id", enrollmentId)
            })
    End Sub

    Private Function BuildTermDueMap(totalAmount As Decimal) As Dictionary(Of String, Decimal)
        Dim prelimDue = Math.Round(totalAmount * 0.25D, 2)
        Dim midtermDue = Math.Round(totalAmount * 0.25D, 2)
        Dim prefinalsDue = Math.Round(totalAmount * 0.25D, 2)
        Dim finalsDue = Math.Round(totalAmount - (prelimDue + midtermDue + prefinalsDue), 2)

        Return New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase) From {
            {"PRELIM", prelimDue},
            {"MIDTERM", midtermDue},
            {"PREFINALS", prefinalsDue},
            {"FINALS", finalsDue}
        }
    End Function

    Private Function BuildZeroTermMap() As Dictionary(Of String, Decimal)
        Return New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase) From {
            {"PRELIM", 0D},
            {"MIDTERM", 0D},
            {"PREFINALS", 0D},
            {"FINALS", 0D}
        }
    End Function

    Private Function BuildTermPaidMapFromPayments(billingId As Integer, termDueMap As Dictionary(Of String, Decimal), Optional excludePaymentId As Integer = 0) As Dictionary(Of String, Decimal)
        Dim termPaidMap = New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase) From {
            {"PRELIM", 0D},
            {"MIDTERM", 0D},
            {"PREFINALS", 0D},
            {"FINALS", 0D}
        }

        Dim payments = ExecuteDataTable(
            "SELECT payment_id, amount, remarks FROM payments WHERE billing_id = @billing_id AND payment_id <> @exclude_id ORDER BY payment_date, payment_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId),
                New MySqlParameter("@exclude_id", excludePaymentId)
            })

        For Each row As DataRow In payments.Rows
            Dim remaining = Convert.ToDecimal(row("amount"))
            Dim remarks = If(row("remarks") Is DBNull.Value, String.Empty, row("remarks").ToString())
            Dim taggedTerm = ExtractPaymentTerm(remarks)

            If taggedTerm = "AUTO" Then
                Dim autoAllocations = ParseAutoTermAllocations(remarks)
                If autoAllocations.Count > 0 Then
                    For Each period In BillingTermOrder
                        If Not autoAllocations.ContainsKey(period) Then
                            Continue For
                        End If

                        Dim periodBalance = Math.Max(0D, termDueMap(period) - termPaidMap(period))
                        Dim allocation = Math.Min(periodBalance, Math.Max(0D, autoAllocations(period)))
                        termPaidMap(period) += allocation
                    Next
                End If
                Continue For
            End If

            Dim targetBalance = Math.Max(0D, termDueMap(taggedTerm) - termPaidMap(taggedTerm))
            Dim taggedAllocation = Math.Min(targetBalance, remaining)
            termPaidMap(taggedTerm) += taggedAllocation
        Next

        Return termPaidMap
    End Function

    Private Function GetRemainingBalanceForTerm(billingId As Integer, currentPaymentId As Integer, term As String) As Decimal
        Dim totalResult = ExecuteScalarValue(
            "SELECT total_amount FROM billing WHERE billing_id = @billing_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId)
            })
        If totalResult Is Nothing OrElse totalResult Is DBNull.Value Then
            Return 0D
        End If

        Dim initialPaid = GetInitialPaidTotal(billingId, currentPaymentId)
        If initialPaid <= 0D Then
            Return 0D
        End If

        Dim remainingForTerms = Math.Max(0D, Convert.ToDecimal(totalResult) - initialPaid)
        Dim termDueMap = BuildTermDueMap(remainingForTerms)
        Dim termPaidMap = BuildTermPaidMapFromPayments(billingId, termDueMap, currentPaymentId)
        Return Math.Max(0D, termDueMap(term) - termPaidMap(term))
    End Function

    Private Function GetInitialPaidTotal(billingId As Integer, Optional excludePaymentId As Integer = 0) As Decimal
        Dim rows = ExecuteDataTable(
            "SELECT amount, remarks FROM payments WHERE billing_id = @billing_id AND payment_id <> @exclude_id ORDER BY payment_date, payment_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId),
                New MySqlParameter("@exclude_id", excludePaymentId)
            })

        Dim taggedInitialTotal As Decimal = 0D
        Dim legacyInitial As Decimal = 0D
        Dim hasLegacyInitial As Boolean = False
        For Each row As DataRow In rows.Rows
            Dim remarks = If(row("remarks") Is DBNull.Value, String.Empty, row("remarks").ToString())
            Dim taggedTerm = ExtractPaymentTerm(remarks)
            If taggedTerm = "AUTO" Then
                Dim amount = Convert.ToDecimal(row("amount"))
                If IsInitialPaymentRemarks(remarks) Then
                    taggedInitialTotal += amount
                ElseIf IsAutoTermPaymentRemarks(remarks) Then
                    Continue For
                ElseIf Not hasLegacyInitial Then
                    legacyInitial = amount
                    hasLegacyInitial = True
                End If
            End If
        Next

        If taggedInitialTotal > 0D Then
            Return taggedInitialTotal
        End If

        Return If(hasLegacyInitial, legacyInitial, 0D)
    End Function

    Private Function NormalizePaymentTerm(termValue As String) As String
        Dim normalized = termValue.Trim().ToUpperInvariant()
        If Array.IndexOf(BillingTermOrder, normalized) >= 0 Then
            Return normalized
        End If
        Return "AUTO"
    End Function

    Private Function ComposePaymentRemarks(selectedTerm As String, remarks As String, billingId As Integer, currentPaymentId As Integer, amount As Decimal) As String
        Dim cleanRemarks = StripPaymentTermTag(remarks).Trim()
        Dim normalizedTerm = NormalizePaymentTerm(selectedTerm)

        If normalizedTerm = "AUTO" Then
            Dim allocations = ComputeAutoTermAllocations(billingId, currentPaymentId, amount)
            If allocations.Count > 0 Then
                Dim allocationText = String.Join("|", allocations.Select(Function(kvp) $"{kvp.Key}={kvp.Value:0.00}"))
                Dim allocationSummary = $"AUTO allocation: {FormatAutoAllocationSummary(allocations)}"
                If String.IsNullOrWhiteSpace(cleanRemarks) Then
                    Return $"[AUTO_TERMS:{allocationText}]{Environment.NewLine}{allocationSummary}"
                End If
                Return $"[AUTO_TERMS:{allocationText}]{Environment.NewLine}{allocationSummary}{Environment.NewLine}{cleanRemarks}"
            End If

            If String.IsNullOrWhiteSpace(cleanRemarks) Then
                Return "[INITIAL]"
            End If
            Return $"[INITIAL]{Environment.NewLine}{cleanRemarks}"
        End If

        If String.IsNullOrWhiteSpace(cleanRemarks) Then
            Return $"[TERM:{normalizedTerm}]"
        End If

        Return $"[TERM:{normalizedTerm}]{Environment.NewLine}{cleanRemarks}"
    End Function

    Private Function ExtractPaymentTerm(remarks As String) As String
        If String.IsNullOrWhiteSpace(remarks) Then
            Return "AUTO"
        End If

        For Each period In BillingTermOrder
            If remarks.IndexOf($"[TERM:{period}]", StringComparison.OrdinalIgnoreCase) >= 0 Then
                Return period
            End If
        Next

        Return "AUTO"
    End Function

    Private Function StripPaymentTermTag(remarks As String) As String
        If String.IsNullOrWhiteSpace(remarks) Then
            Return String.Empty
        End If

        Dim cleaned = remarks
        cleaned = cleaned.Replace("[INITIAL]", String.Empty, StringComparison.OrdinalIgnoreCase)
        For Each period In BillingTermOrder
            cleaned = cleaned.Replace($"[TERM:{period}]", String.Empty, StringComparison.OrdinalIgnoreCase)
        Next
        cleaned = RemoveAutoTermTag(cleaned)
        Return cleaned.Trim()
    End Function

    Private Function IsInitialPaymentRemarks(remarks As String) As Boolean
        If String.IsNullOrWhiteSpace(remarks) Then
            Return False
        End If
        Return remarks.IndexOf("[INITIAL]", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Private Function IsAutoTermPaymentRemarks(remarks As String) As Boolean
        If String.IsNullOrWhiteSpace(remarks) Then
            Return False
        End If

        Return remarks.IndexOf("[AUTO_TERMS:", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Private Function ComputeAutoTermAllocations(billingId As Integer, currentPaymentId As Integer, amount As Decimal) As Dictionary(Of String, Decimal)
        Dim allocations As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
        If amount <= 0D Then
            Return allocations
        End If

        Dim totalResult = ExecuteScalarValue(
            "SELECT total_amount FROM billing WHERE billing_id = @billing_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId)
            })
        If totalResult Is Nothing OrElse totalResult Is DBNull.Value Then
            Return allocations
        End If

        Dim initialPaid = GetInitialPaidTotal(billingId, currentPaymentId)
        If initialPaid <= 0D Then
            Return allocations
        End If

        Dim remainingForTerms = Math.Max(0D, Convert.ToDecimal(totalResult) - initialPaid)
        If remainingForTerms <= 0D Then
            Return allocations
        End If

        Dim termDueMap = BuildTermDueMap(remainingForTerms)
        Dim termPaidMap = BuildTermPaidMapFromPayments(billingId, termDueMap, currentPaymentId)
        Dim remainingPayment = amount

        For Each term In BillingTermOrder
            If remainingPayment <= 0D Then
                Exit For
            End If

            Dim outstanding = Math.Max(0D, termDueMap(term) - termPaidMap(term))
            If outstanding <= 0D Then
                Continue For
            End If

            Dim allocation = Math.Min(outstanding, remainingPayment)
            allocations(term) = allocation
            remainingPayment -= allocation
        Next

        Return allocations
    End Function

    Private Function ParseAutoTermAllocations(remarks As String) As Dictionary(Of String, Decimal)
        Dim result As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
        If String.IsNullOrWhiteSpace(remarks) Then
            Return result
        End If

        Dim startMarker = remarks.IndexOf("[AUTO_TERMS:", StringComparison.OrdinalIgnoreCase)
        If startMarker < 0 Then
            Return result
        End If

        Dim payloadStart = startMarker + "[AUTO_TERMS:".Length
        Dim endMarker = remarks.IndexOf("]", payloadStart, StringComparison.OrdinalIgnoreCase)
        If endMarker < 0 Then
            Return result
        End If

        Dim payload = remarks.Substring(payloadStart, endMarker - payloadStart).Trim()
        If payload = "" Then
            Return result
        End If

        For Each chunk In payload.Split("|"c)
            Dim pair = chunk.Split("="c)
            If pair.Length <> 2 Then
                Continue For
            End If

            Dim term = pair(0).Trim().ToUpperInvariant()
            Dim amountValue As Decimal
            If Array.IndexOf(BillingTermOrder, term) >= 0 AndAlso Decimal.TryParse(pair(1).Trim(), amountValue) Then
                result(term) = Math.Max(0D, amountValue)
            End If
        Next

        Return result
    End Function

    Private Function FormatAutoAllocationSummary(allocations As Dictionary(Of String, Decimal)) As String
        If allocations Is Nothing OrElse allocations.Count = 0 Then
            Return "None"
        End If

        Dim parts As New List(Of String)
        For Each term In BillingTermOrder
            If allocations.ContainsKey(term) AndAlso allocations(term) > 0D Then
                parts.Add($"{term} {allocations(term):0.00}")
            End If
        Next

        Return If(parts.Count = 0, "None", String.Join(", ", parts))
    End Function

    Private Function RemoveAutoTermTag(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return String.Empty
        End If

        Dim startMarker = value.IndexOf("[AUTO_TERMS:", StringComparison.OrdinalIgnoreCase)
        If startMarker < 0 Then
            Return value
        End If

        Dim endMarker = value.IndexOf("]", startMarker, StringComparison.OrdinalIgnoreCase)
        If endMarker < 0 Then
            Return value
        End If

        Return (value.Substring(0, startMarker) & value.Substring(endMarker + 1)).Trim()
    End Function

    Private Function IsExistingPaymentInitial(paymentId As Integer) As Boolean
        If paymentId <= 0 Then
            Return False
        End If

        Dim remarksObj = ExecuteScalarValue(
            "SELECT remarks FROM payments WHERE payment_id = @payment_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@payment_id", paymentId)
            })

        If remarksObj Is Nothing OrElse remarksObj Is DBNull.Value Then
            Return False
        End If

        Return IsInitialPaymentRemarks(remarksObj.ToString())
    End Function

    Private Function FormatBillingStatusForDisplay(status As String) As String
        If String.Equals(status, "PAID", StringComparison.OrdinalIgnoreCase) Then
            Return "FULLY PAID"
        End If
        Return status
    End Function

    Private Sub btnGenerateReceipt_Click(sender As Object, e As EventArgs) Handles btnGenerateReceipt.Click
        Dim paymentId = GetSelectedPaymentId()
        If paymentId <= 0 Then
            ShowError("Select a payment record first to generate a receipt.")
            Return
        End If

        If Not GenerateReceiptForPayment(paymentId, True) Then
            ShowError("Unable to generate receipt for the selected payment.")
        End If
    End Sub

    Private Sub btnExportReceipt_Click(sender As Object, e As EventArgs) Handles btnExportReceipt.Click
        Dim paymentId = GetSelectedPaymentId()
        If paymentId <= 0 Then
            ShowError("Select a payment record first to export a receipt.")
            Return
        End If

        If paymentId <> lastGeneratedPaymentId OrElse String.IsNullOrWhiteSpace(lastGeneratedReceiptText) Then
            If Not GenerateReceiptForPayment(paymentId, False) Then
                ShowError("Unable to prepare receipt for export.")
                Return
            End If
        End If

        Try
            Dim receiptTitle = If(String.IsNullOrWhiteSpace(lastGeneratedReceiptNumber), $"Payment #{paymentId}", lastGeneratedReceiptNumber)
            Dim savedPath = ExportReceiptToDefaultFolder(lastGeneratedReceiptText, receiptTitle)
            ShowInfo($"Receipt exported successfully.{Environment.NewLine}{savedPath}")
        Catch ex As Exception
            ShowError($"Unable to export receipt. {ex.Message}")
        End Try
    End Sub

    Private Function GetSelectedPaymentId() As Integer
        If Not String.IsNullOrWhiteSpace(txtPaymentId.Text) Then
            Dim parsed As Integer
            If Integer.TryParse(txtPaymentId.Text, parsed) Then
                Return parsed
            End If
        End If

        If dgvPayments.CurrentRow IsNot Nothing AndAlso Not dgvPayments.CurrentRow.IsNewRow Then
            Return Convert.ToInt32(dgvPayments.CurrentRow.Cells("payment_id").Value)
        End If

        Return 0
    End Function

    Private Function GenerateReceiptForPayment(paymentId As Integer, showPreview As Boolean) As Boolean
        Dim table = ExecuteDataTable(
            "SELECT p.payment_id, p.payment_date, p.amount, p.payment_method, p.receipt_number, p.remarks AS payment_remarks, " &
            "       b.billing_id, b.total_amount, b.amount_paid, b.balance, " &
            "       e.enrollment_no, s.student_number, CONCAT(s.last_name, ', ', s.first_name) AS student_name, " &
            "       u.full_name AS cashier_name " &
            "FROM payments p " &
            "INNER JOIN billing b ON p.billing_id = b.billing_id " &
            "INNER JOIN enrollments e ON b.enrollment_id = e.enrollment_id " &
            "INNER JOIN students s ON e.student_id = s.student_id " &
            "LEFT JOIN users u ON p.received_by = u.user_id " &
            "WHERE p.payment_id = @payment_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@payment_id", paymentId)
            })

        If table.Rows.Count = 0 Then
            Return False
        End If

        Dim row = table.Rows(0)
        Dim receiptText = BuildReceiptText(row)
        lastGeneratedReceiptText = receiptText
        lastGeneratedReceiptNumber = If(row("receipt_number") Is DBNull.Value, String.Empty, row("receipt_number").ToString())
        lastGeneratedPaymentId = paymentId

        If showPreview Then
            ShowReceiptPreview(receiptText, If(String.IsNullOrWhiteSpace(lastGeneratedReceiptNumber), $"Payment #{paymentId}", lastGeneratedReceiptNumber))
        End If

        Return True
    End Function

    Private Function BuildReceiptText(row As DataRow) As String
        Dim paymentDate = Convert.ToDateTime(row("payment_date"))
        Dim amount = Convert.ToDecimal(row("amount"))
        Dim totalAmount = Convert.ToDecimal(row("total_amount"))
        Dim totalPaid = Convert.ToDecimal(row("amount_paid"))
        Dim balance = Convert.ToDecimal(row("balance"))
        Dim paymentMethod = row("payment_method").ToString().ToUpperInvariant()
        Dim receiptNumber = If(row("receipt_number") Is DBNull.Value, String.Empty, row("receipt_number").ToString())
        Dim paymentRemarks = If(row("payment_remarks") Is DBNull.Value, String.Empty, row("payment_remarks").ToString())
        Dim cashierName = If(row("cashier_name") Is DBNull.Value OrElse String.IsNullOrWhiteSpace(row("cashier_name").ToString()), "N/A", row("cashier_name").ToString())

        Dim builder As New StringBuilder()
        builder.AppendLine("Integrated School Enrollment System")
        builder.AppendLine("OFFICIAL PAYMENT RECEIPT")
        builder.AppendLine(New String("="c, 55))
        builder.AppendLine($"Receipt No: {receiptNumber}")
        builder.AppendLine($"Date/Time : {paymentDate:yyyy-MM-dd HH:mm:ss}")
        builder.AppendLine($"Payment ID: {row("payment_id")}")
        builder.AppendLine(New String("-"c, 55))
        builder.AppendLine($"Student No: {row("student_number")}")
        builder.AppendLine($"Student   : {row("student_name")}")
        builder.AppendLine($"Enrollment: {row("enrollment_no")}")
        builder.AppendLine($"Billing ID: {row("billing_id")}")
        builder.AppendLine(New String("-"c, 55))
        builder.AppendLine($"Payment Method : {paymentMethod}")
        builder.AppendLine($"Amount Paid    : {amount:N2}")
        builder.AppendLine($"Billing Total  : {totalAmount:N2}")
        builder.AppendLine($"Total Paid     : {totalPaid:N2}")
        builder.AppendLine($"Remaining Bal. : {balance:N2}")
        builder.AppendLine($"Received By    : {cashierName}")
        If Not String.IsNullOrWhiteSpace(paymentRemarks) Then
            builder.AppendLine($"Remarks        : {paymentRemarks}")
        End If
        builder.AppendLine(New String("="c, 55))
        builder.AppendLine("Thank you.")
        Return builder.ToString()
    End Function

    Private Sub ShowReceiptPreview(receiptText As String, receiptTitle As String)
        Using preview As New Form()
            preview.Text = $"Receipt Preview - {receiptTitle}"
            preview.StartPosition = FormStartPosition.CenterParent
            preview.Size = New Size(760, 620)
            preview.MinimizeBox = False
            preview.MaximizeBox = False

            Dim txtPreview As New TextBox() With {
                .Multiline = True,
                .ReadOnly = True,
                .ScrollBars = ScrollBars.Both,
                .WordWrap = False,
                .Dock = DockStyle.Fill,
                .Font = New Font("Consolas", 10.0F),
                .Text = receiptText
            }

            Dim panelBottom As New Panel() With {
                .Dock = DockStyle.Bottom,
                .Height = 52
            }

            Dim btnExport As New Button() With {
                .Text = "Export Receipt",
                .Size = New Size(140, 32),
                .Anchor = AnchorStyles.Right Or AnchorStyles.Top,
                .Location = New Point(490, 10)
            }
            AddHandler btnExport.Click, Sub()
                                            Try
                                                Dim savedPath = ExportReceiptToDefaultFolder(receiptText, receiptTitle)
                                                ShowInfo($"Receipt exported successfully.{Environment.NewLine}{savedPath}")
                                            Catch ex As Exception
                                                ShowError($"Unable to export receipt. {ex.Message}")
                                            End Try
                                        End Sub

            Dim btnClose As New Button() With {
                .Text = "Close",
                .Size = New Size(100, 32),
                .Anchor = AnchorStyles.Right Or AnchorStyles.Top,
                .Location = New Point(640, 10)
            }
            AddHandler btnClose.Click, Sub() preview.Close()
            panelBottom.Controls.Add(btnExport)
            panelBottom.Controls.Add(btnClose)

            preview.Controls.Add(txtPreview)
            preview.Controls.Add(panelBottom)
            preview.ShowDialog(Me)
        End Using
    End Sub

    Private Function ExportReceiptToDefaultFolder(receiptText As String, receiptTitle As String) As String
        Dim receiptsFolder = Path.Combine(Application.StartupPath, "Receipts")
        If Not Directory.Exists(receiptsFolder) Then
            Directory.CreateDirectory(receiptsFolder)
        End If

        Dim safeTitle = SanitizeFileName(receiptTitle)
        Dim filePath = Path.Combine(receiptsFolder, $"{safeTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.txt")
        File.WriteAllText(filePath, receiptText, Encoding.UTF8)
        Return filePath
    End Function

    Private Function SanitizeFileName(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return "receipt"
        End If

        Dim cleaned = value
        For Each ch In Path.GetInvalidFileNameChars()
            cleaned = cleaned.Replace(ch, "_"c)
        Next
        Return cleaned.Replace(" "c, "_")
    End Function

    Private Function GetPaymentIdByReceipt(billingId As Integer, receiptNumber As String) As Integer
        If String.IsNullOrWhiteSpace(receiptNumber) Then
            Return 0
        End If

        Dim result = ExecuteScalarValue(
            "SELECT payment_id FROM payments WHERE billing_id = @billing_id AND receipt_number = @receipt_number ORDER BY payment_id DESC LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId),
                New MySqlParameter("@receipt_number", receiptNumber)
            })

        If result Is Nothing OrElse result Is DBNull.Value Then
            Return 0
        End If

        Return Convert.ToInt32(result)
    End Function

End Class
