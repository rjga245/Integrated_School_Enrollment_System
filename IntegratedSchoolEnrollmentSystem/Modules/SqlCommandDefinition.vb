Imports MySql.Data.MySqlClient

Public Class SqlCommandDefinition
    Public Property Query As String = String.Empty
    Public Property Parameters As New List(Of MySqlParameter)
End Class
