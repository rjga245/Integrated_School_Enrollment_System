Public Module RequirementsModule
    Public Function GetRequirementsText() As String
        Return String.Join(Environment.NewLine, {
            "VB.NET Desktop Requirements Based on Project Guidelines",
            "",
            "1. The desktop system must run as a local VB.NET transaction application using .NET 8 Windows Forms.",
            "2. The system must connect to one centralized MySQL database on localhost (127.0.0.1) through XAMPP.",
            "3. The desktop roles must support Admin, Registrar, Cashier, and Faculty transactions.",
            "4. The Admin must verify pending student accounts before student access is allowed.",
            "5. The system must provide integrated modules for accounts, students, academics, enrollment, billing, payments, grades, announcements, and reports.",
            "6. CRUD must work against live MySQL tables with no hardcoded grid data.",
            "7. Reports must combine data from multiple modules as required by the guideline PDF.",
            "8. The VB.NET application must remain offline/local and use the shared database across all modules.",
            "",
            "Required VB.NET Modules",
            "- User and Account Management",
            "- Student Information Management",
            "- Course, Subject, Faculty, Term, and Schedule Management",
            "- Enrollment Processing",
            "- Billing and Assessment",
            "- Payment and Cashiering",
            "- Grades and Announcements",
            "- Registrar, Cashier, Faculty, and Administration Reports"
        })
    End Function
End Module
