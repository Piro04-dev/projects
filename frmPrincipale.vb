Public Class frmPrincipale

    Private Sub frmPrincipale_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Aspetto generale del form
        Me.Text = "Utility Hub"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(30, 30, 30)

        ' Pulsanti principali
        SetupButton(btnCalc, "Calcolatrice", Color.FromArgb(70, 130, 180))
        SetupButton(btnConv, "Convertitore", Color.FromArgb(46, 139, 87))
        SetupButton(btnTimer, "Timer", Color.FromArgb(220, 20, 60))
        SetupButton(btnLanciaDadi, "Lancia Dadi", Color.FromArgb(255, 140, 0))
    End Sub

    ' grafica dei pulsanti
    Private Sub SetupButton(btn As Button, text As String, color As Color)
        btn.Text = text
        btn.BackColor = color
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.ForeColor = Color.White
        btn.Font = New Font("Segoe UI", 11, FontStyle.Bold)
    End Sub

    ' Pulsante Calcolatrice
    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click
        Dim frmCalc As New FormCalcolatrice()
        frmCalc.ShowDialog()
    End Sub

    ' Pulsante Convertitore
    Private Sub btnConv_Click(sender As Object, e As EventArgs) Handles btnConv.Click
        Dim frmConv As New FormConvertitore()
        frmConv.ShowDialog()
    End Sub

    ' Pulsante Timer
    Private Sub btnTimer_Click(sender As Object, e As EventArgs) Handles btnTimer.Click
        Dim frmTimer As New FormTimer()
        frmTimer.ShowDialog()
    End Sub

    'Pulsante lancia dadi
    Private Sub btnLanciaDadi_Click(sender As Object, e As EventArgs) Handles btnLanciaDadi.Click
        Dim frmDadi As New FormLanciaDadi()
        frmDadi.ShowDialog()
    End Sub

End Class
