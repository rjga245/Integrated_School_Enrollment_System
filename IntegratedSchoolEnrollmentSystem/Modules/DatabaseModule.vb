Imports System.Data
Imports System.IO
Imports System.Text
Imports MySql.Data.MySqlClient

Public Module DatabaseModule
    Private Const DefaultServer As String = "127.0.0.1"
    Private Const DefaultPort As String = "3306"
    Private Const DefaultDatabase As String = "integrated_school_enrollment"
    Private Const DefaultUser As String = "root"
    Private Const DefaultPassword As String = ""

    Public ReadOnly Property Server As String
        Get
            Return ReadSetting("ISES_DB_SERVER", DefaultServer)
        End Get
    End Property

    Public ReadOnly Property Port As String
        Get
            Return ReadSetting("ISES_DB_PORT", DefaultPort)
        End Get
    End Property

    Public ReadOnly Property DatabaseName As String
        Get
            Return ReadSetting("ISES_DB_NAME", DefaultDatabase)
        End Get
    End Property

    Public ReadOnly Property Username As String
        Get
            Return ReadSetting("ISES_DB_USER", DefaultUser)
        End Get
    End Property

    Public ReadOnly Property Password As String
        Get
            Return ReadSetting("ISES_DB_PASSWORD", DefaultPassword)
        End Get
    End Property

    Public Function BuildConnectionString(Optional includeDatabase As Boolean = True) As String
        Dim builder As New MySqlConnectionStringBuilder With {
            .Server = Server,
            .Port = UInteger.Parse(Port),
            .UserID = Username,
            .Password = Password,
            .SslMode = MySqlSslMode.Disabled,
            .AllowUserVariables = True
        }

        If includeDatabase Then
            builder.Database = DatabaseName
        End If

        Return builder.ConnectionString
    End Function

    Public Function OpenConnection(Optional includeDatabase As Boolean = True) As MySqlConnection
        Dim connection As New MySqlConnection(BuildConnectionString(includeDatabase))
        connection.Open()
        Return connection
    End Function

    Public Sub InitializeDatabase()
        Using connection = OpenConnection(False)
            ExecuteNonQueryOnConnection(connection, $"CREATE DATABASE IF NOT EXISTS `{DatabaseName}`;")
        End Using

        Using connection = OpenConnection()
            If Not TableExists(connection, "users") Then
                RunSqlScript(connection, GetSqlScriptPath())
            End If

            EnsureUserRoleEnum(connection)
            EnsureAccountStatusEnum(connection)
            EnsureReceiptNumberColumn(connection)
            EnsurePrefinalsColumn(connection)
            EnsureInstallmentFeeColumn(connection)
            EnsureDefaultAdmin(connection)
            ReconcileDataIntegrity(connection)
        End Using
    End Sub

    Public Function ExecuteDataTable(query As String, Optional parameters As List(Of MySqlParameter) = Nothing) As DataTable
        Using connection = OpenConnection()
            Using command As New MySqlCommand(query, connection)
                AddParameters(command, parameters)

                Using adapter As New MySqlDataAdapter(command)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    Return table
                End Using
            End Using
        End Using
    End Function

    Public Function ExecuteScalarValue(query As String, Optional parameters As List(Of MySqlParameter) = Nothing) As Object
        Using connection = OpenConnection()
            Using command As New MySqlCommand(query, connection)
                AddParameters(command, parameters)
                Return command.ExecuteScalar()
            End Using
        End Using
    End Function

    Public Function ExecuteNonQuery(query As String, Optional parameters As List(Of MySqlParameter) = Nothing) As Integer
        Using connection = OpenConnection()
            Return ExecuteNonQueryOnConnection(connection, query, parameters)
        End Using
    End Function

    Public Function ExecuteInTransaction(commands As List(Of SqlCommandDefinition)) As Integer
        Using connection = OpenConnection()
            Using transaction = connection.BeginTransaction()
                Try
                    Dim affectedRows = 0

                    For Each definition In commands
                        Using command As New MySqlCommand(definition.Query, connection, transaction)
                            AddParameters(command, definition.Parameters)
                            affectedRows += command.ExecuteNonQuery()
                        End Using
                    Next

                    transaction.Commit()
                    Return affectedRows
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    Public Function NullableValue(value As Object) As Object
        If value Is Nothing Then
            Return DBNull.Value
        End If

        If TypeOf value Is String AndAlso String.IsNullOrWhiteSpace(CStr(value)) Then
            Return DBNull.Value
        End If

        Return value
    End Function

    Public Function GenerateNextStudentNumber() As String
        Dim prefix = $"STU{Date.Today.Year}"
        Dim countResult = ExecuteScalarValue(
            "SELECT COUNT(*) FROM students WHERE student_number LIKE @prefix;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@prefix", $"{prefix}%")
            })
        Dim sequence = Convert.ToInt32(countResult) + 1
        Return $"{prefix}-{sequence:0000}"
    End Function

    Public Function GenerateNextEnrollmentNumber() As String
        Dim prefix = $"ENR-{Date.Today.Year}"
        Dim countResult = ExecuteScalarValue(
            "SELECT COUNT(*) FROM enrollments WHERE enrollment_no LIKE @prefix;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@prefix", $"{prefix}%")
            })
        Dim sequence = Convert.ToInt32(countResult) + 1
        Return $"{prefix}-{sequence:0000}"
    End Function

    Public Function GenerateNextEmployeeNumber() As String
        Dim prefix = $"EMP-{Date.Today.Year}"
        Dim countResult = ExecuteScalarValue(
            "SELECT COUNT(*) FROM faculty WHERE employee_number LIKE @prefix;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@prefix", $"{prefix}%")
            })
        Dim sequence = Convert.ToInt32(countResult) + 1
        Return $"{prefix}-{sequence:0000}"
    End Function

    Public Function GenerateNextCourseCode() As String
        Dim prefix = $"CRS{Date.Today.Year}"
        Dim countResult = ExecuteScalarValue(
            "SELECT COUNT(*) FROM courses WHERE course_code LIKE @prefix;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@prefix", $"{prefix}%")
            })
        Dim sequence = Convert.ToInt32(countResult) + 1
        Return $"{prefix}-{sequence:0000}"
    End Function

    Public Function GetDefaultCourseId() As Integer
        Dim value = ExecuteScalarValue(
            "SELECT course_id FROM courses WHERE status = 'ACTIVE' ORDER BY course_id LIMIT 1;")

        If value Is Nothing OrElse value Is DBNull.Value Then
            Throw New InvalidOperationException("No active course record is available. Create a course first.")
        End If

        Return Convert.ToInt32(value)
    End Function

    Public Function GetAvailableFacultyUserId() As Integer?
        Dim value = ExecuteScalarValue(
            "SELECT u.user_id FROM users u " &
            "LEFT JOIN faculty f ON u.user_id = f.user_id " &
            "WHERE u.role = 'FACULTY' AND u.account_status = 'VERIFIED' AND f.faculty_id IS NULL " &
            "ORDER BY u.user_id LIMIT 1;")

        If value Is Nothing OrElse value Is DBNull.Value Then
            Return Nothing
        End If

        Return Convert.ToInt32(value)
    End Function

    Public Function GetFacultyIdByUserId(userId As Integer) As Integer?
        Dim value = ExecuteScalarValue(
            "SELECT faculty_id FROM faculty WHERE user_id = @user_id LIMIT 1;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@user_id", userId)
            })

        If value Is Nothing OrElse value Is DBNull.Value Then
            Return Nothing
        End If

        Return Convert.ToInt32(value)
    End Function

    Public Function TableExists(connection As MySqlConnection, tableName As String) As Boolean
        Const query As String = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = @db AND table_name = @table;"
        Using command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@db", DatabaseName)
            command.Parameters.AddWithValue("@table", tableName)
            Return Convert.ToInt32(command.ExecuteScalar()) > 0
        End Using
    End Function

    Private Function ReadSetting(key As String, fallback As String) As String
        Dim value = Environment.GetEnvironmentVariable(key)
        Return If(String.IsNullOrWhiteSpace(value), fallback, value)
    End Function

    Private Function ExecuteNonQueryOnConnection(connection As MySqlConnection, query As String, Optional parameters As List(Of MySqlParameter) = Nothing) As Integer
        Using command As New MySqlCommand(query, connection)
            AddParameters(command, parameters)
            Return command.ExecuteNonQuery()
        End Using
    End Function

    Private Sub AddParameters(command As MySqlCommand, parameters As List(Of MySqlParameter))
        If parameters Is Nothing Then
            Return
        End If

        For Each parameterItem In parameters
            command.Parameters.Add(parameterItem)
        Next
    End Sub

    Private Sub RunSqlScript(connection As MySqlConnection, filePath As String)
        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException($"SQL setup file not found: {filePath}")
        End If

        Dim builder As New StringBuilder()

        For Each line In File.ReadAllLines(filePath)
            Dim trimmed = line.Trim()

            If trimmed.StartsWith("--") OrElse trimmed = "" Then
                Continue For
            End If

            builder.AppendLine(line)
        Next

        For Each statement In builder.ToString().Split(";"c)
            Dim sql = statement.Trim()

            If sql = "" Then
                Continue For
            End If

            Using command As New MySqlCommand(sql, connection)
                command.ExecuteNonQuery()
            End Using
        Next
    End Sub

    Private Function GetSqlScriptPath() As String
        Dim localFixedCopy = Path.Combine(Application.StartupPath, "..\..\..\..\integrated_school_enrollment_system_fixed.sql")
        Dim localOriginalCopy = Path.Combine(Application.StartupPath, "..\..\..\..\integrated_school_enrollment_system.sql")
        Dim downloadFixedCopy = "C:\Users\ronan\Downloads\integrated_school_enrollment_system_fixed.sql"
        Dim downloadOriginalCopy = "C:\Users\ronan\Downloads\integrated_school_enrollment_system.sql"

        If File.Exists(localFixedCopy) Then
            Return Path.GetFullPath(localFixedCopy)
        End If

        If File.Exists(localOriginalCopy) Then
            Return Path.GetFullPath(localOriginalCopy)
        End If

        If File.Exists(downloadFixedCopy) Then
            Return downloadFixedCopy
        End If

        Return downloadOriginalCopy
    End Function

    Private Sub EnsureUserRoleEnum(connection As MySqlConnection)
        Const query As String = "ALTER TABLE users MODIFY COLUMN role ENUM('ADMIN','REGISTRAR','CASHIER','FACULTY','STUDENT') NOT NULL;"
        ExecuteNonQueryOnConnection(connection, query)
    End Sub

    Private Sub EnsureAccountStatusEnum(connection As MySqlConnection)
        Const query As String = "ALTER TABLE users MODIFY COLUMN account_status ENUM('PENDING','VERIFIED','DISABLED','ACTIVE') NOT NULL DEFAULT 'PENDING';"
        ExecuteNonQueryOnConnection(connection, query)
    End Sub

    Private Sub EnsureReceiptNumberColumn(connection As MySqlConnection)
        Const query As String =
"SELECT COUNT(*) FROM information_schema.columns " &
"WHERE table_schema = @db AND table_name = 'payments' AND column_name = 'receipt_number';"

        Using command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@db", DatabaseName)

            If Convert.ToInt32(command.ExecuteScalar()) = 0 Then
                ExecuteNonQueryOnConnection(connection, "ALTER TABLE payments ADD COLUMN receipt_number VARCHAR(50) NULL AFTER payment_method;")
            End If
        End Using
    End Sub

    Private Sub EnsurePrefinalsColumn(connection As MySqlConnection)
        Const query As String =
"SELECT COUNT(*) FROM information_schema.columns " &
"WHERE table_schema = @db AND table_name = 'grades' AND column_name = 'prefinals';"

        Using command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@db", DatabaseName)

            If Convert.ToInt32(command.ExecuteScalar()) = 0 Then
                ExecuteNonQueryOnConnection(connection, "ALTER TABLE grades ADD COLUMN prefinals DECIMAL(5,2) NULL AFTER midterm;")
            End If
        End Using
    End Sub

    Private Sub EnsureInstallmentFeeColumn(connection As MySqlConnection)
        If Not TableExists(connection, "billing") Then
            Return
        End If

        If ColumnExists(connection, "billing", "installment_fee") Then
            Return
        End If

        ExecuteNonQueryOnConnection(connection, "ALTER TABLE billing ADD COLUMN installment_fee DECIMAL(10,2) NOT NULL DEFAULT 0.00 AFTER other_fee;")
    End Sub

    Private Function ColumnExists(connection As MySqlConnection, tableName As String, columnName As String) As Boolean
        Const query As String =
"SELECT COUNT(*) FROM information_schema.columns " &
"WHERE table_schema = @db AND table_name = @table AND column_name = @column;"

        Using command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@db", DatabaseName)
            command.Parameters.AddWithValue("@table", tableName)
            command.Parameters.AddWithValue("@column", columnName)
            Return Convert.ToInt32(command.ExecuteScalar()) > 0
        End Using
    End Function

    Private Sub ReconcileDataIntegrity(connection As MySqlConnection)
        ReconcileAccountsData(connection)
        ReconcileBillingData(connection)
        ReconcileEnrollmentData(connection)
        ReconcileGradesData(connection)
        ReconcileBillingTermSummaryData(connection)
    End Sub

    Private Sub ReconcileAccountsData(connection As MySqlConnection)
        If Not TableExists(connection, "users") Then
            Return
        End If

        ExecuteNonQueryOnConnection(connection, "UPDATE users SET account_status = 'VERIFIED' WHERE account_status = 'ACTIVE';")
        ExecuteNonQueryOnConnection(connection, "UPDATE users SET account_status = 'DISABLED' WHERE IFNULL(is_active, 1) = 0;")

        If TableExists(connection, "students") Then
            ExecuteNonQueryOnConnection(connection,
                "UPDATE users u " &
                "INNER JOIN students s ON s.user_id = u.user_id " &
                "SET u.full_name = TRIM(CONCAT(s.first_name, ' ', IFNULL(CONCAT(s.middle_name, ' '), ''), s.last_name)), " &
                "    u.email = CASE WHEN s.email IS NULL OR s.email = '' THEN u.email ELSE s.email END " &
                "WHERE u.role = 'STUDENT';")

            ExecuteNonQueryOnConnection(connection,
                "UPDATE students s " &
                "INNER JOIN users u ON s.user_id = u.user_id " &
                "SET s.email = CASE WHEN u.email IS NULL OR u.email = '' THEN s.email ELSE u.email END;")
        End If

        If TableExists(connection, "faculty") Then
            ExecuteNonQueryOnConnection(connection,
                "UPDATE users u " &
                "INNER JOIN faculty f ON f.user_id = u.user_id " &
                "SET u.full_name = TRIM(CONCAT(f.first_name, ' ', IFNULL(CONCAT(f.middle_name, ' '), ''), f.last_name)), " &
                "    u.email = CASE WHEN f.email IS NULL OR f.email = '' THEN u.email ELSE f.email END " &
                "WHERE u.role = 'FACULTY';")

            ExecuteNonQueryOnConnection(connection,
                "UPDATE faculty f " &
                "INNER JOIN users u ON f.user_id = u.user_id " &
                "SET f.email = CASE WHEN u.email IS NULL OR u.email = '' THEN f.email ELSE u.email END;")
        End If
    End Sub

    Private Sub ReconcileBillingData(connection As MySqlConnection)
        If Not TableExists(connection, "billing") Then
            Return
        End If

        If ColumnExists(connection, "billing", "installment_fee") Then
            ExecuteNonQueryOnConnection(connection,
                "UPDATE billing " &
                "SET installment_fee = 1200.00, " &
                "    total_amount = ROUND(IFNULL(tuition_fee,0) + IFNULL(miscellaneous_fee,0) + IFNULL(other_fee,0) + 1200.00, 2) " &
                "WHERE UPPER(status) = 'PARTIAL' AND IFNULL(installment_fee,0) = 0;")
        End If

        ExecuteNonQueryOnConnection(connection, "UPDATE billing SET status = 'PAID' WHERE UPPER(status) = 'FULLY PAID';")

        If TableExists(connection, "payments") Then
            ExecuteNonQueryOnConnection(connection,
                "UPDATE billing b " &
                "LEFT JOIN (SELECT billing_id, IFNULL(SUM(amount), 0) AS total_paid FROM payments GROUP BY billing_id) p ON p.billing_id = b.billing_id " &
                "SET b.amount_paid = IFNULL(p.total_paid, 0), " &
                "    b.balance = GREATEST(ROUND(b.total_amount - IFNULL(p.total_paid, 0), 2), 0), " &
                "    b.status = CASE " &
                "        WHEN ROUND(b.total_amount - IFNULL(p.total_paid, 0), 2) <= 0 AND b.total_amount > 0 THEN 'PAID' " &
                "        WHEN IFNULL(p.total_paid, 0) > 0 THEN 'PARTIAL' " &
                "        ELSE 'UNPAID' " &
                "    END;")
        Else
            ExecuteNonQueryOnConnection(connection,
                "UPDATE billing " &
                "SET amount_paid = 0, " &
                "    balance = GREATEST(total_amount, 0), " &
                "    status = CASE WHEN total_amount > 0 THEN 'UNPAID' ELSE 'UNPAID' END;")
        End If
    End Sub

    Private Sub ReconcileEnrollmentData(connection As MySqlConnection)
        If Not TableExists(connection, "enrollments") OrElse Not TableExists(connection, "billing") Then
            Return
        End If

        ExecuteNonQueryOnConnection(connection,
            "UPDATE enrollments e " &
            "INNER JOIN billing b ON b.enrollment_id = e.enrollment_id " &
            "SET e.status = 'ENROLLED', " &
            "    e.approved_at = IFNULL(e.approved_at, NOW()) " &
            "WHERE e.status <> 'CANCELLED' AND b.status IN ('PAID', 'PARTIAL');")

        ExecuteNonQueryOnConnection(connection,
            "UPDATE enrollments e " &
            "INNER JOIN billing b ON b.enrollment_id = e.enrollment_id " &
            "SET e.status = 'PENDING', e.approved_by = NULL, e.approved_at = NULL " &
            "WHERE e.status <> 'CANCELLED' AND b.status = 'UNPAID';")

        If TableExists(connection, "enrollment_details") Then
            ExecuteNonQueryOnConnection(connection,
                "UPDATE enrollment_details ed " &
                "INNER JOIN enrollments e ON e.enrollment_id = ed.enrollment_id " &
                "SET ed.status = CASE " &
                "    WHEN e.status = 'CANCELLED' THEN 'DROPPED' " &
                "    ELSE 'ENROLLED' " &
                "END;")
        End If

        If TableExists(connection, "schedules") AndAlso TableExists(connection, "enrollment_details") Then
            ExecuteNonQueryOnConnection(connection,
                "UPDATE schedules s " &
                "LEFT JOIN (" &
                "   SELECT ed.schedule_id, COUNT(*) AS used_slots " &
                "   FROM enrollment_details ed " &
                "   INNER JOIN enrollments e ON e.enrollment_id = ed.enrollment_id " &
                "   WHERE e.status = 'ENROLLED' AND ed.status = 'ENROLLED' " &
                "   GROUP BY ed.schedule_id" &
                ") x ON x.schedule_id = s.schedule_id " &
                "SET s.available_slots = GREATEST(IFNULL(s.max_slots, 0) - IFNULL(x.used_slots, 0), 0);")
        End If
    End Sub

    Private Sub ReconcileGradesData(connection As MySqlConnection)
        If Not TableExists(connection, "grades") Then
            Return
        End If

        ExecuteNonQueryOnConnection(connection,
            "UPDATE grades " &
            "SET final_grade = ROUND((IFNULL(prelim,0) + IFNULL(midterm,0) + IFNULL(prefinals,0) + IFNULL(finals,0)) / 4, 2) " &
            "WHERE prelim IS NOT NULL AND midterm IS NOT NULL AND prefinals IS NOT NULL AND finals IS NOT NULL;")

        ExecuteNonQueryOnConnection(connection,
            "UPDATE grades " &
            "SET final_grade = NULL " &
            "WHERE prelim IS NULL OR midterm IS NULL OR prefinals IS NULL OR finals IS NULL;")

        ExecuteNonQueryOnConnection(connection,
            "UPDATE grades " &
            "SET remarks = CASE WHEN final_grade >= 75 THEN 'PASSED' ELSE 'FAILED' END " &
            "WHERE final_grade IS NOT NULL;")

        ExecuteNonQueryOnConnection(connection,
            "UPDATE grades " &
            "SET remarks = 'INCOMPLETE' " &
            "WHERE final_grade IS NULL AND (prelim IS NOT NULL OR midterm IS NOT NULL OR prefinals IS NOT NULL OR finals IS NOT NULL);")
    End Sub

    Private Sub ReconcileBillingTermSummaryData(connection As MySqlConnection)
        If Not TableExists(connection, "billing") OrElse Not TableExists(connection, "billing_term_summary") Then
            Return
        End If

        Dim billingTable = QueryTableOnConnection(connection, "SELECT billing_id, total_amount, amount_paid FROM billing ORDER BY billing_id;")

        For Each row As DataRow In billingTable.Rows
            Dim billingId = Convert.ToInt32(row("billing_id"))
            Dim totalAmount = Convert.ToDecimal(row("total_amount"))
            Dim totalPaid = Convert.ToDecimal(row("amount_paid"))

            Dim initialPaid = GetInitialPaidTotalOnConnection(connection, billingId)
            Dim remainingForTerms = Math.Max(0D, totalAmount - initialPaid)
            Dim termDueMap = If(initialPaid > 0D, BuildTermDueMap(remainingForTerms), BuildZeroTermMap())
            Dim termPaidMap = BuildTermPaidMapOnConnection(connection, billingId, termDueMap)
            Dim isFullyPaid = totalAmount > 0D AndAlso totalPaid >= totalAmount

            PersistTermSummaryRow(connection, billingId, "PRELIM", 1, termDueMap("PRELIM"), If(isFullyPaid, termDueMap("PRELIM"), termPaidMap("PRELIM")), isFullyPaid)
            PersistTermSummaryRow(connection, billingId, "MIDTERM", 2, termDueMap("MIDTERM"), If(isFullyPaid, termDueMap("MIDTERM"), termPaidMap("MIDTERM")), isFullyPaid)
            PersistTermSummaryRow(connection, billingId, "PREFINALS", 3, termDueMap("PREFINALS"), If(isFullyPaid, termDueMap("PREFINALS"), termPaidMap("PREFINALS")), isFullyPaid)
            PersistTermSummaryRow(connection, billingId, "FINALS", 4, termDueMap("FINALS"), If(isFullyPaid, termDueMap("FINALS"), termPaidMap("FINALS")), isFullyPaid)
        Next
    End Sub

    Private Function QueryTableOnConnection(connection As MySqlConnection, query As String, Optional parameters As List(Of MySqlParameter) = Nothing) As DataTable
        Using command As New MySqlCommand(query, connection)
            AddParameters(command, parameters)
            Using adapter As New MySqlDataAdapter(command)
                Dim table As New DataTable()
                adapter.Fill(table)
                Return table
            End Using
        End Using
    End Function

    Private Function GetInitialPaidTotalOnConnection(connection As MySqlConnection, billingId As Integer) As Decimal
        If Not TableExists(connection, "payments") Then
            Return 0D
        End If

        Dim table = QueryTableOnConnection(
            connection,
            "SELECT amount, remarks FROM payments WHERE billing_id = @billing_id ORDER BY payment_date, payment_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId)
            })

        Dim taggedInitialTotal As Decimal = 0D
        Dim legacyInitial As Decimal = 0D
        Dim hasLegacyInitial As Boolean = False

        For Each row As DataRow In table.Rows
            Dim amount = Convert.ToDecimal(row("amount"))
            Dim remarks = If(row("remarks") Is DBNull.Value, String.Empty, row("remarks").ToString())
            Dim taggedTerm = ExtractPaymentTermForReconcile(remarks)

            If taggedTerm = "AUTO" Then
                If remarks.IndexOf("[INITIAL]", StringComparison.OrdinalIgnoreCase) >= 0 Then
                    taggedInitialTotal += amount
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

    Private Function BuildTermPaidMapOnConnection(connection As MySqlConnection, billingId As Integer, termDueMap As Dictionary(Of String, Decimal)) As Dictionary(Of String, Decimal)
        Dim termPaidMap = New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase) From {
            {"PRELIM", 0D},
            {"MIDTERM", 0D},
            {"PREFINALS", 0D},
            {"FINALS", 0D}
        }

        If Not TableExists(connection, "payments") Then
            Return termPaidMap
        End If

        Dim payments = QueryTableOnConnection(
            connection,
            "SELECT amount, remarks FROM payments WHERE billing_id = @billing_id ORDER BY payment_date, payment_id;",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId)
            })

        For Each row As DataRow In payments.Rows
            Dim amount = Convert.ToDecimal(row("amount"))
            Dim remarks = If(row("remarks") Is DBNull.Value, String.Empty, row("remarks").ToString())
            Dim taggedTerm = ExtractPaymentTermForReconcile(remarks)

            If taggedTerm = "AUTO" Then
                Continue For
            End If

            If Not termPaidMap.ContainsKey(taggedTerm) Then
                Continue For
            End If

            Dim remaining = Math.Max(0D, termDueMap(taggedTerm) - termPaidMap(taggedTerm))
            Dim allocation = Math.Min(remaining, amount)
            termPaidMap(taggedTerm) += allocation
        Next

        Return termPaidMap
    End Function

    Private Function ExtractPaymentTermForReconcile(remarks As String) As String
        If String.IsNullOrWhiteSpace(remarks) Then
            Return "AUTO"
        End If

        If remarks.IndexOf("[TERM:PRELIM]", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Return "PRELIM"
        End If
        If remarks.IndexOf("[TERM:MIDTERM]", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Return "MIDTERM"
        End If
        If remarks.IndexOf("[TERM:PREFINALS]", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Return "PREFINALS"
        End If
        If remarks.IndexOf("[TERM:FINALS]", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Return "FINALS"
        End If

        Return "AUTO"
    End Function

    Private Sub PersistTermSummaryRow(connection As MySqlConnection, billingId As Integer, termPeriod As String, termOrder As Integer, amountDue As Decimal, amountPaid As Decimal, isFullyPaid As Boolean)
        Dim safePaid = Math.Max(0D, Math.Min(amountDue, amountPaid))
        Dim balance = Math.Max(0D, amountDue - safePaid)
        Dim status = If(isFullyPaid, "PAID", If(balance <= 0D AndAlso amountDue > 0D, "PAID", If(safePaid > 0D, "PARTIAL", "UNPAID")))

        ExecuteNonQueryOnConnection(
            connection,
            "INSERT INTO billing_term_summary (billing_id, term_period, term_order, percentage, amount_due, amount_paid, balance, status) " &
            "VALUES (@billing_id, @term_period, @term_order, 25.00, @amount_due, @amount_paid, @balance, @status) " &
            "ON DUPLICATE KEY UPDATE term_order = VALUES(term_order), percentage = VALUES(percentage), amount_due = VALUES(amount_due), amount_paid = VALUES(amount_paid), balance = VALUES(balance), status = VALUES(status);",
            New List(Of MySqlParameter) From {
                New MySqlParameter("@billing_id", billingId),
                New MySqlParameter("@term_period", termPeriod),
                New MySqlParameter("@term_order", termOrder),
                New MySqlParameter("@amount_due", amountDue),
                New MySqlParameter("@amount_paid", safePaid),
                New MySqlParameter("@balance", balance),
                New MySqlParameter("@status", status)
            })
    End Sub

    Private Sub EnsureDefaultAdmin(connection As MySqlConnection)
        Const countQuery As String = "SELECT COUNT(*) FROM users;"

        Using command As New MySqlCommand(countQuery, connection)
            If Convert.ToInt32(command.ExecuteScalar()) > 0 Then
                Return
            End If
        End Using

        Const insertQuery As String =
"INSERT INTO users (username, password_hash, full_name, email, role, account_status, is_active) " &
"VALUES (@username, @password_hash, @full_name, @email, 'ADMIN', 'VERIFIED', 1);"

        Using command As New MySqlCommand(insertQuery, connection)
            command.Parameters.AddWithValue("@username", "admin")
            command.Parameters.AddWithValue("@password_hash", SecurityModule.HashPassword("admin123"))
            command.Parameters.AddWithValue("@full_name", "System Administrator")
            command.Parameters.AddWithValue("@email", "admin@school.local")
            command.ExecuteNonQuery()
        End Using
    End Sub
End Module
