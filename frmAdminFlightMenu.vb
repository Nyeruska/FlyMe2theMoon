' Form Name: frmAdminFlightMenu
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form serves as the Admin Flight Menu in the system.
'
' Functionality:
' - Allows the admin to create future flights
' - Provides navigation to the Create Flight form
' - Allows the admin to exit the menu
'
' Notes:
' This form acts as a simple navigation menu for flight-related admin tasks.

Public Class frmAdminFlightMenu

    Private Sub btnCreateFutureFlights_Click(sender As Object, e As EventArgs) Handles btnCreateFutureFlight.Click
        Dim frmCreateFlight As New frmCreateFlight
        frmCreateFlight.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class