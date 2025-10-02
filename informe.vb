Imports System.Data
Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO

Public Class informe
    Dim printfont As Font

    Private Sub informe_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Label2.Text = ""
        calcula_informe()
        Label2.Text = ""
    End Sub

    Private Sub calcula_informe()
        Dim cnn As OleDbConnection
        Dim cmd As OleDbDataAdapter
        Dim precio_total As Object
        Dim SQL As Object
        Dim m_tapas(99) As String
        Dim c_tapas(99) As Integer
        Dim p_tapas(99) As Double
        Dim i, j As Short
        Dim num As Short
        Dim precio As Double
        Dim num0 As Short
        Dim precio0 As Double
        Dim precio_total0 As Double
        Dim voy As Short
        Dim dt As DataTable
        Dim tope As Byte
        Dim precio_racion As Single
        Dim actual As Byte

        voy = 0
        ListView1.Columns.Clear()
        ListView1.Columns.Add("Número")
        ListView1.Columns.Add("Artículo")
        ListView1.Columns.Add("Precio")
        ListView1.Columns.Add("Total")

        ListView1.Columns(0).Width = 100
        ListView1.Columns(1).Width = 250
        ListView1.Columns(2).Width = 100
        ListView1.Columns(3).Width = 100
        ListView1.Items.Clear()

        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & fichero & ";")

        SQL = "SELECT DISTINCT articulo FROM Datos"
        cmd = New OleDbDataAdapter(SQL, cnn)

        ' Llenar el DataTable
        dt = New DataTable
        cmd.Fill(dt)

        If dt.Rows.Count = 0 Then
            MsgBox("No se han encontrado los datos buscados")
        Else
            ListView1.Items.Clear()
            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i).Item("articulo") <> "" Then
                    m_tapas(voy) = dt.Rows(i).Item("articulo")
                    voy = voy + 1
                End If
            Next
        End If

        For i = 0 To voy - 1
            SQL = "SELECT DISTINCT articulo, precio FROM Datos WHERE articulo='" & m_tapas(i) & "'"
            cmd = New OleDbDataAdapter(SQL, cnn)

            ' Llenar el DataTable
            dt = New DataTable
            cmd.Fill(dt)

            If (dt.Rows.Count > 1) Then tope = 2 Else tope = 1


            SQL = "SELECT * FROM Datos WHERE articulo='" & m_tapas(i) & "' ORDER BY precio"

            If ComboBox1.Text <> "Todos" And ComboBox1.Text <> "" Then SQL = SQL & " AND dia ='" & ComboBox1.Text & "'"

            cmd = New OleDbDataAdapter(SQL, cnn)

            ' Llenar el DataTable
            dt = New DataTable
            cmd.Fill(dt)

            If dt.Rows.Count <> 0 Then
                precio_racion = dt.Rows(0).Item("precio")
                num = 0 : precio = 0 : num0 = 0 : precio0 = 0
                actual = 0
                precio_total = 0 : precio_total0 = 0
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("articulo") <> "" Then
                        If tope > 1 Then
                            If precio_racion <> dt.Rows(j).Item("precio") Then
                                actual = 1
                                precio_racion = dt.Rows(j).Item("precio")
                            End If

                            If actual = 0 Then
                                num0 += dt.Rows(j).Item("cant")
                                precio0 = dt.Rows(j).Item("precio")
                                precio_total0 = precio_total + dt.Rows(j).Item("cant") * dt.Rows(j).Item("precio")
                                If dt.Rows.Count - 1 > 0 And voy > 1 Then Label2.Text = ((100 / (voy - 1)) * j / (dt.Rows.Count - 1)) * i & " €"
                            Else
                                num += dt.Rows(j).Item("cant")
                                precio = dt.Rows(j).Item("precio")
                                precio_total = precio_total + dt.Rows(j).Item("cant") * dt.Rows(j).Item("precio")
                                If dt.Rows.Count - 1 > 0 And voy > 1 Then Label2.Text = ((100 / (voy - 1)) * j / (dt.Rows.Count - 1)) * i & " €"
                            End If
                        Else
                            num += dt.Rows(j).Item("cant")
                            precio = dt.Rows(j).Item("precio")
                            precio_total = precio_total + dt.Rows(j).Item("cant") * dt.Rows(j).Item("precio")
                            If dt.Rows.Count - 1 > 0 And voy > 1 Then Label2.Text = ((100 / (voy - 1)) * j / (dt.Rows.Count - 1)) * i & " €"

                        End If
                    End If
                Next
                c_tapas(i) = num
                p_tapas(i) = precio
                If tope > 1 Then
                    c_tapas(voy) = num0
                    p_tapas(voy) = precio0
                    m_tapas(voy) = "MEDIA " & m_tapas(i)
                    voy = voy + 1
                End If
            End If

        Next i
        For i = 0 To voy - 1
            For j = 0 To voy - 1
                If c_tapas(j) < c_tapas(i) Then
                    c_tapas(99) = c_tapas(j)
                    m_tapas(99) = m_tapas(j)
                    p_tapas(99) = p_tapas(j)
                    c_tapas(j) = c_tapas(i) : c_tapas(i) = c_tapas(99)
                    m_tapas(j) = m_tapas(i) : m_tapas(i) = m_tapas(99)
                    p_tapas(j) = p_tapas(i) : p_tapas(i) = p_tapas(99)
                End If
            Next
        Next
        For i = 0 To voy - 1
            ListView1.Items.Add(Str(c_tapas(i)), 0)
            ListView1.Items(i).SubItems.Add(m_tapas(i))
            ListView1.Items(i).SubItems.Add(FormatNumber(p_tapas(i), 2, TriState.False, TriState.True, TriState.False))
            ListView1.Items(i).SubItems.Add(FormatNumber(p_tapas(i) * c_tapas(i), 2, TriState.False, TriState.True, TriState.False))
            If i Mod 2 <> 0 Then
                ListView1.Items(i).BackColor = Color.LightGray
            End If
        Next i
        cnn.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim pd As New PrintDocument()
        printfont = New Font("Arial", define_opciones.letra)
        pd.DefaultPageSettings.Landscape = False
        AddHandler pd.PrintPage, AddressOf Me.pd_PrintPage
        pd.Print()
    End Sub
    Private Sub pd_PrintPage(ByVal sender As Object, ByVal ev As PrintPageEventArgs)
        Dim linesperpage As Single = 0
        Dim ypos As Single = 0
        Dim leftmargin As Single = 10
        Dim i As Integer

        ev.Graphics.DrawString("Informe de consumo", printfont, Brushes.Black, leftmargin, 10, New StringFormat())
        ev.Graphics.DrawString("Cant", printfont, Brushes.Black, 10, 30, New StringFormat())
        ev.Graphics.DrawString("Artículo", printfont, Brushes.Black, 70, 30, New StringFormat())
        ev.Graphics.DrawString("Precio", printfont, Brushes.Black, 200, 30, New StringFormat())
        ev.Graphics.DrawString("Total", printfont, Brushes.Black, 250, 30, New StringFormat())

        'Imprime cada linea del archivo
        ypos = 60
        For i = 0 To ListView1.Items.Count
            ev.Graphics.DrawString(ListView1.Items(i).SubItems(1).Text, printfont, Brushes.Black, 10, ypos, New StringFormat())
            ev.Graphics.DrawString(ListView1.Items(i).SubItems(2).Text, printfont, Brushes.Black, 70, ypos, New StringFormat())
            ev.Graphics.DrawString(ListView1.Items(i).SubItems(3).Text, printfont, Brushes.Black, 200, ypos, New StringFormat())
            ev.Graphics.DrawString(ListView1.Items(i).SubItems(4).Text, printfont, Brushes.Black, 250, ypos, New StringFormat())
            ypos += printfont.GetHeight(ev.Graphics)
        Next i

        ypos += printfont.GetHeight(ev.Graphics)
        ev.HasMorePages = False
        Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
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

        sw.WriteLine("Cantidad" & Chr(9) & "Artículo" & Chr(9) & "Precio" & Chr(9) & "Total")
        For i = 0 To ListView1.Items.Count - 1
            sw.WriteLine(ListView1.Items(i).SubItems(0).Text & Chr(9) & ListView1.Items(i).SubItems(1).Text & Chr(9) & ListView1.Items(i).SubItems(2).Text & Chr(9) & ListView1.Items(i).SubItems(3).Text)
        Next i

        sw.Close()

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        calcula_informe()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        calcula_informe()
    End Sub
End Class