<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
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

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pgbStatus = New System.Windows.Forms.ProgressBar()
        Me.lstLogs = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSelecionar = New System.Windows.Forms.Button()
        Me.btnProcessar = New System.Windows.Forms.Button()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.txtCaminhoArquivo = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'pgbStatus
        '
        Me.pgbStatus.Location = New System.Drawing.Point(126, 389)
        Me.pgbStatus.Name = "pgbStatus"
        Me.pgbStatus.Size = New System.Drawing.Size(556, 23)
        Me.pgbStatus.TabIndex = 0
        Me.pgbStatus.Visible = False
        '
        'lstLogs
        '
        Me.lstLogs.FormattingEnabled = True
        Me.lstLogs.Location = New System.Drawing.Point(126, 275)
        Me.lstLogs.Name = "lstLogs"
        Me.lstLogs.Size = New System.Drawing.Size(556, 108)
        Me.lstLogs.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(310, 259)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(184, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "HISTÓRICO DE PROCESSAMENTO"
        '
        'btnSelecionar
        '
        Me.btnSelecionar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelecionar.Location = New System.Drawing.Point(310, 182)
        Me.btnSelecionar.Name = "btnSelecionar"
        Me.btnSelecionar.Size = New System.Drawing.Size(89, 23)
        Me.btnSelecionar.TabIndex = 3
        Me.btnSelecionar.Text = "SELECIONAR"
        Me.btnSelecionar.UseVisualStyleBackColor = True
        '
        'btnProcessar
        '
        Me.btnProcessar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProcessar.Enabled = False
        Me.btnProcessar.Location = New System.Drawing.Point(405, 182)
        Me.btnProcessar.Name = "btnProcessar"
        Me.btnProcessar.Size = New System.Drawing.Size(89, 23)
        Me.btnProcessar.TabIndex = 4
        Me.btnProcessar.Text = "PROCESSAR"
        Me.btnProcessar.UseVisualStyleBackColor = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'txtCaminhoArquivo
        '
        Me.txtCaminhoArquivo.Location = New System.Drawing.Point(126, 211)
        Me.txtCaminhoArquivo.Name = "txtCaminhoArquivo"
        Me.txtCaminhoArquivo.Size = New System.Drawing.Size(556, 20)
        Me.txtCaminhoArquivo.TabIndex = 5
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.SystemColors.MenuBar
        Me.TextBox1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox1.Cursor = System.Windows.Forms.Cursors.Default
        Me.TextBox1.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.TextBox1.Location = New System.Drawing.Point(126, 68)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(556, 35)
        Me.TextBox1.TabIndex = 6
        Me.TextBox1.Text = "IMPORTAÇÃO DE REMESSA"
        Me.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TextBox2
        '
        Me.TextBox2.BackColor = System.Drawing.SystemColors.Menu
        Me.TextBox2.Cursor = System.Windows.Forms.Cursors.No
        Me.TextBox2.Font = New System.Drawing.Font("Ink Free", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.TextBox2.Location = New System.Drawing.Point(12, 392)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(100, 24)
        Me.TextBox2.TabIndex = 7
        Me.TextBox2.Text = "Elivam Martins"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Menu
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.txtCaminhoArquivo)
        Me.Controls.Add(Me.btnProcessar)
        Me.Controls.Add(Me.btnSelecionar)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lstLogs)
        Me.Controls.Add(Me.pgbStatus)
        Me.DoubleBuffered = True
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pgbStatus As ProgressBar
    Friend WithEvents lstLogs As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSelecionar As Button
    Friend WithEvents btnProcessar As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents txtCaminhoArquivo As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
End Class
