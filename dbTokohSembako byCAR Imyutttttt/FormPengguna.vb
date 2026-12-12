
Imports MySql.Data.MySqlClient

Public Class FormPengguna

    ' Koneksi ke database
    Private Function GetConnection() As MySqlConnection
        Return New MySqlConnection("server=127.0.0.1;port=3306;database=db_tokoh_sembako;uid=root;pwd=;")
    End Function

    ' Tampil Data Pengguna
    Private Sub loadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String =
                    "SELECT id_pengguna, nama_lengkap, nama_akun, kata_sandi, jabatan " &
                    "FROM tbl_pengguna ORDER BY id_pengguna ASC"

                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    dgvPengguna.DataSource = Nothing
                    dgvPengguna.DataSource = dt
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Pengaturan Form
    Private Sub FormPengguna_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dgvPengguna.AutoGenerateColumns = False
        dgvPengguna.Columns.Clear()

        dgvPengguna.Columns.Add("id_pengguna", "Id Pengguna")
        dgvPengguna.Columns.Add("nama_lengkap", "Nama Lengkap")
        dgvPengguna.Columns.Add("nama_akun", "Nama Akun")
        dgvPengguna.Columns.Add("kata_sandi", "Kata Sandi")
        dgvPengguna.Columns.Add("jabatan", "Jabatan")

        For Each col As DataGridViewColumn In dgvPengguna.Columns
            col.DataPropertyName = col.Name
        Next

        dgvPengguna.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPengguna.MultiSelect = False
        dgvPengguna.ReadOnly = True

        loadData()

    End Sub

    ' Reset Form
    Sub ResetForm()
        txtIdPenguna.Clear()
        txtNamalengkap.Clear()
        txtNamaakun.Clear()
        txtKatasandi.Clear()
        txtJabatan.Clear()

        txtIdPenguna.ReadOnly = False
        txtIdPenguna.Focus()

        dgvPengguna.ClearSelection()
    End Sub

    ' CREATE (Simpan Data)
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click

        If txtIdPenguna.Text.Trim() = "" OrElse
           txtNamalengkap.Text.Trim() = "" OrElse
           txtNamaakun.Text.Trim() = "" OrElse
           txtKatasandi.Text.Trim() = "" OrElse
           txtJabatan.Text.Trim() = "" Then

            MessageBox.Show("Semua data wajib diisi.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "INSERT INTO tbl_pengguna " &
                    "(id_pengguna, nama_lengkap, nama_akun, kata_sandi, jabatan) " &
                    "VALUES (@id, @nama, @akun, @sandi, @jabatan)"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", txtIdPenguna.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", txtNamalengkap.Text.Trim())
                    cmd.Parameters.AddWithValue("@akun", txtNamaakun.Text.Trim())
                    cmd.Parameters.AddWithValue("@sandi", txtKatasandi.Text)
                    cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text.Trim())

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show("Data Pengguna Berhasil Disimpan.", "Sukses",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)

                ResetForm()
                loadData()

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' UPDATE (Ubah Data)
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtIdPenguna.ReadOnly = False OrElse
           txtIdPenguna.Text.Trim() = "" Then

            MessageBox.Show("Pilih dulu data pada tabel sebelum mengubah data.",
                            "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtNamalengkap.Text.Trim() = "" OrElse
           txtNamaakun.Text.Trim() = "" OrElse
           txtKatasandi.Text.Trim() = "" OrElse
           txtJabatan.Text.Trim() = "" Then

            MessageBox.Show("Semua data wajib diisi.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "UPDATE tbl_pengguna SET " &
                    "nama_lengkap = @nama, " &
                    "nama_akun = @akun, " &
                    "kata_sandi = @sandi, " &
                    "jabatan = @jabatan " &
                    "WHERE id_pengguna = @id"

                Dim baris As Integer

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@nama", txtNamalengkap.Text.Trim())
                    cmd.Parameters.AddWithValue("@akun", txtNamaakun.Text.Trim())
                    cmd.Parameters.AddWithValue("@sandi", txtKatasandi.Text)
                    cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text.Trim())
                    cmd.Parameters.AddWithValue("@id", txtIdPenguna.Text.Trim())

                    baris = cmd.ExecuteNonQuery()

                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Pengguna Berhasil Diperbarui.", "Sukses",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan.", "Informasi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                ResetForm()
                loadData()

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' DELETE (Hapus Data)
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If txtIdPenguna.ReadOnly = False OrElse
           txtIdPenguna.Text.Trim() = "" Then

            MessageBox.Show("Pilih dulu data pada tabel yang akan dihapus.",
                            "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus data pengguna " &
            txtIdPenguna.Text & "?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "DELETE FROM tbl_pengguna WHERE id_pengguna = @id"

                Dim baris As Integer

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", txtIdPenguna.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Pengguna Berhasil Dihapus.", "Sukses",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan.", "Informasi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                ResetForm()
                loadData()

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' Pilih Data dari DataGridView
    Private Sub dgvPengguna_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPengguna.CellClick

        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvPengguna.Rows(e.RowIndex)

        txtIdPenguna.Text = row.Cells("id_pengguna").Value.ToString()
        txtNamalengkap.Text = row.Cells("nama_lengkap").Value.ToString()
        txtNamaakun.Text = row.Cells("nama_akun").Value.ToString()
        txtKatasandi.Text = row.Cells("kata_sandi").Value.ToString()
        txtJabatan.Text = row.Cells("jabatan").Value.ToString()

        txtIdPenguna.ReadOnly = True

    End Sub

    ' RESET
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    ' REFRESH
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        ResetForm()
        loadData()
    End Sub

End Class
