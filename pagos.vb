Imports System.Drawing.Printing
Imports System.Data
Imports System.Data.OleDb

Public Class pagos
    Dim cadena As String
    Dim entregado As Object
    Dim i As Short
    Dim queda(3) As Single
    Dim tot_pago As Single
    Dim printfont As Font
    Dim printTitulo As Font
    Dim printTotal As Font
    Dim cnn As OleDbConnection
    Dim cmd As OleDbCommand
    Dim impreso As Byte


    Private Sub pagos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        impreso = 0
        salida = 1
        queda(0) = 0 : queda(1) = 0 : queda(2) = 0
        TextBox1.Text = "" : TextBox2.Text = "" : TextBox3.Text = "" : TextBox4.Text = ""
        Label4.Text = "" : Label5.Text = ""
        Label6.Text = "Importe del tiket: " & FormatNumber(tot_tik, 2, TriState.False, TriState.True, TriState.False) & " €"

        If define_opciones.bono = 0 Then
            Label1.Visible = False : TextBox1.Visible = False
            TextBox2.Visible = False
            TextBox3.Visible = False
        Else
            Label1.Visible = True : TextBox1.Visible = True
            TextBox2.Visible = True
            TextBox3.Visible = True
        End If

        TextBox5.Text = "Texto en el tiket"
        TextBox5.ForeColor = Color.Silver

        tot_pago = tot_tik
    End Sub
    Private Sub boton_ok()

        If TextBox5.Text = "Texto en el tiket" Then TextBox5.Text = ""
        bonos = Val(TextBox1.Text) + Val(TextBox2.Text) + Val(TextBox3.Text)

        efectivo = tot_tik - bonos
        total_turno_efectivo += efectivo

        If impreso = 1 Then Exit Sub
        impreso = 1
        If modo_prueba = 0 Then
            imprime_tiket()
        End If
        salida = 0 : Me.Close()
    End Sub
    Private Sub pd_PrintPage(ByVal sender As Object, ByVal ev As PrintPageEventArgs)
        Dim linesperpage As Single = 0
        Dim ypos As Single = 0
        Dim leftmargin As Single = 10
        Dim i As Integer

        ev.Graphics.DrawString(define_opciones.cabecera, printTitulo, Brushes.Black, leftmargin, 10, New StringFormat())

        ypos = 35
        If TextBox5.Text <> "Imprime Tiket" Then
            ev.Graphics.DrawString(TextBox5.Text, printTitulo, Brushes.Black, leftmargin, 35, New StringFormat())
            ypos += 25
        End If

        ev.Graphics.DrawString("Tiket Nº  " & no_tiket, printfont, Brushes.Black, leftmargin, ypos, New StringFormat())

        'Imprime cada linea del archivo
        ypos += 25
        For i = 0 To Main.DataGridView1.Rows.Count - 2
            If Convert.ToString(Main.DataGridView1.Rows(i).Cells(2).Value) <> "" Then
                If define_opciones.impri = 0 Then
                    ev.Graphics.DrawString(Main.DataGridView1.Rows(i).Cells(2).Value & " " & Main.DataGridView1.Rows(i).Cells(0).Value, printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
                    Dim total As Double
                    total = Main.DataGridView1.Rows(i).Cells(1).Value * Main.DataGridView1.Rows(i).Cells(2).Value
                    ev.Graphics.DrawString(FormatNumber(total, 2, TriState.True, TriState.False, TriState.True) + " €", printfont, Brushes.Black, 260, ypos, New StringFormat())
                End If
                escribe_concepto(Main.DataGridView1.Rows(i).Cells(2).Value, Main.DataGridView1.Rows(i).Cells(0).Value, Main.DataGridView1.Rows(i).Cells(1).Value)
                ypos += printfont.GetHeight(ev.Graphics)
            End If
        Next

        If define_opciones.separa_comida = 1 Then
            ypos += (printfont.GetHeight(ev.Graphics) * 4)
            ev.Graphics.DrawString("Tiket Nº  " & no_tiket & " - Comida", printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
            ypos += (printfont.GetHeight(ev.Graphics) + (printfont.GetHeight(ev.Graphics) / 2))
        End If

        For i = 0 To Main.DataGridView2.Rows.Count - 2
            If Convert.ToString(Main.DataGridView2.Rows(i).Cells(2).Value) <> "" Then
                If define_opciones.impri = 0 Then
                    ev.Graphics.DrawString(Main.DataGridView2.Rows(i).Cells(2).Value & " " & Main.DataGridView2.Rows(i).Cells(0).Value, printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
                    Dim total As Double
                    total = Main.DataGridView2.Rows(i).Cells(1).Value * Main.DataGridView2.Rows(i).Cells(2).Value
                    ev.Graphics.DrawString(FormatNumber(total, 2, TriState.True, TriState.False, TriState.True) + " €", printfont, Brushes.Black, 260, ypos, New StringFormat())
                End If
                escribe_concepto(Main.DataGridView2.Rows(i).Cells(2).Value, Main.DataGridView2.Rows(i).Cells(0).Value, Main.DataGridView2.Rows(i).Cells(1).Value)
                ypos += printfont.GetHeight(ev.Graphics)
            End If
        Next

        For i = 0 To Main.DataGridView3.Rows.Count - 2
            If Convert.ToString(Main.DataGridView3.Rows(i).Cells(2).Value) <> "" Then
                If define_opciones.impri = 0 Then
                    ev.Graphics.DrawString(Main.DataGridView3.Rows(i).Cells(2).Value & " Media de " & Main.DataGridView3.Rows(i).Cells(0).Value, printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
                    Dim total As Double
                    total = Main.DataGridView3.Rows(i).Cells(1).Value * Main.DataGridView3.Rows(i).Cells(2).Value
                    ev.Graphics.DrawString(FormatNumber(total, 2, TriState.True, TriState.False, TriState.True) + " €", printfont, Brushes.Black, 260, ypos, New StringFormat())
                End If
                escribe_concepto(Main.DataGridView3.Rows(i).Cells(2).Value, Main.DataGridView3.Rows(i).Cells(0).Value, Main.DataGridView3.Rows(i).Cells(1).Value)
                ypos += printfont.GetHeight(ev.Graphics)
            End If

            If Convert.ToString(Main.DataGridView3.Rows(i).Cells(4).Value) <> "" Then
                If define_opciones.impri = 0 Then
                    ev.Graphics.DrawString(Main.DataGridView3.Rows(i).Cells(4).Value & " " & Main.DataGridView3.Rows(i).Cells(0).Value, printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
                    Dim total As Double
                    total = Main.DataGridView3.Rows(i).Cells(4).Value * Main.DataGridView3.Rows(i).Cells(3).Value
                    ev.Graphics.DrawString(FormatNumber(total, 2, TriState.True, TriState.False, TriState.True) + " €", printfont, Brushes.Black, 260, ypos, New StringFormat())
                End If
                escribe_concepto(Main.DataGridView3.Rows(i).Cells(4).Value, Main.DataGridView3.Rows(i).Cells(0).Value, Main.DataGridView3.Rows(i).Cells(3).Value)
                ypos += printfont.GetHeight(ev.Graphics)
            End If
        Next

        ypos += printfont.GetHeight(ev.Graphics)
        ev.Graphics.DrawString("TOTAL: " & FormatNumber(tot_tik, 2, TriState.True, TriState.False, TriState.True) & " €", printTotal, Brushes.Black, leftmargin, ypos, New StringFormat())
        For i = 0 To define_opciones.espacios
            ypos += printfont.GetHeight(ev.Graphics)
            ev.Graphics.DrawString(" ", printfont, Brushes.Black, leftmargin, ypos, New StringFormat())
        Next


        ev.HasMorePages = False
        Close()
    End Sub

    Private Sub imprime_tiket()
        'Dim cadena As String

        If define_opciones.impri = 0 Then
            Dim pd As New PrintDocument()
            printfont = New Font("Arial", define_opciones.letra)
            printTitulo = New Font("Arial", define_opciones.letra, FontStyle.Bold)
            printTotal = New Font("Arial", 12, FontStyle.Bold)
            pd.DefaultPageSettings.Landscape = False
            AddHandler pd.PrintPage, AddressOf Me.pd_PrintPage
            pd.Print()

            If (define_opciones.corte = 1) Then
                ' Enviar comando de corte ESC/POS
                Dim cutCommand As Byte() = {&H1D, &H56, 66, 0}
                RawPrinterHelper.SendBytesToPrinter(pd.PrinterSettings.PrinterName, cutCommand)

            End If
        End If

        'cadena = "INSERT INTO Pagos (dia, tiket, efectivo, bono) VALUES ('" & dia & "', '" & no_tiket & "', '" & efectivo & "', '" & bonos & "')"
        'ejecutaSQL(cadena, ruta & ano & "\datos.mdb")
    End Sub

    Private Sub escribe_concepto(ByRef cantidad As Byte, ByRef articulo As String, ByRef precio As Single)
        Dim cadena As String

        cadena = "INSERT INTO Datos (dia, tiket, cant, articulo, precio) VALUES ('" & dia & "', '" & no_tiket & "', '" & cantidad & "', '" & articulo & "', '" & precio & "')"
        ejecutaSQL(cadena, ruta & ano & "\datos.mdb")
    End Sub

    Private Sub Command2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Command2.Click
        salida = 1 : Me.Close()
    End Sub

    Private Sub Command1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Command1.Click
        boton_ok()
        no_tiket += 1
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        texto_cambiado()
    End Sub

    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox2.TextChanged
        texto_cambiado()
    End Sub

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged
        texto_cambiado()
    End Sub
    Private Sub texto_cambiado()

        bonos = Val(TextBox1.Text) + Val(TextBox2.Text) + Val(TextBox3.Text)
        efectivo = tot_tik - bonos
        Label4.Text = "A pagar efectivo: " & FormatNumber(efectivo, 2, TriState.False, TriState.True, TriState.False) & " €"
    End Sub

    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
        If e.KeyChar = Chr(13) Then
            boton_ok()
        End If
    End Sub

    Private Sub TextBox4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox4.TextChanged
        If TextBox4.Text <> "" Then
            Label5.Text = "A devolver: " & FormatNumber(System.Math.Abs(tot_tik - bonos - Val(TextBox4.Text)), 2, TriState.False, TriState.True, TriState.False) & " €"
        Else
            Label5.Text = ""
        End If
    End Sub

    Private Sub TextBox5_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TextBox5.MouseClick
        If TextBox5.Text = "Texto en el tiket" Then
            TextBox5.Text = ""
            TextBox5.ForeColor = Color.Black
        End If
    End Sub

End Class