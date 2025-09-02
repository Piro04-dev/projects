<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCalcolatrice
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
        txtnum1 = New TextBox()
        txtnum2 = New TextBox()
        cmbOperazione = New ComboBox()
        lblRisultato = New Label()
        btnCalcola = New Button()
        btnEsci = New Button()
        SuspendLayout()
        ' 
        ' txtnum1
        ' 
        txtnum1.Location = New Point(152, 109)
        txtnum1.Name = "txtnum1"
        txtnum1.Size = New Size(100, 23)
        txtnum1.TabIndex = 0
        ' 
        ' txtnum2
        ' 
        txtnum2.Location = New Point(422, 110)
        txtnum2.Name = "txtnum2"
        txtnum2.Size = New Size(100, 23)
        txtnum2.TabIndex = 1
        ' 
        ' cmbOperazione
        ' 
        cmbOperazione.FormattingEnabled = True
        cmbOperazione.Location = New Point(279, 110)
        cmbOperazione.Name = "cmbOperazione"
        cmbOperazione.Size = New Size(121, 23)
        cmbOperazione.TabIndex = 2
        ' 
        ' lblRisultato
        ' 
        lblRisultato.AutoSize = True
        lblRisultato.Location = New Point(587, 113)
        lblRisultato.Name = "lblRisultato"
        lblRisultato.Size = New Size(22, 15)
        lblRisultato.TabIndex = 3
        lblRisultato.Text = "Ris"
        ' 
        ' btnCalcola
        ' 
        btnCalcola.Location = New Point(307, 170)
        btnCalcola.Name = "btnCalcola"
        btnCalcola.Size = New Size(75, 23)
        btnCalcola.TabIndex = 4
        btnCalcola.Text = "Calcola"
        btnCalcola.UseVisualStyleBackColor = True
        ' 
        ' btnEsci
        ' 
        btnEsci.Location = New Point(691, 398)
        btnEsci.Name = "btnEsci"
        btnEsci.Size = New Size(97, 40)
        btnEsci.TabIndex = 12
        btnEsci.Text = "Esci"
        btnEsci.UseVisualStyleBackColor = True
        ' 
        ' FormCalcolatrice
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnEsci)
        Controls.Add(btnCalcola)
        Controls.Add(lblRisultato)
        Controls.Add(cmbOperazione)
        Controls.Add(txtnum2)
        Controls.Add(txtnum1)
        Name = "FormCalcolatrice"
        Text = "FormCalcolatrice"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtnum1 As TextBox
    Friend WithEvents txtnum2 As TextBox
    Friend WithEvents cmbOperazione As ComboBox
    Friend WithEvents lblRisultato As Label
    Friend WithEvents btnCalcola As Button
    Friend WithEvents btnEsci As Button
End Class
