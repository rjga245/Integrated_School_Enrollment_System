<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/auth.php';
require_once __DIR__ . '/../includes/layout.php';

$student = portal_require_student();
$grades = portal_student_grades((int) $student['student_id']);

portal_page_start('Grades', $student);
?>
<section class="panel">
    <h2>Grade Records</h2>
    <p class="panel-subtitle">Monitor your grading performance across all enrolled subjects.</p>
    <div class="table-wrap">
        <table>
            <thead>
            <tr>
                <th>School Year</th>
                <th>Semester</th>
                <th>Code</th>
                <th>Subject</th>
                <th>Prelim</th>
                <th>Midterm</th>
                <th>Prefinals</th>
                <th>Finals</th>
                <th>Final Grade</th>
                <th>Remarks</th>
            </tr>
            </thead>
            <tbody>
            <?php if ($grades === []): ?>
                <tr><td colspan="10" class="muted">No grades available.</td></tr>
            <?php else: ?>
                <?php foreach ($grades as $grade): ?>
                    <tr>
                        <td><?= htmlspecialchars($grade['school_year']) ?></td>
                        <td><?= htmlspecialchars($grade['semester']) ?></td>
                        <td><?= htmlspecialchars($grade['subject_code']) ?></td>
                        <td><?= htmlspecialchars($grade['subject_name']) ?></td>
                        <td><?= htmlspecialchars((string) $grade['prelim']) ?></td>
                        <td><?= htmlspecialchars((string) $grade['midterm']) ?></td>
                        <td><?= htmlspecialchars((string) $grade['prefinals']) ?></td>
                        <td><?= htmlspecialchars((string) $grade['finals']) ?></td>
                        <td><?= htmlspecialchars((string) $grade['final_grade']) ?></td>
                        <?php $remarks = strtoupper((string) $grade['remarks']); ?>
                        <td><span class="status-badge status-<?= strtolower($remarks) ?>"><?= htmlspecialchars((string) $grade['remarks']) ?></span></td>
                    </tr>
                <?php endforeach; ?>
            <?php endif; ?>
            </tbody>
        </table>
    </div>
</section>
<?php portal_page_end(); ?>
