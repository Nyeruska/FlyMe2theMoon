' Form Name: frmAddPassenger
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows a new passenger to be added to the system.
'
' Functionality:
' - Loads states into a combo box
' - Validates all user input fields
' - Generates a new Passenger ID
' - Inserts passenger into TPassengers table
' - Creates login credentials in TUserLogins table
'
' Notes:
' Manual primary key generation is used (MAX + 1).

Imports System.Data.OleDb

Public Class frmAddPassenger

    Private Sub frmAddPassenger_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
                ' load states into combo box
                strSQL = "SELECT intStateID, strState FROM TStates"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dt.Load(drSourceTable)

                cboState.ValueMember = "intStateID"
                cboState.DisplayMember = "strState"
                cboState.DataSource = dt
                cboState.SelectedIndex = -1

                drSourceTable.Close()
                CloseDatabaseConnection()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        ' variables for SQL and insert operations
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim cmdInsert As OleDbCommand

        ' variables for IDs
        Dim intPassengerID As Integer
        Dim intLoginID As Integer
        Dim intRowsAffected As Integer

        ' CLEAN PHONE NUMBER (Step 3)
        Dim strPhone As String = New String(txtPhone.Text.Where(AddressOf Char.IsDigit).ToArray)

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

                ' Validation Section
            ElseIf txtFirstName.Text = "" Then
                MessageBox.Show("First Name is required")
                txtFirstName.Focus()

            ElseIf txtLastName.Text = "" Then
                MessageBox.Show("Last Name is required")
                txtLastName.Focus()

            ElseIf txtAddress.Text = "" Then
                MessageBox.Show("Address is required")
                txtAddress.Focus()

            ElseIf txtCity.Text = "" Then
                MessageBox.Show("City is required")
                txtCity.Focus()

            ElseIf cboState.SelectedIndex = -1 Then
                MessageBox.Show("State is required")
                cboState.Focus()

            ElseIf txtZip.Text = "" Then
                MessageBox.Show("Zip is required")
                txtZip.Focus()

            ElseIf txtPhone.Text = "" Then
                MessageBox.Show("Phone Number is required")
                txtPhone.Focus()

            ElseIf txtEmail.Text = "" Then
                MessageBox.Show("Email is required")
                txtEmail.Focus()

            ElseIf txtEmail.Text.Contains("@") = False Then
                MessageBox.Show("Email must contain an @")
                txtEmail.Focus()

                ' login validation
            ElseIf txtUsername.Text = "" Then
                MessageBox.Show("Username is required")
                txtUsername.Focus()

            ElseIf txtPassword.Text = "" Then
                MessageBox.Show("Password is required")
                txtPassword.Focus()

            Else
                ' Get New Passenger ID 
                strSQL = "SELECT MAX(intPassengerID) + 1 AS NewID FROM TPassengers"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    If IsDBNull(drSourceTable("NewID")) = True Then
                        intPassengerID = 1
                    Else
                        intPassengerID = CInt(drSourceTable("NewID"))
                    End If
                End If

                drSourceTable.Close()

                ' Insert into TPassengers
                strSQL = "INSERT INTO TPassengers (intPassengerID, strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail) " &
                         "VALUES (" & intPassengerID & ", '" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" &
                         txtAddress.Text & "', '" & txtCity.Text & "', " & cboState.SelectedValue & ", '" &
                         txtZip.Text & "', '" & strPhone &
                         "', '" & txtEmail.Text & "')"

                cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                intRowsAffected = cmdInsert.ExecuteNonQuery()

                ' Get New Login ID
                strSQL = "SELECT MAX(intUserLoginID) + 1 AS NewLoginID FROM TUserLogins"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    If IsDBNull(drSourceTable("NewLoginID")) = True Then
                        intLoginID = 1
                    Else
                        intLoginID = CInt(drSourceTable("NewLoginID"))
                    End If
                End If

                drSourceTable.Close()

                ' Insert into TUserLogins
                strSQL = "INSERT INTO TUserLogins (intUserLoginID, strUserName, strPassword, strRole, intUserID) " &
                         "VALUES (" & intLoginID & ", '" & txtUsername.Text & "', '" & txtPassword.Text & "', 'passenger', " & intPassengerID & ")"

                cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                cmdInsert.ExecuteNonQuery()

                MessageBox.Show("Passenger account created successfully")

                ' close connection and form
                CloseDatabaseConnection()
                Close()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
End Class