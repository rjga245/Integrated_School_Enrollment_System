<?php
declare(strict_types=1);

require_once __DIR__ . '/functions.php';

function portal_page_start(string $title, ?array $student = null, bool $showFlash = true): void
{
    $flash = $showFlash ? portal_flash() : null;
    $currentPage = basename((string) ($_SERVER['PHP_SELF'] ?? ''));
    ?>
    <!DOCTYPE html>
    <html lang="en">
    <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title><?= htmlspecialchars($title) ?></title>
        <?php $cssVersion = @filemtime(__DIR__ . '/../public/assets/css/site.css') ?: time(); ?>
        <link rel="stylesheet" href="assets/css/site.css?v=<?= htmlspecialchars((string) $cssVersion) ?>">
    </head>
    <body>
    <div class="page-shell">
        <?php if ($student !== null): ?>
            <aside class="sidebar">
                <div class="brand">
                    <div class="brand-logo-wrap">
                        <img src="assets/img/LOGO.png" alt="Integrated School Enrollment System Logo" class="brand-logo">
                    </div>
                    <div class="brand-text">
                        <span class="brand-kicker">Integrated School</span>
                        <strong>Enrollment System</strong>
                    </div>
                </div>
                <div class="student-block">
                    <strong><?= htmlspecialchars($student['first_name'] . ' ' . $student['last_name']) ?></strong>
                    <span><?= htmlspecialchars($student['student_number']) ?></span>
                </div>
                <nav class="nav">
                    <a href="dashboard.php" class="<?= $currentPage === 'dashboard.php' ? 'is-active' : '' ?>">Dashboard</a>
                    <a href="subjects.php" class="<?= $currentPage === 'subjects.php' ? 'is-active' : '' ?>">Enrolled Subjects</a>
                    <a href="balance.php" class="<?= $currentPage === 'balance.php' ? 'is-active' : '' ?>">Balance</a>
                    <a href="grades.php" class="<?= $currentPage === 'grades.php' ? 'is-active' : '' ?>">Grades</a>
                    <a href="announcements.php" class="<?= $currentPage === 'announcements.php' ? 'is-active' : '' ?>">Announcements</a>
                    <form method="post" action="logout.php" class="js-logout-form" onsubmit="return confirm('Sign out from the student portal?');">
                        <input type="hidden" name="csrf_token" value="<?= htmlspecialchars(portal_csrf_token()) ?>">
                        <button type="submit" class="nav-button js-logout-button">Logout</button>
                    </form>
                </nav>
                <div class="portal-loading" id="portal_loading_logout" aria-hidden="true">
                    <div class="portal-loading__card">
                        <div class="portal-loading__spinner"></div>
                        <h3>Initializing Portal</h3>
                        <p>Please wait while we sign you out...</p>
                    </div>
                </div>
                <script>
                document.addEventListener('DOMContentLoaded', function () {
                    const logoutForm = document.querySelector('.js-logout-form');
                    const logoutButton = document.querySelector('.js-logout-button');
                    const loading = document.getElementById('portal_loading_logout');

                    if (!logoutForm || !loading) {
                        return;
                    }

                    logoutForm.addEventListener('submit', function (event) {
                        if (logoutForm.dataset.submitting === '1') {
                            return;
                        }
                        event.preventDefault();
                        logoutForm.dataset.submitting = '1';
                        loading.classList.add('portal-loading--active');
                        loading.setAttribute('aria-hidden', 'false');
                        if (logoutButton) {
                            logoutButton.disabled = true;
                            logoutButton.textContent = 'Logging Out...';
                        }
                        setTimeout(function () {
                            logoutForm.submit();
                        }, 700);
                    });
                });
                </script>
            </aside>
        <?php endif; ?>
        <main class="content<?= $student === null ? ' content--centered' : '' ?>">
            <?php if ($student !== null): ?>
                <section class="content-hero">
                    <div>
                        <p class="content-kicker">Student Web Portal</p>
                        <h1><?= htmlspecialchars($title) ?></h1>
                    </div>
                    <div class="content-meta">
                        <span><?= htmlspecialchars(date('F d, Y')) ?></span>
                    </div>
                </section>
            <?php endif; ?>
            <?php if ($flash !== null): ?>
                <div class="flash flash--<?= htmlspecialchars($flash['type']) ?>">
                    <?= htmlspecialchars($flash['message']) ?>
                </div>
            <?php endif; ?>
    <?php
}

function portal_page_end(): void
{
    ?>
        </main>
    </div>
    </body>
    </html>
    <?php
}
