<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NewtonsRaphsonandSecantMethodCalculator
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        ComboBox1 = New ComboBox()
        Tolerancelabel = New Label()
        ToleranceTextBox = New TextBox()
        MaxIterlbl = New Label()
        MaxIterationsTextBox = New TextBox()
        txtP0 = New TextBox()
        lblInitial1 = New Label()
        lblInitial2 = New Label()
        txtP1 = New TextBox()
        CalculateButton = New Button()
        txtoutput = New TextBox()
        ClearButton = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(9, 14)
        Label1.Name = "Label1"
        Label1.Size = New Size(151, 30)
        Label1.TabIndex = 0
        Label1.Text = "Select method:"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Newton-Raphson method", "Secant method"})
        ComboBox1.Location = New Point(222, 14)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(349, 38)
        ComboBox1.TabIndex = 1
        ' 
        ' Tolerancelabel
        ' 
        Tolerancelabel.AutoSize = True
        Tolerancelabel.Location = New Point(18, 79)
        Tolerancelabel.Name = "Tolerancelabel"
        Tolerancelabel.Size = New Size(106, 30)
        Tolerancelabel.TabIndex = 2
        Tolerancelabel.Text = "Tolerance:"
        ' 
        ' ToleranceTextBox
        ' 
        ToleranceTextBox.Location = New Point(222, 79)
        ToleranceTextBox.Name = "ToleranceTextBox"
        ToleranceTextBox.Size = New Size(349, 35)
        ToleranceTextBox.TabIndex = 3
        ' 
        ' MaxIterlbl
        ' 
        MaxIterlbl.AutoSize = True
        MaxIterlbl.Location = New Point(18, 139)
        MaxIterlbl.Name = "MaxIterlbl"
        MaxIterlbl.Size = New Size(157, 30)
        MaxIterlbl.TabIndex = 4
        MaxIterlbl.Text = "Max Iterations :"
        ' 
        ' MaxIterationsTextBox
        ' 
        MaxIterationsTextBox.Location = New Point(226, 136)
        MaxIterationsTextBox.Name = "MaxIterationsTextBox"
        MaxIterationsTextBox.Size = New Size(345, 35)
        MaxIterationsTextBox.TabIndex = 5
        ' 
        ' txtP0
        ' 
        txtP0.Location = New Point(226, 197)
        txtP0.Name = "txtP0"
        txtP0.Size = New Size(345, 35)
        txtP0.TabIndex = 6
        ' 
        ' lblInitial1
        ' 
        lblInitial1.AutoSize = True
        lblInitial1.Location = New Point(18, 200)
        lblInitial1.Name = "lblInitial1"
        lblInitial1.Size = New Size(158, 30)
        lblInitial1.TabIndex = 7
        lblInitial1.Text = "Initial guess po:"
        ' 
        ' lblInitial2
        ' 
        lblInitial2.AutoSize = True
        lblInitial2.Location = New Point(18, 256)
        lblInitial2.Name = "lblInitial2"
        lblInitial2.Size = New Size(155, 30)
        lblInitial2.TabIndex = 8
        lblInitial2.Text = "Initial Guess p₁:"
        ' 
        ' txtP1
        ' 
        txtP1.Location = New Point(224, 251)
        txtP1.Name = "txtP1"
        txtP1.Size = New Size(347, 35)
        txtP1.TabIndex = 9
        ' 
        ' CalculateButton
        ' 
        CalculateButton.Location = New Point(641, 14)
        CalculateButton.Name = "CalculateButton"
        CalculateButton.Size = New Size(235, 95)
        CalculateButton.TabIndex = 10
        CalculateButton.Text = "Calculate"
        CalculateButton.UseVisualStyleBackColor = True
        ' 
        ' txtoutput
        ' 
        txtoutput.Cursor = Cursors.No
        txtoutput.Location = New Point(18, 332)
        txtoutput.Multiline = True
        txtoutput.Name = "txtoutput"
        txtoutput.ReadOnly = True
        txtoutput.ScrollBars = ScrollBars.Vertical
        txtoutput.Size = New Size(591, 297)
        txtoutput.TabIndex = 11
        ' 
        ' ClearButton
        ' 
        ClearButton.Location = New Point(645, 150)
        ClearButton.Name = "ClearButton"
        ClearButton.Size = New Size(231, 102)
        ClearButton.TabIndex = 12
        ClearButton.Text = "Clear"
        ClearButton.UseVisualStyleBackColor = True
        ' 
        ' NewtonsRaphsonandSecantMethodCalculator
        ' 
        AutoScaleDimensions = New SizeF(12F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(896, 656)
        Controls.Add(ClearButton)
        Controls.Add(txtoutput)
        Controls.Add(CalculateButton)
        Controls.Add(txtP1)
        Controls.Add(lblInitial2)
        Controls.Add(lblInitial1)
        Controls.Add(txtP0)
        Controls.Add(MaxIterationsTextBox)
        Controls.Add(MaxIterlbl)
        Controls.Add(ToleranceTextBox)
        Controls.Add(Tolerancelabel)
        Controls.Add(ComboBox1)
        Controls.Add(Label1)
        Name = "NewtonsRaphsonandSecantMethodCalculator"
        Text = "NewtonsRaphsonandSecantMethodCalculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Tolerancelabel As Label
    Friend WithEvents ToleranceTextBox As TextBox
    Friend WithEvents MaxIterlbl As Label
    Friend WithEvents MaxIterationsTextBox As TextBox
    Friend WithEvents txtP0 As TextBox
    Friend WithEvents lblInitial1 As Label
    Friend WithEvents lblInitial2 As Label
    Friend WithEvents txtP1 As TextBox
    Friend WithEvents CalculateButton As Button
    Friend WithEvents txtoutput As TextBox
    Friend WithEvents ClearButton As Button

End Class
