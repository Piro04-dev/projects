<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormConvertitore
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
        txtGradi = New TextBox()
        txtDistanza = New TextBox()
        btnCalcolaGradi = New Button()
        btnCalcolaDist = New Button()
        lblRisGradi = New Label()
        lblRisDist = New Label()
        cmbGradi = New ComboBox()
        cmbDist = New ComboBox()
        btnEsci = New Button()
        SuspendLayout()
        ' 
        ' txtGradi
        ' 
        txtGradi.Location = New Point(130, 139)
        txtGradi.Name = "txtGradi"
        txtGradi.Size = New Size(100, 23)
        txtGradi.TabIndex = 0
        ' 
        ' txtDistanza
        ' 
        txtDistanza.Location = New Point(130, 187)
        txtDistanza.Name = "txtDistanza"
        txtDistanza.Size = New Size(100, 23)
        txtDistanza.TabIndex = 1
        ' 
        ' btnCalcolaGradi
        ' 
        btnCalcolaGradi.Location = New Point(311, 139)
        btnCalcolaGradi.Name = "btnCalcolaGradi"
        btnCalcolaGradi.Size = New Size(75, 23)
        btnCalcolaGradi.TabIndex = 2
        btnCalcolaGradi.Text = "Converti"
        btnCalcolaGradi.UseVisualStyleBackColor = True
        ' 
        ' btnCalcolaDist
        ' 
        btnCalcolaDist.Location = New Point(311, 187)
        btnCalcolaDist.Name = "btnCalcolaDist"
        btnCalcolaDist.Size = New Size(75, 23)
        btnCalcolaDist.TabIndex = 3
        btnCalcolaDist.Text = "Converti"
        btnCalcolaDist.UseVisualStyleBackColor = True
        ' 
        ' lblRisGradi
        ' 
        lblRisGradi.AutoSize = True
        lblRisGradi.Location = New Point(423, 142)
        lblRisGradi.Name = "lblRisGradi"
        lblRisGradi.Size = New Size(53, 15)
        lblRisGradi.TabIndex = 4
        lblRisGradi.Text = "Risultato"
        ' 
        ' lblRisDist
        ' 
        lblRisDist.AutoSize = True
        lblRisDist.Location = New Point(423, 191)
        lblRisDist.Name = "lblRisDist"
        lblRisDist.Size = New Size(53, 15)
        lblRisDist.TabIndex = 5
        lblRisDist.Text = "Risultato"
        ' 
        ' cmbGradi
        ' 
        cmbGradi.FormattingEnabled = True
        cmbGradi.Location = New Point(236, 139)
        cmbGradi.Name = "cmbGradi"
        cmbGradi.Size = New Size(69, 23)
        cmbGradi.TabIndex = 6
        ' 
        ' cmbDist
        ' 
        cmbDist.FormattingEnabled = True
        cmbDist.Location = New Point(236, 188)
        cmbDist.Name = "cmbDist"
        cmbDist.Size = New Size(69, 23)
        cmbDist.TabIndex = 7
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
        ' FormConvertitore
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnEsci)
        Controls.Add(cmbDist)
        Controls.Add(cmbGradi)
        Controls.Add(lblRisDist)
        Controls.Add(lblRisGradi)
        Controls.Add(btnCalcolaDist)
        Controls.Add(btnCalcolaGradi)
        Controls.Add(txtDistanza)
        Controls.Add(txtGradi)
        Name = "FormConvertitore"
        Text = "FormConvertitore"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtGradi As TextBox
    Friend WithEvents txtDistanza As TextBox
    Friend WithEvents btnCalcolaGradi As Button
    Friend WithEvents btnCalcolaDist As Button
    Friend WithEvents lblRisGradi As Label
    Friend WithEvents lblRisDist As Label
    Friend WithEvents cmbGradi As ComboBox
    Friend WithEvents cmbDist As ComboBox
    Friend WithEvents btnEsci As Button
End Class
