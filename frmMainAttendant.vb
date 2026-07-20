Option Explicit On

' Form: frmMainAttendant
'
' Purpose:
' This form is the main menu for the Attendant workflow.
' It allows the attendant to:
' - Update Profile
' - View Past Flights
' - View Future Flights
'

Public Class frmMainAttendant

    Private Sub btnPastFlights_Click(sender As Object, e As EventArgs) Handles btnPastFlights.Click
        Dim frmShowAttendantPastFlights As New frmShowAttendantPastFlights
        frmShowAttendantPastFlights.ShowDialog()

    End Sub

    Private Sub btnFutureFlights_Click(sender As Object, e As EventArgs) Handles btnFutureFlights.Click
        Dim frmShowAttendantFutureFlights As New frmShowAttendantFutureFlights
        frmShowAttendantFutureFlights.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        ' Close form
        Close()

    End Sub

End Class