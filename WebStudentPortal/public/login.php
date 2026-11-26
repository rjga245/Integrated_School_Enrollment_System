<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/auth.php';
require_once __DIR__ . '/../includes/layout.php';

portal_require_guest();

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = trim($_POST['username'] ?? '');
    $password = (string) ($_POST['password'] ?? '');
    $token = $_POST['csrf_token'] ?? null;

    portal_flash_input(['username' => $username]);

    if (!portal_validate_csrf(is_string($token) ? $token : null)) {
        portal_flash('Your session expired. Please try signing in again.', 'error');
        portal_redirect('login.php');
    }

    if ($username === '' || $password === '') {
        portal_flash('Username and password are required.', 'error');
        portal_redirect('login.php');
    }

    $usernameCount = portal_safe_execute(function () use ($username): int {
        $stmt = portal_db()->prepare("SELECT COUNT(*) FROM users WHERE username = :username");
        $stmt->execute(['username' => $username]);
        return (int) $stmt->fetchColumn();
    }, 'Sign in is temporarily unavailable. Please try again.');

    if ($usernameCount === false) {
        portal_redirect('login.php');
    }

    $usernameExists = $usernameCount > 0;
    $_SESSION['portal_login_username_exists'] = $usernameExists ? 1 : 0;

    if (!$usernameExists) {
        portal_flash('User does not exist.', 'error');
        portal_redirect('login.php');
    }

    $user = portal_safe_execute(function () use ($username) {
        $stmt = portal_db()->prepare("
            SELECT u.user_id,
                   u.username,
                   u.password_hash,
                   u.role,
                   u.account_status,
                   EXISTS(SELECT 1 FROM students s WHERE s.user_id = u.user_id) AS has_student_profile
            FROM users u
            WHERE u.username = :username
            LIMIT 1
        ");
        $stmt->execute(['username' => $username]);
        return $stmt->fetch();
    }, 'Sign in is temporarily unavailable. Please try again.');

    if ($user === false) {
        portal_redirect('login.php');
    }

    if (!$user) {
        $_SESSION['portal_login_username_exists'] = 0;
        portal_flash('User does not exist.', 'error');
        portal_redirect('login.php');
    }

    if (strtoupper((string) $user['role']) !== 'STUDENT') {
        portal_flash('This account is not allowed in the student portal.', 'error');
        portal_redirect('login.php');
    }

    if ((int) ($user['has_student_profile'] ?? 0) <> 1) {
        portal_flash('Student profile not found for this account. Please contact the administrator.', 'error');
        portal_redirect('login.php');
    }

    $storedHash = strtolower(trim((string) ($user['password_hash'] ?? '')));
    if ($storedHash === '') {
        portal_flash('Password is not configured for this account. Please contact the administrator.', 'error');
        portal_redirect('login.php');
    }

    $inputHash = portal_hash_password($password);
    if (!hash_equals($storedHash, $inputHash)) {
        portal_flash('Incorrect password.', 'error');
        portal_redirect('login.php');
    }

    if (($user['account_status'] ?? '') !== 'VERIFIED') {
        portal_flash('Your account is not yet verified by the administrator.', 'warning');
        portal_redirect('login.php');
    }

    $_SESSION['student_user_id'] = (int) $user['user_id'];
    portal_clear_old_input();
    portal_redirect('dashboard.php');
}

portal_page_start('Student Login', null, false);
$flash = portal_flash();
?>
<section class="panel auth-card auth-card--split">
    <div class="auth-left">
        <h1 class="hero-title">Student Portal</h1>
        <p class="hero-subtitle">Sign in to view your subjects, balance, grades, and announcements.</p>
        <form method="post" class="grid" id="login_form">
            <input type="hidden" name="csrf_token" value="<?= htmlspecialchars(portal_csrf_token()) ?>">
            <div class="field">
                <label for="username">Username</label>
                <input id="username" name="username" value="<?= htmlspecialchars(portal_old_input('username')) ?>" required maxlength="50">
            </div>
            <div class="field">
                <label for="password">Password</label>
                <input id="password" name="password" type="password" required maxlength="100">
            </div>
            <div class="inline-row">
                <div class="checkbox-row">
                    <label class="checkbox-label" for="show_password">
                        <input id="show_password" type="checkbox">
                        <span>Show Password</span>
                    </label>
                </div>
                <?php if ($flash !== null): ?>
                    <div class="flash flash--<?= htmlspecialchars($flash['type']) ?> flash--inline">
                        <?= htmlspecialchars($flash['message']) ?>
                    </div>
                <?php endif; ?>
            </div>
            <div class="actions">
                <button class="btn btn--primary" type="submit" id="btn_sign_in">Sign In</button>
                <a class="btn btn--secondary" href="register.php">Register</a>
            </div>
        </form>
    </div>
    <div class="auth-right">
        <div class="auth-badge">Lyceum of Alabang</div>
        <h2>Welcome back</h2>
        <p>Access your subjects, balances, grades, and announcements in one secure portal.</p>
        <div class="auth-art">
            <img class="auth-logo" src="assets/img/loa-logo.png" alt="Lyceum of Alabang Logo">
            <div class="orb orb--one"></div>
            <div class="orb orb--two"></div>
            <div class="wave"></div>
        </div>
        <ul class="auth-points">
            <li>Verified student accounts</li>
            <li>Real-time grade updates</li>
            <li>Balance and billing records</li>
        </ul>
    </div>
</section>
<div class="portal-loading" id="portal_loading" aria-hidden="true">
    <div class="portal-loading__card">
        <div class="portal-loading__spinner"></div>
        <h3>Initializing Portal</h3>
        <p>Please wait while we verify your account...</p>
    </div>
</div>
<script>
document.addEventListener('DOMContentLoaded', function () {
    const passwordInput = document.getElementById('password');
    const showPassword = document.getElementById('show_password');
    const loginForm = document.getElementById('login_form');
    const loading = document.getElementById('portal_loading');
    const signInButton = document.getElementById('btn_sign_in');

    if (!passwordInput || !showPassword) {
        return;
    }

    showPassword.addEventListener('change', function () {
        passwordInput.type = showPassword.checked ? 'text' : 'password';
    });

    if (loginForm && loading) {
        loginForm.addEventListener('submit', function (event) {
            if (loginForm.dataset.submitting === '1') {
                return;
            }
            event.preventDefault();
            loginForm.dataset.submitting = '1';
            loading.classList.add('portal-loading--active');
            loading.setAttribute('aria-hidden', 'false');
            if (signInButton) {
                signInButton.disabled = true;
                signInButton.textContent = 'Signing In...';
            }
            setTimeout(function () {
                loginForm.submit();
            }, 900);
        });
    }
});
</script>
<?php portal_page_end(); ?>
