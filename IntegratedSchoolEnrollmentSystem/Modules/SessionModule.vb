Public Module SessionModule
    Public Property CurrentUserId As Integer
    Public Property CurrentUsername As String = String.Empty
    Public Property CurrentRole As String = String.Empty
    Public Property CurrentStatus As String = String.Empty

    Public Sub Clear()
        CurrentUserId = 0
        CurrentUsername = String.Empty
        CurrentRole = String.Empty
        CurrentStatus = String.Empty
    End Sub

    Public Function HasAnyRole(ParamArray roles As String()) As Boolean
        For Each role In roles
            If String.Equals(CurrentRole, role, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next

        Return False
    End Function
End Module
