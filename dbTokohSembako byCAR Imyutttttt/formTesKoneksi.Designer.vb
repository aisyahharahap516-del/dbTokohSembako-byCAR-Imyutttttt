<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formTesKoneksi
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
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.btnTesKoneksi = New System.Windows.Forms.Button()
        Me.lblHasil = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.BackColor = System.Drawing.Color.MistyRose
        Me.lblJudul.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.Location = New System.Drawing.Point(264, 41)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(271, 28)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "UJI KONEKSI DATABASE"
        '
        'btnTesKoneksi
        '
        Me.btnTesKoneksi.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTesKoneksi.Location = New System.Drawing.Point(294, 121)
        Me.btnTesKoneksi.Name = "btnTesKoneksi"
        Me.btnTesKoneksi.Size = New System.Drawing.Size(202, 46)
        Me.btnTesKoneksi.TabIndex = 1
        Me.btnTesKoneksi.Text = "TES KONEKSI"
        Me.btnTesKoneksi.UseVisualStyleBackColor = True
        '
        'lblHasil
        '
        Me.lblHasil.AutoSize = True
        Me.lblHasil.BackColor = System.Drawing.Color.MistyRose
        Me.lblHasil.Font = New System.Drawing.Font("Monotype Corsiva", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHasil.Location = New System.Drawing.Point(337, 226)
        Me.lblHasil.Name = "lblHasil"
        Me.lblHasil.Size = New System.Drawing.Size(110, 28)
        Me.lblHasil.TabIndex = 0
        Me.lblHasil.Text = "Belum diuji"
        '
        'formTesKoneksi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Salmon
        Me.ClientSize = New System.Drawing.Size(867, 450)
        Me.Controls.Add(Me.btnTesKoneksi)
        Me.Controls.Add(Me.lblHasil)
        Me.Controls.Add(Me.lblJudul)
        Me.Name = "formTesKoneksi"
        Me.Text = "formTesKoneksi"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents btnTesKoneksi As Button
    Friend WithEvents lblHasil As Label
End Class
