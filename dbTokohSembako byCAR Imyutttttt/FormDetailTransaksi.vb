
Imports MySql.Data.MySqlClient

Public Class FormDetailTransaksi

    Private selectedIdDetail As String = ""

    ' Koneksi database
    Private Function GetConnection() As MySqlConnection
        Return New MySqlConnection(
            "server=127.0.0.1;port=3306;database=db_tokoh_sembako;uid=root;pwd=;")
    End Function

    ' Membuat ID detail transaksi otomatis
    Private Function GenerateIdDetail() As String
        Dim nomor As Integer = 1

        Using conn As MySqlConnection = GetConnection()
            conn.Open()

            Dim query As String =
                "SELECT id_detail FROM tbl_detail_transaksi " &
                "ORDER BY id_detail DESC LIMIT 1"

            Using cmd As New MySqlCommand(query, conn)
                Dim hasil As Object = cmd.ExecuteScalar()

                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then
                    Dim idTerakhir As String = hasil.ToString()
                    Dim angka As Integer

                    If idTerakhir.StartsWith("DT") AndAlso
                        Integer.TryParse(idTerakhir.Substring(2), angka) Then
                        nomor = angka + 1
                    End If
                End If
            End Using
        End Using

        Return "DT" & nomor.ToString("000")
    End Function

    ' Menghitung subtotal
    Private Sub HitungSubtotal()
        Dim jumlah As Decimal
        Dim harga As Decimal

        If Decimal.TryParse(txtJumlah.Text, jumlah) AndAlso
           Decimal.TryParse(txtHarga.Text, harga) Then

            txtSubtotal.Text = (jumlah * harga).ToString("0.##")
        Else
            txtSubtotal.Clear()
        End If
    End Sub

    Private Sub txtJumlah_TextChanged(sender As Object, e As EventArgs) Handles txtJumlah.TextChanged
        HitungSubtotal()
    End Sub

    Private Sub txtHarga_TextChanged(sender As Object, e As EventArgs) Handles txtHarga.TextChanged
        HitungSubtotal()
    End Sub

    ' Menampilkan data
    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()

                Dim query As String =
                    "SELECT id_detail, id_transaksi, id_barang, jumlah, harga, subtotal " &
                    "FROM tbl_detail_transaksi ORDER BY id_detail ASC"

                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    ' Menghilangkan kolom yang dobel
                    dgvDetailTransaksi.DataSource = Nothing
                    dgvDetailTransaksi.Columns.Clear()
                    dgvDetailTransaksi.AutoGenerateColumns = True

                    ' Menampilkan data
                    dgvDetailTransaksi.DataSource = dt

                    dgvDetailTransaksi.AutoSizeColumnsMode =
    DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message)
        End Try
    End Sub

    ' Mengosongkan form
    Private Sub ResetForm()
        txtIdDetail.Text = GenerateIdDetail()
        txtIdTransaksi.Clear()
        txtIdBarang.Clear()
        txtJumlah.Clear()
        txtHarga.Clear()
        txtSubtotal.Clear()

        selectedIdDetail = ""

        txtIdDetail.ReadOnly = True
        txtSubtotal.ReadOnly = True

        txtIdTransaksi.Focus()
    End Sub

    ' Validasi input
    Private Function ValidasiForm() As Boolean

        If txtIdTransaksi.Text.Trim() = "" Then
            MessageBox.Show("ID Transaksi harus diisi.")
            txtIdTransaksi.Focus()
            Return False
        End If

        If txtIdBarang.Text.Trim() = "" Then
            MessageBox.Show("ID Barang harus diisi.")
            txtIdBarang.Focus()
            Return False
        End If

        Dim jumlah As Decimal
        If Not Decimal.TryParse(txtJumlah.Text, jumlah) OrElse jumlah <= 0 Then
            MessageBox.Show("Jumlah harus diisi dengan angka lebih dari 0.")
            txtJumlah.Focus()
            Return False
        End If

        Dim harga As Decimal
        If Not Decimal.TryParse(txtHarga.Text, harga) OrElse harga < 0 Then
            MessageBox.Show("Harga harus diisi dengan angka yang benar.")
            txtHarga.Focus()
            Return False
        End If

        Return True
    End Function

    ' Saat form dibuka
    Private Sub FormDetailTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtIdDetail.ReadOnly = True
        txtSubtotal.ReadOnly = True

        LoadData()
        ResetForm()
    End Sub

    ' Tombol Simpan
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click

        If Not ValidasiForm() Then Exit Sub

        Try
            HitungSubtotal()

            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "INSERT INTO detail_transaksi " &
                    "(id_detail, id_transaksi, id_barang, jumlah, harga, subtotal) " &
                    "VALUES (@id_detail, @id_transaksi, @id_barang, @jumlah, @harga, @subtotal)"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id_detail", txtIdDetail.Text)
                    cmd.Parameters.AddWithValue("@id_transaksi", txtIdTransaksi.Text)
                    cmd.Parameters.AddWithValue("@id_barang", txtIdBarang.Text)
                    cmd.Parameters.AddWithValue("@jumlah", Convert.ToDecimal(txtJumlah.Text))
                    cmd.Parameters.AddWithValue("@harga", Convert.ToDecimal(txtHarga.Text))
                    cmd.Parameters.AddWithValue("@subtotal", Convert.ToDecimal(txtSubtotal.Text))

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data detail transaksi berhasil disimpan.",
                            "Sukses", MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            LoadData()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message)
        End Try

    End Sub

    ' Memilih data pada DataGridView
    Private Sub dgvDetailTransaksi_CellClick(
        sender As Object, e As DataGridViewCellEventArgs
    ) Handles dgvDetailTransaksi.CellClick

        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvDetailTransaksi.Rows(e.RowIndex)

        selectedIdDetail = row.Cells("id_detail").Value.ToString()

        txtIdDetail.Text = selectedIdDetail
        txtIdTransaksi.Text = row.Cells("id_transaksi").Value.ToString()
        txtIdBarang.Text = row.Cells("id_barang").Value.ToString()
        txtJumlah.Text = row.Cells("jumlah").Value.ToString()
        txtHarga.Text = row.Cells("harga").Value.ToString()
        txtSubtotal.Text = row.Cells("subtotal").Value.ToString()

    End Sub

    ' Tombol Update
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If selectedIdDetail = "" Then
            MessageBox.Show("Pilih data yang ingin diubah terlebih dahulu.")
            Return
        End If

        If Not ValidasiForm() Then Return

        Try
            HitungSubtotal()

            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "UPDATE detail_transaksi SET " &
                    "id_transaksi=@id_transaksi, " &
                    "id_barang=@id_barang, " &
                    "jumlah=@jumlah, " &
                    "harga=@harga, " &
                    "subtotal=@subtotal " &
                    "WHERE id_detail=@id_detail"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id_detail", selectedIdDetail)
                    cmd.Parameters.AddWithValue("@id_transaksi", txtIdTransaksi.Text)
                    cmd.Parameters.AddWithValue("@id_barang", txtIdBarang.Text)
                    cmd.Parameters.AddWithValue("@jumlah", Convert.ToDecimal(txtJumlah.Text))
                    cmd.Parameters.AddWithValue("@harga", Convert.ToDecimal(txtHarga.Text))
                    cmd.Parameters.AddWithValue("@subtotal", Convert.ToDecimal(txtSubtotal.Text))

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data berhasil diubah.",
                            "Sukses", MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            LoadData()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data: " & ex.Message)
        End Try

    End Sub

    ' Tombol Reset
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    ' Tombol Delete
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If selectedIdDetail = "" Then
            MessageBox.Show("Pilih data yang ingin dihapus terlebih dahulu.")
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus data ini?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "DELETE FROM detail_transaksi WHERE id_detail=@id_detail"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_detail", selectedIdDetail)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data berhasil dihapus.",
                            "Sukses", MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            LoadData()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data: " & ex.Message)
        End Try

    End Sub

    ' Tombol Refresh
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        LoadData()
        ResetForm()
    End Sub

    ' Tombol BAYAR
    Private Sub btnBayar_Click(sender As Object, e As EventArgs) Handles btnBayar.Click

        If txtIdTransaksi.Text.Trim() = "" Then
            MessageBox.Show("Pilih atau isi ID Transaksi terlebih dahulu.")
            Return
        End If

        Dim f As New FormPembayaran()
        f.IdTransaksiDipilih = txtIdTransaksi.Text.Trim()
        f.ShowDialog()

    End Sub

End Class
