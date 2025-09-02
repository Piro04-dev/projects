
Imports System.Web

Public Class FormConvertitore
    Private Sub FormConvertitore_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(30, 30, 30)
        Me.Text = "Convertitore Unitá"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Font = New Font("Segoe UI", 10, FontStyle.Regular)

        'combobox gradi
        cmbGradi.BackColor = Color.White
        cmbGradi.ForeColor = Color.Black
        cmbGradi.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        cmbGradi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGradi.Items.Clear()
        cmbGradi.Items.Add("Celsius")
        cmbGradi.Items.Add("Fahrenheit")
        cmbGradi.SelectedIndex = 0
        cmbGradi.Location = New Point(50, 50)
        cmbGradi.Size = New Size(150, 30)

        'TextBox Gradi 
        txtGradi.BackColor = Color.White
        txtGradi.ForeColor = Color.Black
        txtGradi.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        txtGradi.Location = New Point(220, 50)
        txtGradi.Size = New Size(100, 30)

        'Pulsante Gradi
        btnCalcolaGradi.BackColor = Color.FromArgb(70, 130, 180)
        btnCalcolaGradi.FlatStyle = FlatStyle.Flat
        btnCalcolaGradi.FlatAppearance.BorderSize = 0
        btnCalcolaGradi.ForeColor = Color.White
        btnCalcolaGradi.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnCalcolaGradi.Text = "Converti Gradi"
        btnCalcolaGradi.Location = New Point(50, 100)
        btnCalcolaGradi.Size = New Size(270, 35)

        ' Label risultato Gradi 
        lblRisGradi.BackColor = Color.WhiteSmoke
        lblRisGradi.ForeColor = Color.Black
        lblRisGradi.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblRisGradi.BorderStyle = BorderStyle.FixedSingle
        lblRisGradi.TextAlign = ContentAlignment.MiddleCenter
        lblRisGradi.Location = New Point(50, 150)
        lblRisGradi.Size = New Size(270, 35)

        ' ComboBox Distanza
        cmbDist.BackColor = Color.White
        cmbDist.ForeColor = Color.Black
        cmbDist.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        cmbDist.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDist.Items.Clear()
        cmbDist.Items.Add("Km")
        cmbDist.Items.Add("Miglia")
        cmbDist.SelectedIndex = 0
        cmbDist.Location = New Point(50, 220)
        cmbDist.Size = New Size(150, 30)

        'TextBox Distanze 
        txtDistanza.BackColor = Color.White
        txtDistanza.ForeColor = Color.Black
        txtDistanza.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        txtDistanza.Location = New Point(220, 220)
        txtDistanza.Size = New Size(100, 30)

        ' Pulsante Distanze
        btnCalcolaDist.BackColor = Color.FromArgb(46, 139, 87)
        btnCalcolaDist.FlatStyle = FlatStyle.Flat
        btnCalcolaDist.FlatAppearance.BorderSize = 0
        btnCalcolaDist.ForeColor = Color.White
        btnCalcolaDist.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnCalcolaDist.Text = "Converti Distanza"
        btnCalcolaDist.Location = New Point(50, 270)
        btnCalcolaDist.Size = New Size(270, 35)

        ' Label risultato Distanza
        lblRisDist.BackColor = Color.WhiteSmoke
        lblRisDist.ForeColor = Color.Black
        lblRisDist.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblRisDist.BorderStyle = BorderStyle.FixedSingle
        lblRisDist.TextAlign = ContentAlignment.MiddleCenter
        lblRisDist.Location = New Point(50, 320)
        lblRisDist.Size = New Size(270, 35)

        '  Pulsante Esci 
        btnEsci.BackColor = Color.FromArgb(178, 34, 34)
        btnEsci.FlatStyle = FlatStyle.Flat
        btnEsci.FlatAppearance.BorderSize = 0
        btnEsci.ForeColor = Color.White
        btnEsci.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnEsci.Text = "Esci"
        btnEsci.Location = New Point(50, 380)
        btnEsci.Size = New Size(270, 35)
    End Sub

    Private Sub btnCalcolaGradi_Click(sender As Object, e As EventArgs) Handles btnCalcolaGradi.Click
        Dim valoreGradi As Double
        Dim unita As String
        If Double.TryParse(txtGradi.Text, valoreGradi) Then
            unita = cmbGradi.SelectedItem.ToString()

            If unita = "Celsius" Then
                lblRisGradi.Text = $"{valoreGradi} °C = {CelsiusToFahrenheit(valoreGradi):F2} °F"
            ElseIf unita = "Fahrenheit" Then
                lblRisGradi.Text = $"{valoreGradi} °F = {FahrenheitToCelsius(valoreGradi):F2} °C"
            End If
        Else
            lblRisGradi.Text = "Inserisci un valore numerico valido."
        End If
    End Sub
    Private Sub btnCalcolaDist_Click(sender As Object, e As EventArgs) Handles btnCalcolaDist.Click
        Dim valoreDist As Double
        If Double.TryParse(txtDistanza.Text, valoreDist) Then
            Dim unitaDist As String = cmbDist.SelectedItem.ToString()

            If unitaDist = "Km" Then
                lblRisDist.Text = $"{valoreDist} Km = {KmToMiglia(valoreDist):F2} mi"
            ElseIf unitaDist = "Miglia" Then
                lblRisDist.Text = $"{valoreDist} mi = {MigliaToKm(valoreDist):F2} Km"
            End If
        Else
            lblRisDist.Text = "Inserisci un valore numerico valido."
        End If
    End Sub

    Private Function CelsiusToFahrenheit(celsius As Double) As Double
        Return (celsius * 9 / 5) + 32
    End Function

    Private Function FahrenheitToCelsius(fahrenheit As Double) As Double
        Return (fahrenheit - 32) * 5 / 9
    End Function

    Private Function KmToMiglia(km As Double) As Double
        Return km * 0.621371
    End Function

    Private Function MigliaToKm(miglia As Double) As Double
        Return miglia / 0.621371
    End Function

    Private Sub btnEsci_Click(sender As Object, e As EventArgs) Handles btnEsci.Click
        Me.Close()
    End Sub

End Class
