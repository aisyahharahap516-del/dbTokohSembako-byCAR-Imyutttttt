<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Formpembayaran
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnQris = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnGopay = New System.Windows.Forms.Button()
        Me.btnDana = New System.Windows.Forms.Button()
        Me.btnOvo = New System.Windows.Forms.Button()
        Me.btnTunai = New System.Windows.Forms.Button()
        Me.btnBayar = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dgvPembayaran = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnTransfer = New System.Windows.Forms.Button()
        Me.txtIdpembayaran = New System.Windows.Forms.TextBox()
        Me.txtTotalbayar = New System.Windows.Forms.TextBox()
        Me.txtIdtransaksi = New System.Windows.Forms.TextBox()
        CType(Me.dgvPembayaran, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnQris
        '
        Me.btnQris.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnQris.Font = New System.Drawing.Font("Monotype Corsiva", 18.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnQris.ForeColor = System.Drawing.Color.White
        Me.btnQris.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.scanner
        Me.btnQris.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnQris.Location = New System.Drawing.Point(830, 86)
        Me.btnQris.Name = "btnQris"
        Me.btnQris.Size = New System.Drawing.Size(144, 58)
        Me.btnQris.TabIndex = 1
        Me.btnQris.Text = "QRIS"
        Me.btnQris.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Monotype Corsiva", 20.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.MistyRose
        Me.Label1.Location = New System.Drawing.Point(888, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(235, 49)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Metode  Bayar"
        '
        'btnGopay
        '
        Me.btnGopay.BackColor = System.Drawing.Color.Green
        Me.btnGopay.Font = New System.Drawing.Font("Monotype Corsiva", 18.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGopay.ForeColor = System.Drawing.Color.Black
        Me.btnGopay.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.smartphone
        Me.btnGopay.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnGopay.Location = New System.Drawing.Point(815, 172)
        Me.btnGopay.Name = "btnGopay"
        Me.btnGopay.Size = New System.Drawing.Size(159, 58)
        Me.btnGopay.TabIndex = 1
        Me.btnGopay.Text = "GoPay"
        Me.btnGopay.UseVisualStyleBackColor = False
        '
        'btnDana
        '
        Me.btnDana.BackColor = System.Drawing.Color.Teal
        Me.btnDana.Font = New System.Drawing.Font("Monotype Corsiva", 18.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDana.ForeColor = System.Drawing.Color.White
        Me.btnDana.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.purse
        Me.btnDana.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDana.Location = New System.Drawing.Point(1025, 86)
        Me.btnDana.Name = "btnDana"
        Me.btnDana.Size = New System.Drawing.Size(183, 58)
        Me.btnDana.TabIndex = 1
        Me.btnDana.Text = "DANA"
        Me.btnDana.UseVisualStyleBackColor = False
        '
        'btnOvo
        '
        Me.btnOvo.BackColor = System.Drawing.Color.Purple
        Me.btnOvo.Font = New System.Drawing.Font("Monotype Corsiva", 18.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOvo.ForeColor = System.Drawing.Color.White
        Me.btnOvo.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.mobile_banking
        Me.btnOvo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOvo.Location = New System.Drawing.Point(1025, 172)
        Me.btnOvo.Name = "btnOvo"
        Me.btnOvo.Size = New System.Drawing.Size(132, 58)
        Me.btnOvo.TabIndex = 1
        Me.btnOvo.Text = "OVO"
        Me.btnOvo.UseVisualStyleBackColor = False
        '
        'btnTunai
        '
        Me.btnTunai.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnTunai.Font = New System.Drawing.Font("Monotype Corsiva", 18.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTunai.ForeColor = System.Drawing.Color.Black
        Me.btnTunai.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.wallet
        Me.btnTunai.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTunai.Location = New System.Drawing.Point(830, 257)
        Me.btnTunai.Name = "btnTunai"
        Me.btnTunai.Size = New System.Drawing.Size(144, 58)
        Me.btnTunai.TabIndex = 1
        Me.btnTunai.Text = "Tunai"
        Me.btnTunai.UseVisualStyleBackColor = False
        '
        'btnBayar
        '
        Me.btnBayar.BackColor = System.Drawing.Color.Lime
        Me.btnBayar.Font = New System.Drawing.Font("Monotype Corsiva", 14.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBayar.ForeColor = System.Drawing.Color.White
        Me.btnBayar.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.wallet
        Me.btnBayar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBayar.Location = New System.Drawing.Point(438, 356)
        Me.btnBayar.Name = "btnBayar"
        Me.btnBayar.Size = New System.Drawing.Size(162, 58)
        Me.btnBayar.TabIndex = 1
        Me.btnBayar.Text = "BAYAR"
        Me.btnBayar.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnReset.Font = New System.Drawing.Font("Monotype Corsiva", 14.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.White
        Me.btnReset.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.refresh
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(632, 356)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(144, 58)
        Me.btnReset.TabIndex = 1
        Me.btnReset.Text = "RESET"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.MistyRose
        Me.Label2.Location = New System.Drawing.Point(27, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(194, 28)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "ID PEMBAYARAN"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.MistyRose
        Me.Label3.Location = New System.Drawing.Point(27, 132)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(163, 28)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "ID TRANSAKSI"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.MistyRose
        Me.Label4.Location = New System.Drawing.Point(35, 240)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(155, 28)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "TOTAL BAYAR"
        '
        'dgvPembayaran
        '
        Me.dgvPembayaran.AllowUserToAddRows = False
        Me.dgvPembayaran.AllowUserToDeleteRows = False
        Me.dgvPembayaran.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPembayaran.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPembayaran.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dgvPembayaran.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPembayaran.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5})
        Me.dgvPembayaran.Location = New System.Drawing.Point(23, 420)
        Me.dgvPembayaran.MultiSelect = False
        Me.dgvPembayaran.Name = "dgvPembayaran"
        Me.dgvPembayaran.ReadOnly = True
        Me.dgvPembayaran.RowHeadersVisible = False
        Me.dgvPembayaran.RowHeadersWidth = 62
        Me.dgvPembayaran.RowTemplate.Height = 28
        Me.dgvPembayaran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPembayaran.Size = New System.Drawing.Size(1185, 315)
        Me.dgvPembayaran.TabIndex = 7
        '
        'Column1
        '
        Me.Column1.HeaderText = "Id Pembayaran"
        Me.Column1.MinimumWidth = 8
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.HeaderText = "Id Transaksi"
        Me.Column2.MinimumWidth = 8
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.HeaderText = "Total Bayar"
        Me.Column3.MinimumWidth = 8
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.HeaderText = "Metode Pembayar"
        Me.Column4.MinimumWidth = 8
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.HeaderText = "Status"
        Me.Column5.MinimumWidth = 8
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'btnTransfer
        '
        Me.btnTransfer.BackColor = System.Drawing.Color.Lime
        Me.btnTransfer.Font = New System.Drawing.Font("Monotype Corsiva", 18.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTransfer.ForeColor = System.Drawing.Color.Black
        Me.btnTransfer.Image = Global.dbTokohSembako_byCAR_Imyutttttt.My.Resources.Resources.bank_transfer
        Me.btnTransfer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTransfer.Location = New System.Drawing.Point(1025, 257)
        Me.btnTransfer.Name = "btnTransfer"
        Me.btnTransfer.Size = New System.Drawing.Size(259, 58)
        Me.btnTransfer.TabIndex = 1
        Me.btnTransfer.Text = "Transfer Bank"
        Me.btnTransfer.UseVisualStyleBackColor = False
        '
        'txtIdpembayaran
        '
        Me.txtIdpembayaran.Location = New System.Drawing.Point(32, 68)
        Me.txtIdpembayaran.Name = "txtIdpembayaran"
        Me.txtIdpembayaran.Size = New System.Drawing.Size(181, 26)
        Me.txtIdpembayaran.TabIndex = 8
        '
        'txtTotalbayar
        '
        Me.txtTotalbayar.Location = New System.Drawing.Point(32, 302)
        Me.txtTotalbayar.Name = "txtTotalbayar"
        Me.txtTotalbayar.Size = New System.Drawing.Size(181, 26)
        Me.txtTotalbayar.TabIndex = 8
        '
        'txtIdtransaksi
        '
        Me.txtIdtransaksi.Location = New System.Drawing.Point(32, 193)
        Me.txtIdtransaksi.Name = "txtIdtransaksi"
        Me.txtIdtransaksi.Size = New System.Drawing.Size(181, 26)
        Me.txtIdtransaksi.TabIndex = 8
        '
        'Formpembayaran
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Salmon
        Me.ClientSize = New System.Drawing.Size(1371, 709)
        Me.Controls.Add(Me.txtIdtransaksi)
        Me.Controls.Add(Me.txtTotalbayar)
        Me.Controls.Add(Me.txtIdpembayaran)
        Me.Controls.Add(Me.dgvPembayaran)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnTransfer)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnBayar)
        Me.Controls.Add(Me.btnTunai)
        Me.Controls.Add(Me.btnOvo)
        Me.Controls.Add(Me.btnDana)
        Me.Controls.Add(Me.btnGopay)
        Me.Controls.Add(Me.btnQris)
        Me.Name = "Formpembayaran"
        Me.Text = "FormPembayaran"
        CType(Me.dgvPembayaran, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnQris As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btnGopay As Button
    Friend WithEvents btnDana As Button
    Friend WithEvents btnOvo As Button
    Friend WithEvents btnTunai As Button
    Friend WithEvents btnTransfer As Button
    Friend WithEvents btnBayar As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents dgvPembayaran As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents txtIdpembayaran As TextBox
    Friend WithEvents txtTotalbayar As TextBox
    Friend WithEvents txtIdtransaksi As TextBox
End Class
