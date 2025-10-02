Public Class anticopia

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim contrasena As String

        contrasena = Hour(Now) & Minute(Now)
        If TextBox1.Text = contrasena Then
            My.Computer.Registry.CurrentUser.CreateSubKey("Anticopy")
            My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Anticopy", "fc12", "1")
            MsgBox("Copia amiga definida")
            Me.Close()
        Else
            salidaf = 1
            Me.Close()
        End If
    End Sub
End Class