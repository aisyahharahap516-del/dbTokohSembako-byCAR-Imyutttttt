<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPengguna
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
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.dgvPengguna = New System.Windows.Forms.DataGridView()
        Me.txtJabatan = New System.Windows.Forms.TextBox()
        Me.txtKatasandi = New System.Windows.Forms.TextBox()
        Me.txtNamaakun = New System.Windows.Forms.TextBox()
        Me.txtNamalengkap = New System.Windows.Forms.TextBox()
        Me.txtIdPenguna = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pengguna = New System.Windows.Forms.Label()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.Transaksi = New System.Windows.Forms.GroupBox()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvPengguna, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Transaksi.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.Salmon
        Me.btnRefresh.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.Color.MistyRose
        Me.btnRefresh.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.refresh
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(1234, 351)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(127, 36)
        Me.btnRefresh.TabIndex = 28
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'dgvPengguna
        '
        Me.dgvPengguna.AllowUserToAddRows = False
        Me.dgvPengguna.AllowUserToDeleteRows = False
        Me.dgvPengguna.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPengguna.BackgroundColor = System.Drawing.Color.MistyRose
        Me.dgvPengguna.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPengguna.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5})
        Me.dgvPengguna.Location = New System.Drawing.Point(11, 391)
        Me.dgvPengguna.MultiSelect = False
        Me.dgvPengguna.Name = "dgvPengguna"
        Me.dgvPengguna.ReadOnly = True
        Me.dgvPengguna.RowHeadersWidth = 62
        Me.dgvPengguna.RowTemplate.Height = 28
        Me.dgvPengguna.Size = New System.Drawing.Size(1362, 262)
        Me.dgvPengguna.TabIndex = 27
        '
        'txtJabatan
        '
        Me.txtJabatan.Location = New System.Drawing.Point(212, 245)
        Me.txtJabatan.Name = "txtJabatan"
        Me.txtJabatan.Size = New System.Drawing.Size(385, 34)
        Me.txtJabatan.TabIndex = 1
        '
        'txtKatasandi
        '
        Me.txtKatasandi.Location = New System.Drawing.Point(212, 195)
        Me.txtKatasandi.Name = "txtKatasandi"
        Me.txtKatasandi.Size = New System.Drawing.Size(385, 34)
        Me.txtKatasandi.TabIndex = 1
        '
        'txtNamaakun
        '
        Me.txtNamaakun.Location = New System.Drawing.Point(212, 140)
        Me.txtNamaakun.Name = "txtNamaakun"
        Me.txtNamaakun.Size = New System.Drawing.Size(385, 34)
        Me.txtNamaakun.TabIndex = 1
        '
        'txtNamalengkap
        '
        Me.txtNamalengkap.Location = New System.Drawing.Point(212, 89)
        Me.txtNamalengkap.Name = "txtNamalengkap"
        Me.txtNamalengkap.Size = New System.Drawing.Size(385, 34)
        Me.txtNamalengkap.TabIndex = 1
        '
        'txtIdPenguna
        '
        Me.txtIdPenguna.Location = New System.Drawing.Point(212, 39)
        Me.txtIdPenguna.Name = "txtIdPenguna"
        Me.txtIdPenguna.Size = New System.Drawing.Size(385, 34)
        Me.txtIdPenguna.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.MistyRose
        Me.Label5.Location = New System.Drawing.Point(6, 251)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 28)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Jabatan"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.MistyRose
        Me.Label1.Location = New System.Drawing.Point(6, 195)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(110, 28)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Kata Sandi"
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.Salmon
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.MistyRose
        Me.btnReset.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.refresh
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(1200, 184)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(133, 34)
        Me.btnReset.TabIndex = 31
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.MistyRose
        Me.Label4.Location = New System.Drawing.Point(1, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(117, 28)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Nama Akun"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.MistyRose
        Me.Label3.Location = New System.Drawing.Point(1, 95)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(144, 28)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Nama Lengkap"
        '
        'pengguna
        '
        Me.pengguna.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar
        Me.pengguna.AutoSize = True
        Me.pengguna.ForeColor = System.Drawing.Color.MistyRose
        Me.pengguna.Location = New System.Drawing.Point(0, 39)
        Me.pengguna.Name = "pengguna"
        Me.pengguna.Size = New System.Drawing.Size(118, 28)
        Me.pengguna.TabIndex = 0
        Me.pengguna.Text = "id Pengguna"
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.Salmon
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSimpan.ForeColor = System.Drawing.Color.MistyRose
        Me.btnSimpan.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.floppy_disk_pen__1_
        Me.btnSimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSimpan.Location = New System.Drawing.Point(1200, 71)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(133, 34)
        Me.btnSimpan.TabIndex = 33
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'Transaksi
        '
        Me.Transaksi.BackColor = System.Drawing.Color.Salmon
        Me.Transaksi.Controls.Add(Me.txtJabatan)
        Me.Transaksi.Controls.Add(Me.txtKatasandi)
        Me.Transaksi.Controls.Add(Me.txtNamaakun)
        Me.Transaksi.Controls.Add(Me.txtNamalengkap)
        Me.Transaksi.Controls.Add(Me.txtIdPenguna)
        Me.Transaksi.Controls.Add(Me.Label5)
        Me.Transaksi.Controls.Add(Me.Label1)
        Me.Transaksi.Controls.Add(Me.Label4)
        Me.Transaksi.Controls.Add(Me.Label3)
        Me.Transaksi.Controls.Add(Me.pengguna)
        Me.Transaksi.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Transaksi.Location = New System.Drawing.Point(11, 47)
        Me.Transaksi.Name = "Transaksi"
        Me.Transaksi.Size = New System.Drawing.Size(1166, 307)
        Me.Transaksi.TabIndex = 29
        Me.Transaksi.TabStop = False
        Me.Transaksi.Text = "Pengguna"
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.Salmon
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.MistyRose
        Me.btnUpdate.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.file_edit
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(1200, 126)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(133, 34)
        Me.btnUpdate.TabIndex = 32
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
        Me.btnDelete.Location = New System.Drawing.Point(1200, 236)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(133, 34)
        Me.btnDelete.TabIndex = 30
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "Id Pengguna"
        Me.Column1.HeaderText = "Id Pengguna"
        Me.Column1.MinimumWidth = 8
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "Nama Lengkap"
        Me.Column2.HeaderText = "Nama Lengkap"
        Me.Column2.MinimumWidth = 8
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "Nama Akun"
        Me.Column3.HeaderText = "Nama Akun"
        Me.Column3.MinimumWidth = 8
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "Kata Sandi"
        Me.Column4.HeaderText = "Kata Sandi"
        Me.Column4.MinimumWidth = 8
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "Jabatan"
        Me.Column5.HeaderText = "Jabatan"
        Me.Column5.MinimumWidth = 8
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'FormPengguna
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1384, 700)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.dgvPengguna)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.Transaksi)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Name = "FormPengguna"
        Me.Text = "FormPengguna"
        CType(Me.dgvPengguna, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Transaksi.ResumeLayout(False)
        Me.Transaksi.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvPengguna As DataGridView
    Friend WithEvents txtJabatan As TextBox
    Friend WithEvents txtKatasandi As TextBox
    Friend WithEvents txtNamaakun As TextBox
    Friend WithEvents txtNamalengkap As TextBox
    Friend WithEvents txtIdPenguna As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnReset As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents pengguna As Label
    Friend WithEvents btnSimpan As Button
    Friend WithEvents Transaksi As GroupBox
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
End Class
