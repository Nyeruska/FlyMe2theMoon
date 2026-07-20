' Form Name: frmAdminMainMenu
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form serves as the main Admin Menu in the FlyMe2theMoon system.
'
' Functionality:
' - Provides access to Pilot Management
' - Provides access to Attendant Management
' - Provides access to Flight Management
' - Provides access to Statistics page
' - Allows admin to exit the system
'
' Notes:
' This form acts as a navigation hub for all admin features.

Public Class frmAdminMainMenu

    Private Sub btnPilotManagement_Click(sender As Object, e As EventArgs) Handles btnPilotManagement.Click
        Dim frmAdminPilotMenu As New frmAdminPilotMenu
        frmAdminPilotMenu.ShowDialog()
    End Sub

    Private Sub btnAttendantManagement_Click(sender As Object, e As EventArgs) Handles btnAttendantManagement.Click
        Dim frmAdminAttendantMenu As New frmAdminAttendantMenu
        frmAdminAttendantMenu.ShowDialog()
    End Sub

    Private Sub btnFlightManagement_Click(sender As Object, e As EventArgs) Handles btnFlightManagement.Click
        Dim frmAdminFlightMenu As New frmAdminFlightMenu
        frmAdminFlightMenu.ShowDialog()
    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
        Dim frmStatistics As New frmStatistics
        frmStatistics.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class