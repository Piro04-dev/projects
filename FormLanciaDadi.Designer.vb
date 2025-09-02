<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLanciaDadi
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
        lblDado1 = New Label()
        lblDado2 = New Label()
        btnLanciaDadi = New Button()
        txtFacceD1 = New TextBox()
        txtFacceD2 = New TextBox()
        btnEsci = New Button()
        SuspendLayout()
        ' 
        ' lblDado1
        ' 
        lblDado1.AutoSize = True
        lblDado1.Location = New Point(192, 94)
        lblDado1.Name = "lblDado1"
        lblDado1.Size = New Size(43, 15)
        lblDado1.TabIndex = 0
        lblDado1.Text = "dado 1"
        ' 
        ' lblDado2
        ' 
        lblDado2.AutoSize = True
        lblDado2.Location = New Point(484, 94)
        lblDado2.Name = "lblDado2"
        lblDado2.Size = New Size(43, 15)
        lblDado2.TabIndex = 1
        lblDado2.Text = "dado 2"
        ' 
        ' btnLanciaDadi
        ' 
        btnLanciaDadi.Location = New Point(333, 166)
        btnLanciaDadi.Name = "btnLanciaDadi"
        btnLanciaDadi.Size = New Size(75, 23)
        btnLanciaDadi.TabIndex = 2
        btnLanciaDadi.Text = "Lancia !"
        btnLanciaDadi.UseVisualStyleBackColor = True
        ' 
        ' txtFacceD1
        ' 
        txtFacceD1.Location = New Point(179, 215)
        txtFacceD1.Name = "txtFacceD1"
        txtFacceD1.PlaceholderText = "N° facce D1"
        txtFacceD1.Size = New Size(80, 23)
        txtFacceD1.TabIndex = 3
        ' 
        ' txtFacceD2
        ' 
        txtFacceD2.Location = New Point(471, 215)
        txtFacceD2.Name = "txtFacceD2"
        txtFacceD2.PlaceholderText = "N° facce D2"
        txtFacceD2.Size = New Size(100, 23)
        txtFacceD2.TabIndex = 4
        ' 
        ' btnEsci
        ' 
        btnEsci.Location = New Point(691, 398)
        btnEsci.Name = "btnEsci"
        btnEsci.Size = New Size(97, 40)
        btnEsci.TabIndex = 13
        btnEsci.Text = "Esci"
        btnEsci.UseVisualStyleBackColor = True
        ' 
        ' FormLanciaDadi
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnEsci)
        Controls.Add(txtFacceD2)
        Controls.Add(txtFacceD1)
        Controls.Add(btnLanciaDadi)
        Controls.Add(lblDado2)
        Controls.Add(lblDado1)
        Name = "FormLanciaDadi"
        Text = "FormLanciaDadi"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblDado1 As Label
    Friend WithEvents lblDado2 As Label
    Friend WithEvents btnLanciaDadi As Button
    Friend WithEvents txtFacceD1 As TextBox
    Friend WithEvents txtFacceD2 As TextBox
    Friend WithEvents btnEsci As Button
End Class
