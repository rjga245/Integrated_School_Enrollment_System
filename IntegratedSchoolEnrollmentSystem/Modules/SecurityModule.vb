Imports System.Security.Cryptography
Imports System.Text

Public Module SecurityModule
    Public Function HashPassword(plainText As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim hash = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText))
            Return Convert.ToHexString(hash).ToLowerInvariant()
        End Using
    End Function

    Public Function PasswordMatches(plainText As String, storedValue As String) As Boolean
        If String.IsNullOrWhiteSpace(storedValue) Then
            Return False
        End If

        Dim hashed = HashPassword(plainText)
        Return String.Equals(storedValue.Trim(), hashed, StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(storedValue.Trim(), plainText, StringComparison.Ordinal)
    End Function
End Module
