Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedItem = "Modo Calefacción" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = False
        End If
        If ComboBox1.SelectedItem = "Modo Ventilación" Then

            PictureBox2.Visible = True
        End If
        If ComboBox1.SelectedItem = "Modo Aire Acondicionado" Then
            PictureBox2.Visible = True
            PictureBox1.Visible = False
        End If
        If ComboBox1.SelectedItem = "Modo Ventilación" Then
            Label3.Text = "Temperatura del sistema : 24 °C"


        ElseIf ComboBox1.SelectedItem = "Modo Aire Acondicionado" Then
            Label3.Text = "Temperatura del sistema : 18 °C"
        ElseIf ComboBox1.SelectedItem = "Modo Calefacción" Then
            Label3.Text = "Temperatura del sistema : 32 °C"


        End If
    End Sub

End Class
