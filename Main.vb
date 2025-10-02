Option Explicit On

Imports System.Drawing.Printing
Imports System.Data
Imports System.Data.OleDb

Imports System.IO

Public Class Main
    Public printfont As Font
    Private total_impresion As Integer
    Private impresion As New Hashtable()
    Private cambiado As Boolean

    Private Sub grabaPrecios()
        Dim valor As Short

        If salidaf = 0 And cambio_precios = True Then
            valor = MsgBox("Se van a grabar las modificaciones de precios. ¿Está seguro?", MsgBoxStyle.YesNo, "Confirmación")
            If valor = MsgBoxResult.Yes Then
                graba_datos()
            End If
        End If
    End Sub

    Private Sub Main_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        grabaPrecios()
    End Sub

    Private Sub Main_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        salidaf = 0

        LabelTurno.Text = ""
        Label7.Text = ""
        Label8.Text = ""
        Label9.Text = ""
        cambiado = False
        cambio_precios = False
        turno_actual = 99

        If demo = False Then
            If UCase(My.Computer.Name.ToString) <> "DAMALE" And UCase(My.Computer.Name.ToString) <> "CALLECABO" Then
                Dim readValue As String
                readValue = ""

                Try
                    readValue = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\anticopy", "fc12", Nothing)
                Catch ex As Exception
                    readValue = ""
                End Try

                If readValue <> "1" Then anticopia.ShowDialog()
                If salidaf = 1 Then Me.Close()
            End If
        End If
        Me.Text = "Tickets Caseta Calle Cabo 2013 v" & n_version

        carga_datos()
        Turno.ShowDialog()

        'calcula_totales_turno()
        resumen()

        Dim coord As Point

        If ProtegerCasillasToolStripMenuItem.Checked = True Then
            coord = DataGridView1.Location
            DataGridView1.Location = New Point(coord.X, 0)
            DataGridView1.Size = New Size(DataGridView1.Size.Width(), DataGridView1.Size.Height() + 30)
            coord = DataGridView2.Location
            DataGridView2.Location = New Point(coord.X, 0)
            DataGridView2.Size = New Size(DataGridView2.Size.Width(), DataGridView2.Size.Height() + 30)
            coord = DataGridView3.Location
            DataGridView3.Location = New Point(coord.X, 0)
            DataGridView3.Size = New Size(DataGridView3.Size.Width(), DataGridView3.Size.Height() + 30)
        Else
            coord = DataGridView1.Location
            DataGridView1.Location = New Point(coord.X, 38)
            DataGridView1.Size = New Size(DataGridView1.Size.Width(), DataGridView1.Size.Height() - 30)
            coord = DataGridView2.Location
            DataGridView2.Location = New Point(coord.X, 38)
            DataGridView2.Size = New Size(DataGridView2.Size.Width(), DataGridView2.Size.Height() - 30)
            coord = DataGridView3.Location
            DataGridView3.Location = New Point(coord.X, 38)
            DataGridView3.Size = New Size(DataGridView3.Size.Width(), DataGridView3.Size.Height() - 30)
        End If
    End Sub

    Private Sub carga_datos()
        Dim i As Integer
        Dim sr As StreamReader

        modo_prueba = 0
        ruta = My.Application.Info.DirectoryPath & "\"

        If Not File.Exists(ruta & "datos.dat") Then
            define_opciones.bono = 0
            define_opciones.vuelta = 0
            define_opciones.bebidas = 10
            define_opciones.raciones = 15
            define_opciones.tapas = 15
            define_opciones.pon_medias = 1
            define_opciones.letra = 10
            define_opciones.cambio_turno = 0
            define_opciones.hora_cambio_turno = 20
            define_opciones.fichero = ""
            define_opciones.ancho = 115
            define_opciones.tipo_letra = 10
            define_opciones.coma = 44
            define_opciones.espacios = 0
            define_opciones.separa_comida = 0
            define_opciones.corte = False
            cambiar_bd()

        Else
            'StreamReader representa un lector que puede leer una cadena secuencial
            'de caracteres desde un flujo de bytes, contiene al archivo de texto
            sr = New StreamReader(ruta & "datos.dat")
            define_opciones.bono = sr.ReadLine()
            define_opciones.cabecera = sr.ReadLine()
            define_opciones.impri = sr.ReadLine()
            define_opciones.vuelta = sr.ReadLine()
            define_opciones.pon_medias = sr.ReadLine()
            define_opciones.bebidas = sr.ReadLine()
            define_opciones.tapas = sr.ReadLine()
            define_opciones.raciones = sr.ReadLine()
            define_opciones.letra = sr.ReadLine()
            define_opciones.cambio_turno = sr.ReadLine()
            define_opciones.hora_cambio_turno = sr.ReadLine()
            define_opciones.fichero = sr.ReadLine()
            define_opciones.ancho = sr.ReadLine()
            define_opciones.tipo_letra = sr.ReadLine()
            define_opciones.coma = sr.ReadLine()
            define_opciones.espacios = sr.ReadLine()
            define_opciones.separa_comida = sr.ReadLine()

            Try
                define_opciones.corte = sr.ReadLine()
            Catch ex As Exception
                define_opciones.corte = False
            End Try
            sr.Close()
            fichero = Directory.GetCurrentDirectory()
            Dim contador As Byte

            contador = 0
            For i = Len(define_opciones.fichero) To 1 Step -1
                If Mid(define_opciones.fichero, i, 1) = "\" Then
                    If contador = 0 Then contador = 1 Else Exit For
                End If
            Next
            If i > 1 Then fichero = fichero & Mid(define_opciones.fichero, i, Len(define_opciones.fichero) - i + 1)

            define_opciones.fichero = fichero

            For i = Len(fichero) To 1 Step -1
                If Mid(fichero, i, 1) = "\" Then
                    ano = Mid(fichero, 1, i)
                    Exit For
                End If
            Next
            ano = Mid(ano, Len(ano) - 4, 4)
            ano_actual = Val(ano)
        End If


        If ano_actual < 2000 Then
            cambiar_bd()
        End If

        If File.Exists(ruta & ano & "\datos.dts") Then
            sr = New StreamReader(ruta & ano & "\datos.dts")

            define_opciones.bebidas = sr.ReadLine()
            define_opciones.tapas = sr.ReadLine()
            define_opciones.raciones = sr.ReadLine()
            sr.Close()
        End If

        'no_tiket = 0
        Dim alto As Integer
        Dim ancho As Integer

        alto = DataGridView3.Size.Height
        ancho = DataGridView2.Size.Width

        If define_opciones.pon_medias = 1 Then
            DataGridView3.Size = New Size(ancho * 1.2 + 20, alto)
        Else
            DataGridView3.Size = New Size(ancho, alto)
        End If

        carga_tapas()
        resumen()
    End Sub
    Private Sub carga_tapas()
        Dim cadena, agotado As String
        Dim sr As StreamReader

        If File.Exists(ruta & ano & "\datos.beb") Then
            sr = New StreamReader(ruta & ano & "\datos.beb")

            Dim voy = 0
            DataGridView1.Rows.Clear()
            DataGridView2.Rows.Clear()
            DataGridView3.Rows.Clear()
            DataGridView1.Columns.Clear()
            DataGridView2.Columns.Clear()
            DataGridView3.Columns.Clear()

            Dim columna As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna1 As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna2 As DataGridViewColumn = New DataGridViewTextBoxColumn()

            DataGridView1.Columns.Add(columna)
            DataGridView1.Columns.Add(columna1)
            DataGridView1.Columns.Add(columna2)

            DataGridView1.Columns(0).Width = 150
            DataGridView1.Columns(1).Width = 45
            DataGridView1.Columns(2).Width = 45
            DataGridView1.Font = New System.Drawing.Font("Arial", define_opciones.tipo_letra, System.Drawing.FontStyle.Bold)

            'Bebidas
            For i = 0 To define_opciones.bebidas ' Bebidas
                DataGridView1.Rows.Add()
                cadena = sr.ReadLine()
                agotado = sr.ReadLine()
                If agotado = "gris" Then
                    DataGridView1.Rows(voy).Cells(0).Style.BackColor = Color.LightGray
                    DataGridView1.Rows(voy).Cells(1).Style.BackColor = Color.LightGray
                    DataGridView1.Rows(voy).Cells(0).ReadOnly = True
                    DataGridView1.Rows(voy).Cells(1).ReadOnly = True
                    DataGridView1.Rows(voy).Cells(2).ReadOnly = True
                End If
                If agotado = "verde" Then
                    DataGridView1.Rows(voy).Cells(0).Style.BackColor = Color.LightGreen
                    DataGridView1.Rows(voy).Cells(1).Style.BackColor = Color.LightGreen
                    If ProtegerCasillasToolStripMenuItem.Checked = True Then
                        DataGridView1.Rows(voy).Cells(0).ReadOnly = True
                        DataGridView1.Rows(voy).Cells(1).ReadOnly = True
                        DataGridView1.Rows(voy).Cells(2).ReadOnly = False
                    Else
                        DataGridView1.Rows(voy).Cells(0).ReadOnly = False
                        DataGridView1.Rows(voy).Cells(1).ReadOnly = False
                        DataGridView1.Rows(voy).Cells(2).ReadOnly = False
                    End If
                End If
                If agotado = "amarillo" Then
                    DataGridView1.Rows(voy).Cells(0).Style.BackColor = Color.Yellow
                    DataGridView1.Rows(voy).Cells(1).Style.BackColor = Color.Yellow
                    DataGridView1.Rows(voy).Cells(2).Style.BackColor = Color.Yellow
                    DataGridView1.Rows(voy).Cells(0).ReadOnly = True
                    DataGridView1.Rows(voy).Cells(1).ReadOnly = True
                    DataGridView1.Rows(voy).Cells(2).ReadOnly = True
                End If

                DataGridView1.Rows(voy).Cells(0).Value = cadena
                cadena = sr.ReadLine()
                DataGridView1.Rows(voy).Cells(1).Value = decimales(cadena)
                If DataGridView1.Rows(voy).Cells(1).Value = "0" Then DataGridView1.Rows(voy).Cells(1).Value = ""
                voy = voy + 1
            Next i
            sr.Close()
        End If

        If File.Exists(ruta & ano & "\datos.tap") Then
            sr = New StreamReader(ruta & ano & "\datos.tap")

            Dim voy = 0
            Dim columna As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna1 As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna2 As DataGridViewColumn = New DataGridViewTextBoxColumn()

            DataGridView2.Columns.Add(columna)
            DataGridView2.Columns.Add(columna1)
            DataGridView2.Columns.Add(columna2)

            DataGridView2.Columns(0).Width = 150
            DataGridView2.Columns(1).Width = 45
            DataGridView2.Columns(2).Width = 45
            DataGridView2.Font = New System.Drawing.Font("Arial", define_opciones.tipo_letra, System.Drawing.FontStyle.Bold)

            'Tapas
            For i = 0 To define_opciones.tapas ' Tapas
                DataGridView2.Rows.Add()
                cadena = sr.ReadLine()
                agotado = sr.ReadLine()
                If agotado = "gris" Then
                    DataGridView2.Rows(voy).Cells(0).Style.BackColor = Color.LightGray
                    DataGridView2.Rows(voy).Cells(1).Style.BackColor = Color.LightGray
                    DataGridView2.Rows(voy).Cells(0).ReadOnly = True
                    DataGridView2.Rows(voy).Cells(1).ReadOnly = True
                    DataGridView2.Rows(voy).Cells(2).ReadOnly = True
                End If
                If agotado = "verde" Then
                    DataGridView2.Rows(voy).Cells(0).Style.BackColor = Color.LightGreen
                    DataGridView2.Rows(voy).Cells(1).Style.BackColor = Color.LightGreen
                    If ProtegerCasillasToolStripMenuItem.Checked = True Then
                        DataGridView2.Rows(voy).Cells(0).ReadOnly = True
                        DataGridView2.Rows(voy).Cells(1).ReadOnly = True
                        DataGridView2.Rows(voy).Cells(2).ReadOnly = False
                    Else
                        DataGridView2.Rows(voy).Cells(0).ReadOnly = False
                        DataGridView2.Rows(voy).Cells(1).ReadOnly = False
                        DataGridView2.Rows(voy).Cells(2).ReadOnly = False
                    End If
                End If
                If agotado = "amarillo" Then
                    DataGridView2.Rows(voy).Cells(0).Style.BackColor = Color.Yellow
                    DataGridView2.Rows(voy).Cells(1).Style.BackColor = Color.Yellow
                    DataGridView2.Rows(voy).Cells(2).Style.BackColor = Color.Yellow
                    DataGridView2.Rows(voy).Cells(0).ReadOnly = True
                    DataGridView2.Rows(voy).Cells(1).ReadOnly = True
                    DataGridView2.Rows(voy).Cells(2).ReadOnly = True
                End If

                DataGridView2.Rows(voy).Cells(0).Value = cadena
                cadena = sr.ReadLine()
                DataGridView2.Rows(voy).Cells(1).Value = decimales(cadena)
                If DataGridView2.Rows(voy).Cells(1).Value = "0" Then DataGridView2.Rows(voy).Cells(1).Value = ""
                voy = voy + 1
            Next i
            sr.Close()
        End If


        If File.Exists(ruta & ano & "\datos.rac") Then
            sr = New StreamReader(ruta & ano & "\datos.rac")

            Dim voy = 0
            Dim columna As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna1 As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna2 As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna3 As DataGridViewColumn = New DataGridViewTextBoxColumn()
            Dim columna4 As DataGridViewColumn = New DataGridViewTextBoxColumn()

            DataGridView3.Columns.Add(columna)
            DataGridView3.Columns.Add(columna1)
            DataGridView3.Columns.Add(columna2)
            DataGridView3.Columns.Add(columna3)
            DataGridView3.Columns.Add(columna4)

            DataGridView3.Columns(0).Width = 150
            DataGridView3.Columns(1).Width = 45
            DataGridView3.Columns(2).Width = 45
            DataGridView3.Columns(3).Width = 45
            DataGridView3.Columns(4).Width = 45

            If define_opciones.pon_medias = 0 Then
                DataGridView3.Columns(1).Width = 0
                DataGridView3.Columns(2).Width = 0
            End If
            DataGridView3.Font = New System.Drawing.Font("Arial", define_opciones.tipo_letra, System.Drawing.FontStyle.Bold)

            'Raciones
            For i = 0 To define_opciones.raciones ' Raciones
                DataGridView3.Rows.Add()
                cadena = sr.ReadLine()
                agotado = sr.ReadLine()
                If agotado = "gris" Then
                    DataGridView3.Rows(voy).Cells(0).Style.BackColor = Color.LightGray
                    DataGridView3.Rows(voy).Cells(1).Style.BackColor = Color.LightGray
                    DataGridView3.Rows(voy).Cells(3).Style.BackColor = Color.LightGray
                    DataGridView3.Rows(voy).Cells(0).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(1).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(2).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(3).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(4).ReadOnly = True
                End If
                If agotado = "verde" Then
                    DataGridView3.Rows(voy).Cells(0).Style.BackColor = Color.LightGreen
                    DataGridView3.Rows(voy).Cells(1).Style.BackColor = Color.LightGreen
                    DataGridView3.Rows(voy).Cells(3).Style.BackColor = Color.LightGreen
                    If ProtegerCasillasToolStripMenuItem.Checked = True Then
                        DataGridView3.Rows(voy).Cells(0).ReadOnly = True
                        DataGridView3.Rows(voy).Cells(1).ReadOnly = True
                        DataGridView3.Rows(voy).Cells(2).ReadOnly = False
                        DataGridView3.Rows(voy).Cells(3).ReadOnly = True
                        DataGridView3.Rows(voy).Cells(4).ReadOnly = False
                    Else
                        DataGridView3.Rows(voy).Cells(0).ReadOnly = False
                        DataGridView3.Rows(voy).Cells(1).ReadOnly = False
                        DataGridView3.Rows(voy).Cells(2).ReadOnly = False
                        DataGridView3.Rows(voy).Cells(3).ReadOnly = False
                        DataGridView3.Rows(voy).Cells(4).ReadOnly = False
                    End If
                End If
                If agotado = "amarillo" Then
                    DataGridView3.Rows(voy).Cells(0).Style.BackColor = Color.Yellow
                    DataGridView3.Rows(voy).Cells(1).Style.BackColor = Color.Yellow
                    DataGridView3.Rows(voy).Cells(2).Style.BackColor = Color.Yellow
                    DataGridView3.Rows(voy).Cells(3).Style.BackColor = Color.Yellow
                    DataGridView3.Rows(voy).Cells(4).Style.BackColor = Color.Yellow
                    DataGridView3.Rows(voy).Cells(0).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(1).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(2).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(3).ReadOnly = True
                    DataGridView3.Rows(voy).Cells(4).ReadOnly = True
                End If

                DataGridView3.Rows(voy).Cells(0).Value = cadena
                cadena = sr.ReadLine()
                DataGridView3.Rows(voy).Cells(1).Value = decimales(cadena)
                If DataGridView3.Rows(voy).Cells(1).Value = "0" Then DataGridView3.Rows(voy).Cells(1).Value = ""

                cadena = sr.ReadLine()
                DataGridView3.Rows(voy).Cells(3).Value = decimales(cadena)
                If DataGridView3.Rows(voy).Cells(3).Value = "0" Then DataGridView3.Rows(voy).Cells(3).Value = ""
                voy = voy + 1
            Next i
            sr.Close()
        End If

        nuevo_tiket()
    End Sub
    Private Sub calcula_totales_turno()
        Dim cnn As OleDbConnection
        Dim cmd As OleDbDataAdapter
        Dim SQL As String
        Dim tabla As DataTable
        Dim tabla2 As DataTable
        'Dim anoPasado As Integer
        'Dim diferencia As Single

        tabla = Nothing
        tabla = New DataTable
        tabla2 = Nothing
        tabla2 = New DataTable

        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & ruta & "anteriores.mdb;")
        SQL = "SELECT * FROM Historial WHERE ano=" & ano_actual & " AND turno=" & turno_actual
        cmd = New OleDbDataAdapter(SQL, cnn)
        cmd.Fill(tabla)

        If tabla.Rows.Count > 0 Then
            total_turno_efectivo = tabla.Rows(0).Item("total") + tabla.Rows(0).Item("bono")
            totalTurno = total_turno_efectivo
            no_tiket = tabla.Rows(0).Item("tikets")
        Else
            totalTurno = 0
            total_turno_efectivo = 0
            no_tiket = 0
        End If

        'anoPasado = ano_actual - 1
        'SQL = "SELECT * FROM Historial WHERE ano=" & anoPasado & " AND turno=" & turno_actual
        'cmd = New OleDbDataAdapter(SQL, cnn)
        'cmd.Fill(tabla2)

        'If tabla2.Rows.Count > 0 Then TotalAnoPasado = tabla2.Rows(0).Item("total") + tabla2.Rows(0).Item("bono")
        cnn.Close()
    End Sub

    Private Sub resumen()
        Dim anoPasado As Integer
        Dim diferencia As Single

        anoPasado = ano_actual - 1
        Label7.Text = FormatNumber(totalTurno, 2, TriState.True, TriState.False, TriState.True) & " €"
        diferencia = totalTurno - totalTurnoAnterior
        Label9.Text = "Dif: " & FormatNumber(diferencia, 2, TriState.True, TriState.False, TriState.True) & " €"
        Label8.Text = anoPasado & ": " & FormatNumber(totalTurnoAnterior, 2, TriState.True, TriState.False, TriState.True) & " €"

    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        ContextMenuStrip1.Show(Button1, 0, Button1.Location.Y + Button1.Size.Height - 15)

    End Sub

    Private Sub nuevo_tiket()
        Dim diferencia As Single

        tot_tik = 0

        resumen()

        Label4.Text = "Ticket " & no_tiket
        Label5.Text = "0 €"
    End Sub

    Private Sub DataGridView1_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        If e.ColumnIndex < 2 Then cambio_precios = True
        recalcula_total()
    End Sub

    Private Sub DataGridView2_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellEndEdit
        If e.ColumnIndex < 2 Then cambio_precios = True
        recalcula_total()
    End Sub

    Private Sub DataGridView3_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView3.CellEndEdit
        If e.ColumnIndex <> 2 And e.ColumnIndex <> 4 Then cambio_precios = True
        recalcula_total()
    End Sub


    Private Sub recalcula_total()
        Dim i As Integer
        Dim valor As Single

        tot_tik = 0

        For i = 0 To DataGridView1.Rows.Count - 1
            Try
                If DataGridView1.Rows(i).Cells(2).Value <> Nothing AndAlso DataGridView1.Rows(i).Cells(2).Value > 0 Then
                    valor = (DataGridView1.Rows(i).Cells(1).Value * DataGridView1.Rows(i).Cells(2).Value)
                    tot_tik += valor
                End If
            Catch es As Exception
                DataGridView1.Rows(i).Cells(2).Value = 0
            End Try
        Next

        For i = 0 To DataGridView2.Rows.Count - 1
            If DataGridView2.Rows(i).Cells(2).Value <> Nothing AndAlso DataGridView2.Rows(i).Cells(2).Value > 0 Then
                valor = (DataGridView2.Rows(i).Cells(1).Value * DataGridView2.Rows(i).Cells(2).Value)
                tot_tik += valor
            End If

        Next

        For i = 0 To DataGridView3.Rows.Count - 1
            If DataGridView3.Rows(i).Cells(2).Value <> Nothing AndAlso DataGridView3.Rows(i).Cells(2).Value > 0 Then
                valor = (DataGridView3.Rows(i).Cells(1).Value * DataGridView3.Rows(i).Cells(2).Value)
                tot_tik += valor
            End If

            If DataGridView3.Rows(i).Cells(4).Value <> Nothing AndAlso DataGridView3.Rows(i).Cells(4).Value > 0 Then
                valor = (DataGridView3.Rows(i).Cells(3).Value * DataGridView3.Rows(i).Cells(4).Value)
                tot_tik += valor
            End If
        Next

        Label5.Text = FormatNumber(tot_tik, 2, TriState.True, TriState.False, TriState.True) & " €"
    End Sub

    Private Sub ConfiguraciónToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConfiguraciónToolStripMenuItem.Click
        graba_datos()
        config.ShowDialog()
        carga_datos()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim cadena As String

        recalcula_total()

        pagos.ShowDialog()

        If salida = 0 Then
            If demo = True Then
                If no_tiket > 5 Then
                    MsgBox("Este programa es una Demo y sólo deja introducir 5 tikets" & no_tiket)
                    Exit Sub
                End If
            End If

            totalTurno += tot_tik

            Dim cnn As OleDbConnection
            Dim cmd As OleDbDataAdapter
            Dim SQL As String
            Dim tabla As DataTable

            cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & ruta & "anteriores.mdb;")
            tabla = Nothing
            tabla = New DataTable

            If turno_actual <10 Then
                SQL="SELECT * FROM Historial WHERE ano=" & ano_actual & " AND turno=" & turno_actual
                cmd= New OleDbDataAdapter(SQL, cnn)
                cmd.Fill(tabla)

                If tabla.Rows.Count > 0 Then
                    cadena = "UPDATE Historial SET total='" & totalTurno & "', bono='" & bonos & "', tikets=" & no_tiket & " WHERE ano=" & ano_actual & " AND turno=" & turno_actual
                    ejecutaSQL(cadena, ruta & "anteriores.mdb")
                Else
                    cadena = "INSERT INTO Historial (ano, turno, bono, total, tikets) VALUES (" & ano_actual & ", " & turno_actual & ", " & bonos & ", '" & totalTurno & "'," & no_tiket & ")"
                    ejecutaSQL(cadena, ruta & "anteriores.mdb")
                End If
                cnn.Close()
            End If

            For i = 0 To DataGridView1.Rows.Count - 2
                    DataGridView1.Rows(i).Cells(2).Value = ""
                Next

                For i = 0 To DataGridView2.Rows.Count - 2
                    DataGridView2.Rows(i).Cells(2).Value = ""
                Next

                For i = 0 To DataGridView3.Rows.Count - 2
                    DataGridView3.Rows(i).Cells(2).Value = ""
                    DataGridView3.Rows(i).Cells(4).Value = ""
                Next

                resumen()
                'Label7.Text = "Total: " & FormatNumber(tot_turno, 2, TriState.False, TriState.True, TriState.False) & " €"
                TotalTiket.Text = FormatNumber(tot_tik, 2, TriState.False, TriState.True, TriState.False) + " €"
                tot_tik = 0
                If modo_prueba = 0 Then nuevo_tiket()
            End If
    End Sub

    Private Sub ProtegerCasillasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProtegerCasillasToolStripMenuItem.Click
        cambio_precios = True

        If ProtegerCasillasToolStripMenuItem.Checked = True Then
            ProtegerCasillasToolStripMenuItem.Checked = False
            Button3.Enabled = True
            Button4.Enabled = True
            Button5.Enabled = True
            Button6.Enabled = True
            Button7.Enabled = True
            Button8.Enabled = True
            BorrarTodosLosPreciosToolStripMenuItem.Enabled = True
            QuitarTodasLasCasillasAgotadasToolStripMenuItem.Enabled = True

            For i = 0 To DataGridView1.Rows.Count - 2
                DataGridView1.Rows(i).Cells(0).ReadOnly = False
                DataGridView1.Rows(i).Cells(1).ReadOnly = False
            Next

            For i = 0 To DataGridView2.Rows.Count - 2
                DataGridView2.Rows(i).Cells(0).ReadOnly = False
                DataGridView2.Rows(i).Cells(1).ReadOnly = False
            Next

            For i = 0 To DataGridView3.Rows.Count - 2
                DataGridView3.Rows(i).Cells(0).ReadOnly = False
                DataGridView3.Rows(i).Cells(1).ReadOnly = False
                DataGridView3.Rows(i).Cells(3).ReadOnly = False
            Next
        Else
            ProtegerCasillasToolStripMenuItem.Checked = True
            Button3.Enabled = False
            Button4.Enabled = False
            Button5.Enabled = False
            Button6.Enabled = False
            Button7.Enabled = False
            Button8.Enabled = False

            BorrarTodosLosPreciosToolStripMenuItem.Enabled = False
            QuitarTodasLasCasillasAgotadasToolStripMenuItem.Enabled = False

            For i = 0 To DataGridView1.Rows.Count - 2
                DataGridView1.Rows(i).Cells(0).ReadOnly = True
                DataGridView1.Rows(i).Cells(1).ReadOnly = True
            Next

            For i = 0 To DataGridView2.Rows.Count - 2
                DataGridView2.Rows(i).Cells(0).ReadOnly = True
                DataGridView2.Rows(i).Cells(1).ReadOnly = True
            Next

            For i = 0 To DataGridView3.Rows.Count - 2
                DataGridView3.Rows(i).Cells(0).ReadOnly = True
                DataGridView3.Rows(i).Cells(1).ReadOnly = True
                DataGridView3.Rows(i).Cells(3).ReadOnly = True
            Next
        End If

        Dim coord As Point

        If ProtegerCasillasToolStripMenuItem.Checked = True Then
            coord = DataGridView1.Location
            DataGridView1.Location = New Point(coord.X, 0)
            DataGridView1.Size = New Size(DataGridView1.Size.Width(), DataGridView1.Size.Height() + 30)
            coord = DataGridView2.Location
            DataGridView2.Location = New Point(coord.X, 0)
            DataGridView2.Size = New Size(DataGridView2.Size.Width(), DataGridView2.Size.Height() + 30)
            coord = DataGridView3.Location
            DataGridView3.Location = New Point(coord.X, 0)
            DataGridView3.Size = New Size(DataGridView3.Size.Width(), DataGridView3.Size.Height() + 30)
        Else
            coord = DataGridView1.Location
            DataGridView1.Location = New Point(coord.X, 38)
            DataGridView1.Size = New Size(DataGridView1.Size.Width(), DataGridView1.Size.Height() - 30)
            coord = DataGridView2.Location
            DataGridView2.Location = New Point(coord.X, 38)
            DataGridView2.Size = New Size(DataGridView2.Size.Width(), DataGridView2.Size.Height() - 30)
            coord = DataGridView3.Location
            DataGridView3.Location = New Point(coord.X, 38)
            DataGridView3.Size = New Size(DataGridView3.Size.Width(), DataGridView3.Size.Height() - 30)
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim numero_filas As Integer

        numero_filas = DataGridView1.Rows.Count - 1
        DataGridView1.Rows.Add()
        DataGridView1.Rows(numero_filas).Cells(0).Style.BackColor = Color.LightGreen
        DataGridView1.Rows(numero_filas).Cells(1).Style.BackColor = Color.LightGreen
        If ProtegerCasillasToolStripMenuItem.Checked = True Then
            DataGridView1.Rows(numero_filas).Cells(0).ReadOnly = True
            DataGridView1.Rows(numero_filas).Cells(1).ReadOnly = True
        End If
        define_opciones.bebidas += 1
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim numero_filas As Integer

        numero_filas = DataGridView1.Rows.Count - 2

        DataGridView1.Rows.Remove(DataGridView1.Rows(numero_filas))
        define_opciones.bebidas -= 1
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim numero_filas As Integer

        numero_filas = DataGridView2.Rows.Count - 1
        DataGridView2.Rows.Add()
        DataGridView2.Rows(numero_filas).Cells(0).Style.BackColor = Color.LightGreen
        DataGridView2.Rows(numero_filas).Cells(1).Style.BackColor = Color.LightGreen
        If ProtegerCasillasToolStripMenuItem.Checked = True Then
            DataGridView2.Rows(numero_filas).Cells(0).ReadOnly = True
            DataGridView2.Rows(numero_filas).Cells(1).ReadOnly = True
        End If
        define_opciones.tapas += 1
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim numero_filas As Integer

        numero_filas = DataGridView2.Rows.Count - 2

        DataGridView2.Rows.Remove(DataGridView2.Rows(numero_filas))
        define_opciones.tapas -= 1
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Dim numero_filas As Integer

        numero_filas = DataGridView3.Rows.Count - 1
        DataGridView3.Rows.Add()
        DataGridView3.Rows(numero_filas).Cells(0).Style.BackColor = Color.LightGreen
        DataGridView3.Rows(numero_filas).Cells(1).Style.BackColor = Color.LightGreen
        DataGridView3.Rows(numero_filas).Cells(3).Style.BackColor = Color.LightGreen
        If ProtegerCasillasToolStripMenuItem.Checked = True Then
            DataGridView3.Rows(numero_filas).Cells(0).ReadOnly = True
            DataGridView3.Rows(numero_filas).Cells(1).ReadOnly = True
            DataGridView3.Rows(numero_filas).Cells(3).ReadOnly = True
        End If
        define_opciones.raciones += 1
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Dim numero_filas As Integer

        numero_filas = DataGridView3.Rows.Count - 2

        DataGridView3.Rows.Remove(DataGridView3.Rows(numero_filas))
        define_opciones.raciones -= 1
    End Sub

    Private Sub pd_ImprimeResumen(ByVal sender As Object, ByVal ev As PrintPageEventArgs)
        Dim linesperpage As Single = 0
        Dim ypos As Single = 0
        Dim leftmargin As Single = 10
        Dim i As Integer
        Dim nturnos(20) As String

        nturnos(0) = "Jueves Mañana" : nturnos(1) = "Jueves Noche" : nturnos(2) = "Viernes Mañana" : nturnos(3) = "Viernes Noche"
        nturnos(4) = "Sábado Mañana" : nturnos(5) = "Sábado Noche" : nturnos(6) = "Domingo Mañana"
        nturnos(7) = "Domingo Noche" : nturnos(8) = "Lunes Mañana" : nturnos(9) = "Lunes Noche" : nturnos(10) = "Evento NO feria 1"
        nturnos(11) = "Evento NO Feria 2"

        ev.Graphics.DrawString(define_opciones.cabecera, printfont, Brushes.Black, leftmargin, 10, New StringFormat())

        ypos = 35

        ev.Graphics.DrawString("Turno: " & nturnos(turno_actual), printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
        ypos += 25

        ev.Graphics.DrawString("Número de tikets: " & no_tiket - 1, printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
        ypos += 25

        ev.Graphics.DrawString("Total del turno  " & FormatNumber(totalTurno, 2, TriState.True, TriState.False, TriState.True) & " Euros", printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
        ypos += 25

        If no_tiket > 1 Then i = totalTurno / (no_tiket - 1) Else i = 0
        ev.Graphics.DrawString("Importe medio de tiket: " & FormatNumber(i, 2, TriState.True, TriState.False, TriState.True) & " Euros", printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
        ev.HasMorePages = False
    End Sub

    Private Sub CambiarTurnoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CambiarTurnoToolStripMenuItem.Click
        Dim diferencia As Single
        Dim total_las As Single

        If define_opciones.impri = 0 Then
            Dim pd As New PrintDocument()
            printfont = New Font("Arial", define_opciones.letra)
            pd.DefaultPageSettings.Landscape = False
            AddHandler pd.PrintPage, AddressOf Me.pd_ImprimeResumen
            pd.Print()

            If (define_opciones.corte = 1) Then
                ' Enviar comando de corte ESC/POS
                Dim cutCommand As Byte() = {&H1D, &H56, 66, 0}
                RawPrinterHelper.SendBytesToPrinter(pd.PrinterSettings.PrinterName, cutCommand)
            End If
        End If

        Turno.ShowDialog()
        'calcula_totales_turno()
        resumen()

    End Sub

    Private Sub BorrarTodosLosPreciosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BorrarTodosLosPreciosToolStripMenuItem.Click
        cambio_precios = True

        If ProtegerCasillasToolStripMenuItem.Checked = False Then
            For i = 0 To DataGridView1.Rows.Count - 2
                DataGridView1.Rows(i).Cells(1).Value = ""
                DataGridView1.Rows(i).Cells(0).Value = ""
            Next

            For i = 0 To DataGridView2.Rows.Count - 2
                DataGridView2.Rows(i).Cells(1).Value = ""
                DataGridView1.Rows(i).Cells(0).Value = ""
            Next

            For i = 0 To DataGridView3.Rows.Count - 2
                DataGridView3.Rows(i).Cells(1).Value = ""
                DataGridView3.Rows(i).Cells(3).Value = ""
                DataGridView1.Rows(i).Cells(0).Value = ""
            Next
        Else
            MsgBox("Las casillas están protegidas. Debe desprotegerlas antes de borrar los precios")
        End If
    End Sub

    Private Sub DataGridView1_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseDoubleClick
        Dim fila As Integer

        If ProtegerCasillasToolStripMenuItem.Checked = True Then Exit Sub

        fila = e.RowIndex
        cambio_precios = True

        If DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Then
            DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.Yellow
            DataGridView1.Rows(fila).Cells(1).Style.BackColor = Color.Yellow
            DataGridView1.Rows(fila).Cells(2).Style.BackColor = Color.Yellow
            DataGridView1.Rows(fila).Cells(2).ReadOnly = True
            If ProtegerCasillasToolStripMenuItem.Checked = False Then
                DataGridView1.Rows(fila).Cells(0).ReadOnly = True
                DataGridView1.Rows(fila).Cells(1).ReadOnly = True
            End If
        Else
            DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen
            DataGridView1.Rows(fila).Cells(1).Style.BackColor = Color.LightGreen
            DataGridView1.Rows(fila).Cells(2).Style.BackColor = Color.White
            DataGridView1.Rows(fila).Cells(2).Value = ""
            DataGridView1.Rows(fila).Cells(1).Value = ""
            DataGridView1.Rows(fila).Cells(2).ReadOnly = False
            If ProtegerCasillasToolStripMenuItem.Checked = False Then
                DataGridView1.Rows(fila).Cells(0).ReadOnly = False
                DataGridView1.Rows(fila).Cells(1).ReadOnly = False
            End If
        End If
    End Sub

    Private Sub DataGridView2_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView2.CellMouseDoubleClick
        Dim fila As Integer

        If ProtegerCasillasToolStripMenuItem.Checked = True Then Exit Sub

        cambio_precios = True
        fila = e.RowIndex

        If DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Then
            DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.Yellow
            DataGridView2.Rows(fila).Cells(1).Style.BackColor = Color.Yellow
            DataGridView2.Rows(fila).Cells(2).Style.BackColor = Color.Yellow
            DataGridView2.Rows(fila).Cells(2).ReadOnly = True
            If ProtegerCasillasToolStripMenuItem.Checked = False Then
                DataGridView2.Rows(fila).Cells(0).ReadOnly = True
                DataGridView2.Rows(fila).Cells(1).ReadOnly = True
            End If
        Else
            DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen
            DataGridView2.Rows(fila).Cells(1).Style.BackColor = Color.LightGreen
            DataGridView2.Rows(fila).Cells(2).Style.BackColor = Color.White
            DataGridView2.Rows(fila).Cells(2).Value = ""
            DataGridView2.Rows(fila).Cells(1).Value = ""
            DataGridView2.Rows(fila).Cells(2).ReadOnly = False
            If ProtegerCasillasToolStripMenuItem.Checked = False Then
                DataGridView2.Rows(fila).Cells(0).ReadOnly = False
                DataGridView2.Rows(fila).Cells(1).ReadOnly = False
            End If
        End If
    End Sub
    Private Sub DataGridView1_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        Dim fila As Integer

        fila = e.RowIndex
        If e.Button = Windows.Forms.MouseButtons.Right And (DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Or DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.LightGray) Then
            cambio_precios = True
            If DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Then
                DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.LightGray
                DataGridView1.Rows(fila).Cells(1).Style.BackColor = Color.LightGray
                DataGridView1.Rows(fila).Cells(5).ReadOnly = True
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView1.Rows(fila).Cells(0).ReadOnly = True
                    DataGridView1.Rows(fila).Cells(1).ReadOnly = True
                End If
            Else
                DataGridView1.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen
                DataGridView1.Rows(fila).Cells(1).Style.BackColor = Color.LightGreen
                DataGridView1.Rows(fila).Cells(5).ReadOnly = False
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView1.Rows(fila).Cells(0).ReadOnly = False
                    DataGridView1.Rows(fila).Cells(1).ReadOnly = False
                End If
            End If
        End If

    End Sub
    Private Sub DataGridView2_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView2.CellMouseClick
        Dim fila As Integer

        fila = e.RowIndex
        If e.Button = Windows.Forms.MouseButtons.Right And (DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Or DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.LightGray) Then
            cambio_precios = True
            If DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Then
                DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.LightGray
                DataGridView2.Rows(fila).Cells(1).Style.BackColor = Color.LightGray
                DataGridView2.Rows(fila).Cells(2).ReadOnly = True
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView2.Rows(fila).Cells(0).ReadOnly = True
                    DataGridView2.Rows(fila).Cells(1).ReadOnly = True
                End If
            Else
                DataGridView2.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen
                DataGridView2.Rows(fila).Cells(1).Style.BackColor = Color.LightGreen
                DataGridView2.Rows(fila).Cells(2).ReadOnly = False
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView2.Rows(fila).Cells(0).ReadOnly = False
                    DataGridView2.Rows(fila).Cells(1).ReadOnly = False
                End If
            End If
        End If

    End Sub

    Private Sub DataGridView3_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView3.CellMouseClick
        Dim fila As Integer

        fila = e.RowIndex
        If e.Button = Windows.Forms.MouseButtons.Right And (DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Or DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.LightGray) Then
            cambio_precios = True
            If DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Then
                DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.LightGray
                DataGridView3.Rows(fila).Cells(1).Style.BackColor = Color.LightGray
                DataGridView3.Rows(fila).Cells(3).Style.BackColor = Color.LightGray
                DataGridView3.Rows(fila).Cells(4).ReadOnly = True
                DataGridView3.Rows(fila).Cells(2).ReadOnly = True
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView3.Rows(fila).Cells(0).ReadOnly = True
                    DataGridView3.Rows(fila).Cells(1).ReadOnly = True
                    DataGridView3.Rows(fila).Cells(3).ReadOnly = True
                End If
            Else
                DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen
                DataGridView3.Rows(fila).Cells(1).Style.BackColor = Color.LightGreen
                DataGridView3.Rows(fila).Cells(3).Style.BackColor = Color.LightGreen
                DataGridView3.Rows(fila).Cells(4).ReadOnly = False
                DataGridView3.Rows(fila).Cells(2).ReadOnly = False
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView3.Rows(fila).Cells(0).ReadOnly = False
                    DataGridView3.Rows(fila).Cells(1).ReadOnly = False
                    DataGridView3.Rows(fila).Cells(3).ReadOnly = False
                End If
            End If
        End If
    End Sub

    Private Sub DataGridView3_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView3.CellMouseDoubleClick
        Dim fila As Integer

        If ProtegerCasillasToolStripMenuItem.Checked = True Then Exit Sub

        cambio_precios = True
        fila = e.RowIndex
        If DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen Then
            DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.Yellow
            DataGridView3.Rows(fila).Cells(1).Style.BackColor = Color.Yellow
            DataGridView3.Rows(fila).Cells(2).Style.BackColor = Color.Yellow
            DataGridView3.Rows(fila).Cells(3).Style.BackColor = Color.Yellow
            DataGridView3.Rows(fila).Cells(4).Style.BackColor = Color.Yellow
            DataGridView3.Rows(fila).Cells(2).ReadOnly = True
            DataGridView3.Rows(fila).Cells(4).ReadOnly = True
            If ProtegerCasillasToolStripMenuItem.Checked = False Then
                DataGridView3.Rows(fila).Cells(0).ReadOnly = True
                DataGridView3.Rows(fila).Cells(1).ReadOnly = True
            End If
        Else
            DataGridView3.Rows(fila).Cells(0).Style.BackColor = Color.LightGreen
            DataGridView3.Rows(fila).Cells(1).Style.BackColor = Color.LightGreen
            DataGridView3.Rows(fila).Cells(2).Style.BackColor = Color.White
            DataGridView3.Rows(fila).Cells(3).Style.BackColor = Color.LightGreen
            DataGridView3.Rows(fila).Cells(4).Style.BackColor = Color.White
            DataGridView3.Rows(fila).Cells(2).ReadOnly = False
            DataGridView3.Rows(fila).Cells(4).ReadOnly = True
            If ProtegerCasillasToolStripMenuItem.Checked = False Then
                DataGridView3.Rows(fila).Cells(0).ReadOnly = False
                DataGridView3.Rows(fila).Cells(1).ReadOnly = False
            End If
        End If
    End Sub

    Private Sub QuitarTodasLasCasillasAgotadasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuitarTodasLasCasillasAgotadasToolStripMenuItem.Click
        limpia_agotadas()
        cambio_precios = True
    End Sub
    Private Sub limpia_agotadas()
        For i = 0 To DataGridView1.Rows.Count - 2
            If DataGridView1.Rows(i).Cells(0).Style.BackColor = Color.LightGray Then
                DataGridView1.Rows(i).Cells(0).Style.BackColor = Color.LightGreen
                DataGridView1.Rows(i).Cells(1).Style.BackColor = Color.LightGreen
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView1.Rows(i).Cells(0).ReadOnly = False
                    DataGridView1.Rows(i).Cells(1).ReadOnly = False
                End If
                DataGridView1.Rows(i).Cells(2).ReadOnly = False
            End If
        Next

        For i = 0 To DataGridView2.Rows.Count - 2
            If DataGridView2.Rows(i).Cells(0).Style.BackColor = Color.LightGray Then
                DataGridView2.Rows(i).Cells(0).Style.BackColor = Color.LightGreen
                DataGridView2.Rows(i).Cells(1).Style.BackColor = Color.LightGreen
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView2.Rows(i).Cells(0).ReadOnly = False
                    DataGridView2.Rows(i).Cells(1).ReadOnly = False
                End If
                DataGridView2.Rows(i).Cells(2).ReadOnly = False
            End If
        Next

        For i = 0 To DataGridView3.Rows.Count - 2
            If DataGridView3.Rows(i).Cells(0).Style.BackColor = Color.LightGray Then
                DataGridView3.Rows(i).Cells(0).Style.BackColor = Color.LightGreen
                DataGridView3.Rows(i).Cells(1).Style.BackColor = Color.LightGreen
                DataGridView3.Rows(i).Cells(3).Style.BackColor = Color.LightGreen
                If ProtegerCasillasToolStripMenuItem.Checked = False Then
                    DataGridView3.Rows(i).Cells(0).ReadOnly = False
                    DataGridView3.Rows(i).Cells(1).ReadOnly = False
                    DataGridView3.Rows(i).Cells(3).ReadOnly = False
                End If
                DataGridView3.Rows(i).Cells(2).ReadOnly = False
                DataGridView3.Rows(i).Cells(4).ReadOnly = False
            End If
        Next
    End Sub

    Private Sub CrearToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CrearToolStripMenuItem.Click
        graba_precios()

        crea_ano()
        carga_datos()
        limpia_agotadas()
    End Sub

    Private Sub CambiarToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CambiarToolStripMenuItem.Click
        graba_precios()

        cambiar_bd()
    End Sub

    Private Sub cambiar_bd()
        OpenFileDialog1.Filter = "Bases de datos|*.mdb"
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.ShowDialog()
        fichero = OpenFileDialog1.FileName
        If fichero = "" Or fichero = "OpenFileDialog1" Then
            MsgBox("ERROR: Debe especificar una base de datos", MsgBoxStyle.Critical, "ERROR")
        End If
        Dim sr As StreamWriter

        If File.Exists(ruta & "datos.dat") Then
            'sobreescribir el texto (no añadir al final)
            sr = New StreamWriter(ruta & "datos.dat", False)
        Else
            'crear un archivo vacío
            sr = File.CreateText(ruta & "datos.dat")
        End If
        sr.WriteLine(define_opciones.bono)
        sr.WriteLine(define_opciones.cabecera)
        sr.WriteLine(define_opciones.impri)
        sr.WriteLine(define_opciones.vuelta)
        sr.WriteLine(define_opciones.pon_medias)
        sr.WriteLine(define_opciones.bebidas)
        sr.WriteLine(define_opciones.tapas)
        sr.WriteLine(define_opciones.raciones)
        sr.WriteLine(define_opciones.letra)
        sr.WriteLine(define_opciones.cambio_turno)
        sr.WriteLine(define_opciones.hora_cambio_turno)
        sr.WriteLine(fichero)
        sr.WriteLine(define_opciones.ancho)
        sr.WriteLine(define_opciones.tipo_letra)
        sr.WriteLine(define_opciones.coma)
        sr.Close()

        carga_datos()
        MsgBox("Base de datos cargada")
    End Sub

    Private Sub VerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VerToolStripMenuItem.Click

        MsgBox("Base de datos en uso: " & ruta & ano & "\datos.mdb")
    End Sub

    Private Sub graba_datos()
        Dim i As Byte
        Dim sw As StreamWriter

        If File.Exists(ruta & ano & "\datos.beb") Then
            'sobreescribir el texto (no añadir al final)
            sw = New StreamWriter(ruta & ano & "\datos.beb", False)
        Else
            'crear un archivo vacío
            sw = File.CreateText(ruta & ano & "\datos.beb")
        End If

        For i = 0 To define_opciones.bebidas ' Bebidas
            sw.WriteLine(DataGridView1.Rows(i).Cells(0).Value)
            If DataGridView1.Rows(i).Cells(0).Style.BackColor = Color.LightGreen Then sw.WriteLine("verde")
            If DataGridView1.Rows(i).Cells(0).Style.BackColor = Color.LightGray Then sw.WriteLine("gris")
            If DataGridView1.Rows(i).Cells(0).Style.BackColor = Color.Yellow Then sw.WriteLine("amarillo")
            sw.WriteLine(decimales(DataGridView1.Rows(i).Cells(1).Value))
        Next i

        sw.Close()
        If File.Exists(ruta & ano & "\datos.tap") Then
            sw = New StreamWriter(ruta & ano & "\datos.tap", False)
        Else
            'crear un archivo vacío
            sw = File.CreateText(ruta & ano & "\datos.tap")
        End If

        For i = 0 To define_opciones.tapas ' Tapas
            sw.WriteLine(DataGridView2.Rows(i).Cells(0).Value)
            If DataGridView2.Rows(i).Cells(0).Style.BackColor = Color.LightGreen Then sw.WriteLine("verde")
            If DataGridView2.Rows(i).Cells(0).Style.BackColor = Color.LightGray Then sw.WriteLine("gris")
            If DataGridView2.Rows(i).Cells(0).Style.BackColor = Color.Yellow Then sw.WriteLine("amarillo")
            sw.WriteLine(decimales(DataGridView2.Rows(i).Cells(1).Value))
        Next i

        sw.Close()
        If File.Exists(ruta & ano & "\datos.rac") Then
            sw = New StreamWriter(ruta & ano & "\datos.rac", False)
        Else
            'crear un archivo vacío
            sw = File.CreateText(ruta & ano & "\datos.rac")
        End If
        For i = 0 To define_opciones.raciones ' Raciones
            sw.WriteLine(DataGridView3.Rows(i).Cells(0).Value)
            If DataGridView3.Rows(i).Cells(0).Style.BackColor = Color.LightGreen Then sw.WriteLine("verde")
            If DataGridView3.Rows(i).Cells(0).Style.BackColor = Color.LightGray Then sw.WriteLine("gris")
            If DataGridView3.Rows(i).Cells(0).Style.BackColor = Color.Yellow Then sw.WriteLine("amarillo")
            sw.WriteLine(decimales(DataGridView3.Rows(i).Cells(1).Value))
            sw.WriteLine(decimales(DataGridView3.Rows(i).Cells(3).Value))
        Next i
        sw.Close()

        If File.Exists(ruta & ano & "\datos.dts") Then
            'sobreescribir el texto (no añadir al final)
            sw = New StreamWriter(ruta & ano & "\datos.dts", False)
        Else
            'crear un archivo vacío
            sw = File.CreateText(ruta & ano & "\datos.dts")
        End If
        sw.WriteLine(define_opciones.bebidas)
        sw.WriteLine(define_opciones.tapas)
        sw.WriteLine(define_opciones.raciones)
        sw.Close()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim respuesta As Integer

        If turno_actual < 10 Then
            If Hour(Now) >= define_opciones.hora_cambio_turno And cambio_turno = 0 And cambiado = False Then
                cambiado = True
                respuesta = MsgBox("Ha llegado la hora del cambio de turno. Cunado se produzca no olvide pulsar la opción Cerrar turno del menú")
            End If
        End If
    End Sub

    Private Sub pd_PrintPage(ByVal sender As Object, ByVal ev As PrintPageEventArgs)
        Dim linesperpage As Single = 0
        Dim ypos As Single = 0
        Dim leftmargin As Single = 10

        'Imprime cada linea del archivo
        ypos = 10

        For i = 0 To total_impresion
            ev.Graphics.DrawString(impresion(i), printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
            ypos += 15
        Next

        ev.HasMorePages = False
        Close()
    End Sub

    Private Sub EstadísticasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EstadísticasToolStripMenuItem.Click
        estadisticas.ShowDialog()
    End Sub

    Private Sub ConsumoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConsumoToolStripMenuItem.Click
        informe.ShowDialog()
    End Sub

    Private Sub DeArtínulosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeArtínulosToolStripMenuItem.Click
        list_articulos.ShowDialog()
    End Sub

    Private Sub AnularTiketToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AnularTiketToolStripMenuItem.Click
        anular_tiket.ShowDialog()
        calcula_totales_turno()
    End Sub

    Private Sub GrabarPreciosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GrabarPreciosToolStripMenuItem.Click
        graba_precios()
    End Sub

    Private Sub graba_precios()
        graba_datos()
        carga_tapas()
        cambio_precios = False
    End Sub

    Private Sub ImprimirPreciosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ImprimirPreciosToolStripMenuItem.Click
        Dim pd As New PrintDocument()
        total_impresion = 0
        For i = 0 To DataGridView1.Rows.Count - 2
            impresion.Add(i, DataGridView1.Rows(i).Cells(0).Value & "  " & DataGridView1.Rows(i).Cells(1).Value & " €")
            total_impresion += 1
        Next

        For i = 0 To DataGridView2.Rows.Count - 2
            impresion.Add(total_impresion, DataGridView2.Rows(i).Cells(0).Value & "  " & DataGridView2.Rows(i).Cells(1).Value & " €")
            total_impresion += 1
        Next

        For i = 0 To DataGridView3.Rows.Count - 2
            If define_opciones.pon_medias = 0 Then
                impresion.Add(total_impresion, DataGridView3.Rows(i).Cells(0).Value & "  " & DataGridView3.Rows(i).Cells(1).Value & " €")
            Else
                impresion.Add(total_impresion, DataGridView3.Rows(i).Cells(0).Value & "  " & DataGridView3.Rows(i).Cells(1).Value & " € / " & DataGridView3.Rows(i).Cells(3).Value & " €")
            End If
            total_impresion += 1
        Next

        printfont = New Font("Arial", define_opciones.letra)
        pd.DefaultPageSettings.Landscape = False
        AddHandler pd.PrintPage, AddressOf Me.pd_PrintPage
        pd.Print()

    End Sub

    Private Sub AcercaDeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AcercaDeToolStripMenuItem.Click
        SplashScreen1.ShowDialog()
    End Sub
End Class

