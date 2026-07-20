' Form Name: frmAdminAttendantMenu
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form serves as the Admin Attendant Menu in the system.
'
' Functionality:
' - Allows admin to add a new attendant
' - Allows admin to update attendant information
' - Allows admin to assign attendants to flights
' - Allows admin to exit the menu
'
' Notes:
' This form acts as a navigation menu for attendant-related admin tasks.

Public Class frmAdminAttendantMenu

    Private Sub btnAddAttendant_Click(sender As Object, e As EventArgs) Handles btnAddAttendant.Click
        Dim frmAddAttendant As New frmAddAttendant
        frmAddAttendant.ShowDialog()
    End Sub

    Private Sub btnUpdateAttendant_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim frmUpdateAttendantAdmin As New frmUpdateAttendantAdmin
        frmUpdateAttendantAdmin.ShowDialog()
    End Sub

    Private Sub btnAssignAttendantToFlight_Click(sender As Object, e As EventArgs) Handles btnAssignAttendantToFlight.Click
        Dim frmAssignAttendantToFlight As New frmAssignAttendantToFlight
        frmAssignAttendantToFlight.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class