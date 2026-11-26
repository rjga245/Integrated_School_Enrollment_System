<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/auth.php';
require_once __DIR__ . '/../includes/layout.php';

$student = portal_require_student();
$subjects = portal_student_subjects((int) $student['student_id']);
$balances = portal_student_balance((int) $student['student_id']);
$grades = portal_student_grades((int) $student['student_id']);
$announcements = portal_announcements();

portal_page_start('Dashboard', $student);
?>
<section class="cards">
    <div class="card">
        <div class="card__label">Enrolled Subjects</div>
        <div class="card__value"><?= count($subjects) ?></div>
    </div>
    <div class="card">
        <div class="card__label">Billing Records</div>
        <div class="card__value"><?= count($balances) ?></div>
    </div>
    <div class="card">
        <div class="card__label">Grade Entries</div>
        <div class="card__value"><?= count($grades) ?></div>
    </div>
    <div class="card">
        <div class="card__label">Announcements</div>
        <div class="card__value"><?= count($announcements) ?></div>
    </div>
</section>

<section class="panel">
    <h2>Student Profile</h2>
    <p class="panel-subtitle">Your verified student information.</p>
    <div class="profile-grid">
        <div class="profile-item"><span>Student Number</span><strong><?= htmlspecialchars($student['student_number']) ?></strong></div>
        <div class="profile-item"><span>Username</span><strong><?= htmlspecialchars($student['username']) ?></strong></div>
        <div class="profile-item"><span>Name</span><strong><?= htmlspecialchars($student['first_name'] . ' ' . $student['last_name']) ?></strong></div>
        <div class="profile-item"><span>Email</span><strong><?= htmlspecialchars((string) $student['email']) ?></strong></div>
        <div class="profile-item"><span>Birthdate</span><strong><?= htmlspecialchars((string) $student['birthdate']) ?></strong></div>
        <div class="profile-item"><span>Contact Number</span><strong><?= htmlspecialchars((string) $student['contact_number']) ?></strong></div>
    </div>
</section>
<?php portal_page_end(); ?>
