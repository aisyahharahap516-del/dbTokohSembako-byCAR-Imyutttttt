Imports MySql.Data.MySqlClient

Public Class FormBarang

    ' --- KONEKSI
    Private Function GetConnection() As MySqlConnection
        Dim cs As New MySqlConnectionStringBuilder()
        cs.Server = "localhost"
        cs.UserID = "root"
        cs.Password = ""
        cs.Database = "db_tokoh_sembako"
        Return New MySqlConnection(cs.ConnectionString)
    End Function

    ' --- READ (Tampil Data Barang)
    Private Sub loadData()
        Try
            Using db As MySqlConnection = GetConnection()
                Dim query As String = "SELECT * FROM tbl_barang"
                Using adapter As New MySqlDataAdapter(query, db)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvBarang.DataSource = Nothing
                    dgvBarang.Columns.Clear()
                    dgvBarang.AutoGenerateColumns = True
                    dgvBarang.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub FormBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
    End Sub

    ' --- CLEAR (Bersihkan form)
    Sub ResetForm()
        txtIdBarang.Clear()
        txtKodeBarang.Clear()
        txtNamaBarang.Clear()
        txtIdKategori.Clear()
        txtSatuan.Clear()
        txtHargaJual.Clear()
        txtStok.Clear()
        txtIdBarang.Focus()
        txtIdBarang.ReadOnly = False
    End Sub

    ' --- CREATE (Simpan Data)
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtIdBarang.Text.Trim() = "" OrElse txtKodeBarang.Text.Trim() = "" OrElse txtNamaBarang.Text.Trim() = "" Then
            MessageBox.Show("id_barang, kode_barang, dan nama_barang wajib di isi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim cekQuery As String = "SELECT COUNT(*) FROM tbl_barang WHERE id_barang=@id_barang"

                Using cekCmd As New MySqlCommand(cekQuery, conn)
                    cekCmd.Parameters.AddWithValue("@id_barang", txtIdBarang.Text)
                    If Convert.ToInt32(cekCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show("ID barang sudah ada. Gunakan ID lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                Dim query As String =
                    "INSERT INTO tbl_barang (id_barang, kode_barang, nama_barang, id_kategori, satuan, harga_jual, stok) " &
                    "VALUES (@id_barang, @kode_barang, @nama_barang, @id_kategori, @satuan, @harga_jual, @stok)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_barang", txtIdBarang.Text)
                    cmd.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Text)
                    cmd.Parameters.AddWithValue("@nama_barang", txtNamaBarang.Text)
                    cmd.Parameters.AddWithValue("@id_kategori", txtIdKategori.Text)
                    cmd.Parameters.AddWithValue("@satuan", txtSatuan.Text)
                    cmd.Parameters.AddWithValue("@harga_jual", txtHargaJual.Text)
                    cmd.Parameters.AddWithValue("@stok", txtStok.Text)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Barang Berhasil Disimpan", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ResetForm()
                loadData()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Private Sub dgvBarang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBarang.CellClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvBarang.Rows(e.RowIndex)
        txtIdBarang.Text = row.Cells("id_barang").Value.ToString()
        txtKodeBarang.Text = row.Cells("kode_barang").Value.ToString()
        txtNamaBarang.Text = row.Cells("nama_barang").Value.ToString()
        txtIdKategori.Text = row.Cells("id_kategori").Value.ToString()
        txtSatuan.Text = row.Cells("satuan").Value.ToString()
        txtHargaJual.Text = row.Cells("harga_jual").Value.ToString()
        txtStok.Text = row.Cells("stok").Value.ToString()
        txtIdBarang.ReadOnly = True
    End Sub

    ' --- UPDATE (Ubah Data)
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtIdBarang.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.", "pilih data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "UPDATE tbl_barang SET kode_barang = @kode_barang, nama_barang = @nama_barang, id_kategori = @id_kategori, satuan = @satuan, harga_jual = @harga_jual, stok = @stok WHERE id_barang = @id_barang"
                Dim baris As Integer

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_barang", txtIdBarang.Text)
                    cmd.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Text)
                    cmd.Parameters.AddWithValue("@nama_barang", txtNamaBarang.Text)
                    cmd.Parameters.AddWithValue("@id_kategori", txtIdKategori.Text)
                    cmd.Parameters.AddWithValue("@satuan", txtSatuan.Text)
                    cmd.Parameters.AddWithValue("@harga_jual", txtHargaJual.Text)
                    cmd.Parameters.AddWithValue("@stok", txtStok.Text)
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. pastikan id_barang benar", "data tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Barang Berhasil diubah.", "sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                loadData()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.ToString())
        End Try
    End Sub

    ' --- DELETE (Hapus Data)
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtIdBarang.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.", "pilih data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Barang " & txtIdBarang.Text & ": " & txtNamaBarang.Text & "? " & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim baris As Integer = 0
                Dim query As String = "DELETE FROM tbl_barang WHERE id_barang = @id_barang"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_barang", txtIdBarang.Text)
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Barang Berhasil Dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data Tidak ditemukan. atau dihapus", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                loadData()
                ResetForm()
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Barang tidak bisa dihapus karena sudah dipakai di data transaksi.", "Gagal Hapus", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' --- REFRESH
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        loadData()
    End Sub

End Class