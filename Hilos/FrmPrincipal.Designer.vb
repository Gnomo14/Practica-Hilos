<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPrincipal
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
        Me.btnSinHilos = New System.Windows.Forms.Button()
        Me.btnHilos = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnSinHilos
        '
        Me.btnSinHilos.Location = New System.Drawing.Point(89, 39)
        Me.btnSinHilos.Name = "btnSinHilos"
        Me.btnSinHilos.Size = New System.Drawing.Size(191, 75)
        Me.btnSinHilos.TabIndex = 0
        Me.btnSinHilos.Text = "Sin Hilos"
        Me.btnSinHilos.UseVisualStyleBackColor = True
        '
        'btnHilos
        '
        Me.btnHilos.Location = New System.Drawing.Point(89, 153)
        Me.btnHilos.Name = "btnHilos"
        Me.btnHilos.Size = New System.Drawing.Size(191, 75)
        Me.btnHilos.TabIndex = 1
        Me.btnHilos.Text = "Con Hilos"
        Me.btnHilos.UseVisualStyleBackColor = True
        '
        'FrmPrincipal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(373, 327)
        Me.Controls.Add(Me.btnHilos)
        Me.Controls.Add(Me.btnSinHilos)
        Me.Name = "FrmPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ejemplo de Hilo"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnSinHilos As Button
    Friend WithEvents btnHilos As Button
End Class
