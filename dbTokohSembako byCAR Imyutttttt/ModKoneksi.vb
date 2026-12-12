Imports MySql.Data.MySqlClient

Module ModKoneksi
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(
        "server=localhost;user id=root;password=;database=db_tokoh_sembako;")
    End Function

    Public conn As MySqlConnection

    Public Sub BukaKoneksi()

        Dim cs As New MySqlConnectionStringBuilder()

        cs.Server = "localhost"
        cs.UserID = "root"
        cs.Password = ""
        cs.Database = "db_tokoh_sembako"

        conn = New MySqlConnection(cs.ConnectionString)
        conn.Open()

    End Sub

    Public Sub TutupKoneksi()

        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If

    End Sub

End Module