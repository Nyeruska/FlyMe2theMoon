' Form Name: frmCreateFlight
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows the Admin to create a new future flight.
'
' Functionality:
' - Loads airports into From and To combo boxes
' - Loads planes into a combo box
' - Validates all flight input fields
' - Generates a new Flight ID
' - Inserts a new flight into the TFlights table
'
' Notes:
' Only future flights can be created (date must be greater than today).

Imports System.Data.OleDb

Public Class frmCreateFlight

    Private Sub frmCreateFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' variables for SQL and data handling
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim dtAirports As New DataTable
        Dim dtPlanes As New DataTable

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

            Else
                ' set date and time picker formats
                dtmFlightDate.Format = DateTimePickerFormat.Short

                dtmDepartureTime.Format = DateTimePickerFormat.Time
                dtmDepartureTime.ShowUpDown = True

                dtmLandingTime.Format = DateTimePickerFormat.Time
                dtmLandingTime.ShowUpDown = True

                ' Load Airports into Combo Boxes
                strSQL = "SELECT intAirportID, strAirportCity + ' (' + strAirportCode + ')' AS AirportName " &
                         "FROM TAirports ORDER BY strAirportCity"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtAirports.Load(drSourceTable)
                drSourceTable.Close()

                cboFromAirport.ValueMember = "intAirportID"
                cboFromAirport.DisplayMember = "AirportName"
                cboFromAirport.DataSource = dtAirports.Copy()
                cboFromAirport.SelectedIndex = -1

                cboToAirport.ValueMember = "intAirportID"
                cboToAirport.DisplayMember = "AirportName"
                cboToAirport.DataSource = dtAirports
                cboToAirport.SelectedIndex = -1

                ' Load Planes into Combo Box
                strSQL = "SELECT intPlaneID, strPlaneNumber FROM TPlanes ORDER BY strPlaneNumber"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtPlanes.Load(drSourceTable)
                drSourceTable.Close()

                cboPlane.ValueMember = "intPlaneID"
                cboPlane.DisplayMember = "strPlaneNumber"
                cboPlane.DataSource = dtPlanes
                cboPlane.SelectedIndex = -1

                CloseDatabaseConnection()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub

    Private Sub btnCreateFlight_Click(sender As Object, e As EventArgs) Handles btnCreateFlight.Click

        ' variables for SQL and insert operations
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim cmdInsert As OleDbCommand
        Dim intNewID As Integer

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

                ' Validation Section
            ElseIf txtFlightNumber.Text = "" Then
                MessageBox.Show("Flight Number is required")
                txtFlightNumber.Focus()

            ElseIf cboFromAirport.SelectedIndex = -1 Then
                MessageBox.Show("From Airport is required")
                cboFromAirport.Focus()

            ElseIf cboToAirport.SelectedIndex = -1 Then
                MessageBox.Show("To Airport is required")
                cboToAirport.Focus()

            ElseIf txtMiles.Text = "" Then
                MessageBox.Show("Miles Flown is required")
                txtMiles.Focus()

            ElseIf cboPlane.SelectedIndex = -1 Then
                MessageBox.Show("Plane is required")
                cboPlane.Focus()

            ElseIf dtmFlightDate.Value.Date <= Date.Today Then
                MessageBox.Show("Flight date must be greater than today")
                dtmFlightDate.Focus()

            Else
                ' Get New Flight ID (MAX + 1)
                strSQL = "SELECT MAX(intFlightID) + 1 AS NewID FROM TFlights"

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

                ' Insert into TFlights
                strSQL = "INSERT INTO TFlights (intFlightID, strFlightNumber, dtmFlightDate, dtmTimeofDeparture, dtmTimeOfLanding, intFromAirportID, intToAirportID, intMilesFlown, intPlaneID) " &
                         "VALUES (" & intNewID & ", '" & txtFlightNumber.Text & "', '" & dtmFlightDate.Value.Date & "', '" &
                         dtmDepartureTime.Value & "', '" & dtmLandingTime.Value & "', " & cboFromAirport.SelectedValue & ", " &
                         cboToAirport.SelectedValue & ", " & txtMiles.Text & ", " & cboPlane.SelectedValue & ")"

                cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                cmdInsert.ExecuteNonQuery()

                MessageBox.Show("Flight created successfully")

                ' clear fields after insert
                txtFlightNumber.Clear()
                txtMiles.Clear()
                cboFromAirport.SelectedIndex = -1
                cboToAirport.SelectedIndex = -1
                cboPlane.SelectedIndex = -1

                dtmFlightDate.Value = Date.Today
                dtmDepartureTime.Value = Date.Now
                dtmLandingTime.Value = Date.Now

                txtFlightNumber.Focus()
            End If

            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        ' close the form
        Close()

    End Sub

End Class