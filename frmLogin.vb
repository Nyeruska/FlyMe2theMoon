' Form Name: frmLogin
' Author: Nyerus Lomomba
' Date:
' Purpose:
' This form allows users to log into the FlyMe2theMoon system.
'
' Functionality:
' - Validates username and password input
' - Checks credentials against TUserLogins table
' - Determines user role (Passenger, Pilot, Attendant, Admin)
' - Opens the correct main menu based on role
' - Allows new passengers to register
'
' Notes:
' Uses parameterized query for login validation.

Imports System.Data.OleDb

Public Class frmLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        ' variables for SQL and data handling
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader

        Dim strRole As String = ""
        Dim intID As Integer = 0

        Try
            ' check database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

                ' Validation Section
            ElseIf txtUsername.Text = "" Then
                MessageBox.Show("User Name is required.")
                txtUsername.Focus()

            ElseIf txtPassword.Text = "" Then
                MessageBox.Show("Password is required.")
                txtPassword.Focus()

            Else
                ' Check Login Credentials
                strSQL = "SELECT strRole, intUserID " &
                         "FROM TUserLogins " &
                         "WHERE strUserName = ? AND strPassword = ?"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)

                ' pass parameters to query
                cmdSelect.Parameters.AddWithValue("@Username", txtUsername.Text)
                cmdSelect.Parameters.AddWithValue("@Password", txtPassword.Text)

                drSourceTable = cmdSelect.ExecuteReader

                ' If user is found
                If drSourceTable.Read() = True Then
                    strRole = drSourceTable("strRole").ToString.ToLower()
                    intID = CInt(drSourceTable("intUserID"))
                Else
                    MessageBox.Show("Invalid username or password.")
                End If

                drSourceTable.Close()
                CloseDatabaseConnection()

                ' Role-Based Navigation
                If strRole = "passenger" Then
                    g_intPassengerID = intID
                    Dim frmMainPassenger As New frmMainPassenger
                    frmMainPassenger.ShowDialog()

                ElseIf strRole = "pilot" Then
                    g_intPilotID = intID
                    Dim frmMainPilot As New frmMainPilot
                    frmMainPilot.ShowDialog()

                ElseIf strRole = "attendant" Then
                    g_intAttendantID = intID
                    Dim frmMainAttendant As New frmMainAttendant
                    frmMainAttendant.ShowDialog()

                ElseIf strRole = "admin" Then
                    g_intAdminID = intID
                    Dim frmAdminMainMenu As New frmAdminMainMenu
                    frmAdminMainMenu.ShowDialog()

                ElseIf strRole <> "" Then
                    MessageBox.Show("User role not recognized.")
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub


    Private Sub btnNewPassenger_Click(sender As Object, e As EventArgs) Handles btnNewPassenger.Click

        ' open Add Passenger form
        Dim frmAddPassenger As New frmAddPassenger
        frmAddPassenger.ShowDialog()

    End Sub


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        ' close the form
        Close()

    End Sub

End Class