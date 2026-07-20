' Form Name: frmMainPassenger
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form serves as the main menu for Passenger users in the system.
'
' Functionality:
' - Allows passenger to book a flight
' - Allows passenger to view past flights
' - Allows passenger to view future flights
' - Allows passenger to exit the menu
'
' Notes:
' This form acts as a navigation menu for passenger-related features.
Public Class frmMainPassenger

    Private Sub btnUpdateProfile_Click(sender As Object, e As EventArgs) Handles btnUpdateProfile.Click
        Dim frmUpdatePassenger As New frmUpdatePassenger
        frmUpdatePassenger.ShowDialog()
    End Sub

    Private Sub btnBookFlight_Click(sender As Object, e As EventArgs) Handles btnBookFlight.Click
        Dim frmBookFlight As New frmBookFlight
        frmBookFlight.ShowDialog()
    End Sub

    Private Sub btnShowPastFlights_Click(sender As Object, e As EventArgs) Handles btnPastFlights.Click
        Dim frmShowPassengerPastFlights As New frmShowPassengerPastFlights
        frmShowPassengerPastFlights.ShowDialog()
    End Sub

    Private Sub btnShowFutureFlights_Click(sender As Object, e As EventArgs) Handles btnFutureFlights.Click
        Dim frmShowPassengerFutureFlights As New frmShowPassengerFutureFlights
        frmShowPassengerFutureFlights.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class