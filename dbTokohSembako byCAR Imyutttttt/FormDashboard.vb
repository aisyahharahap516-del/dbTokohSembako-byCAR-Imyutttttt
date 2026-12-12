Imports MySql.Data.MySqlClient

Public Class FormDashboard

    ' Sesuaikan jika nama database/password berbeda
    Private Const KONEKSI As String =
        "server=localhost;user id=root;password=;database=db_tokoh_sembako"

    ' Menampilkan jumlah data ke label
    Private Sub TampilJumlah(query As String, lbl As Label)
        Try
            Using conn As New MySqlConnection(KONEKSI)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    lbl.Text = Convert.ToString(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' Menampilkan transaksi terbaru
    Private Sub LoadData()
        Try
            Using conn As New MySqlConnection(KONEKSI)
                Dim query As String =
                    "SELECT t.tanggal_transaksi AS 'Tanggal Transaksi', " &
                    "p.nama_pelanggan AS 'Nama Pelanggan', " &
                    "t.total_harga AS 'Total Harga', " &
                    "t.uang_bayar AS 'Uang Bayar', " &
                    "t.kembalian AS 'Kembalian' " &
                    "FROM tbl_transaksi t " &
                    "LEFT JOIN tbl_pelanggan p ON t.id_pelanggan = p.id_pelanggan " &
                    "ORDER BY t.tanggal_transaksi DESC, t.id_transaksi DESC " &
                    "LIMIT 10"

                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    dgvTransaksi.DataSource = Nothing
                    dgvTransaksi.Columns.Clear()
                    dgvTransaksi.AutoGenerateColumns = True
                    dgvTransaksi.DataSource = dt
                    dgvTransaksi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    dgvTransaksi.ReadOnly = True
                    dgvTransaksi.AllowUserToAddRows = False
                    dgvTransaksi.RowHeadersVisible = False
                End Using
                Return ' TAMBAHAN: mencegah LoadData memanggil dirinya terus-menerus
                LoadData()
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    ' TAMBAHAN: memunculkan data di DataGridView saat form dibuka
    Private Sub FormDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

End Class