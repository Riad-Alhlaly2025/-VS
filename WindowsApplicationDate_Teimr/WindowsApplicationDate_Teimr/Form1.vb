Public Class Form1

    Dim Mode As String = ""   ' لمعرفة ما الذي سيتم عرضه حالياً

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Select Case Mode

            Case "Time"
                Label1.Text = TimeString

            Case "Date"
                Label1.Text = DateString

            Case "Now"
                Label1.Text = Now

            Case "Hour"
                Label1.Text = Hour(Now)

            Case "Minute"
                Label1.Text = Minute(Now)

            Case "Second"
                Label1.Text = Second(Now)

            Case "Month"
                Label1.Text = Month(Now)

            Case "Year"
                Label1.Text = Year(Now)

            Case "Weekday"
                Label1.Text = Weekday(Now)

        End Select
    End Sub

    '-----------------------------------------
    ' الأوامر عند الضغط على أزرار ToolStrip
    '-----------------------------------------

    Private Sub TimeMenu_Click(sender As Object, e As EventArgs) Handles TimeMenu.Click
        Mode = "Time"
    End Sub

    Private Sub DateMenu_Click(sender As Object, e As EventArgs) Handles DateMenu.Click
        Mode = "Date"
    End Sub

    Private Sub NowMenu_Click(sender As Object, e As EventArgs) Handles NowMenu.Click
        Mode = "Now"
    End Sub

    Private Sub HourMenu_Click(sender As Object, e As EventArgs) Handles HourMenu.Click
        Mode = "Hour"
    End Sub

    Private Sub MinuteMenu_Click(sender As Object, e As EventArgs) Handles MinuteMenu.Click
        Mode = "Minute"
    End Sub

    Private Sub SecondMenu_Click(sender As Object, e As EventArgs) Handles SecondMenu.Click
        Mode = "Second"
    End Sub

    Private Sub MonthMenu_Click(sender As Object, e As EventArgs) Handles MonthMenu.Click
        Mode = "Month"
    End Sub

    Private Sub YearMenu_Click(sender As Object, e As EventArgs) Handles YearMenu.Click
        Mode = "Year"
    End Sub

    Private Sub WeekdayMenu_Click(sender As Object, e As EventArgs) Handles WeekdayMenu.Click
        Mode = "Weekday"
    End Sub

End Class