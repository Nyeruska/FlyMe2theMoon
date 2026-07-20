

' Form: frmUpdateAttendantAdmin
'
' Purpose:
' This form allows the Admin to select an attendant, view the
' attendant's current information, and update that attendant's record.
'
' Tables Used:
' - TAttendants
'
' 

Option Explicit On
Imports System.Data.OleDb

Public Class frmUpdateAttendantAdmin

    Private blnLoading As Boolean = False

    Private Sub frmUpdateAttendantAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim dtAttendants As New DataTable

        Try
            blnLoading = True

            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

            Else
                strSQL = "SELECT intAttendantID, strLastName + ', ' + strFirstName AS AttendantName " &
                         "FROM TAttendants ORDER BY strLastName, strFirstName"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dtAttendants.Load(drSourceTable)
                drSourceTable.Close()

                cboAttendant.ValueMember = "intAttendantID"
                cboAttendant.DisplayMember = "AttendantName"
                cboAttendant.DataSource = dtAttendants
                cboAttendant.SelectedIndex = -1

                CloseDatabaseConnection()
            End If

            blnLoading = False

        Catch ex As Exception
            blnLoading = False
            MessageBox.Show(ex.Message)
            CloseDatabaseConnection()
        End Try

    End Sub


    Private Sub cboAttendant_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAttendant.SelectedIndexChanged

        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader

        Try
            If blnLoading = False And cboAttendant.SelectedIndex <> -1 Then

                If OpenDatabaseConnectionSQLServer() = False Then
                    MessageBox.Show("Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Text & " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Close()

                Else
                    strSQL = "SELECT strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination " &
                             "FROM TAttendants WHERE intAttendantID = " & cboAttendant.SelectedValue

                    cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                    drSourceTable = cmdSelect.ExecuteReader

                    If drSourceTable.Read() Then
                        txtFirstName.Text = drSourceTable("strFirstName").ToString
                        txtLastName.Text = drSourceTable("strLastName").ToString
                        txtEmployeeID.Text = drSourceTable("strEmployeeID").ToString
                        txtDateOfHire.Text = CDate(drSourceTable("dtmDateOfHire")).ToShortDateString
                        txtDateOfTermination.Text = CDate(drSourceTable("dtmDateOfTermination")).ToShortDateString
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

        Dim strSQL As String = ""
        Dim cmdUpdate As OleDbCommand
        Dim intRowsAffected As Integer

        Try
            If cboAttendant.SelectedIndex = -1 Then
                MessageBox.Show("Please select an Attendant")
                cboAttendant.Focus()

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

            Else
                If OpenDatabaseConnectionSQLServer() = False Then
                    MessageBox.Show("Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Text & " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Close()

                Else
                    strSQL = "UPDATE TAttendants SET " &
                             "strFirstName = '" & txtFirstName.Text & "', " &
                             "strLastName = '" & txtLastName.Text & "', " &
                             "strEmployeeID = '" & txtEmployeeID.Text & "', " &
                             "dtmDateOfHire = '" & CDate(txtDateOfHire.Text) & "', " &
                             "dtmDateOfTermination = '" & CDate(txtDateOfTermination.Text) & "' " &
                             "WHERE intAttendantID = " & cboAttendant.SelectedValue

                    cmdUpdate = New OleDbCommand(strSQL, m_conAdministrator)
                    intRowsAffected = cmdUpdate.ExecuteNonQuery()

                    If intRowsAffected = 1 Then
                        MessageBox.Show("Attendant updated successfully")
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