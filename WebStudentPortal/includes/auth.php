<?php
declare(strict_types=1);

require_once __DIR__ . '/functions.php';

function portal_require_guest(): void
{
    if (!empty($_SESSION['student_user_id'])) {
        portal_flash('An account is already signed in. Please log out first before using another account.', 'warning');
        portal_redirect('dashboard.php');
    }
}

function portal_require_student(): array
{
    $student = portal_current_student();

    if ($student === null) {
        portal_flash('Please sign in first.', 'error');
        portal_redirect('login.php');
    }

    if (($student['account_status'] ?? '') !== 'VERIFIED') {
        unset($_SESSION['student_user_id']);
        portal_flash('Your account is not yet verified by the administrator.', 'warning');
        portal_redirect('login.php');
    }

    return $student;
}
