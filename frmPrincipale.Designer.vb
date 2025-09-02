<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrincipale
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
        btnCalc = New Button()
        btnConv = New Button()
        btnTimer = New Button()
        btnLanciaDadi = New Button()
        SuspendLayout()
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(86, 97)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(108, 43)
        btnCalc.TabIndex = 0
        btnCalc.Text = "Calcolatrice"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnConv
        ' 
        btnConv.Location = New Point(308, 97)
        btnConv.Name = "btnConv"
        btnConv.Size = New Size(108, 43)
        btnConv.TabIndex = 1
        btnConv.Text = "Convertitore"
        btnConv.UseVisualStyleBackColor = True
        ' 
        ' btnTimer
        ' 
        btnTimer.Location = New Point(545, 97)
        btnTimer.Name = "btnTimer"
        btnTimer.Size = New Size(108, 43)
        btnTimer.TabIndex = 2
        btnTimer.Text = "Timer"
        btnTimer.UseVisualStyleBackColor = True
        ' 
        ' btnLanciaDadi
        ' 
        btnLanciaDadi.Location = New Point(308, 209)
        btnLanciaDadi.Name = "btnLanciaDadi"
        btnLanciaDadi.Size = New Size(108, 43)
        btnLanciaDadi.TabIndex = 3
        btnLanciaDadi.Text = "Dadi"
        btnLanciaDadi.UseVisualStyleBackColor = True
        ' 
        ' frmPrincipale
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnLanciaDadi)
        Controls.Add(btnTimer)
        Controls.Add(btnConv)
        Controls.Add(btnCalc)
        Name = "frmPrincipale"
        Text = "frmPrincipale"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnCalc As Button
    Friend WithEvents btnConv As Button
    Friend WithEvents btnTimer As Button
    Friend WithEvents btnLanciaDadi As Button
End Class
