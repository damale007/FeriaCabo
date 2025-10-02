Imports System.Data
Imports System.Data.OleDb
Imports System.IO

Public Class list_articulos

    Private Sub list_articulos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        With ListView1
            .Columns.Clear()
            .Columns.Add("ID", "ID")
            .Columns.Add("Turno", "Turno")
            .Columns.Add("Tiket", "Tiket")
            .Columns.Add("Cant", "Cant")
            .Columns.Add("Artículo", "Artículo")
            .Columns.Add("Precio", "Precio")
            .Columns.Add("Total", "Total")
        End With

        ListView1.Columns(0).Width = 0
        ListView1.Columns(1).Width = 200
        ListView1.Columns(2).Width = 90
        ListView1.Columns(3).Width = 90
        ListView1.Columns(4).Width = 200
        ListView1.Columns(5).Width = 90
        ListView1.Columns(6).Width = 90
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim archivo As String
        Dim sw As StreamWriter
        Dim i As Integer

        SaveFileDialog1.Filter = "Archivos Excel (*.xls)|*.xls"
        SaveFileDialog1.ShowDialog()

        archivo = SaveFileDialog1.FileName

        If File.Exists(archivo) Then
            Dim valor As Integer
            valor = MsgBox("El fichero ya existe. ¿Desea sobreescribirlo?", vbYesNo, "Atención")
            'sobreescribir el texto (no añadir al final)
            If valor = vbYes Then sw = New StreamWriter(archivo, False) Else Exit Sub
        Else
            'crear un archivo vacío
            sw = File.CreateText(archivo)
        End If

        sw.WriteLine("Turno: " & ListView1.Items(i).SubItems(1).Text)
        sw.WriteLine("Tiket" & Chr(9) & "Cant." & Chr(9) & "Artículo" & Chr(9) & "Precio" & Chr(9) & "Total")
        For i = 0 To ListView1.Items.Count - 1
            sw.WriteLine(ListView1.Items(i).SubItems(2).Text & Chr(9) & ListView1.Items(i).SubItems(3).Text & Chr(9) & ListView1.Items(i).SubItems(4).Text & Chr(9) & ListView1.Items(i).SubItems(5).Text & Chr(9) & ListView1.Items(i).SubItems(6).Text)
        Next i

        sw.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim cnn As OleDbConnection
        Dim cmd As OleDbDataAdapter
        Dim SQL As String
        Dim tabla As DataTable
        Dim total As Double

        tabla = New DataTable
        Try
            cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & fichero & ";")

            SQL = "SELECT * FROM Datos"

            If ComboBox1.Text <> "" And ComboBox1.Text <> "Todos" Then
                SQL = SQL & " Where dia = '" & ComboBox1.Text & "'"
            End If
            cmd = New OleDbDataAdapter(SQL, cnn)
            cmd.Fill(tabla)
        Catch
            MsgBox("Error al abrir la base de datos", , "Error")
        End Try

        total = 0
        ListView1.Items.Clear()
        For i = 0 To tabla.Rows.Count - 1
            If tabla(i).Item("dia") <> "" Then
                ListView1.Items.Add(tabla(i).Item("ID"), 0)
                ListView1.Items(i).SubItems.Add(tabla(i).Item("dia"))
                ListView1.Items(i).SubItems.Add(tabla(i).Item("tiket"))
                ListView1.Items(i).SubItems.Add(tabla(i).Item("cant"))
                ListView1.Items(i).SubItems.Add(tabla(i).Item("articulo"))
                ListView1.Items(i).SubItems.Add(tabla(i).Item("precio"))
                ListView1.Items(i).SubItems.Add(tabla(i).Item("precio") * tabla(i).Item("cant"))

                total = total + tabla(i).Item("precio") * tabla(i).Item("cant")
            End If
            If i Mod 2 <> 0 Then
                ListView1.Items(i).BackColor = Color.LightGray
            End If
        Next i

        ToolStripStatusLabel1.Text = "Total: " & FormatNumber(total, 2, TriState.False, TriState.True, TriState.False) & " €"
        ToolStripStatusLabel2.Text = "Conceptos: " & tabla.Rows.Count
    End Sub
End Class