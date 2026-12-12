Public Class formTesKoneksi

    Private Sub btnTesKoneksi1_Click(sender As Object, e As EventArgs) Handles btnTesKoneksi.Click

        Try
            BukaKoneksi()

            lblHasil.Text = "Koneksi Berhasil!"

            TutupKoneksi()

        Catch ex As Exception

            lblHasil.Text = "Koneksi Gagal: " & ex.Message

        End Try

    End Sub

End Class