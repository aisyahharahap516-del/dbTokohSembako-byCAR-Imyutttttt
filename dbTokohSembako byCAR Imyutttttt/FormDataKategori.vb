Imports MySql.Data.MySqlClient

Public Class FormDataKategori

    ' --- KONEKSI (ditaruh di sini supaya tidak error lagi)
    Private Function GetConnection() As MySqlConnection
        Dim cs As New MySqlConnectionStringBuilder()
        cs.Server = "localhost"
        cs.UserID = "root"
        cs.Password = ""
        cs.Database = "db_tokoh_sembako"
        Return New MySqlConnection(cs.ConnectionString)
    End Function

    ' --- READ (Tampil Data Kategori)
    Private Sub loadData()
        Try
            Using db As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_kategori, nama_kategori, keterangan FROM tbl_kategori ORDER BY id_kategori ASC"
                Using adapter As New MySqlDataAdapter(query, db)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvDataKategori.DataSource = Nothing
                    dgvDataKategori.Columns.Clear()
                    dgvDataKategori.AutoGenerateColumns = True
                    dgvDataKategori.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub FormDataKategori_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
    End Sub

    ' --- CLEAR (Bersihkan form)
    Sub ResetForm()
        txtIdKategori.Clear()
        txtNamaKategori.Clear()
        txtKeterangan.Clear()
        txtIdKategori.Focus()
        txtIdKategori.ReadOnly = False
    End Sub

    ' --- CREATE (Simpan Data)
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtIdKategori.Text.Trim() = "" OrElse txtNamaKategori.Text.Trim() = "" Then
            MessageBox.Show("id_kategori dan nama_kategori wajib di isi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim cekQuery As String = "SELECT COUNT(*) FROM tbl_kategori WHERE id_kategori=@id_kategori"

                Using cekCmd As New MySqlCommand(cekQuery, conn)
                    cekCmd.Parameters.AddWithValue("@id_kategori", txtIdKategori.Text)
                    If Convert.ToInt32(cekCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show("ID kategori sudah ada. Gunakan ID lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                Dim query As String =
    "INSERT INTO tbl_kategori (id_kategori, nama_kategori, keterangan) " &
    "VALUES (@id_kategori, @nama_kategori, @keterangan)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kategori", txtIdKategori.Text)
                    cmd.Parameters.AddWithValue("@nama_kategori", txtNamaKategori.Text)
                    cmd.Parameters.AddWithValue("@keterangan", txtKeterangan.Text)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Kategori Berhasil Disimpan", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub dgvDataKategori_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDataKategori.CellClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvDataKategori.Rows(e.RowIndex)
        txtIdKategori.Text = row.Cells("id_kategori").Value.ToString()
        txtNamaKategori.Text = row.Cells("nama_kategori").Value.ToString()
        txtKeterangan.Text = row.Cells("keterangan").Value.ToString()
        txtIdKategori.ReadOnly = True
    End Sub

    ' --- UPDATE (Ubah Data)
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtIdKategori.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.", "pilih data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "UPDATE tbl_kategori SET nama_kategori = @nama_kategori, keterangan = @keterangan WHERE id_kategori = @id_kategori"
                Dim baris As Integer

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kategori", txtIdKategori.Text)
                    cmd.Parameters.AddWithValue("@nama_kategori", txtNamaKategori.Text)
                    cmd.Parameters.AddWithValue("@keterangan", txtKeterangan.Text)
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. pastikan id_kategori benar", "data tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Kategori Berhasil diubah.", "sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        If txtIdKategori.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.", "pilih data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Kategori " & txtIdKategori.Text & ": " & txtNamaKategori.Text & "? " & vbCrLf &
            "Semua barang dalam kategori ini juga akan terhapus." & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim baris As Integer = 0

                ' Hapus data barang terlebih dahulu
                Dim queryBarang As String = "DELETE FROM tbl_barang WHERE id_kategori = @id_kategori"
                Using cmd As New MySqlCommand(queryBarang, conn)
                    cmd.Parameters.AddWithValue("@id_kategori", txtIdKategori.Text)
                    cmd.ExecuteNonQuery()
                End Using

                ' Setelah itu hapus data kategori
                Dim query As String = "DELETE FROM tbl_kategori WHERE id_kategori = @id_kategori"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kategori", txtIdKategori.Text)
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Kategori Berhasil Dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data Tidak ditemukan. atau dihapus", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                loadData()
                ResetForm()
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' --- REFRESH
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        loadData()
    End Sub

End Class