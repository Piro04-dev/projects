Public Class FormLanciaDadi

    Private Sub FormLanciaDadi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(30, 30, 30)
        Me.Text = "Lanciatore di Dadi"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Label primo dado
        lblDado1.BackColor = Color.WhiteSmoke
        lblDado1.ForeColor = Color.Black
        lblDado1.Font = New Font("Segoe UI", 32, FontStyle.Bold)
        lblDado1.TextAlign = ContentAlignment.MiddleCenter
        lblDado1.BorderStyle = BorderStyle.FixedSingle
        lblDado1.Size = New Size(100, 100)
        lblDado1.Location = New Point(50, 50)

        ' Label secondo dado
        lblDado2.BackColor = Color.WhiteSmoke
        lblDado2.ForeColor = Color.Black
        lblDado2.Font = New Font("Segoe UI", 32, FontStyle.Bold)
        lblDado2.TextAlign = ContentAlignment.MiddleCenter
        lblDado2.BorderStyle = BorderStyle.FixedSingle
        lblDado2.Size = New Size(100, 100)
        lblDado2.Location = New Point(180, 50)

        ' TextBox facce dadi
        txtFacceD1.BackColor = Color.White
        txtFacceD2.BackColor = Color.White
        txtFacceD1.ForeColor = Color.Black
        txtFacceD2.ForeColor = Color.Black
        txtFacceD1.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        txtFacceD2.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        txtFacceD1.Location = New Point(50, 170)
        txtFacceD2.Location = New Point(180, 170)
        txtFacceD1.Size = New Size(100, 30)
        txtFacceD2.Size = New Size(100, 30)

        ' Pulsante lancia dadi
        btnLanciaDadi.BackColor = Color.FromArgb(70, 130, 180)
        btnLanciaDadi.FlatStyle = FlatStyle.Flat
        btnLanciaDadi.FlatAppearance.BorderSize = 0
        btnLanciaDadi.ForeColor = Color.White
        btnLanciaDadi.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnLanciaDadi.Text = "Lancia Dadi"
        btnLanciaDadi.Size = New Size(230, 40)
        btnLanciaDadi.Location = New Point(50, 220)

        ' Pulsante esci
        btnEsci.BackColor = Color.FromArgb(178, 34, 34)
        btnEsci.FlatStyle = FlatStyle.Flat
        btnEsci.FlatAppearance.BorderSize = 0
        btnEsci.ForeColor = Color.White
        btnEsci.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnEsci.Text = "Esci"
        btnEsci.Location = New Point(50, 380)
        btnEsci.Size = New Size(270, 35)
    End Sub

    Private Sub btnLanciaDadi_Click(sender As Object, e As EventArgs) Handles btnLanciaDadi.Click
        Dim rnd As New Random()
        Dim facceD1 As Integer
        Dim facceD2 As Integer

        If Me.txtFacceD1.Text = "" Or Me.txtFacceD2.Text = "" Then
            MsgBox("Inserisci il numero di facce per entrambi i dadi.", MsgBoxStyle.Critical, "Errore")
            Exit Sub
        End If

        facceD1 = Me.txtFacceD1.Text
        facceD2 = Me.txtFacceD2.Text

        If facceD1 < 1 Or facceD2 < 1 Then
            MessageBox.Show("Il numero di facce deve essere almeno 1.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' Genera numeri casuali
            Dim die1 As Integer = rnd.Next(1, facceD1 + 1)
            Dim die2 As Integer = rnd.Next(1, facceD2 + 1)

            lblDado1.Text = die1.ToString()
            lblDado2.Text = die2.ToString()
        End If
    End Sub

    Private Sub btnEsci_Click(sender As Object, e As EventArgs) Handles btnEsci.Click
        Me.Close()
    End Sub

    ' Solo numeri nei TextBox
    Private Sub txtFacceD1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtFacceD1.KeyPress
        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtFacceD2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtFacceD2.KeyPress
        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

End Class

