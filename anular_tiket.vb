Imports System.Data.OleDb

Public Class anular_tiket

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim cnn As OleDbConnection
        Dim cmd As OleDbDataAdapter
        Dim dt As DataTable
        Dim SQL As Object
        Dim total As Double


        If TextBox1.Text = "" Then
            MsgBox("El campo de número de tiket no puede estar en blanco")
            Exit Sub
        End If

        If ComboBox1.Text = "" Then
            MsgBox("El campo de turno no puede estar en blanco")
            Exit Sub
        End If

        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & fichero & ";")

        SQL = "SELECT * FROM Datos WHERE dia = '" & ComboBox1.Text & "' AND tiket = " & TextBox1.Text
        cmd = New OleDbDataAdapter(SQL, cnn)

        ' Llenar el DataTable
        dt = New DataTable
        cmd.Fill(dt)
        cnn.Close()

        If dt.Rows.Count = 0 Then
            MsgBox("No se ha encontrado ese núemero de tiket en ese turno.")
            Exit Sub
        End If

        ListBox1.Items.Clear()
        total = 0
        For i = 0 To dt.Rows.Count - 1
            ListBox1.Items.Add(dt.Rows(i).Item("cant") & " " & dt.Rows(i).Item("articulo"))
            total = total + (dt.Rows(i).Item("cant") * dt.Rows(i).Item("precio"))
        Next
        ListBox1.Items.Add(" ")
        ListBox1.Items.Add("TOTAL TIKET: " & total & "€")

        Dim valor As Short

        valor = MsgBox("Se va a borrar el tiket " & TextBox1.Text & " del " & ComboBox1.Text & ". ¿Está seguro?", MsgBoxStyle.YesNo, "Confirmación")
        If valor = MsgBoxResult.Yes Then
            SQL = "DELETE * FROM Datos WHERE dia = '" & ComboBox1.Text & "' AND tiket = " & TextBox1.Text
            ejecutaSQL(SQL, fichero)

            cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & ruta & "anteriores.mdb;")

            SQL = "SELECT * FROM historial WHERE ano = " & ano_actual & " AND turno = " & ComboBox1.SelectedIndex
            cmd = New OleDbDataAdapter(SQL, cnn)
            dt = New DataTable
            cmd.Fill(dt)

            Dim totalp As Double
            Dim tikets As Double

            totalp = dt.Rows(0).Item("total") - total
            tikets = dt.Rows(0).Item("tikets") - 1

            totalTurno -= total

            SQL = "UPDATE Historial SET total='" & totalp & "', tikets=" & tikets & " WHERE ano=" & ano_actual & " AND turno=" & ComboBox1.SelectedIndex
            ejecutaSQL(SQL, ruta & "anteriores.mdb")

            MsgBox("Tiket Anulado")
            Me.Close()
        End If
    End Sub

    Private Sub anular_tiket_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Text = ""
        ComboBox1.Text = ""
        ListBox1.Items.Clear()
    End Sub
End Class