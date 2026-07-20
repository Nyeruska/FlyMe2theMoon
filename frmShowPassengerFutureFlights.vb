Option Explicit On
Imports System.Data.OleDb

' Form: frmShowPassengerFutureFlights
'
' Purpose:
' This form displays all future flights for the logged-in passenger.
'
' Tables Used:
' - TFlights
' - TFlightPassengers
'

Public Class frmShowPassengerFutureFlights

    Private Sub frmShowPassengerFutureFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Declare variables
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader

        Try
            ' Clear ListBox
            lstFutureFlights.Items.Clear()

            ' Open Database Connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

            Else
                ' Build SQL Query (Future Flights)
                strSQL = "SELECT F.strFlightNumber, F.dtmFlightDate, F.dtmTimeOfDeparture, F.dtmTimeOfLanding, F.intMilesFlown " &
                         "FROM TFlights F " &
                         "INNER JOIN TFlightPassengers PF ON F.intFlightID = PF.intFlightID " &
                         "WHERE PF.intPassengerID = " & g_intPassengerID & " " &
                         "AND CONVERT(DATE, F.dtmFlightDate) >= CONVERT(DATE, GETDATE()) " &
                         "ORDER BY F.dtmFlightDate"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                ' Check if no records found
                If drSourceTable.HasRows = False Then
                    MessageBox.Show("No future flights found for this passenger.")
                End If

                ' Load Data into ListBox
                While drSourceTable.Read()
                    lstFutureFlights.Items.Add(
                        drSourceTable("strFlightNumber").ToString & "   " &
                        CDate(drSourceTable("dtmFlightDate")).ToShortDateString & "   " &
                        CDate(drSourceTable("dtmTimeOfDeparture")).ToShortTimeString & "   " &
                        CDate(drSourceTable("dtmTimeOfLanding")).ToShortTimeString & "   " &
                        drSourceTable("intMilesFlown").ToString & " miles"
                    )
                End While

                ' Close connection
                drSourceTable.Close()
                CloseDatabaseConnection()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        ' Close form
        Close()

    End Sub

End Class