<?php
declare(strict_types=1);

require_once __DIR__ . '/../config/config.php';

function portal_hash_password(string $plainText): string
{
    return strtolower(hash('sha256', $plainText));
}

function portal_redirect(string $path): void
{
    header('Location: ' . $path);
    exit;
}

function portal_flash(?string $message = null, string $type = 'info'): ?array
{
    if ($message !== null) {
        $_SESSION['flash'] = ['message' => $message, 'type' => $type];
        return null;
    }

    if (!isset($_SESSION['flash'])) {
        return null;
    }

    $flash = $_SESSION['flash'];
    unset($_SESSION['flash']);
    return $flash;
}

function portal_flash_input(array $input): void
{
    $_SESSION['old_input'] = $input;
}

function portal_old_input(string $key, string $default = ''): string
{
    if (!isset($_SESSION['old_input']) || !is_array($_SESSION['old_input'])) {
        return $default;
    }

    $value = $_SESSION['old_input'][$key] ?? $default;
    return is_string($value) ? $value : $default;
}

function portal_clear_old_input(): void
{
    unset($_SESSION['old_input']);
}

function portal_csrf_token(): string
{
    if (empty($_SESSION['csrf_token'])) {
        $_SESSION['csrf_token'] = bin2hex(random_bytes(32));
    }

    return (string) $_SESSION['csrf_token'];
}

function portal_validate_csrf(?string $token): bool
{
    return is_string($token) && isset($_SESSION['csrf_token']) && hash_equals((string) $_SESSION['csrf_token'], $token);
}

function portal_is_valid_email(string $email): bool
{
    return filter_var($email, FILTER_VALIDATE_EMAIL) !== false;
}

function portal_is_valid_contact(string $contact): bool
{
    if ($contact === '') {
        return true;
    }

    if (!preg_match('/^[0-9+\-\s()]+$/', $contact)) {
        return false;
    }

    $digits = preg_replace('/\D+/', '', $contact);
    $length = strlen((string) $digits);
    return $length >= 7 && $length <= 15;
}

function portal_is_valid_birthdate(string $birthdate): bool
{
    $date = DateTime::createFromFormat('Y-m-d', $birthdate);
    if (!$date || $date->format('Y-m-d') !== $birthdate) {
        return false;
    }

    return $date <= new DateTime('today');
}

function portal_safe_execute(callable $callback, string $errorMessage)
{
    try {
        return $callback();
    } catch (Throwable $exception) {
        portal_flash($errorMessage, 'error');
        return false;
    }
}

function portal_generate_student_number(PDO $pdo): string
{
    $prefix = 'STU' . date('Y');
    $stmt = $pdo->prepare("SELECT COUNT(*) FROM students WHERE student_number LIKE :prefix");
    $stmt->execute(['prefix' => $prefix . '%']);
    $sequence = (int) $stmt->fetchColumn() + 1;
    return sprintf('%s-%04d', $prefix, $sequence);
}

function portal_default_course_id(PDO $pdo): ?int
{
    $stmt = $pdo->query("SELECT course_id FROM courses WHERE status = 'ACTIVE' ORDER BY course_id LIMIT 1");
    $value = $stmt->fetchColumn();
    return $value === false ? null : (int) $value;
}

function portal_current_student(): ?array
{
    if (empty($_SESSION['student_user_id'])) {
        return null;
    }

    $sql = "SELECT u.user_id, u.username, u.account_status, s.student_id, s.student_number, s.first_name, s.last_name, s.middle_name, s.gender, s.birthdate, s.address, s.contact_number, s.email
            FROM users u
            INNER JOIN students s ON u.user_id = s.user_id
            WHERE u.user_id = :user_id AND u.role = 'STUDENT'
            LIMIT 1";
    $stmt = portal_db()->prepare($sql);
    $stmt->execute(['user_id' => $_SESSION['student_user_id']]);
    $student = $stmt->fetch();

    return $student ?: null;
}

function portal_student_subjects(int $studentId): array
{
    $sql = "SELECT t.school_year, t.semester, sub.subject_code, sub.subject_name, sch.section, sch.day_of_week, sch.time_start, sch.time_end,
                   CONCAT(f.last_name, ', ', f.first_name) AS faculty_name
            FROM enrollments e
            INNER JOIN enrollment_details ed ON e.enrollment_id = ed.enrollment_id
            INNER JOIN schedules sch ON ed.schedule_id = sch.schedule_id
            INNER JOIN subjects sub ON sch.subject_id = sub.subject_id
            INNER JOIN academic_terms t ON e.term_id = t.term_id
            LEFT JOIN faculty f ON sch.faculty_id = f.faculty_id
            WHERE e.student_id = :student_id AND e.status <> 'CANCELLED'
            ORDER BY e.enrollment_id DESC, sub.subject_code";
    $stmt = portal_db()->prepare($sql);
    $stmt->execute(['student_id' => $studentId]);
    return $stmt->fetchAll();
}

function portal_student_balance(int $studentId): array
{
    $sql = "SELECT b.billing_id, e.enrollment_id, t.school_year, t.semester, b.installment_fee, b.total_amount, b.amount_paid, b.balance, b.status
            FROM billing b
            INNER JOIN enrollments e ON b.enrollment_id = e.enrollment_id
            INNER JOIN academic_terms t ON e.term_id = t.term_id
            WHERE e.student_id = :student_id
            ORDER BY b.billing_id DESC";
    $stmt = portal_db()->prepare($sql);
    $stmt->execute(['student_id' => $studentId]);
    $rows = $stmt->fetchAll();
    foreach ($rows as &$row) {
        if (strcasecmp((string) $row['status'], 'PAID') === 0) {
            $row['status'] = 'FULLY PAID';
        }
    }
    unset($row);
    return $rows;
}

function portal_student_balance_term_summary(int $studentId): array
{
    $sql = "SELECT summary.billing_id, summary.term_period, summary.term_order, summary.percentage, summary.amount_due, summary.amount_paid, summary.balance, summary.status
            FROM (
                SELECT x.billing_id,
                       'UPON ENROLLMENT' AS term_period,
                       0 AS term_order,
                       NULL AS percentage,
                       x.initial_due AS amount_due,
                       x.initial_paid AS amount_paid,
                       GREATEST(x.initial_due - x.initial_paid, 0) AS balance,
                       CASE
                           WHEN x.initial_due <= 0 THEN 'PAID'
                           WHEN GREATEST(x.initial_due - x.initial_paid, 0) <= 0 THEN 'PAID'
                           WHEN x.initial_paid > 0 THEN 'PARTIAL'
                           ELSE 'UNPAID'
                       END AS status
                FROM (
                    SELECT b.billing_id,
                           GREATEST(b.total_amount - IFNULL(ts.total_term_due, 0), 0) AS initial_due,
                           LEAST(IFNULL(p.initial_paid, 0), GREATEST(b.total_amount - IFNULL(ts.total_term_due, 0), 0)) AS initial_paid
                    FROM billing b
                    INNER JOIN enrollments e ON b.enrollment_id = e.enrollment_id
                    LEFT JOIN (
                        SELECT billing_id, SUM(amount_due) AS total_term_due
                        FROM billing_term_summary
                        GROUP BY billing_id
                    ) ts ON ts.billing_id = b.billing_id
                    LEFT JOIN (
                        SELECT billing_id, SUM(amount) AS initial_paid
                        FROM payments
                        WHERE remarks IS NULL OR remarks NOT LIKE '%[TERM:%]%'
                        GROUP BY billing_id
                    ) p ON p.billing_id = b.billing_id
                    WHERE e.student_id = :student_id
                ) x

                UNION ALL

                SELECT ts.billing_id, ts.term_period, ts.term_order, ts.percentage, ts.amount_due, ts.amount_paid, ts.balance, ts.status
                FROM billing_term_summary ts
                INNER JOIN billing b ON ts.billing_id = b.billing_id
                INNER JOIN enrollments e ON b.enrollment_id = e.enrollment_id
                WHERE e.student_id = :student_id
            ) AS summary
            ORDER BY summary.billing_id DESC, summary.term_order ASC";
    $stmt = portal_db()->prepare($sql);
    $stmt->execute(['student_id' => $studentId]);
    $rows = $stmt->fetchAll();
    if ($rows === []) {
        return [];
    }

    $billingIds = [];
    foreach ($rows as $row) {
        $billingIds[(int) $row['billing_id']] = true;
    }
    $initialPaidMap = portal_initial_paid_map(array_keys($billingIds));

    foreach ($rows as &$row) {
        if (strcasecmp((string) $row['term_period'], 'UPON ENROLLMENT') !== 0) {
            continue;
        }

        $billingId = (int) $row['billing_id'];
        $initialDue = (float) $row['amount_due'];
        $initialPaid = isset($initialPaidMap[$billingId]) ? (float) $initialPaidMap[$billingId] : 0.0;
        $cappedInitialPaid = min(max(0.0, $initialPaid), max(0.0, $initialDue));
        $initialBalance = max(0.0, $initialDue - $cappedInitialPaid);
        $row['amount_paid'] = $cappedInitialPaid;
        $row['balance'] = $initialBalance;
        if ($initialDue <= 0.0 || $initialBalance <= 0.0) {
            $row['status'] = 'PAID';
        } elseif ($cappedInitialPaid > 0.0) {
            $row['status'] = 'PARTIAL';
        } else {
            $row['status'] = 'UNPAID';
        }
    }
    unset($row);

    return $rows;
}

function portal_initial_paid_map(array $billingIds): array
{
    if ($billingIds === []) {
        return [];
    }

    $placeholders = implode(',', array_fill(0, count($billingIds), '?'));
    $sql = "SELECT billing_id, amount, remarks
            FROM payments
            WHERE billing_id IN ($placeholders)
            ORDER BY billing_id ASC, payment_date ASC, payment_id ASC";
    $stmt = portal_db()->prepare($sql);
    $stmt->execute(array_values($billingIds));
    $payments = $stmt->fetchAll();

    $taggedTotals = [];
    $legacyFirstAuto = [];
    foreach ($payments as $payment) {
        $billingId = (int) $payment['billing_id'];
        $amount = (float) $payment['amount'];
        $remarks = (string) ($payment['remarks'] ?? '');

        if (preg_match('/\[TERM:(PRELIM|MIDTERM|PREFINALS|FINALS)\]/i', $remarks) === 1) {
            continue;
        }

        if (preg_match('/\[INITIAL\]/i', $remarks) === 1) {
            if (!isset($taggedTotals[$billingId])) {
                $taggedTotals[$billingId] = 0.0;
            }
            $taggedTotals[$billingId] += $amount;
            continue;
        }

        if (!isset($legacyFirstAuto[$billingId])) {
            $legacyFirstAuto[$billingId] = $amount;
        }
    }

    $result = [];
    foreach ($billingIds as $billingId) {
        $id = (int) $billingId;
        if (isset($taggedTotals[$id]) && $taggedTotals[$id] > 0.0) {
            $result[$id] = $taggedTotals[$id];
        } elseif (isset($legacyFirstAuto[$id])) {
            $result[$id] = $legacyFirstAuto[$id];
        } else {
            $result[$id] = 0.0;
        }
    }

    return $result;
}

function portal_student_grades(int $studentId): array
{
    $sql = "SELECT t.school_year, t.semester, sub.subject_code, sub.subject_name, g.prelim, g.midterm, g.prefinals, g.finals, g.final_grade, g.remarks
            FROM grades g
            INNER JOIN enrollment_details ed ON g.enrollment_detail_id = ed.enrollment_detail_id
            INNER JOIN enrollments e ON ed.enrollment_id = e.enrollment_id
            INNER JOIN schedules sch ON ed.schedule_id = sch.schedule_id
            INNER JOIN subjects sub ON sch.subject_id = sub.subject_id
            INNER JOIN academic_terms t ON e.term_id = t.term_id
            WHERE e.student_id = :student_id
            ORDER BY e.enrollment_id DESC, sub.subject_code";
    $stmt = portal_db()->prepare($sql);
    $stmt->execute(['student_id' => $studentId]);
    return $stmt->fetchAll();
}

function portal_announcements(): array
{
    $stmt = portal_db()->query("SELECT announcement_id, title, content, created_at FROM announcements WHERE is_active = 1 AND audience IN ('ALL', 'STUDENTS') ORDER BY announcement_id DESC");
    return $stmt->fetchAll();
}
