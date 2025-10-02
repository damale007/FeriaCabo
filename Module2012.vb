Option Explicit On
Imports System.Data
Imports System.Data.OleDb

Imports System.IO

Module Module2012
    Public Structure precios
        Dim nombre As String
        Dim precio As String
        Dim protegida As String
    End Structure
    Public Structure opc
        Dim bono As Byte
        Dim vuelta As Byte
        Dim cabecera As String
        Dim impri As Byte
        Dim bebidas As Byte
        Dim raciones As Byte
        Dim tapas As Byte
        Dim pon_medias As Byte
        Dim letra As Byte
        Dim cambio_turno As Byte
        Dim hora_cambio_turno As Byte
        Dim fichero As String
        Dim ancho As Integer
        Dim tipo_letra As Byte
        Dim coma As Byte
        Dim espacios As Byte
        Dim separa_comida As Byte
        Dim corte As Byte
    End Structure

    Public modo_prueba As Byte
    Public turno_actual As Byte
    Public cambio_turno As Byte
    Public define_opciones As opc
    Public dia As String
    Public no_tiket As Short
    Public parametro As Byte
    Public busqueda As String
    Public modifica As Byte
    Public fichero As String
    Public salida As Byte
    Public principal As Byte
    Public inicial As Integer
    Public tot_tik As Double
    Public totalTurno As Double
    Public ano As String
    Public salidaf As Byte
    Public cierre As String
    Public totalTurnoAnterior As Double
    Public last_result_bono As Double
    Public ano_actual As Integer
    Public total_turno_efectivo As Double
    Public ruta As String
    Public bonos As Single
    Public efectivo As Single
    Public cambio_precios As Boolean
    Public Const n_version = "1.8.3"
    Public demo As Boolean = False

    Public Function decimales(ByRef cadena As String) As String
        Dim j As Short
        If cadena = "" Then
            decimales = "0"
            Exit Function
        Else
            For j = 1 To Len(cadena)
                If (Mid(cadena, j, 1) = "." Or Mid(cadena, j, 1) = ",") And Mid(cadena, j, 1) = Chr(define_opciones.coma) Then
                    Mid(cadena, j, 1) = "="
                Else
                    If Mid(cadena, j, 1) = "=" Then Mid(cadena, j, 1) = Chr(define_opciones.coma)
                End If
            Next j
        End If
        decimales = cadena
    End Function
    Public Function ejecutaSQL(ByVal cadena As String, ByVal fichero_sql As String)
        Dim result As Integer
        Dim cnn As OleDbConnection
        Dim cmd As OleDbCommand
        Dim posicion As Integer
        Dim sql As String
        Dim reader As OleDbDataReader
        Dim retorno As Integer

        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & fichero_sql & ";")

        cnn.Open()
        cmd = New OleDbCommand(cadena, cnn)
        result = cmd.ExecuteNonQuery()
        retorno = result

        If Mid(cadena, 1, 6) = "INSERT" Then
            posicion = InStr(12, cadena, "(")
            sql = "SELECT id FROM " & Mid(cadena, 13, posicion - 13) & " ORDER BY id DESC"

            cmd = New OleDbCommand(sql, cnn)
            reader = cmd.ExecuteReader()
            reader.Read()

            retorno = reader.Item("id")
        End If
        cnn.Close()
        Return retorno
    End Function
    Public Sub cierra_turno(ByVal turnoc As Integer)
        Dim cnn As OleDbConnection
        Dim cmd As OleDbDataAdapter
        Dim SQL As String
        Dim tabla As DataTable
        Dim suma As Single
        Dim bono As Single
        Dim voy As Integer
        Dim nturnos(10) As String
        Dim ult_tiket As Integer

        nturnos(0) = "Jueves Mañana" : nturnos(1) = "Jueves Noche" : nturnos(2) = "Viernes Mañana" : nturnos(3) = "Viernes Noche"
        nturnos(4) = "Sábado Mañana" : nturnos(5) = "Sábado Noche" : nturnos(6) = "Domingo Mañana"
        nturnos(7) = "Domingo Noche" : nturnos(8) = "Lunes Mañana" : nturnos(9) = "Lunes Noche"

        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & ruta & ano_actual & "\datos.mdb;")

        voy = 0
        tabla = Nothing
        tabla = New DataTable
        SQL = "SELECT * FROM Datos WHERE dia='" & nturnos(turnoc) & "'"
        cmd = New OleDbDataAdapter(SQL, cnn)
        cmd.Fill(tabla)

        suma = 0 : bono = 0
        Dim num_tik As Integer

        num_tik = 0
        ult_tiket = 0

        For i = 0 To tabla.Rows.Count - 1
            suma += tabla(i).Item("cant") * tabla(i).Item("precio")
            If tabla(i).Item("tiket") <> ult_tiket Then
                ult_tiket = tabla(i).Item("tiket")
                num_tik += 1
            End If
        Next

        cnn.Close()
        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & ruta & "anteriores.mdb;")
        tabla = Nothing
        tabla = New DataTable
        SQL = "SELECT * FROM Historial WHERE ano=" & ano_actual & " AND turno=" & turnoc
        cmd = New OleDbDataAdapter(SQL, cnn)
        cmd.Fill(tabla)
        cnn.Close()

        If tabla.Rows.Count > 0 Then
            SQL = "UPDATE Historial SET total='" & suma & "', bono='" & bono & "', tikets=" & num_tik & " WHERE ano=" & ano_actual & " AND turno=" & turnoc
            ejecutaSQL(SQL, ruta & "anteriores.mdb")
        Else
            SQL = "INSERT INTO Historial (ano, turno, total, bono, tikets) VALUES (" & ano_actual & ", " & turnoc & ", '" & suma & "', '" & bono & "'," & num_tik & ")"
            ejecutaSQL(SQL, ruta & "anteriores.mdb")
        End If
        cnn.Close()
    End Sub

    Public Sub crea_ano()
        Dim cadena As String
        Dim sr As StreamWriter
        Dim old_ano As String
        Dim valor As Integer
        Dim cadena_orig As String

        old_ano = ano

        ano = InputBox("Introduce año actual")
        If ano = "" Then Exit Sub
        cadena = ruta & "\" & ano
        cadena_orig = ruta & "\" & old_ano
        MkDir(ano)
        fichero = ruta & ano & "\datos.mdb"
        File.Copy(ruta & "datos.mdb", ruta & ano & "\datos.mdb", True)

        valor = MsgBox("¿Desea que el nuevo año mantenga las tapas del anterior?", MsgBoxStyle.YesNo)
        If valor = vbYes Then
            File.Copy(ruta & old_ano & "\datos.beb", ruta & ano & "\datos.beb", True)
            File.Copy(ruta & old_ano & "\datos.tap", ruta & ano & "\datos.tap", True)
            File.Copy(ruta & old_ano & "\datos.rac", ruta & ano & "\datos.rac", True)
        End If

        If File.Exists(ruta & ano & "\datos.dat") Then
            'sobreescribir el texto (no añadir al final)
            sr = New StreamWriter(ruta & ano & "\datos.dat", False)
        Else
            'crear un archivo vacío
            sr = File.CreateText(ruta & ano & "\datos.dat")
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
        sr.WriteLine(cadena & "\datos.mdb")
        sr.WriteLine(define_opciones.ancho)
        sr.WriteLine(define_opciones.tipo_letra)
        sr.WriteLine(define_opciones.coma)
        sr.Close()

        MsgBox("Proceso concluido satisfactoriamente.", , "O.k.")
    End Sub
    Public Sub calculo_cambio_turno()
        Dim cnn As OleDbConnection
        Dim cmd As OleDbDataAdapter
        Dim SQL As String
        Dim tabla As DataTable

        cnn = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & ruta & "anteriores.mdb;")
        tabla = Nothing
        tabla = New DataTable
        Dim ano_ant As Integer

        ano_ant = ano_actual - 1

        SQL = "SELECT * FROM Historial WHERE ano=" & ano_ant & " AND turno=" & turno_actual
        cmd = New OleDbDataAdapter(SQL, cnn)
        cmd.Fill(tabla)

        If tabla.Rows.Count > 0 Then
            totalTurnoAnterior = tabla.Rows(0).Item("total")
            last_result_bono = tabla.Rows(0).Item("bono")
        Else
            totalTurnoAnterior = 0
            last_result_bono = 0
        End If

        tabla.Clear()

        SQL = "SELECT * FROM Historial WHERE ano=" & ano_actual & " AND turno=" & turno_actual
        cmd = New OleDbDataAdapter(SQL, cnn)
        cmd.Fill(tabla)

        If tabla.Rows.Count > 0 Then
            no_tiket = tabla.Rows(0).Item("tikets")
            totalTurno = tabla.Rows(0).Item("total")
        Else
            no_tiket = 0
            totalTurno = 0
        End If

        cnn.Close()
    End Sub
End Module
