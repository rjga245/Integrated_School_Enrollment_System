# Web-Based Student Portal

This folder contains the separate PHP website required by the project guidelines.

## Scope Implemented

- Student account registration
- Pending account verification flow
- Student login after verification
- Read-only views for:
- enrolled subjects
- balance inquiry
- grades
- announcements

## Shared Database

The portal uses the same local MySQL database as the VB.NET app:

- Host: `127.0.0.1`
- Port: `3306`
- Database: `integrated_school_enrollment`

The portal supports the same environment variable overrides used by the desktop app:

- `ISES_DB_SERVER`
- `ISES_DB_PORT`
- `ISES_DB_NAME`
- `ISES_DB_USER`
- `ISES_DB_PASSWORD`

## XAMPP Setup

1. Copy the `WebStudentPortal` folder into your XAMPP `htdocs` directory.
2. Make sure the SQL file has been imported into MySQL:
   `C:\Users\ronan\Downloads\integrated_school_enrollment_system.sql`
3. Start Apache and MySQL in XAMPP.
4. Open:
   `http://localhost/WebStudentPortal/public/login.php`

## Important Behavior

- Registration creates a `users` record with role `STUDENT` and status `PENDING`.
- Registration also creates the linked `students` record.
- Students cannot sign in until the account is verified in the VB.NET desktop system.
- The web portal is read-only after login, except for registration.
