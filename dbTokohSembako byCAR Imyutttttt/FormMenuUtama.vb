Public Class FormMenuUtama

    ' Fungsi untuk Menu dinamis
    Public Sub LoadForm(ByVal form As Form)

        pnlTengah.Controls.Clear()

        form.TopLevel = False
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill
        form.StartPosition = FormStartPosition.Manual
        form.Location = New Point(0, 0)

        pnlTengah.Controls.Add(form)
        form.Show()

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        LoadForm(New FormDashboard)
    End Sub

    Private Sub btnDataKategori_Click(sender As Object, e As EventArgs) Handles btnDataKategori.Click
        LoadForm(New FormDataKategori)
    End Sub

    Private Sub btnDataBarang_Click(sender As Object, e As EventArgs) Handles btnDataBarang.Click
        LoadForm(New FormBarang)
    End Sub

    Private Sub btnDataPelanggan_Click(sender As Object, e As EventArgs) Handles btnDataPelanggan.Click
        LoadForm(New frompelanggan)
    End Sub

    Private Sub btnTransaksi_Click(sender As Object, e As EventArgs) Handles btnTransaksi.Click
        LoadForm(New FormDetailTransaksi)
    End Sub

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs)
        ' LoadForm(New FormLaporan())
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        If MessageBox.Show("Yakin ingin keluar dari aplikasi?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub FormDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using login As New FormLoginBaru()
            If login.ShowDialog() <> DialogResult.OK Then
                Close()
                Return
            End If
        End Using

        LoadForm(New FormDashboard) ' TAMBAHAN: Dashboard langsung tampil setelah login
    End Sub

End Class