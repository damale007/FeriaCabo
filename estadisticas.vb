Imports System.Data
Imports System.Data.OleDb
Imports System.IO

Public Class estadisticas
    Private Sub estadisticas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        With ListView1
            .Columns.Clear()
            .Columns.Add("Turno")
            .Columns.Add("Tikets")
            .Columns.Add("Cantidad")
            .Columns.Add("Año pasado")
            .Columns.Add("Total actual")
            .Columns.Add("Total año pasado")
            .Columns.Add("Diferencia turno")
            .Columns.Add("Porcentaje")
        End With

        ListView1.Columns(0).Width = 150
        ListView1.Columns(1).Width = 70
        ListView1.Columns(2).Width = 120
        ListView1.Columns(3).Width = 120
        ListView1.Columns(4).Width = 120
        ListView1.Columns(5).Width = 120
        ListView1.Columns(6).Width = 120
        ListView1.Columns(7).Width = 120

        ProgressBar1.Visible = False

        If turno_actual >= 10 Then
            Button2.Enabled = False
            Button1.Enabled = False
            MsgBox("Las estadísticas sólo están disponibles en Feria")
        Else
            calculo()
        End If
    End Sub

    Private Sub calculo()
        Dim cnn As OleDbConnection
        Dim cmd As OleDbDataAdapter
        Dim SQL As String
        Dim tabla As DataTable
        Dim total, total2 As Double
        Dim total_actual, total_anterior, totalAnteriorComparable As Double
        Dim total_tikets As Single
        Dim voy As Integer

        Dim ano_anterior As Integer
        Dim tikets As Integer

        Dim turnos(10) As String

        turnos(0) = "Jueves Mañana" : turnos(1) = "Jueves Noche" : turnos(2) = "Viernes Mañana" : turnos(3) = "Viernes Noche"
        turnos(4) = "Sábado Mañana" : turnos(5) = "Sábado Noche" : turnos(6) = "Domingo Mañana"
        turnos(7) = "Domingo Noche" : turnos(8) = "Lunes Mañana" : turnos(9) = "Lunes Noche"


        ano_anterior = ano_actual - 1

        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & ruta & "anteriores.mdb;")
        tabla = Nothing
        tabla = New DataTable
        SQL = "SELECT * FROM Historial WHERE ano=" & ano_actual & " OR ano=" & ano_anterior & " ORDER BY ano, turno"
        cmd = New OleDbDataAdapter(SQL, cnn)
        cmd.Fill(tabla)

        cnn.Close()

        ListView1.Items.Clear()

        voy = 0 : total_actual = 0 : total_anterior = 0 : total_tikets = 0 : totalAnteriorComparable = 0

        For j = 0 To 9
            total = 0 : total2 = 0 : tikets = 0
            For i = 0 To tabla.Rows.Count - 1
                If tabla.Rows(i).Item("ano") = ano_actual And tabla.Rows(i).Item("turno") = j Then
                    If tabla.Rows(i).Item("bono") IsNot DBNull.Value Then total = tabla.Rows(i).Item("bono") + tabla.Rows(i).Item("total") Else total = tabla.Rows(i).Item("total")
                    total_actual += total
                    tikets = tabla.Rows(i).Item("tikets")
                    total_tikets += tikets

                End If

                If tabla.Rows(i).Item("ano") = ano_anterior And tabla.Rows(i).Item("turno") = j Then
                    If tabla.Rows(i).Item("bono") IsNot DBNull.Value Then total2 = tabla.Rows(i).Item("bono") + tabla.Rows(i).Item("total") Else total2 = tabla.Rows(i).Item("bono")
                    total_anterior += total2
                End If
            Next

            If tabla.Rows.Count > 0 Then
                ListView1.Items.Add(turnos(j), 0)
                ListView1.Items(voy).SubItems.Add(tikets)
                ListView1.Items(voy).SubItems.Add(FormatNumber(total, 2, TriState.True, TriState.False, TriState.True))
                ListView1.Items(voy).SubItems.Add(FormatNumber(total2, 2, TriState.True, TriState.False, TriState.True))
                ListView1.Items(voy).SubItems.Add(FormatNumber(total_actual, 2, TriState.True, TriState.False, TriState.True))
                ListView1.Items(voy).SubItems.Add(FormatNumber(total_anterior, 2, TriState.True, TriState.False, TriState.True))

                If total > 0 Then

                End If
                If total > 0 Then
                    ListView1.Items(voy).SubItems.Add(FormatNumber(total - total2, 2, TriState.True, TriState.False, TriState.True))
                    ListView1.Items(voy).SubItems.Add(FormatNumber((total * 100) / total2 - 100, 2, TriState.True, TriState.False, TriState.True) & "%")

                    totalAnteriorComparable += total2
                Else
                    ListView1.Items(voy).SubItems.Add(FormatNumber(0, 2, TriState.True, TriState.False, TriState.True))
                    ListView1.Items(voy).SubItems.Add(FormatNumber(0, 2, TriState.True, TriState.False, TriState.True) & "%")
                End If

                If total - total2 < 0 Then
                    ListView1.Items(voy).ForeColor = Color.Red
                End If
                If voy Mod 2 <> 0 Then
                    ListView1.Items(voy).BackColor = Color.LightGray
                End If
                voy += 1
            End If
        Next j
        ListView1.Items.Add("TOTAL", 0)
        ListView1.Items(voy).SubItems.Add(total_tikets)
        ListView1.Items(voy).SubItems.Add(FormatNumber(total_actual, 2, TriState.True, TriState.False, TriState.True))
        ListView1.Items(voy).SubItems.Add(FormatNumber(total_anterior, 2, TriState.True, TriState.False, TriState.True))
        ListView1.Items(voy).SubItems.Add(" ")
        ListView1.Items(voy).SubItems.Add(" ")
        ListView1.Items(voy).SubItems.Add(FormatNumber(total_actual - totalAnteriorComparable, 2, TriState.True, TriState.False, TriState.True))
        ListView1.Items(voy).SubItems.Add(FormatNumber((total_actual * 100) / totalAnteriorComparable - 100, 2, TriState.True, TriState.False, TriState.True))
        ListView1.Items(voy).Font = New System.Drawing.Font(ListView1.Items(voy).Font, FontStyle.Bold)
        If total_actual - total_anterior < 0 Then ListView1.Items(voy).SubItems(3).ForeColor = Color.Red
        voy += 1

        ListView1.Items.Add("Beneficio:", 0)
        ListView1.Items(voy).SubItems.Add(FormatNumber(total_actual * 0.2, 2, TriState.True, TriState.False, TriState.True))

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ProgressBar1.Visible = True
        For i = 0 To 9
            ProgressBar1.Value = i * 100 / 10
            cierra_turno(i)
        Next

        calculo()
        ProgressBar1.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim archivo As String
        Dim sw As StreamWriter
        Dim i As Integer
        Dim nturnos(10) As String

        nturnos(0) = "Jueves Mañana" : nturnos(1) = "Jueves Noche" : nturnos(2) = "Viernes Mañana" : nturnos(3) = "Viernes Noche"
        nturnos(4) = "Sábado Mañana" : nturnos(5) = "Sábado Noche" : nturnos(6) = "Domingo Mañana"
        nturnos(7) = "Domingo Noche" : nturnos(8) = "Lunes Mañana" : nturnos(9) = "Lunes Noche"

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

        sw.WriteLine("Turno" & Chr(9) & "Cantidad")
        For i = 0 To 9
            sw.WriteLine(nturnos(i) & Chr(9) & ListView1.Items(i).SubItems(2).Text)
        Next i

        sw.Close()

    End Sub
End Class