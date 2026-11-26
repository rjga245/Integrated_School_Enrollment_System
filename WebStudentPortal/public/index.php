<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/functions.php';

if (!empty($_SESSION['student_user_id'])) {
    portal_redirect('dashboard.php');
}

portal_redirect('login.php');
