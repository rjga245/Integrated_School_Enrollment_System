<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/auth.php';
require_once __DIR__ . '/../includes/layout.php';

$student = portal_require_student();
$announcements = portal_announcements();

portal_page_start('Announcements', $student);
?>
<section class="panel">
    <h2>Recent Updates</h2>
    <p class="panel-subtitle">Latest school and academic updates for students.</p>
    <?php if ($announcements === []): ?>
        <p class="muted">No announcements available.</p>
    <?php else: ?>
        <?php foreach ($announcements as $announcement): ?>
            <article class="announcement-card">
                <h3><?= htmlspecialchars($announcement['title']) ?></h3>
                <p class="muted announcement-date"><?= htmlspecialchars((string) $announcement['created_at']) ?></p>
                <p><?= nl2br(htmlspecialchars($announcement['content'])) ?></p>
            </article>
        <?php endforeach; ?>
    <?php endif; ?>
</section>
<?php portal_page_end(); ?>
