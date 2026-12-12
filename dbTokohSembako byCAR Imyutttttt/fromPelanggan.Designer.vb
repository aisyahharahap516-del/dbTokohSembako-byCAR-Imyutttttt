<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frompelanggan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.txtNotelepon = New System.Windows.Forms.TextBox()
        Me.txtNamaPelanggan = New System.Windows.Forms.TextBox()
        Me.txtIdpelanggan = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvPelanggan = New System.Windows.Forms.DataGridView()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pengguna = New System.Windows.Forms.Label()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.Transaksi = New System.Windows.Forms.GroupBox()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvPelanggan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Transaksi.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.Salmon
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.MistyRose
        Me.btnReset.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.refresh
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(1208, 143)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(133, 34)
        Me.btnReset.TabIndex = 38
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.Salmon
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSimpan.ForeColor = System.Drawing.Color.MistyRose
        Me.btnSimpan.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.floppy_disk_pen__1_
        Me.btnSimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSimpan.Location = New System.Drawing.Point(1203, 30)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(133, 34)
        Me.btnSimpan.TabIndex = 40
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.Salmon
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.MistyRose
        Me.btnUpdate.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.file_edit
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(1209, 85)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(133, 34)
        Me.btnUpdate.TabIndex = 39
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Salmon
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.MistyRose
        Me.btnDelete.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.trash
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(1203, 195)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(133, 34)
        Me.btnDelete.TabIndex = 37
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(212, 195)
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(385, 34)
        Me.txtAlamat.TabIndex = 1
        '
        'txtNotelepon
        '
        Me.txtNotelepon.Location = New System.Drawing.Point(212, 140)
        Me.txtNotelepon.Name = "txtNotelepon"
        Me.txtNotelepon.Size = New System.Drawing.Size(385, 34)
        Me.txtNotelepon.TabIndex = 1
        '
        'txtNamaPelanggan
        '
        Me.txtNamaPelanggan.Location = New System.Drawing.Point(212, 89)
        Me.txtNamaPelanggan.Name = "txtNamaPelanggan"
        Me.txtNamaPelanggan.Size = New System.Drawing.Size(385, 34)
        Me.txtNamaPelanggan.TabIndex = 1
        '
        'txtIdpelanggan
        '
        Me.txtIdpelanggan.Location = New System.Drawing.Point(212, 39)
        Me.txtIdpelanggan.Name = "txtIdpelanggan"
        Me.txtIdpelanggan.Size = New System.Drawing.Size(385, 34)
        Me.txtIdpelanggan.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.MistyRose
        Me.Label1.Location = New System.Drawing.Point(6, 195)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 28)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Alamat"
        '
        'dgvPelanggan
        '
        Me.dgvPelanggan.AllowUserToAddRows = False
        Me.dgvPelanggan.AllowUserToDeleteRows = False
        Me.dgvPelanggan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPelanggan.BackgroundColor = System.Drawing.Color.MistyRose
        Me.dgvPelanggan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPelanggan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        Me.dgvPelanggan.Location = New System.Drawing.Point(12, 379)
        Me.dgvPelanggan.MultiSelect = False
        Me.dgvPelanggan.Name = "dgvPelanggan"
        Me.dgvPelanggan.ReadOnly = True
        Me.dgvPelanggan.RowHeadersWidth = 62
        Me.dgvPelanggan.RowTemplate.Height = 28
        Me.dgvPelanggan.Size = New System.Drawing.Size(1328, 245)
        Me.dgvPelanggan.TabIndex = 34
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.MistyRose
        Me.Label4.Location = New System.Drawing.Point(1, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(100, 28)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "no telepon"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.MistyRose
        Me.Label3.Location = New System.Drawing.Point(1, 95)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(158, 28)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Nama Pelanggan"
        '
        'pengguna
        '
        Me.pengguna.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar
        Me.pengguna.AutoSize = True
        Me.pengguna.ForeColor = System.Drawing.Color.MistyRose
        Me.pengguna.Location = New System.Drawing.Point(0, 39)
        Me.pengguna.Name = "pengguna"
        Me.pengguna.Size = New System.Drawing.Size(121, 28)
        Me.pengguna.TabIndex = 0
        Me.pengguna.Text = "id pelanggan"
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.Salmon
        Me.btnRefresh.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.Color.MistyRose
        Me.btnRefresh.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.refresh
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(1202, 337)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(127, 36)
        Me.btnRefresh.TabIndex = 35
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'Transaksi
        '
        Me.Transaksi.BackColor = System.Drawing.Color.Salmon
        Me.Transaksi.Controls.Add(Me.txtAlamat)
        Me.Transaksi.Controls.Add(Me.txtNotelepon)
        Me.Transaksi.Controls.Add(Me.txtNamaPelanggan)
        Me.Transaksi.Controls.Add(Me.txtIdpelanggan)
        Me.Transaksi.Controls.Add(Me.Label1)
        Me.Transaksi.Controls.Add(Me.Label4)
        Me.Transaksi.Controls.Add(Me.Label3)
        Me.Transaksi.Controls.Add(Me.pengguna)
        Me.Transaksi.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Transaksi.Location = New System.Drawing.Point(12, 12)
        Me.Transaksi.Name = "Transaksi"
        Me.Transaksi.Size = New System.Drawing.Size(1166, 307)
        Me.Transaksi.TabIndex = 36
        Me.Transaksi.TabStop = False
        Me.Transaksi.Text = "transaksi"
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "Id pelanggan"
        Me.Column1.HeaderText = "Id pelanggan"
        Me.Column1.MinimumWidth = 8
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "Id pelanggan"
        Me.Column2.HeaderText = "Id pelanggan"
        Me.Column2.MinimumWidth = 8
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "No telepon"
        Me.Column3.HeaderText = "No telepon"
        Me.Column3.MinimumWidth = 8
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "Alammat"
        Me.Column4.HeaderText = "Alamat"
        Me.Column4.MinimumWidth = 8
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'fromPelanggan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1360, 636)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.dgvPelanggan)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.Transaksi)
        Me.Name = "fromPelanggan"
        Me.Text = "fromPelanggan"
        CType(Me.dgvPelanggan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Transaksi.ResumeLayout(False)
        Me.Transaksi.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnReset As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents txtNotelepon As TextBox
    Friend WithEvents txtNamaPelanggan As TextBox
    Friend WithEvents txtIdpelanggan As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvPelanggan As DataGridView
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents pengguna As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Transaksi As GroupBox
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
End Class
