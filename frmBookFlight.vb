' Form Name: frmBookFlight
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows a passenger to select and book a future flight.
'
' Functionality:
' - Loads all future flights into a combo box
' - Calculates flight cost based on business rules
' - Allows user to select seat type
' - Inserts booking into TFlightPassengers table
'
' Notes:
' Cost is calculated using multiple conditions such as miles, seat type, state, and flight history.

Imports System.Data.OleDb

Public Class frmBookFlight

    ' variable to store total cost
    Private decTotalCost As Decimal

    Private Sub frmBookFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' variables for SQL and data handling
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim dt As New DataTable

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

            Else
                ' Load Future Flights into Combo Box
                strSQL = "SELECT intFlightID, strFlightNumber + ' ' + CONVERT(VARCHAR, dtmFlightDate, 101) AS FlightInfo " &
                         "FROM TFlights " &
                         "WHERE dtmFlightDate > GETDATE() " &
                         "ORDER BY dtmFlightDate"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dt.Load(drSourceTable)

                cboSelectFlight.ValueMember = "intFlightID"
                cboSelectFlight.DisplayMember = "FlightInfo"
                cboSelectFlight.DataSource = dt
                cboSelectFlight.SelectedIndex = -1

                drSourceTable.Close()
                lblTotalCost.Text = "$0.00"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnCalculateCost_Click(sender As Object, e As EventArgs) Handles btnCalculateCost.Click

        ' variables for SQL and calculations
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader

        Dim intMiles As Integer
        Dim strPlaneType As String = ""
        Dim strAirportCode As String = ""
        Dim intReservedSeats As Integer = 0
        Dim strState As String = ""
        Dim intFlightCount As Integer = 0

        ' base cost
        decTotalCost = 250D

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

                ' Validation Section
            ElseIf cboSelectFlight.SelectedIndex = -1 Then
                MessageBox.Show("Please select a flight")
                cboSelectFlight.Focus()

            ElseIf radReservedSeat.Checked = False And radCheckInSeat.Checked = False Then
                MessageBox.Show("Please select a seat option")
                radReservedSeat.Focus()

            Else
                ' Get Flight Details
                strSQL = "SELECT TF.intMilesFlown, TPT.strPlaneType, TA.strAirportCode " &
                         "FROM TFlights TF " &
                         "JOIN TPlanes TP ON TF.intPlaneID = TP.intPlaneID " &
                         "JOIN TPlaneTypes TPT ON TP.intPlaneTypeID = TPT.intPlaneTypeID " &
                         "JOIN TAirports TA ON TF.intToAirportID = TA.intAirportID " &
                         "WHERE TF.intFlightID = " & cboSelectFlight.SelectedValue

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    intMiles = CInt(drSourceTable("intMilesFlown"))
                    strPlaneType = drSourceTable("strPlaneType").ToString()
                    strAirportCode = drSourceTable("strAirportCode").ToString()
                End If

                drSourceTable.Close()

                ' Cost Rules (Miles)
                If intMiles > 750 Then
                    decTotalCost += 50D
                End If

                ' Reserved Seats Count
                strSQL = "SELECT COUNT(*) AS ReservedSeats " &
                         "FROM TFlightPassengers " &
                         "WHERE intFlightID = " & cboSelectFlight.SelectedValue

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    intReservedSeats = CInt(drSourceTable("ReservedSeats"))
                End If

                drSourceTable.Close()

                If intReservedSeats > 8 Then
                    decTotalCost += 100D
                ElseIf intReservedSeats < 4 Then
                    decTotalCost -= 50D
                End If

                ' Plane Type Adjustment
                If strPlaneType = "Airbus A350" Then
                    decTotalCost += 35D
                ElseIf strPlaneType = "Boeing 747-8" Then
                    decTotalCost -= 25D
                End If

                ' Airport Adjustment
                If strAirportCode = "MIA" Then
                    decTotalCost += 15D
                End If

                ' Seat Type Adjustment
                If radReservedSeat.Checked = True Then
                    decTotalCost += 125D
                End If

                ' Get Passenger State
                strSQL = "SELECT TS.strState " &
                         "FROM TPassengers TP " &
                         "JOIN TStates TS ON TP.intStateID = TS.intStateID " &
                         "WHERE TP.intPassengerID = " & g_intPassengerID

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    strState = drSourceTable("strState").ToString()
                End If

                drSourceTable.Close()

                ' State Discount
                If strState = "Ohio" Then
                    decTotalCost = decTotalCost * 0.9D
                ElseIf strState = "Kentucky" Then
                    decTotalCost = decTotalCost * 0.95D
                End If

                ' Loyalty Discount (Flight Count)
                strSQL = "SELECT COUNT(*) AS FlightCount " &
                         "FROM TFlightPassengers " &
                         "WHERE intPassengerID = " & g_intPassengerID

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    intFlightCount = CInt(drSourceTable("FlightCount"))
                End If

                drSourceTable.Close()

                If intFlightCount > 10 Then
                    decTotalCost = decTotalCost * 0.8D
                ElseIf intFlightCount > 5 Then
                    decTotalCost = decTotalCost * 0.9D
                End If

                ' display total cost
                lblTotalCost.Text = FormatCurrency(decTotalCost)
                CloseDatabaseConnection()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub

    Private Sub btnBookFlight_Click(sender As Object, e As EventArgs) Handles btnBookFlight.Click

        ' variables for insert
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim cmdInsert As OleDbCommand
        Dim intNewID As Integer
        Dim strSeat As String = ""
        Dim intAlreadyBooked As Integer

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

                ' Validation Section
            ElseIf cboSelectFlight.SelectedIndex = -1 Then
                MessageBox.Show("Please select a flight")
                cboSelectFlight.Focus()

            ElseIf radReservedSeat.Checked = False And radCheckInSeat.Checked = False Then
                MessageBox.Show("Please select a seat option")
                radReservedSeat.Focus()

            ElseIf lblTotalCost.Text = "$0.00" Then
                MessageBox.Show("Please calculate the flight cost first")
                btnCalculateCost.Focus()

            Else
                ' determine seat type
                If radReservedSeat.Checked = True Then
                    strSeat = "Reserved"
                ElseIf radCheckInSeat.Checked = True Then
                    strSeat = "Check-In"
                End If

                ' Check if Passenger Already Booked Flight
                strSQL = "SELECT COUNT(*) AS AlreadyBooked " &
         "FROM TFlightPassengers " &
         "WHERE intFlightID = " & cboSelectFlight.SelectedValue & " " &
         "AND intPassengerID = " & g_intPassengerID

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    intAlreadyBooked = CInt(drSourceTable("AlreadyBooked"))
                End If

                drSourceTable.Close()

                If intAlreadyBooked > 0 Then
                    MessageBox.Show("You have already booked this flight.")
                    cboSelectFlight.Focus()
                Else
                    ' determine seat type
                    If radReservedSeat.Checked = True Then
                        strSeat = "Reserved"
                    ElseIf radCheckInSeat.Checked = True Then
                        strSeat = "Check-In"
                    End If

                    ' keep your Get New ID and Insert Booking code here
                End If

                ' Get New ID 
                strSQL = "SELECT MAX(intFlightPassengerID) + 1 AS NewID FROM TFlightPassengers"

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

                ' Insert Booking
                strSQL = "INSERT INTO TFlightPassengers (intFlightPassengerID, intFlightID, intPassengerID, strSeat) " &
                         "VALUES (" & intNewID & ", " & cboSelectFlight.SelectedValue & ", " & g_intPassengerID & ", '" & strSeat & "')"

                cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                cmdInsert.ExecuteNonQuery()

                MessageBox.Show("Flight booked successfully. Total Cost: " & lblTotalCost.Text)

                ' clear form
                cboSelectFlight.SelectedIndex = -1
                radReservedSeat.Checked = False
                radCheckInSeat.Checked = False
                lblTotalCost.Text = "$0.00"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        ' close form
        Close()
    End Sub

End Class