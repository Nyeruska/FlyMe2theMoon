' Form Name: frmAdminPilotMenu
' Author: Nyerus Lomomba
' Date: 
' Purpose:
' This form serves as the Admin Pilot Menu in the FlyMe2theMoon application.
' It allows the administrator to manage pilot-related tasks.
'
' Functionality:
' - Open Add Pilot form to create a new pilot record
' - Open Update Pilot form to modify existing pilot information
' - Open Assign Pilot to Flight form to link pilots with flights
' - Exit and close the Admin Pilot Menu
'
' Notes:
' Each button opens a separate form using ShowDialog to ensure the user
' completes the task before returning to this menu.
Public Class frmAdminPilotMenu

    Private Sub btnAddPilot_Click(sender As Object, e As EventArgs) Handles btnAddPilot.Click
        Dim frmAddPilot As New frmAddPilot
        frmAddPilot.ShowDialog()
    End Sub

    Private Sub btnUpdatePilot_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim frmUpdatePilotAdmin As New frmUpdatePilotAdmin
        frmUpdatePilotAdmin.ShowDialog()
    End Sub

    Private Sub btnAssignPilotToFlight_Click(sender As Object, e As EventArgs) Handles btnAssignPilotToFlight.Click
        Dim frmAssignPilotToFlight As New frmAssignPilotToFlight
        frmAssignPilotToFlight.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class