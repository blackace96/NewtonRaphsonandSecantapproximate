Imports System.Math

Public Class NewtonsRaphsonandSecantMethodCalculator

    ' Function: f(x) = cos(x) - x
    Private Function F(x As Double) As Double
        Return Math.Cos(x) - x
    End Function

    ' Derivative: f'(x) = -sin(x) - 1
    Private Function FPrime(x As Double) As Double
        Return -Math.Sin(x) - 1
    End Function

    Private Sub NewtonsRaphsonandSecantMethodCalculator_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Populate ComboBox with methods
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Newton-Raphson")
        ComboBox1.Items.Add("Secant")
        ComboBox1.SelectedIndex = -1

        ' Hide txtP1 and label initially
        txtP1.Visible = False
        lblInitial2.Visible = False
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim selectedMethod As String = ComboBox1.SelectedItem?.ToString()
        Dim isSecant As Boolean = (selectedMethod = "Secant")
        txtP1.Visible = isSecant
        lblInitial2.Visible = isSecant
    End Sub

    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        Dim method As String = ComboBox1.SelectedItem?.ToString()
        Dim tol As Double
        Dim maxIter As Integer
        Dim output As String = ""

        ' Validate method selection
        If String.IsNullOrWhiteSpace(method) OrElse (method <> "Newton-Raphson" AndAlso method <> "Secant") Then
            MessageBox.Show("Please select a valid method: 'Newton-Raphson' or 'Secant'.")
            Exit Sub
        End If

        ' Validate tolerance
        If Not Double.TryParse(ToleranceTextBox.Text, tol) Then
            MessageBox.Show("Please enter a valid numeric tolerance.")
            Exit Sub
        End If

        ' Validate max iterations
        If Not Integer.TryParse(MaxIterationsTextBox.Text, maxIter) Then
            MessageBox.Show("Please enter a valid number for maximum iterations.")
            Exit Sub
        End If

        ' Newton-Raphson Method
        If method = "Newton-Raphson" Then
            Dim p0 As Double
            If Not Double.TryParse(txtP0.Text, p0) Then
                MessageBox.Show("Enter a valid numeric value for initial guess P0.")
                Exit Sub
            End If

            Dim p As Double
            output &= "Newton-Raphson Method" & Environment.NewLine
            For i = 1 To maxIter
                If FPrime(p0) = 0 Then
                    output &= $"Iteration {i}: Derivative is zero. Cannot continue." & Environment.NewLine
                    Exit For
                End If

                p = p0 - (F(p0) / FPrime(p0))
                output &= $"Iteration {i}: p = {p:F6}" & Environment.NewLine

                If Math.Abs(p - p0) < tol Then
                    output &= "Procedure completed successfully." & Environment.NewLine
                    Exit For
                End If
                p0 = p
            Next

        ElseIf method = "Secant" Then
            ' Secant Method
            Dim p0 As Double, p1 As Double
            If Not Double.TryParse(txtP0.Text, p0) Then
                MessageBox.Show("Enter a valid numeric value for initial guess P0.")
                Exit Sub
            End If
            If Not Double.TryParse(txtP1.Text, p1) Then
                MessageBox.Show("Enter a valid numeric value for initial guess P1.")
                Exit Sub
            End If

            Dim q0 As Double = F(p0)
            Dim q1 As Double = F(p1)
            Dim p As Double

            output &= "Secant Method" & Environment.NewLine
            For i = 2 To maxIter
                If (q1 - q0) = 0 Then
                    output &= $"Iteration {i - 1}: Division by zero. Cannot continue." & Environment.NewLine
                    Exit For
                End If

                p = p1 - q1 * (p1 - p0) / (q1 - q0)
                output &= $"Iteration {i - 1}: p = {p:F6}" & Environment.NewLine

                If Math.Abs(p - p1) < tol Then
                    output &= "Procedure completed successfully." & Environment.NewLine
                    Exit For
                End If

                p0 = p1
                q0 = q1
                p1 = p
                q1 = F(p)
            Next
        End If

        ' Display output in txtoutput TextBox
        txtoutput.Text = output

        ' Automatically clear inputs after calculation
        ComboBox1.SelectedIndex = -1
        txtP0.Clear()
        txtP1.Clear()
        ToleranceTextBox.Clear()
        MaxIterationsTextBox.Clear()
        txtP1.Visible = False
        lblInitial2.Visible = False
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        ComboBox1.SelectedIndex = -1
        txtP0.Clear()
        txtP1.Clear()
        ToleranceTextBox.Clear()
        MaxIterationsTextBox.Clear()
        txtoutput.Clear()
        txtP1.Visible = False
        lblInitial2.Visible = False
    End Sub

End Class
