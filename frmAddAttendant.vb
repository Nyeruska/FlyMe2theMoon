' Form Name: frmAddAttendant
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows the Admin to add a new attendant into the system.
'
' Functionality:
' - Validates attendant input fields
' - Generates a new Attendant ID
' - Inserts a new attendant record into the TAttendants table
'
' Notes:
' Manual primary key generation is used (MAX + 1).

Imports System.Data.OleDb

Public Class frmAddAttendant

    Private Sub frmAddAttendant_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Default termination date 

        txtDateOfTermination.Text = "1/1/2099"

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        ' variables for SQL and insert operations

        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim cmdInsert As OleDbCommand
        Dim cmdCheck As OleDbCommand
        Dim intNewID As Integer
        Dim intEmployeeCount As Integer

        ' variables for login
        Dim intLoginID As Integer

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

            ElseIf txtEmployeeID.Text = "" Then
                MessageBox.Show("Employee ID is required")
                txtEmployeeID.Focus()

            ElseIf txtDateOfHire.Text = "" Then
                MessageBox.Show("Date Of Hire is required")
                txtDateOfHire.Focus()

                ' Login Validation Section

            ElseIf txtUsername.Text = "" Then
                MessageBox.Show("Username is required")
                txtUsername.Focus()

            ElseIf txtPassword.Text = "" Then
                MessageBox.Show("Password is required")
                txtPassword.Focus()

            Else
                ' Check If Employee ID Already Exists

                strSQL = "SELECT COUNT(*) FROM TAttendants " &
                         "WHERE strEmployeeID = '" & txtEmployeeID.Text & "'"

                cmdCheck = New OleDbCommand(strSQL, m_conAdministrator)
                intEmployeeCount = CInt(cmdCheck.ExecuteScalar())

                If intEmployeeCount > 0 Then
                    MessageBox.Show("Employee ID already exists.")
                    txtEmployeeID.Focus()

                Else

                    ' Get New Attendant ID 

                    strSQL = "SELECT MAX(intAttendantID) + 1 AS NewID FROM TAttendants"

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

                    ' Insert into TAttendants

                    strSQL = "INSERT INTO TAttendants (intAttendantID, strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination) " &
                             "VALUES (" & intNewID & ", '" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" & txtEmployeeID.Text & "', '" &
                             CDate(txtDateOfHire.Text) & "', '1/1/2099')"

                    cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                    cmdInsert.ExecuteNonQuery()

                    ' Get New Login ID (MAX + 1)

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
                             "VALUES (" & intLoginID & ", '" & txtUsername.Text & "', '" & txtPassword.Text & "', 'attendant', " & intNewID & ")"

                    cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                    cmdInsert.ExecuteNonQuery()

                    MessageBox.Show("Attendant added successfully")

                    txtFirstName.Clear()
                    txtLastName.Clear()
                    txtEmployeeID.Clear()
                    txtDateOfHire.Clear()
                    txtUsername.Clear()
                    txtPassword.Clear()

                    txtFirstName.Focus()
                End If

                CloseDatabaseConnection()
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