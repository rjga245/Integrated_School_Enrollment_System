<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/functions.php';

if ($_SERVER['REQUEST_METHOD'] !== 'POST' || !portal_validate_csrf($_POST['csrf_token'] ?? null)) {
    portal_flash('Sign out request could not be confirmed.', 'error');
    portal_redirect('login.php');
}

unset($_SESSION['student_user_id']);
portal_flash('You have been signed out.', 'success');
portal_redirect('login.php');
