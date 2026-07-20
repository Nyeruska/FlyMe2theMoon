'*********************************************************************************************************
' Form Name: frmAssignPilotToFlight
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows the Admin to assign a pilot to a future flight.
'
' Functionality:
' - Loads pilots into a combo box
' - Loads future flights into a combo box
' - Validates the pilot and flight selections
' - Calls a stored procedure to assign the selected pilot to the selected flight
'
' Notes:
' This form uses combo boxes and a stored procedure for assignment.
'*********************************************************************************************************

Imports System.Data.OleDb

Public Class frmAssignPilotToFlight

    Private Sub frmAssignPilotToFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' variables for SQL and data handling
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim dtPilots As New DataTable
        Dim dtFlights As New DataTable

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()
            Else
                '***************************************
                ' Load Pilots into Combo Box
                '***************************************
                strSQL = "SELECT intPilotID, strLastName + ', ' + strFirstName AS PilotName " &
                         "FROM TPilots ORDER BY strLastName, strFirstName"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtPilots.Load(drSourceTable)
                drSourceTable.Close()

                cboSelectPilot.ValueMember = "intPilotID"
                cboSelectPilot.DisplayMember = "PilotName"
                cboSelectPilot.DataSource = dtPilots
                cboSelectPilot.SelectedIndex = -1

                '***************************************
                ' Load Future Flights into Combo Box
                '***************************************
                strSQL = "SELECT intFlightID, strFlightNumber + ' ' + CONVERT(VARCHAR, dtmFlightDate, 101) AS FlightInfo " &
                         "FROM TFlights WHERE dtmFlightDate >= GETDATE() ORDER BY dtmFlightDate"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtFlights.Load(drSourceTable)
                drSourceTable.Close()

                cboSelectFlight.ValueMember = "intFlightID"
                cboSelectFlight.DisplayMember = "FlightInfo"
                cboSelectFlight.DataSource = dtFlights
                cboSelectFlight.SelectedIndex = -1
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        ' command object for stored procedure
        Dim cmdInsert As OleDbCommand
        Dim cmdCheck As OleDbCommand
        Dim strSQL As String = ""
        Dim intAssignmentCount As Integer

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                            "The application will now close.",
                            Text & " Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

                ' validate pilot selection
            ElseIf cboSelectPilot.SelectedIndex = -1 Then
                MessageBox.Show("Please select a Pilot")
                cboSelectPilot.Focus()

                ' validate flight selection
            ElseIf cboSelectFlight.SelectedIndex = -1 Then
                MessageBox.Show("Please select a Flight")
                cboSelectFlight.Focus()

            Else
                '***************************************
                ' Check If Pilot Is Already Assigned
                '***************************************
                strSQL = "SELECT COUNT(*) FROM TPilotFlights " &
                     "WHERE intPilotID = " & cboSelectPilot.SelectedValue & " " &
                     "AND intFlightID = " & cboSelectFlight.SelectedValue

                cmdCheck = New OleDbCommand(strSQL, m_conAdministrator)
                intAssignmentCount = CInt(cmdCheck.ExecuteScalar())

                If intAssignmentCount > 0 Then
                    MessageBox.Show("This pilot is already assigned to this flight.")
                    cboSelectPilot.Focus()

                Else
                    ' create command for stored procedure
                    cmdInsert = New OleDbCommand("InsertPilotFlightAssignment", m_conAdministrator)
                    cmdInsert.CommandType = CommandType.StoredProcedure

                    ' pass pilot and flight values to stored procedure
                    cmdInsert.Parameters.AddWithValue("@PilotID", cboSelectPilot.SelectedValue)
                    cmdInsert.Parameters.AddWithValue("@FlightID", cboSelectFlight.SelectedValue)

                    ' execute assignment
                    cmdInsert.ExecuteNonQuery()

                    MessageBox.Show("Pilot assigned to flight successfully")

                    ' clear selections after assignment
                    cboSelectPilot.SelectedIndex = -1
                    cboSelectFlight.SelectedIndex = -1
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        ' close the form
        Close()
    End Sub

End Class