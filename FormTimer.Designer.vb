<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormTimer
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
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

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla mediante l'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblTempo = New Label()
        btnStartPausa = New Button()
        btnReset = New Button()
        btnEsci = New Button()
        SuspendLayout()
        ' 
        ' lblTempo
        ' 
        lblTempo.AutoSize = True
        lblTempo.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTempo.Location = New Point(357, 137)
        lblTempo.Name = "lblTempo"
        lblTempo.Size = New Size(97, 37)
        lblTempo.TabIndex = 5
        lblTempo.Text = "Tempo"
        ' 
        ' btnStartPausa
        ' 
        btnStartPausa.Location = New Point(254, 137)
        btnStartPausa.Name = "btnStartPausa"
        btnStartPausa.Size = New Size(97, 40)
        btnStartPausa.TabIndex = 6
        btnStartPausa.Text = "Start / Pausa"
        btnStartPausa.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(460, 137)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(97, 40)
        btnReset.TabIndex = 7
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnEsci
        ' 
        btnEsci.Location = New Point(691, 398)
        btnEsci.Name = "btnEsci"
        btnEsci.Size = New Size(97, 40)
        btnEsci.TabIndex = 11
        btnEsci.Text = "Esci"
        btnEsci.UseVisualStyleBackColor = True
        ' 
        ' FormTimer
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnEsci)
        Controls.Add(btnReset)
        Controls.Add(btnStartPausa)
        Controls.Add(lblTempo)
        Name = "FormTimer"
        Text = "FormTimer"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTempo As Label
    Friend WithEvents btnStartPausa As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnEsci As Button
End Class
