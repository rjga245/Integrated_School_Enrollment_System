<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/auth.php';
require_once __DIR__ . '/../includes/layout.php';

portal_require_guest();

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $input = [
        'username' => trim($_POST['username'] ?? ''),
        'password' => (string) ($_POST['password'] ?? ''),
        'confirm_password' => (string) ($_POST['confirm_password'] ?? ''),
        'first_name' => trim($_POST['first_name'] ?? ''),
        'last_name' => trim($_POST['last_name'] ?? ''),
        'middle_name' => trim($_POST['middle_name'] ?? ''),
        'gender' => trim($_POST['gender'] ?? ''),
        'birthdate' => trim($_POST['birthdate'] ?? ''),
        'address' => trim($_POST['address'] ?? ''),
        'contact_number' => trim($_POST['contact_number'] ?? ''),
        'email' => trim($_POST['email'] ?? ''),
    ];
    $token = $_POST['csrf_token'] ?? null;

    portal_flash_input($input);

    if (!portal_validate_csrf(is_string($token) ? $token : null)) {
        portal_flash('Your session expired. Please submit the registration again.', 'error');
        portal_redirect('register.php');
    }

    if (in_array('', [$input['username'], $input['password'], $input['confirm_password'], $input['first_name'], $input['last_name'], $input['gender'], $input['birthdate'], $input['email']], true)) {
        portal_flash('Please complete the required registration fields.', 'error');
        portal_redirect('register.php');
    }

    if (strlen($input['username']) < 4 || strlen($input['username']) > 50 || !preg_match('/^[A-Za-z0-9_.\-\s]+$/', $input['username'])) {
        portal_flash('Username must be 4 to 50 characters and may only contain letters, numbers, spaces, dots, underscores, or dashes.', 'error');
        portal_redirect('register.php');
    }

    if (strlen($input['password']) < 8) {
        portal_flash('Password must be at least 8 characters long.', 'error');
        portal_redirect('register.php');
    }

    if ($input['password'] !== $input['confirm_password']) {
        portal_flash('Passwords do not match.', 'error');
        portal_redirect('register.php');
    }

    if (!portal_is_valid_email($input['email'])) {
        portal_flash('Enter a valid email address.', 'error');
        portal_redirect('register.php');
    }

    if (!portal_is_valid_birthdate($input['birthdate'])) {
        portal_flash('Enter a valid birthdate.', 'error');
        portal_redirect('register.php');
    }

    if (!in_array($input['gender'], ['MALE', 'FEMALE'], true)) {
        portal_flash('Select a valid gender.', 'error');
        portal_redirect('register.php');
    }

    if (!portal_is_valid_contact($input['contact_number'])) {
        portal_flash('Enter a valid contact number.', 'error');
        portal_redirect('register.php');
    }

    $pdo = portal_safe_execute(fn () => portal_db(), 'Registration is temporarily unavailable. Please try again.');
    if (!$pdo instanceof PDO) {
        portal_redirect('register.php');
    }

    $userExists = portal_safe_execute(function () use ($pdo, $input): int {
        $userCheck = $pdo->prepare("SELECT COUNT(*) FROM users WHERE username = :username");
        $userCheck->execute(['username' => $input['username']]);
        return (int) $userCheck->fetchColumn();
    }, 'Registration is temporarily unavailable. Please try again.');
    if ($userExists === false) {
        portal_redirect('register.php');
    }
    if ($userExists > 0) {
        portal_flash('That username is already in use.', 'error');
        portal_redirect('register.php');
    }

    $emailExists = portal_safe_execute(function () use ($pdo, $input): int {
        $emailCheck = $pdo->prepare("SELECT COUNT(*) FROM students WHERE email = :email");
        $emailCheck->execute(['email' => $input['email']]);
        return (int) $emailCheck->fetchColumn();
    }, 'Registration is temporarily unavailable. Please try again.');
    if ($emailExists === false) {
        portal_redirect('register.php');
    }
    if ($emailExists > 0) {
        portal_flash('That email address is already registered.', 'error');
        portal_redirect('register.php');
    }

    try {
        $pdo->beginTransaction();
        $courseId = portal_default_course_id($pdo);

        if ($courseId === null) {
            throw new RuntimeException('No active course is available for student registration.');
        }

        $fullName = trim($input['first_name'] . ' ' . ($input['middle_name'] !== '' ? $input['middle_name'] . ' ' : '') . $input['last_name']);

        $userStmt = $pdo->prepare("INSERT INTO users (username, password_hash, full_name, email, role, account_status, is_active) VALUES (:username, :password_hash, :full_name, :email, 'STUDENT', 'PENDING', 1)");
        $userStmt->execute([
            'username' => $input['username'],
            'password_hash' => portal_hash_password($input['password']),
            'full_name' => $fullName,
            'email' => $input['email'],
        ]);

        $userId = (int) $pdo->lastInsertId();
        $studentNumber = portal_generate_student_number($pdo);

        $studentStmt = $pdo->prepare(
            "INSERT INTO students (user_id, student_number, course_id, year_level, first_name, last_name, middle_name, gender, birthdate, address, contact_number, email, student_status)
             VALUES (:user_id, :student_number, :course_id, :year_level, :first_name, :last_name, :middle_name, :gender, :birthdate, :address, :contact_number, :email, :student_status)"
        );
        $studentStmt->execute([
            'user_id' => $userId,
            'student_number' => $studentNumber,
            'course_id' => $courseId,
            'year_level' => 1,
            'first_name' => $input['first_name'],
            'last_name' => $input['last_name'],
            'middle_name' => $input['middle_name'] !== '' ? $input['middle_name'] : null,
            'gender' => $input['gender'],
            'birthdate' => $input['birthdate'],
            'address' => $input['address'] !== '' ? $input['address'] : null,
            'contact_number' => $input['contact_number'] !== '' ? $input['contact_number'] : null,
            'email' => $input['email'],
            'student_status' => 'REGULAR',
        ]);

        $pdo->commit();
        portal_clear_old_input();
        portal_flash('Registration submitted. Please wait for admin verification before signing in.', 'success');
        portal_redirect('login.php');
    } catch (Throwable $exception) {
        if ($pdo->inTransaction()) {
            $pdo->rollBack();
        }
        portal_flash($exception->getMessage() !== '' ? $exception->getMessage() : 'Registration could not be completed right now.', 'error');
        portal_redirect('register.php');
    }
}

portal_page_start('Student Registration');
?>
<section class="panel auth-card">
    <h1 class="hero-title">Create Student Account</h1>
    <p class="hero-subtitle">Complete your registration. Your account will stay pending until it is verified.</p>
    <form method="post" class="grid grid--2" id="register_form" onsubmit="return confirm('Submit this registration request?');">
        <input type="hidden" name="csrf_token" value="<?= htmlspecialchars(portal_csrf_token()) ?>">
        <div class="field">
            <label for="first_name">First Name</label>
            <input id="first_name" name="first_name" value="<?= htmlspecialchars(portal_old_input('first_name')) ?>" required maxlength="100">
        </div>
        <div class="field">
            <label for="last_name">Last Name</label>
            <input id="last_name" name="last_name" value="<?= htmlspecialchars(portal_old_input('last_name')) ?>" required maxlength="100">
        </div>
        <div class="field">
            <label for="middle_name">Middle Name</label>
            <input id="middle_name" name="middle_name" value="<?= htmlspecialchars(portal_old_input('middle_name')) ?>" maxlength="100">
        </div>
        <div class="field">
            <label for="gender">Gender</label>
            <select id="gender" name="gender" required>
                <option value="">Select gender</option>
                <option value="MALE" <?= portal_old_input('gender') === 'MALE' ? 'selected' : '' ?>>Male</option>
                <option value="FEMALE" <?= portal_old_input('gender') === 'FEMALE' ? 'selected' : '' ?>>Female</option>
            </select>
        </div>
        <div class="field">
            <label for="birthdate">Birthdate</label>
            <input id="birthdate" name="birthdate" type="date" value="<?= htmlspecialchars(portal_old_input('birthdate')) ?>" required max="<?= htmlspecialchars(date('Y-m-d')) ?>">
        </div>
        <div class="field">
            <label for="contact_number">Contact Number</label>
            <input id="contact_number" name="contact_number" value="<?= htmlspecialchars(portal_old_input('contact_number')) ?>" maxlength="20">
        </div>
        <div class="field">
            <label for="email">Email</label>
            <input id="email" name="email" type="email" value="<?= htmlspecialchars(portal_old_input('email')) ?>" required maxlength="150">
        </div>
        <div class="field">
            <label for="username">Username</label>
            <input id="username" name="username" value="<?= htmlspecialchars(portal_old_input('username')) ?>" required maxlength="50">
        </div>
        <div class="field">
            <label for="password">Password</label>
            <input id="password" name="password" type="password" value="<?= htmlspecialchars(portal_old_input('password')) ?>" required>
        </div>
        <div class="field">
            <label for="confirm_password">Confirm Password</label>
            <input id="confirm_password" name="confirm_password" type="password" value="<?= htmlspecialchars(portal_old_input('confirm_password')) ?>" required>
        </div>
        <div class="field" style="grid-column: 1 / -1;">
            <label for="address">Address</label>
            <textarea id="address" name="address"><?= htmlspecialchars(portal_old_input('address')) ?></textarea>
        </div>
        <div class="actions" style="grid-column: 1 / -1;">
            <button class="btn btn--primary" type="submit" id="btn_register_submit">Submit Registration</button>
            <a class="btn btn--secondary" href="login.php">Back to Login</a>
        </div>
    </form>
</section>
<div class="portal-loading" id="portal_loading" aria-hidden="true">
    <div class="portal-loading__card">
        <div class="portal-loading__spinner"></div>
        <h3>Initializing Portal</h3>
        <p>Please wait while we process your registration...</p>
    </div>
</div>
<script>
document.addEventListener('DOMContentLoaded', function () {
    const registerForm = document.getElementById('register_form');
    const loading = document.getElementById('portal_loading');
    const submitButton = document.getElementById('btn_register_submit');

    if (!registerForm || !loading) {
        return;
    }

    registerForm.addEventListener('submit', function (event) {
        if (registerForm.dataset.submitting === '1') {
            return;
        }
        registerForm.dataset.submitting = '1';
        loading.classList.add('portal-loading--active');
        loading.setAttribute('aria-hidden', 'false');
        if (submitButton) {
            submitButton.disabled = true;
            submitButton.textContent = 'Submitting...';
        }
        event.preventDefault();
        setTimeout(function () {
            registerForm.submit();
        }, 900);
    });
});
</script>
<?php portal_page_end(); ?>
