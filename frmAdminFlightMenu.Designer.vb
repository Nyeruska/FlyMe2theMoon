<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminFlightMenu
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
        Me.btnCreateFutureFlight = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(365, 65)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(116, 45)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnCreateFutureFlight
        '
        Me.btnCreateFutureFlight.Location = New System.Drawing.Point(26, 65)
        Me.btnCreateFutureFlight.Name = "btnCreateFutureFlight"
        Me.btnCreateFutureFlight.Size = New System.Drawing.Size(264, 45)
        Me.btnCreateFutureFlight.TabIndex = 2
        Me.btnCreateFutureFlight.Text = "Create Future Flights"
        Me.btnCreateFutureFlight.UseVisualStyleBackColor = True
        '
        'frmAdminFlightMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(536, 183)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCreateFutureFlight)
        Me.Name = "frmAdminFlightMenu"
        Me.Text = "Admin Flight Menu"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnExit As Button
    Friend WithEvents btnCreateFutureFlight As Button
End Class
