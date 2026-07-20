<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStatistics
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
        Me.lstAttendantMiles = New System.Windows.Forms.ListBox()
        Me.lstPilotMiles = New System.Windows.Forms.ListBox()
        Me.lblAverageMiles = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblTotalFlights = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblTotalCustomers = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnLoadStatistics = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lstAttendantMiles
        '
        Me.lstAttendantMiles.FormattingEnabled = True
        Me.lstAttendantMiles.ItemHeight = 25
        Me.lstAttendantMiles.Location = New System.Drawing.Point(29, 392)
        Me.lstAttendantMiles.Name = "lstAttendantMiles"
        Me.lstAttendantMiles.Size = New System.Drawing.Size(586, 254)
        Me.lstAttendantMiles.TabIndex = 1
        '
        'lstPilotMiles
        '
        Me.lstPilotMiles.FormattingEnabled = True
        Me.lstPilotMiles.ItemHeight = 25
        Me.lstPilotMiles.Location = New System.Drawing.Point(47, 74)
        Me.lstPilotMiles.Name = "lstPilotMiles"
        Me.lstPilotMiles.Size = New System.Drawing.Size(558, 254)
        Me.lstPilotMiles.TabIndex = 0
        '
        'lblAverageMiles
        '
        Me.lblAverageMiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAverageMiles.Location = New System.Drawing.Point(926, 310)
        Me.lblAverageMiles.Name = "lblAverageMiles"
        Me.lblAverageMiles.Size = New System.Drawing.Size(240, 58)
        Me.lblAverageMiles.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(688, 343)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(155, 25)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Average Miles:"
        '
        'lblTotalFlights
        '
        Me.lblTotalFlights.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalFlights.Location = New System.Drawing.Point(926, 186)
        Me.lblTotalFlights.Name = "lblTotalFlights"
        Me.lblTotalFlights.Size = New System.Drawing.Size(240, 58)
        Me.lblTotalFlights.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(688, 205)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(136, 25)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Total Flights:"
        '
        'lblTotalCustomers
        '
        Me.lblTotalCustomers.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalCustomers.Location = New System.Drawing.Point(926, 74)
        Me.lblTotalCustomers.Name = "lblTotalCustomers"
        Me.lblTotalCustomers.Size = New System.Drawing.Size(240, 58)
        Me.lblTotalCustomers.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(688, 86)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(175, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total Customers:"
        '
        'btnLoadStatistics
        '
        Me.btnLoadStatistics.Location = New System.Drawing.Point(693, 511)
        Me.btnLoadStatistics.Name = "btnLoadStatistics"
        Me.btnLoadStatistics.Size = New System.Drawing.Size(247, 70)
        Me.btnLoadStatistics.TabIndex = 2
        Me.btnLoadStatistics.Text = "Load Statistics"
        Me.btnLoadStatistics.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(1006, 511)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(119, 70)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmStatistics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1275, 749)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblTotalCustomers)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblTotalFlights)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblAverageMiles)
        Me.Controls.Add(Me.lstAttendantMiles)
        Me.Controls.Add(Me.lstPilotMiles)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnLoadStatistics)
        Me.Name = "frmStatistics"
        Me.Text = "Statistics"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblAverageMiles As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblTotalFlights As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblTotalCustomers As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lstAttendantMiles As ListBox
    Friend WithEvents lstPilotMiles As ListBox
    Friend WithEvents btnLoadStatistics As Button
    Friend WithEvents btnExit As Button
End Class
