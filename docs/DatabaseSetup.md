# Database Setup

## Expected Defaults

- Server: `127.0.0.1`
- Port: `3306`
- Database: `integrated_school_enrollment`
- Username: `root`
- Password: blank by default in many XAMPP setups

## Environment Variable Overrides

- `ISES_DB_SERVER`
- `ISES_DB_PORT`
- `ISES_DB_NAME`
- `ISES_DB_USER`
- `ISES_DB_PASSWORD`

## SQL Import

Import the provided SQL file into XAMPP MySQL so the application can read the required tables:

- `C:\Users\ronan\Downloads\integrated_school_enrollment_system.sql`

After the import, run the WinForms app and press `Test Connection`.
