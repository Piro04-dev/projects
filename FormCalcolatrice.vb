Public Class FormCalcolatrice

    Private Sub FormCalcolatrice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(30, 30, 30)
        Me.Text = "Calcolatrice"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Font = New Font("Segoe UI", 10, FontStyle.Regular)

        ' TextBox Numero 1
        txtnum1.BackColor = Color.White
        txtnum1.ForeColor = Color.Black
        txtnum1.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        txtnum1.Location = New Point(50, 50)
        txtnum1.Size = New Size(100, 30)

        '  ComboBox Operazioni
        cmbOperazione.BackColor = Color.White
        cmbOperazione.ForeColor = Color.Black
        cmbOperazione.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        cmbOperazione.DropDownStyle = ComboBoxStyle.DropDownList
        cmbOperazione.Items.Clear()
        cmbOperazione.Items.AddRange(New String() {"+", "-", "*", "/"})
        cmbOperazione.SelectedIndex = 0
        cmbOperazione.Location = New Point(170, 50)
        cmbOperazione.Size = New Size(60, 30)

        '  TextBox Numero 2 
        txtnum2.BackColor = Color.White
        txtnum2.ForeColor = Color.Black
        txtnum2.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        txtnum2.Location = New Point(250, 50)
        txtnum2.Size = New Size(100, 30)

        '  Pulsante Calcola 
        btnCalcola.BackColor = Color.FromArgb(70, 130, 180)
        btnCalcola.FlatStyle = FlatStyle.Flat
        btnCalcola.FlatAppearance.BorderSize = 0
        btnCalcola.ForeColor = Color.White
        btnCalcola.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnCalcola.Text = "Calcola"
        btnCalcola.Location = New Point(50, 100)
        btnCalcola.Size = New Size(300, 35)

        'Label Risultato 
        lblRisultato.BackColor = Color.WhiteSmoke
        lblRisultato.ForeColor = Color.Black
        lblRisultato.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblRisultato.BorderStyle = BorderStyle.FixedSingle
        lblRisultato.TextAlign = ContentAlignment.MiddleCenter
        lblRisultato.Location = New Point(50, 150)
        lblRisultato.Size = New Size(300, 35)

        '  Pulsante Esci 
        btnEsci.BackColor = Color.FromArgb(178, 34, 34)
        btnEsci.FlatStyle = FlatStyle.Flat
        btnEsci.FlatAppearance.BorderSize = 0
        btnEsci.ForeColor = Color.White
        btnEsci.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnEsci.Text = "Esci"
        btnEsci.Location = New Point(50, 210)
        btnEsci.Size = New Size(300, 35)
    End Sub

    Private Sub btnCalcola_Click(sender As Object, e As EventArgs) Handles btnCalcola.Click
        Try
            Dim num1 As Double = Double.Parse(txtnum1.Text)
            Dim num2 As Double = Double.Parse(txtnum2.Text)
            Dim op As String = cmbOperazione.SelectedItem.ToString()
            Dim risultato As Double = 0

            Select Case op
                Case "+"
                    risultato = num1 + num2
                Case "-"
                    risultato = num1 - num2
                Case "*"
                    risultato = num1 * num2
                Case "/"
                    risultato = num1 / num2
            End Select

            lblRisultato.Text = "Risultato: " & risultato
        Catch ex As Exception
            MessageBox.Show("Errore: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEsci_Click(sender As Object, e As EventArgs) Handles btnEsci.Click
        Me.Close()
    End Sub

End Class
