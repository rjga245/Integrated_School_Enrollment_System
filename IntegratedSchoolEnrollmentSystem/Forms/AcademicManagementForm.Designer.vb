<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class AcademicManagementForm
    Inherits Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        SuspendLayout()
        Text = "Course, Subject, Faculty, Term, and Schedule Management"
        StartPosition = FormStartPosition.CenterParent
        BackColor = Color.FromArgb(247, 241, 232)
        Font = New Font("Cambria", 10.5F)
        ClientSize = New Size(1280, 760)
        tabs.Dock = DockStyle.Fill
        Controls.Add(tabs)
        tabs.TabPages.Add(CreateCoursesPage())
        tabs.TabPages.Add(CreateSubjectsPage())
        tabs.TabPages.Add(CreateFacultyPage())
        tabs.TabPages.Add(CreateTermsPage())
        tabs.TabPages.Add(CreateSchedulesPage())
        ResumeLayout(False)
    End Sub
End Class












