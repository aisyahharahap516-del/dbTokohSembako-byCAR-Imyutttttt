Imports MySql.Data.MySqlClient

Public Class FormLoginBaru

    Private Const KONEKSI As String =
        "server=localhost;user id=root;password=;database=db_tokoh_sembako"

    Private Sub FormLoginBaru_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
        AcceptButton = btnLogin
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Using conn As New MySqlConnection(KONEKSI)
                conn.Open()
                Dim query As String =
                    "SELECT kata_sandi FROM tbl_pengguna WHERE nama_akun=@user"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@user", txtUserName.Text.Trim())
                    Dim hasil As Object = cmd.ExecuteScalar()

                    If hasil Is Nothing Then
                        MsgBox("Username tidak ditemukan!")
                        txtUserName.Focus()
                    ElseIf hasil.ToString().Trim() <> txtPassword.Text.Trim() Then
                        MsgBox("Password salah!")
                        txtPassword.Clear()
                        txtPassword.Focus()
                    Else
                        DialogResult = DialogResult.OK
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        DialogResult = DialogResult.Cancel
    End Sub


End Class