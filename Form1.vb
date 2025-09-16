Public Class Form1
    Private Sub cbColor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbColor.SelectedIndexChanged
        Dim selectColor As String = cbColor.SelectedItem.ToString()
        Select Case selectColor
            Case "Purple"
                Me.BackColor = Color.Purple
            Case "Pink"
                Me.BackColor = Color.Pink
            Case "Red"
                Me.BackColor = Color.Red
            Case "Blue"
                Me.BackColor = Color.Blue
            Case "Green"
                Me.BackColor = Color.Green
            Case Else
                Me.BackColor = Color.White
        End Select
    End Sub
End Class
