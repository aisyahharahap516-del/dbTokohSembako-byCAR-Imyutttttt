
Imports MySql.Data.MySqlClient

Public Class frompelanggan

    ' Koneksi ke database
    Private Function GetConnection() As MySqlConnection
        Return New MySqlConnection(
            "server=127.0.0.1;port=3306;database=db_tokoh_sembako;uid=root;pwd=;")
    End Function

    ' TAMPIL DATA PELANGGAN
    Private Sub loadData()
        Try
            Using conn As MySqlConnection = GetConnection()

                Dim query As String =
                    "SELECT id_pelanggan, nama_pelanggan, no_telepon, alamat " &
                    "FROM tbl_pelanggan ORDER BY id_pelanggan ASC"

                Using adapter As New MySqlDataAdapter(query, conn)

                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    dgvPelanggan.DataSource = Nothing
                    dgvPelanggan.DataSource = dt

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' PENGATURAN FORM
    Private Sub FormPelanggan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dgvPelanggan.AutoGenerateColumns = False
        dgvPelanggan.Columns.Clear()

        dgvPelanggan.Columns.Add("id_pelanggan", "Id Pelanggan")
        dgvPelanggan.Columns.Add("nama_pelanggan", "Nama Pelanggan")
        dgvPelanggan.Columns.Add("no_telepon", "No Telepon")
        dgvPelanggan.Columns.Add("alamat", "Alamat")

        For Each col As DataGridViewColumn In dgvPelanggan.Columns
            col.DataPropertyName = col.Name
        Next

        dgvPelanggan.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        dgvPelanggan.MultiSelect = False
        dgvPelanggan.ReadOnly = True
        dgvPelanggan.AllowUserToAddRows = False

        loadData()

    End Sub

    ' RESET FORM
    Private Sub ResetForm()

        txtIdpelanggan.Clear()
        txtNamaPelanggan.Clear()
        txtNotelepon.Clear()
        txtAlamat.Clear()

        txtIdpelanggan.ReadOnly = False
        txtIdpelanggan.Focus()

        dgvPelanggan.ClearSelection()

    End Sub

    ' SIMPAN DATA
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click

        If txtIdpelanggan.Text.Trim() = "" OrElse
           txtNamaPelanggan.Text.Trim() = "" OrElse
           txtNotelepon.Text.Trim() = "" OrElse
           txtAlamat.Text.Trim() = "" Then

            MessageBox.Show("Semua data wajib diisi.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "INSERT INTO tbl_pelanggan " &
                    "(id_pelanggan, nama_pelanggan, no_telepon, alamat) " &
                    "VALUES (@id, @nama, @telepon, @alamat)"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", txtIdpelanggan.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", txtNamaPelanggan.Text.Trim())
                    cmd.Parameters.AddWithValue("@telepon", txtNotelepon.Text.Trim())
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim())

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show("Data Pelanggan Berhasil Disimpan.",
                                "Sukses", MessageBoxButtons.OK,
                                MessageBoxIcon.Information)

            End Using

            ResetForm()
            loadData()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' UPDATE DATA
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtIdpelanggan.ReadOnly = False OrElse
           txtIdpelanggan.Text.Trim() = "" Then

            MessageBox.Show("Pilih dulu data pada tabel sebelum mengubah data.",
                            "Pilih Data", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        If txtNamaPelanggan.Text.Trim() = "" OrElse
           txtNotelepon.Text.Trim() = "" OrElse
           txtAlamat.Text.Trim() = "" Then

            MessageBox.Show("Semua data wajib diisi.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "UPDATE tbl_pelanggan SET " &
                    "nama_pelanggan = @nama, " &
                    "no_telepon = @telepon, " &
                    "alamat = @alamat " &
                    "WHERE id_pelanggan = @id"

                Dim baris As Integer

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@nama", txtNamaPelanggan.Text.Trim())
                    cmd.Parameters.AddWithValue("@telepon", txtNotelepon.Text.Trim())
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim())
                    cmd.Parameters.AddWithValue("@id", txtIdpelanggan.Text.Trim())

                    baris = cmd.ExecuteNonQuery()

                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Pelanggan Berhasil Diperbarui.",
                                    "Sukses", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan.", "Informasi",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning)
                End If

            End Using

            ResetForm()
            loadData()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' DELETE DATA
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If txtIdpelanggan.ReadOnly = False OrElse
           txtIdpelanggan.Text.Trim() = "" Then

            MessageBox.Show("Pilih dulu data pada tabel yang akan dihapus.",
                            "Pilih Data", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus data pelanggan " &
            txtIdpelanggan.Text & "?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "DELETE FROM tbl_pelanggan WHERE id_pelanggan = @id"

                Dim baris As Integer

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", txtIdpelanggan.Text.Trim())
                    baris = cmd.ExecuteNonQuery()

                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Pelanggan Berhasil Dihapus.",
                                    "Sukses", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan.", "Informasi",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning)
                End If

            End Using

            ResetForm()
            loadData()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' PILIH DATA DARI TABEL
    Private Sub dgvPelanggan_CellClick(sender As Object,
        e As DataGridViewCellEventArgs) Handles dgvPelanggan.CellClick

        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvPelanggan.Rows(e.RowIndex)

        txtIdpelanggan.Text =
            Convert.ToString(row.Cells("id_pelanggan").Value)

        txtNamaPelanggan.Text =
            Convert.ToString(row.Cells("nama_pelanggan").Value)

        txtNotelepon.Text =
            Convert.ToString(row.Cells("no_telepon").Value)

        txtAlamat.Text =
            Convert.ToString(row.Cells("alamat").Value)

        txtIdpelanggan.ReadOnly = True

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
