' Form Name: frmMainPilot
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form serves as the main menu for Pilot users in the system.
'
' Functionality:
' - Allows pilot to update their profile
' - Allows pilot to view past flights
' - Allows pilot to view future flights
' - Allows pilot to exit the menu
'
' Notes:
' This form acts as a navigation menu for pilot-related features.
Public Class frmMainPilot

    Private Sub btnShowPastFlights_Click(sender As Object, e As EventArgs) Handles btnPastFlights.Click
        Dim frmShowPilotPastFlights As New frmShowPilotPastFlights
        frmShowPilotPastFlights.ShowDialog()
    End Sub

    Private Sub btnShowFutureFlights_Click(sender As Object, e As EventArgs) Handles btnFutureFlights.Click
        Dim frmShowPilotFutureFlights As New frmShowPilotFutureFlights
        frmShowPilotFutureFlights.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class