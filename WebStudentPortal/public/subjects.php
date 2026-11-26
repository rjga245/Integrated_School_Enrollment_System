<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/auth.php';
require_once __DIR__ . '/../includes/layout.php';

$student = portal_require_student();
$subjects = portal_student_subjects((int) $student['student_id']);

portal_page_start('Enrolled Subjects', $student);
?>
<section class="panel">
    <h2>Current Subject Schedule</h2>
    <p class="panel-subtitle">View your active class schedules and assigned faculty.</p>
    <div class="table-wrap">
        <table>
            <thead>
            <tr>
                <th>School Year</th>
                <th>Semester</th>
                <th>Code</th>
                <th>Subject</th>
                <th>Section</th>
                <th>Schedule</th>
                <th>Faculty</th>
            </tr>
            </thead>
            <tbody>
            <?php if ($subjects === []): ?>
                <tr><td colspan="7" class="muted">No enrolled subjects available.</td></tr>
            <?php else: ?>
                <?php foreach ($subjects as $subject): ?>
                    <tr>
                        <td><?= htmlspecialchars($subject['school_year']) ?></td>
                        <td><?= htmlspecialchars($subject['semester']) ?></td>
                        <td><?= htmlspecialchars($subject['subject_code']) ?></td>
                        <td><?= htmlspecialchars($subject['subject_name']) ?></td>
                        <td><?= htmlspecialchars((string) $subject['section']) ?></td>
                        <td><?= htmlspecialchars((string) $subject['day_of_week'] . ' ' . $subject['time_start'] . '-' . $subject['time_end']) ?></td>
                        <td><?= htmlspecialchars((string) $subject['faculty_name']) ?></td>
                    </tr>
                <?php endforeach; ?>
            <?php endif; ?>
            </tbody>
        </table>
    </div>
</section>
<?php portal_page_end(); ?>
