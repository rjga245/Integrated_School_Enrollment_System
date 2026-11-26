<?php
declare(strict_types=1);

require_once __DIR__ . '/../includes/auth.php';
require_once __DIR__ . '/../includes/layout.php';

$student = portal_require_student();
$balances = portal_student_balance((int) $student['student_id']);
$termSummaries = portal_student_balance_term_summary((int) $student['student_id']);

$termSummaryByBilling = [];
foreach ($termSummaries as $summary) {
    $billingId = (int) $summary['billing_id'];
    if (!isset($termSummaryByBilling[$billingId])) {
        $termSummaryByBilling[$billingId] = [];
    }
    $termSummaryByBilling[$billingId][] = $summary;
}

portal_page_start('Balance', $student);
?>
<section class="panel">
    <h2>Billing Overview</h2>
    <p class="panel-subtitle">Track your billing totals, payments, and per-term balances.</p>
    <div class="table-wrap">
        <table>
            <thead>
            <tr>
                <th>Billing ID</th>
                <th>Enrollment</th>
                <th>School Year</th>
                <th>Semester</th>
                <th>Installment Fee</th>
                <th>Total</th>
                <th>Paid</th>
                <th>Balance</th>
                <th>Status</th>
            </tr>
            </thead>
            <tbody>
            <?php if ($balances === []): ?>
                <tr><td colspan="9" class="muted">No billing records available.</td></tr>
            <?php else: ?>
                <?php foreach ($balances as $balance): ?>
                    <tr>
                        <td><?= htmlspecialchars((string) $balance['billing_id']) ?></td>
                        <td><?= htmlspecialchars((string) $balance['enrollment_id']) ?></td>
                        <td><?= htmlspecialchars($balance['school_year']) ?></td>
                        <td><?= htmlspecialchars($balance['semester']) ?></td>
                        <td><?= number_format((float) $balance['installment_fee'], 2) ?></td>
                        <td><?= number_format((float) $balance['total_amount'], 2) ?></td>
                        <td><?= number_format((float) $balance['amount_paid'], 2) ?></td>
                        <td><?= number_format((float) $balance['balance'], 2) ?></td>
                        <td><span class="status-badge status-<?= strtolower(str_replace(' ', '-', (string) $balance['status'])) ?>"><?= htmlspecialchars((string) $balance['status']) ?></span></td>
                    </tr>
                    <tr class="billing-summary-row">
                        <td colspan="9">
                            <?php $billingId = (int) $balance['billing_id']; ?>
                            <?php $summaryRows = $termSummaryByBilling[$billingId] ?? []; ?>
                            <?php if ($summaryRows === []): ?>
                                <div class="muted">No term summary available.</div>
                            <?php else: ?>
                                <div class="summary-title">Term Billing Summary</div>
                                <div class="table-wrap table-wrap--nested">
                                    <table>
                                        <thead>
                                        <tr>
                                            <th>Term Period</th>
                                            <th>Percentage</th>
                                            <th>Amount Due</th>
                                            <th>Amount Paid</th>
                                            <th>Balance</th>
                                            <th>Status</th>
                                        </tr>
                                        </thead>
                                        <tbody>
                                        <?php foreach ($summaryRows as $summary): ?>
                                            <tr>
                                                <td><?= htmlspecialchars((string) $summary['term_period']) ?></td>
                                                <td><?= number_format((float) $summary['percentage'], 2) ?>%</td>
                                                <td><?= number_format((float) $summary['amount_due'], 2) ?></td>
                                                <td><?= number_format((float) $summary['amount_paid'], 2) ?></td>
                                                <td><?= number_format((float) $summary['balance'], 2) ?></td>
                                                <td><span class="status-badge status-<?= strtolower(str_replace(' ', '-', (string) $summary['status'])) ?>"><?= htmlspecialchars((string) $summary['status']) ?></span></td>
                                            </tr>
                                        <?php endforeach; ?>
                                        </tbody>
                                    </table>
                                </div>
                            <?php endif; ?>
                        </td>
                    </tr>
                <?php endforeach; ?>
            <?php endif; ?>
            </tbody>
        </table>
    </div>
</section>
<?php portal_page_end(); ?>
