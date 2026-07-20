<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCreateFlight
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboPlane = New System.Windows.Forms.ComboBox()
        Me.cboToAirport = New System.Windows.Forms.ComboBox()
        Me.cboFromAirport = New System.Windows.Forms.ComboBox()
        Me.txtMiles = New System.Windows.Forms.TextBox()
        Me.txtFlightNumber = New System.Windows.Forms.TextBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnCreateFlight = New System.Windows.Forms.Button()
        Me.dtmFlightDate = New System.Windows.Forms.DateTimePicker()
        Me.dtmDepartureTime = New System.Windows.Forms.DateTimePicker()
        Me.dtmLandingTime = New System.Windows.Forms.DateTimePicker()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(48, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(122, 25)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Flight Date:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(48, 44)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(152, 25)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "Flight Number:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(48, 509)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 25)
        Me.Label8.TabIndex = 35
        Me.Label8.Text = "Plane:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(53, 443)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 25)
        Me.Label7.TabIndex = 34
        Me.Label7.Text = "Miles:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(48, 387)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(112, 25)
        Me.Label6.TabIndex = 33
        Me.Label6.Text = "To Airport:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(48, 321)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(136, 25)
        Me.Label5.TabIndex = 32
        Me.Label5.Text = "From Airport:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(48, 249)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(148, 25)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Landing Time:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(48, 176)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(166, 25)
        Me.Label3.TabIndex = 30
        Me.Label3.Text = "Departure Time:"
        '
        'cboPlane
        '
        Me.cboPlane.FormattingEnabled = True
        Me.cboPlane.Location = New System.Drawing.Point(233, 506)
        Me.cboPlane.Name = "cboPlane"
        Me.cboPlane.Size = New System.Drawing.Size(269, 33)
        Me.cboPlane.TabIndex = 29
        '
        'cboToAirport
        '
        Me.cboToAirport.FormattingEnabled = True
        Me.cboToAirport.Location = New System.Drawing.Point(233, 377)
        Me.cboToAirport.Name = "cboToAirport"
        Me.cboToAirport.Size = New System.Drawing.Size(269, 33)
        Me.cboToAirport.TabIndex = 28
        '
        'cboFromAirport
        '
        Me.cboFromAirport.FormattingEnabled = True
        Me.cboFromAirport.Location = New System.Drawing.Point(233, 321)
        Me.cboFromAirport.Name = "cboFromAirport"
        Me.cboFromAirport.Size = New System.Drawing.Size(269, 33)
        Me.cboFromAirport.TabIndex = 27
        '
        'txtMiles
        '
        Me.txtMiles.Location = New System.Drawing.Point(233, 443)
        Me.txtMiles.Name = "txtMiles"
        Me.txtMiles.Size = New System.Drawing.Size(269, 31)
        Me.txtMiles.TabIndex = 26
        '
        'txtFlightNumber
        '
        Me.txtFlightNumber.Location = New System.Drawing.Point(233, 44)
        Me.txtFlightNumber.Name = "txtFlightNumber"
        Me.txtFlightNumber.Size = New System.Drawing.Size(269, 31)
        Me.txtFlightNumber.TabIndex = 22
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(306, 584)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(102, 53)
        Me.btnExit.TabIndex = 21
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnCreateFlight
        '
        Me.btnCreateFlight.Location = New System.Drawing.Point(48, 583)
        Me.btnCreateFlight.Name = "btnCreateFlight"
        Me.btnCreateFlight.Size = New System.Drawing.Size(208, 54)
        Me.btnCreateFlight.TabIndex = 20
        Me.btnCreateFlight.Text = "Create Flight"
        Me.btnCreateFlight.UseVisualStyleBackColor = True
        '
        'dtmFlightDate
        '
        Me.dtmFlightDate.Location = New System.Drawing.Point(251, 112)
        Me.dtmFlightDate.Name = "dtmFlightDate"
        Me.dtmFlightDate.Size = New System.Drawing.Size(251, 31)
        Me.dtmFlightDate.TabIndex = 38
        '
        'dtmDepartureTime
        '
        Me.dtmDepartureTime.Location = New System.Drawing.Point(251, 171)
        Me.dtmDepartureTime.Name = "dtmDepartureTime"
        Me.dtmDepartureTime.Size = New System.Drawing.Size(251, 31)
        Me.dtmDepartureTime.TabIndex = 39
        '
        'dtmLandingTime
        '
        Me.dtmLandingTime.Location = New System.Drawing.Point(263, 242)
        Me.dtmLandingTime.Name = "dtmLandingTime"
        Me.dtmLandingTime.Size = New System.Drawing.Size(200, 31)
        Me.dtmLandingTime.TabIndex = 40
        '
        'frmCreateFlight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(621, 750)
        Me.Controls.Add(Me.dtmLandingTime)
        Me.Controls.Add(Me.dtmDepartureTime)
        Me.Controls.Add(Me.dtmFlightDate)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cboPlane)
        Me.Controls.Add(Me.cboToAirport)
        Me.Controls.Add(Me.cboFromAirport)
        Me.Controls.Add(Me.txtMiles)
        Me.Controls.Add(Me.txtFlightNumber)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCreateFlight)
        Me.Name = "frmCreateFlight"
        Me.Text = "Create Flight"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents cboPlane As ComboBox
    Friend WithEvents cboToAirport As ComboBox
    Friend WithEvents cboFromAirport As ComboBox
    Friend WithEvents txtMiles As TextBox
    Friend WithEvents txtFlightNumber As TextBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnCreateFlight As Button
    Friend WithEvents dtmFlightDate As DateTimePicker
    Friend WithEvents dtmDepartureTime As DateTimePicker
    Friend WithEvents dtmLandingTime As DateTimePicker
End Class
