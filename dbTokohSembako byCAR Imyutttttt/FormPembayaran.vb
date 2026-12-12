
Imports MySql.Data.MySqlClient

Public Class Formpembayaran
    Private Function GetConnection() As MySqlConnection
        Return New MySqlConnection(
            "server=127.0.0.1;port=3306;database=db_tokoh_sembako;uid=root;pwd=;")
    End Function

    Public Property IdTransaksiDipilih As String = ""

    Private metodeTerpilih As String = ""

    ' =====================================
    ' LOAD DATA PEMBAYARAN
    ' =====================================
    Private Sub loadData()

        Try
            Using conn As MySqlConnection = GetConnection()

                Dim query As String =
                    "SELECT id_pembayaran, id_transaksi, total_bayar, " &
                    "metode_pembayaran, status FROM tbl_pembayaran " &
                    "ORDER BY id_pembayaran ASC"

                Using adapter As New MySqlDataAdapter(query, conn)

                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    ' Menghilangkan kolom yang dobel
                    dgvPembayaran.DataSource = Nothing
                    dgvPembayaran.Columns.Clear()
                    dgvPembayaran.AutoGenerateColumns = True

                    dgvPembayaran.DataSource = dt

                End Using

            End Using

            dgvPembayaran.Columns("id_pembayaran").HeaderText = "Id Pembayaran"
            dgvPembayaran.Columns("id_transaksi").HeaderText = "Id Transaksi"
            dgvPembayaran.Columns("total_bayar").HeaderText = "Total Bayar"
            dgvPembayaran.Columns("metode_pembayaran").HeaderText = "Metode Pembayaran"
            dgvPembayaran.Columns("status").HeaderText = "Status"

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message)
        End Try

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub pembayaran_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        dgvPembayaran.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        dgvPembayaran.ReadOnly = True
        dgvPembayaran.AllowUserToAddRows = False
        dgvPembayaran.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        txtIdpembayaran.ReadOnly = True
        txtTotalbayar.ReadOnly = True

        ' Event tombol metode pembayaran
        AddHandler btnQris.Click, AddressOf Metode_Click
        AddHandler btnDana.Click, AddressOf Metode_Click
        AddHandler btnGopay.Click, AddressOf Metode_Click
        AddHandler btnOvo.Click, AddressOf Metode_Click
        AddHandler btnTunai.Click, AddressOf Metode_Click
        AddHandler btnTransfer.Click, AddressOf Metode_Click

        loadData()
        resetform()

        If IdTransaksiDipilih <> "" Then
            TampilkanPembayaran(IdTransaksiDipilih)
        End If

    End Sub

    ' =====================================
    ' MEMILIH METODE PEMBAYARAN
    ' =====================================
    Private Sub Metode_Click(
        sender As Object,
        e As EventArgs
    )

        Dim btn As Button = DirectCast(sender, Button)

        Select Case btn.Name

            Case "btnQris"
                metodeTerpilih = "QRIS"

            Case "btnDana"
                metodeTerpilih = "DANA"

            Case "btnGopay"
                metodeTerpilih = "GOPAY"

            Case "btnOvo"
                metodeTerpilih = "OVO"

            Case "btnTunai"
                metodeTerpilih = "TUNAI"

            Case "btnTransfer"
                metodeTerpilih = "TRANSFER BANK"

        End Select

        MessageBox.Show(
            "Metode pembayaran dipilih: " & metodeTerpilih,
            "Metode Pembayaran",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

    ' =====================================
    ' MENAMPILKAN DATA TRANSAKSI
    ' =====================================
    Private Sub TampilkanPembayaran(idTransaksi As String)

        Try
            Using conn As MySqlConnection = GetConnection()

                conn.Open()

                ' Cek pembayaran sebelumnya
                Dim queryCek As String =
                    "SELECT id_pembayaran, total_bayar, " &
                    "metode_pembayaran FROM tbl_pembayaran " &
                    "WHERE id_transaksi=@id LIMIT 1"

                Using cmd As New MySqlCommand(queryCek, conn)

                    cmd.Parameters.AddWithValue("@id", idTransaksi)

                    Using rd As MySqlDataReader = cmd.ExecuteReader()

                        If rd.Read() Then

                            txtIdpembayaran.Text =
                                rd("id_pembayaran").ToString()

                            txtIdtransaksi.Text = idTransaksi

                            txtTotalbayar.Text =
                                Convert.ToDecimal(
                                    rd("total_bayar")
                                ).ToString("0")

                            metodeTerpilih =
                                rd("metode_pembayaran").ToString()

                            txtIdpembayaran.ReadOnly = True

                            Return

                        End If

                    End Using

                End Using

                ' Mengambil total dari tabel transaksi
                Dim queryTotal As String =
                    "SELECT COALESCE(total_bayar,0) " &
                    "FROM tbl_detail_transaksi WHERE id_transaksi=@id"

                Using cmd As New MySqlCommand(queryTotal, conn)

                    cmd.Parameters.AddWithValue("@id", idTransaksi)

                    Dim hasil As Object = cmd.ExecuteScalar()

                    If hasil Is Nothing OrElse IsDBNull(hasil) Then

                        MessageBox.Show("Data transaksi tidak ditemukan!")
                        Return

                    End If

                    txtTotalbayar.Text =
                        Convert.ToDecimal(hasil).ToString("0")

                End Using

                txtIdtransaksi.Text = idTransaksi

                ' Membuat ID pembayaran
                If idTransaksi.Length > 2 Then

                    txtIdpembayaran.Text =
                        "BY" & idTransaksi.Substring(2)

                End If

                txtIdpembayaran.ReadOnly = True

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan transaksi: " & ex.Message
            )

        End Try

    End Sub

    ' =====================================
    ' RESET FORM
    ' =====================================
    Private Sub resetform()

        txtIdpembayaran.Clear()
        txtIdtransaksi.Clear()
        txtTotalbayar.Clear()

        metodeTerpilih = ""

        dgvPembayaran.ClearSelection()

    End Sub

    ' =====================================
    ' TOMBOL BAYAR
    ' =====================================
    Private Sub btnBayar_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBayar.Click

        If txtIdtransaksi.Text.Trim() = "" Then

            MessageBox.Show("Silakan pilih transaksi terlebih dahulu!")
            Exit Sub

        End If

        If metodeTerpilih = "" Then

            MessageBox.Show(
                "Silakan pilih metode pembayaran terlebih dahulu!"
            )

            Exit Sub

        End If

        If txtIdpembayaran.Text.Trim() = "" OrElse
           txtTotalbayar.Text.Trim() = "" Then

            MessageBox.Show("Data pembayaran belum lengkap!")
            Exit Sub

        End If

        Try

            Using conn As MySqlConnection = GetConnection()

                conn.Open()

                ' Cek apakah pembayaran sudah tersedia
                Dim queryUpdate As String =
                    "UPDATE tbl_pembayaran SET " &
                    "metode_pembayaran=@metode, " &
                    "status='Lunas' " &
                    "WHERE id_pembayaran=@id " &
                    "AND id_transaksi=@transaksi"

                Dim hasil As Integer

                Using cmd As New MySqlCommand(queryUpdate, conn)

                    cmd.Parameters.AddWithValue(
                        "@metode", metodeTerpilih)

                    cmd.Parameters.AddWithValue(
                        "@id", txtIdpembayaran.Text.Trim())

                    cmd.Parameters.AddWithValue(
                        "@transaksi", txtIdtransaksi.Text.Trim())

                    hasil = cmd.ExecuteNonQuery()

                End Using

                ' Jika belum ada, masukkan data pembayaran
                If hasil = 0 Then

                    Dim queryInsert As String =
                        "INSERT INTO tbl_pembayaran " &
                        "(id_pembayaran, id_transaksi, total_bayar, " &
                        "metode_pembayaran, status) " &
                        "VALUES (@id, @transaksi, @total, @metode, 'Lunas')"

                    Using cmd As New MySqlCommand(queryInsert, conn)

                        cmd.Parameters.AddWithValue(
                            "@id", txtIdpembayaran.Text.Trim())

                        cmd.Parameters.AddWithValue(
                            "@transaksi", txtIdtransaksi.Text.Trim())

                        cmd.Parameters.AddWithValue(
                            "@total",
                            Convert.ToDecimal(txtTotalbayar.Text))

                        cmd.Parameters.AddWithValue(
                            "@metode", metodeTerpilih)

                        cmd.ExecuteNonQuery()

                    End Using

                End If

            End Using

            MessageBox.Show(
                "Pembayaran berhasil!" & vbCrLf & vbCrLf &
                "ID Pembayaran : " & txtIdpembayaran.Text & vbCrLf &
                "ID Transaksi : " & txtIdtransaksi.Text & vbCrLf &
                "Total Bayar : " & txtTotalbayar.Text & vbCrLf &
                "Metode : " & metodeTerpilih & vbCrLf &
                "Status : Lunas",
                "Pembayaran Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            loadData()
            resetform()

        Catch ex As Exception

            MessageBox.Show(
                "Pembayaran gagal: " & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' =====================================
    ' TOMBOL RESET
    ' =====================================
    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        resetform()

    End Sub

    ' =====================================
    ' KLIK DATA GRID VIEW
    ' =====================================
    Private Sub dgvPembayaran_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvPembayaran.CellClick

        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvPembayaran.Rows(e.RowIndex)

        txtIdpembayaran.Text =
            row.Cells("id_pembayaran").Value.ToString()

        txtIdtransaksi.Text =
            row.Cells("id_transaksi").Value.ToString()

        txtTotalbayar.Text =
            row.Cells("total_bayar").Value.ToString()

        metodeTerpilih =
            row.Cells("metode_pembayaran").Value.ToString()

        txtIdpembayaran.ReadOnly = True

    End Sub

End Class
