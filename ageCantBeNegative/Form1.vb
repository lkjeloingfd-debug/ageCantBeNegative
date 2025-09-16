Public Class Form1
    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        ' Dim input As Integer
        Try
            Dim input As Integer = Convert.ToInt32(ageInput.Text)
            If input < 0 Then
                Throw New Exception("ageCantBeNegative")
            End If
        Catch ex As FormatException
            output.Text = ("age must be a number")
        Catch ex As Exception
            output.Text = ex.Message

        End Try
    End Sub
End Class
