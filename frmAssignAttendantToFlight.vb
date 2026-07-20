' Form Name: frmAssignAttendantToFlight
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows the Admin to assign an attendant to a future flight.
'
' Functionality:
' - Loads attendants into a combo box
' - Loads future flights into a combo box
' - Validates selections
' - Generates a new AttendantFlight ID
' - Inserts assignment into TAttendantFlights table
'
' Notes:
' Uses manual primary key generation (MAX + 1).

Imports System.Data.OleDb

Public Class frmAssignAttendantToFlight

    Private Sub frmAssignAttendantToFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' variables for SQL and data handling
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim dtAttendants As New DataTable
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
                ' Load Attendants into Combo Box
                strSQL = "SELECT intAttendantID, strLastName + ', ' + strFirstName AS AttendantName " &
                         "FROM TAttendants ORDER BY strLastName, strFirstName"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtAttendants.Load(drSourceTable)
                drSourceTable.Close()

                cboSelectAttendant.ValueMember = "intAttendantID"
                cboSelectAttendant.DisplayMember = "AttendantName"
                cboSelectAttendant.DataSource = dtAttendants
                cboSelectAttendant.SelectedIndex = -1

                ' Load Future Flights into Combo Box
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

        ' variables for SQL and insert
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim cmdInsert As OleDbCommand
        Dim cmdCheck As OleDbCommand
        Dim intNewID As Integer
        Dim intAssignmentCount As Integer

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                            "The application will now close.",
                            Text & " Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

                ' Validation Section
            ElseIf cboSelectAttendant.SelectedIndex = -1 Then
                MessageBox.Show("Please select an Attendant")
                cboSelectAttendant.Focus()

            ElseIf cboSelectFlight.SelectedIndex = -1 Then
                MessageBox.Show("Please select a Flight")
                cboSelectFlight.Focus()

            Else
                ' Check If Attendant Is Already Assigned
                strSQL = "SELECT COUNT(*) FROM TAttendantFlights " &
                     "WHERE intAttendantID = " & cboSelectAttendant.SelectedValue & " " &
                     "AND intFlightID = " & cboSelectFlight.SelectedValue

                cmdCheck = New OleDbCommand(strSQL, m_conAdministrator)
                intAssignmentCount = CInt(cmdCheck.ExecuteScalar())

                If intAssignmentCount > 0 Then
                    MessageBox.Show("This attendant is already assigned to this flight.")
                    cboSelectAttendant.Focus()

                Else
                    ' Get New AttendantFlight ID (MAX + 1)
                    strSQL = "SELECT MAX(intAttendantFlightID) + 1 AS NewID FROM TAttendantFlights"

                    cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                    drSourceTable = cmdSelect.ExecuteReader

                    If drSourceTable.Read() Then
                        If IsDBNull(drSourceTable("NewID")) = True Then
                            intNewID = 1
                        Else
                            intNewID = CInt(drSourceTable("NewID"))
                        End If
                    End If

                    drSourceTable.Close()

                    ' Insert Assignment into TAttendantFlights
                    strSQL = "INSERT INTO TAttendantFlights (intAttendantFlightID, intAttendantID, intFlightID) " &
                         "VALUES (" & intNewID & ", " & cboSelectAttendant.SelectedValue & ", " & cboSelectFlight.SelectedValue & ")"

                    cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                    cmdInsert.ExecuteNonQuery()

                    MessageBox.Show("Attendant assigned to flight successfully")

                    cboSelectAttendant.SelectedIndex = -1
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