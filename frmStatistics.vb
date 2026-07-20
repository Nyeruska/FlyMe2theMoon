' Form Name: frmStatistics
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form displays statistical information for the FlyMe2theMoon system.
'
' Functionality:
' - Displays total number of customers
' - Displays total number of flights
' - Displays average miles flown
' - Displays total miles flown by each pilot
' - Displays total miles flown by each attendant
'
' Notes:
' Uses SQL aggregate functions (COUNT, AVG, SUM) and JOINs to retrieve data.

Imports System.Data.OleDb

Public Class frmStatistics

    Private Sub btnLoadStatistics_Click(sender As Object, e As EventArgs) Handles btnLoadStatistics.Click

        ' declare variables for SQL execution
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader

        Try
            ' clear list boxes before loading new data
            lstPilotMiles.Items.Clear()
            lstAttendantMiles.Items.Clear()

            ' add headings
            lstPilotMiles.Items.Add("Pilot Miles")
            lstPilotMiles.Items.Add("--------------------------------")

            lstAttendantMiles.Items.Add("Attendant Miles")
            lstAttendantMiles.Items.Add("--------------------------------")

            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

            Else
                ' Get Total Customers
                strSQL = "SELECT COUNT(*) AS TotalCustomers FROM TPassengers"
                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    lblTotalCustomers.Text = drSourceTable("TotalCustomers").ToString()
                End If

                drSourceTable.Close()

                ' Get Total Flights
                strSQL = "SELECT COUNT(*) AS TotalFlights FROM TFlights"
                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    lblTotalFlights.Text = drSourceTable("TotalFlights").ToString()
                End If

                drSourceTable.Close()

                ' Get Average Miles Flown
                strSQL = "SELECT AVG(intMilesFlown) AS AverageMiles FROM TFlights"
                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    lblAverageMiles.Text = FormatNumber(drSourceTable("AverageMiles"), 0)
                End If

                drSourceTable.Close()

                ' Get Pilot Miles (JOIN + SUM)
                strSQL = "SELECT TP.strLastName + ', ' + TP.strFirstName AS PilotName, SUM(TF.intMilesFlown) AS TotalMiles " &
                         "FROM TPilots TP " &
                         "JOIN TPilotFlights TPF ON TP.intPilotID = TPF.intPilotID " &
                         "JOIN TFlights TF ON TPF.intFlightID = TF.intFlightID " &
                         "GROUP BY TP.strLastName, TP.strFirstName " &
                         "ORDER BY TP.strLastName, TP.strFirstName"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                ' load pilot miles
                While drSourceTable.Read()
                    lstPilotMiles.Items.Add(drSourceTable("PilotName").ToString() & " - " &
                                            drSourceTable("TotalMiles").ToString() & " miles")
                End While

                drSourceTable.Close()

                ' Get Attendant Miles (JOIN + SUM)
                strSQL = "SELECT TA.strLastName + ', ' + TA.strFirstName AS AttendantName, SUM(TF.intMilesFlown) AS TotalMiles " &
                         "FROM TAttendants TA " &
                         "JOIN TAttendantFlights TAF ON TA.intAttendantID = TAF.intAttendantID " &
                         "JOIN TFlights TF ON TAF.intFlightID = TF.intFlightID " &
                         "GROUP BY TA.strLastName, TA.strFirstName " &
                         "ORDER BY TA.strLastName, TA.strFirstName"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                ' load attendant miles into list box
                While drSourceTable.Read()
                    lstAttendantMiles.Items.Add(drSourceTable("AttendantName").ToString() & " - " &
                                                drSourceTable("TotalMiles").ToString() & " miles")
                End While

                drSourceTable.Close()

                ' close database connection
                CloseDatabaseConnection()
            End If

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