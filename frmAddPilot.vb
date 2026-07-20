' Form Name: frmAddPilot
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows the Admin to add a new Pilot into the system.
'
' Functionality:
' - Loads pilot roles into a combo box from the TPilotRoles table
' - Validates user input fields
' - Calls stored procedure InsertPilot to insert a new pilot record
' - Clears form after successful insert
'
' Notes:
' Uses OleDb connection and stored procedures for database interaction.

Imports System.Data.OleDb

Public Class frmAddPilot

    Private Sub frmAddPilot_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' variables for SQL query and data handling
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
                ' Default termination date 
                txtDateOfTermination.Text = "1/1/2099"

                ' Load Pilot Roles
                strSQL = "SELECT intPilotRoleID, strPilotRole FROM TPilotRoles ORDER BY strPilotRole"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dt.Load(drSourceTable)

                cboPilotRole.ValueMember = "intPilotRoleID"
                cboPilotRole.DisplayMember = "strPilotRole"
                cboPilotRole.DataSource = dt
                cboPilotRole.SelectedIndex = -1

                drSourceTable.Close()
                CloseDatabaseConnection()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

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

            ElseIf txtDateOfLicense.Text = "" Then
                MessageBox.Show("Date Of License is required")
                txtDateOfLicense.Focus()

            ElseIf cboPilotRole.SelectedIndex = -1 Then
                MessageBox.Show("Pilot Role is required")
                cboPilotRole.Focus()

                ' Login Validation Section
            ElseIf txtUserName.Text = "" Then
                MessageBox.Show("Username is required")
                txtUserName.Focus()

            ElseIf txtPassword.Text = "" Then
                MessageBox.Show("Password is required")
                txtPassword.Focus()

            Else
                ' Check If Employee ID Already Exists
                strSQL = "SELECT COUNT(*) FROM TPilots " &
                         "WHERE strEmployeeID = '" & txtEmployeeID.Text & "'"

                cmdCheck = New OleDbCommand(strSQL, m_conAdministrator)
                intEmployeeCount = CInt(cmdCheck.ExecuteScalar())

                If intEmployeeCount > 0 Then
                    MessageBox.Show("Employee ID already exists.")
                    txtEmployeeID.Focus()

                Else
                    ' Get New Pilot ID
                    strSQL = "SELECT MAX(intPilotID) + 1 AS NewID FROM TPilots"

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

                    ' Insert into TPilots
                    strSQL = "INSERT INTO TPilots (intPilotID, strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination, dtmDateOfLicense, intPilotRoleID) " &
                             "VALUES (" & intNewID & ", '" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" & txtEmployeeID.Text & "', '" &
                             CDate(txtDateOfHire.Text) & "', '1/1/2099', '" & CDate(txtDateOfLicense.Text) & "', " & cboPilotRole.SelectedValue & ")"

                    cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                    cmdInsert.ExecuteNonQuery()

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
                             "VALUES (" & intLoginID & ", '" & txtUserName.Text & "', '" & txtPassword.Text & "', 'pilot', " & intNewID & ")"

                    cmdInsert = New OleDbCommand(strSQL, m_conAdministrator)
                    cmdInsert.ExecuteNonQuery()

                    MessageBox.Show("Pilot added successfully")

                    txtFirstName.Clear()
                    txtLastName.Clear()
                    txtEmployeeID.Clear()
                    txtDateOfHire.Clear()
                    txtDateOfLicense.Clear()
                    txtUserName.Clear()
                    txtPassword.Clear()
                    cboPilotRole.SelectedIndex = -1

                    txtDateOfTermination.Text = "1/1/2099"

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