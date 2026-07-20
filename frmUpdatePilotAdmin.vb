' Form: frmUpdatePilotAdmin
'
' Purpose:
' This form allows the Admin to select a pilot, view the pilot's
' current information, and update that pilot's record.
'
' Tables Used:
' - TPilots
' - TPilotRoles
'
Option Explicit On
Imports System.Data.OleDb


Public Class frmUpdatePilotAdmin

    Private blnLoading As Boolean = False

    Private Sub frmUpdatePilotAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Declare variables
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim dtPilots As New DataTable
        Dim dtRoles As New DataTable

        Try
            blnLoading = True

            ' Open Database Connection            
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

            Else
                ' Load Pilot ComboBox
                strSQL = "SELECT intPilotID, strLastName + ', ' + strFirstName AS PilotName " &
                         "FROM TPilots ORDER BY strLastName, strFirstName"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtPilots.Load(drSourceTable)
                drSourceTable.Close()

                cboPilot.ValueMember = "intPilotID"
                cboPilot.DisplayMember = "PilotName"
                cboPilot.DataSource = dtPilots
                cboPilot.SelectedIndex = -1

                ' Load Pilot Role ComboBox
                strSQL = "SELECT intPilotRoleID, strPilotRole FROM TPilotRoles ORDER BY strPilotRole"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtRoles.Load(drSourceTable)
                drSourceTable.Close()

                cboPilotRole.ValueMember = "intPilotRoleID"
                cboPilotRole.DisplayMember = "strPilotRole"
                cboPilotRole.DataSource = dtRoles
                cboPilotRole.SelectedIndex = -1

                CloseDatabaseConnection()
            End If

            blnLoading = False

        Catch ex As Exception
            blnLoading = False
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub


    Private Sub cboPilot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPilot.SelectedIndexChanged

        ' Declare variables
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader

        Try
            ' Make sure a pilot is selected and form is done loading
            If blnLoading = False And cboPilot.SelectedIndex <> -1 Then

                ' Open Database Connection
                If OpenDatabaseConnectionSQLServer() = False Then
                    MessageBox.Show("Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Text & " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Close()

                Else
                    ' Load Selected Pilot Data
                    strSQL = "SELECT strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination, dtmDateOfLicense, intPilotRoleID " &
                             "FROM TPilots WHERE intPilotID = " & cboPilot.SelectedValue

                    cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                    drSourceTable = cmdSelect.ExecuteReader

                    If drSourceTable.Read() Then
                        txtFirstName.Text = drSourceTable("strFirstName").ToString
                        txtLastName.Text = drSourceTable("strLastName").ToString
                        txtEmployeeID.Text = drSourceTable("strEmployeeID").ToString
                        txtDateOfHire.Text = CDate(drSourceTable("dtmDateOfHire")).ToShortDateString
                        txtDateOfTermination.Text = CDate(drSourceTable("dtmDateOfTermination")).ToShortDateString
                        txtDateOfLicense.Text = CDate(drSourceTable("dtmDateOfLicense")).ToShortDateString
                        cboPilotRole.SelectedValue = drSourceTable("intPilotRoleID")
                    End If

                    drSourceTable.Close()
                    CloseDatabaseConnection()
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub


    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        ' Declare variables
        Dim strSQL As String = ""
        Dim cmdUpdate As OleDbCommand
        Dim intRowsAffected As Integer

        Try
            ' Validate Input
            If cboPilot.SelectedIndex = -1 Then
                MessageBox.Show("Please select a Pilot")
                cboPilot.Focus()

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

            ElseIf txtDateOfTermination.Text = "" Then
                MessageBox.Show("Date Of Termination is required")
                txtDateOfTermination.Focus()

            ElseIf txtDateOfLicense.Text = "" Then
                MessageBox.Show("Date Of License is required")
                txtDateOfLicense.Focus()

            ElseIf cboPilotRole.SelectedIndex = -1 Then
                MessageBox.Show("Pilot Role is required")
                cboPilotRole.Focus()

            Else
                ' Open Database Connection
                If OpenDatabaseConnectionSQLServer() = False Then
                    MessageBox.Show("Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Text & " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Close()

                Else
                    ' Build UPDATE Statement
                    strSQL = "UPDATE TPilots SET " &
                             "strFirstName = '" & txtFirstName.Text & "', " &
                             "strLastName = '" & txtLastName.Text & "', " &
                             "strEmployeeID = '" & txtEmployeeID.Text & "', " &
                             "dtmDateOfHire = '" & CDate(txtDateOfHire.Text) & "', " &
                             "dtmDateOfTermination = '" & CDate(txtDateOfTermination.Text) & "', " &
                             "dtmDateOfLicense = '" & CDate(txtDateOfLicense.Text) & "', " &
                             "intPilotRoleID = " & cboPilotRole.SelectedValue & " " &
                             "WHERE intPilotID = " & cboPilot.SelectedValue

                    cmdUpdate = New OleDbCommand(strSQL, m_conAdministrator)
                    intRowsAffected = cmdUpdate.ExecuteNonQuery()

                    ' Confirm Update
                    If intRowsAffected = 1 Then
                        MessageBox.Show("Pilot updated successfully")
                    Else
                        MessageBox.Show("Update failed")
                    End If

                    CloseDatabaseConnection()
                    Close()
                End If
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