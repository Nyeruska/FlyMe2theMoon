Option Explicit On
Imports System.Data.OleDb

' Form: frmUpdatePassenger
'
' Purpose:
' This form allows a logged-in passenger to update their profile
' information such as name, address, city, state, zip, phone, and email.
'
' Tables Used:
' - TPassengers
' - TStates
'
' Notes:
' Phone number is cleaned before saving (digits only).

Public Class frmUpdatePassenger

    Private Sub frmUpdatePassenger_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Declare variables
        Dim strSQL As String = ""
        Dim cmdSelect As OleDbCommand
        Dim drSourceTable As OleDbDataReader
        Dim dt As New DataTable

        Try
            ' open database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error." & vbNewLine &
                                "The application will now close.",
                                Text & " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()

            Else
                ' Load State ComboBox
                strSQL = "SELECT intStateID, strState FROM TStates"

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader
                dt.Load(drSourceTable)
                drSourceTable.Close()

                cboState.ValueMember = "intStateID"
                cboState.DisplayMember = "strState"
                cboState.DataSource = dt

                ' Load Current Passenger Data
                strSQL = "SELECT strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail " &
                         "FROM TPassengers " &
                         "WHERE intPassengerID = " & g_intPassengerID

                cmdSelect = New OleDbCommand(strSQL, m_conAdministrator)
                drSourceTable = cmdSelect.ExecuteReader

                If drSourceTable.Read() Then
                    txtFirstName.Text = drSourceTable("strFirstName").ToString
                    txtLastName.Text = drSourceTable("strLastName").ToString
                    txtAddress.Text = drSourceTable("strAddress").ToString
                    txtCity.Text = drSourceTable("strCity").ToString
                    cboState.SelectedValue = drSourceTable("intStateID")
                    txtZip.Text = drSourceTable("strZip").ToString
                    txtPhone.Text = drSourceTable("strPhoneNumber").ToString
                    txtEmail.Text = drSourceTable("strEmail").ToString
                End If

                drSourceTable.Close()
                CloseDatabaseConnection()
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

        ' STEP 3: Clean Phone Number
        Dim strPhone As String = New String(txtPhone.Text.Where(AddressOf Char.IsDigit).ToArray)

        Try
            ' Validation Section           
            If txtFirstName.Text = "" Then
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

            Else
                ' Open Database Connection
                If OpenDatabaseConnectionSQLServer() = False Then
                    MessageBox.Show("Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Text & " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Close()

                Else
                    ' UPDATE with cleaned phone
                    strSQL = "UPDATE TPassengers SET " &
                             "strFirstName = '" & txtFirstName.Text & "', " &
                             "strLastName = '" & txtLastName.Text & "', " &
                             "strAddress = '" & txtAddress.Text & "', " &
                             "strCity = '" & txtCity.Text & "', " &
                             "intStateID = " & cboState.SelectedValue & ", " &
                             "strZip = '" & txtZip.Text & "', " &
                             "strPhoneNumber = '" & strPhone & "', " &
                             "strEmail = '" & txtEmail.Text & "' " &
                             "WHERE intPassengerID = " & g_intPassengerID

                    cmdUpdate = New OleDbCommand(strSQL, m_conAdministrator)
                    intRowsAffected = cmdUpdate.ExecuteNonQuery()

                    ' Confirm Update
                    If intRowsAffected = 1 Then
                        MessageBox.Show("Update successful")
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