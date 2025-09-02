Public Class FormTimer
    Dim booTimerAttivo As Boolean = False
    Dim tempoTrascorso As TimeSpan = TimeSpan.Zero
    Dim timer As New Timer With {.Interval = 100} ' tempo di aggiornamento del timer in millisecondi

    Private Sub FormTimer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(30, 30, 30)
        Me.Text = "Timer"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Font = New Font("Segoe UI", 10, FontStyle.Regular)

        ' Label tempo
        lblTempo.BackColor = Color.WhiteSmoke
        lblTempo.ForeColor = Color.Black
        lblTempo.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTempo.BorderStyle = BorderStyle.FixedSingle
        lblTempo.TextAlign = ContentAlignment.MiddleCenter
        lblTempo.Location = New Point(50, 40)
        lblTempo.Size = New Size(300, 60)
        lblTempo.Text = "00:00:00.0"

        ' Pulsante Start/Pausa
        btnStartPausa.BackColor = Color.FromArgb(70, 130, 180)
        btnStartPausa.FlatStyle = FlatStyle.Flat
        btnStartPausa.FlatAppearance.BorderSize = 0
        btnStartPausa.ForeColor = Color.White
        btnStartPausa.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnStartPausa.Text = "Start"
        btnStartPausa.Location = New Point(50, 120)
        btnStartPausa.Size = New Size(140, 40)

        ' Pulsante Reset
        btnReset.BackColor = Color.FromArgb(255, 140, 0)
        btnReset.FlatStyle = FlatStyle.Flat
        btnReset.FlatAppearance.BorderSize = 0
        btnReset.ForeColor = Color.White
        btnReset.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnReset.Text = "Reset"
        btnReset.Location = New Point(210, 120)
        btnReset.Size = New Size(140, 40)

        ' Pulsante Esci
        btnEsci.BackColor = Color.FromArgb(178, 34, 34)
        btnEsci.FlatStyle = FlatStyle.Flat
        btnEsci.FlatAppearance.BorderSize = 0
        btnEsci.ForeColor = Color.White
        btnEsci.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnEsci.Text = "Esci"
        btnEsci.Location = New Point(50, 180)
        btnEsci.Size = New Size(300, 40)

        ' Timer handler
        AddHandler timer.Tick, AddressOf TimerTick
    End Sub

    Private Sub TimerTick(sender As Object, e As EventArgs)
        tempoTrascorso = tempoTrascorso.Add(TimeSpan.FromMilliseconds(100))
        lblTempo.Text = tempoTrascorso.ToString("hh\:mm\:ss\.f")
    End Sub

    ' Start / Pause
    Private Sub btnStartPausa_Click(sender As Object, e As EventArgs) Handles btnStartPausa.Click
        If booTimerAttivo Then
            timer.Stop()
            booTimerAttivo = False
            btnStartPausa.Text = "Start"
        Else
            timer.Start()
            booTimerAttivo = True
            btnStartPausa.Text = "Pause"
        End If
    End Sub

    ' Reset
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        timer.Stop()
        booTimerAttivo = False
        tempoTrascorso = TimeSpan.Zero
        lblTempo.Text = "00:00:00.0"
        btnStartPausa.Text = "Start"
    End Sub

    Private Sub btnEsci_Click(sender As Object, e As EventArgs) Handles btnEsci.Click
        Me.Close()
    End Sub
End Class

