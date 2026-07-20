<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminMainMenu
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnFlightManagement = New System.Windows.Forms.Button()
        Me.btnAttendantManagement = New System.Windows.Forms.Button()
        Me.btnPilotManagement = New System.Windows.Forms.Button()
        Me.btnStatistics = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(70, 467)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(144, 63)
        Me.btnExit.TabIndex = 7
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnFlightManagement
        '
        Me.btnFlightManagement.Location = New System.Drawing.Point(61, 234)
        Me.btnFlightManagement.Name = "btnFlightManagement"
        Me.btnFlightManagement.Size = New System.Drawing.Size(247, 58)
        Me.btnFlightManagement.TabIndex = 6
        Me.btnFlightManagement.Text = "Flight Management"
        Me.btnFlightManagement.UseVisualStyleBackColor = True
        '
        'btnAttendantManagement
        '
        Me.btnAttendantManagement.Location = New System.Drawing.Point(61, 134)
        Me.btnAttendantManagement.Name = "btnAttendantManagement"
        Me.btnAttendantManagement.Size = New System.Drawing.Size(247, 60)
        Me.btnAttendantManagement.TabIndex = 5
        Me.btnAttendantManagement.Text = "Attendant Management"
        Me.btnAttendantManagement.UseVisualStyleBackColor = True
        '
        'btnPilotManagement
        '
        Me.btnPilotManagement.Location = New System.Drawing.Point(61, 33)
        Me.btnPilotManagement.Name = "btnPilotManagement"
        Me.btnPilotManagement.Size = New System.Drawing.Size(246, 63)
        Me.btnPilotManagement.TabIndex = 4
        Me.btnPilotManagement.Text = "Pilot Management"
        Me.btnPilotManagement.UseVisualStyleBackColor = True
        '
        'btnStatistics
        '
        Me.btnStatistics.Location = New System.Drawing.Point(61, 346)
        Me.btnStatistics.Name = "btnStatistics"
        Me.btnStatistics.Size = New System.Drawing.Size(246, 66)
        Me.btnStatistics.TabIndex = 8
        Me.btnStatistics.Text = "Statistics"
        Me.btnStatistics.UseVisualStyleBackColor = True
        '
        'frmAdminMainMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(468, 631)
        Me.Controls.Add(Me.btnStatistics)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnFlightManagement)
        Me.Controls.Add(Me.btnAttendantManagement)
        Me.Controls.Add(Me.btnPilotManagement)
        Me.Name = "frmAdminMainMenu"
        Me.Text = "Admin Main Menu"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnExit As Button
    Friend WithEvents btnFlightManagement As Button
    Friend WithEvents btnAttendantManagement As Button
    Friend WithEvents btnPilotManagement As Button
    Friend WithEvents btnStatistics As Button
End Class
