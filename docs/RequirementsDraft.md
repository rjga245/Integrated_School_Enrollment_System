# Integrated School Enrollment System VB.NET Requirements

This requirements file now follows the extracted project guideline PDF for the VB.NET desktop transaction system.

## Guideline-Based Scope

1. The project uses one centralized MySQL database on `127.0.0.1` only.
2. The VB.NET system is the face-to-face transaction system for Admin, Registrar, Cashier, and Faculty.
3. The database must stay shared with the future web portal so updates reflect across both systems.
4. The desktop application must remain local/offline and must not use hosted services.

## Required VB.NET Users and Roles

1. `ADMIN` manages accounts and verifies pending student registrations.
2. `REGISTRAR` manages student records and enrollment processing.
3. `CASHIER` manages billing and payment transactions.
4. `FACULTY` manages grades and announcements.

## Implemented VB.NET Requirements

1. Login with account status validation against the live MySQL `users` table.
2. Admin verification workflow for pending student accounts.
3. Student information CRUD for `students`.
4. Academic setup CRUD for `courses`, `subjects`, `faculty`, `academic_terms`, and `schedules`.
5. Enrollment header/detail CRUD for `enrollments` and `enrollment_details`.
6. Billing CRUD for `billing`.
7. Payment CRUD for `payments`, including receipt number support added by bootstrap migration.
8. Grades CRUD for `grades`.
9. Announcements CRUD for `announcements`.
10. Integrated reports that combine data from multiple modules as required in the guidelines.

## Technical Requirements

1. Platform: `.NET 8` WinForms using VB.NET.
2. Project structure inside the app uses `Forms` and `Modules`.
3. Database provider: `MySql.Data`.
4. The application initializes the local database and imports the provided SQL schema if the tables are missing.
5. The application bootstraps a default admin account only when the `users` table is empty.
