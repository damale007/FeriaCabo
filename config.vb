Imports System.IO

Public Class config
    Dim modo_raciones As Byte

    Private Sub config_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Text = define_opciones.cabecera
        CheckBox3.CheckState = define_opciones.bono
        CheckBox5.CheckState = define_opciones.pon_medias
        CheckBox2.CheckState = define_opciones.impri
        CheckBox4.CheckState = define_opciones.separa_comida
        modo_raciones = define_opciones.pon_medias
        ComboBox1.SelectedIndex = define_opciones.letra - 8
        ComboBox1.Text = define_opciones.letra
        ComboBox2.Text = define_opciones.tipo_letra
        CheckBox6.Checked = define_opciones.cambio_turno
        TextBox2.Text = define_opciones.hora_cambio_turno
        TextBox2.Enabled = CheckBox6.CheckState
        TextBox4.Text = define_opciones.ancho
        TextBox5.Text = Chr(define_opciones.coma)
        TextBox3.Text = define_opciones.espacios
        If (define_opciones.corte = 1) Then
            CheckBox7.Checked = True
        Else
            CheckBox7.Checked = False
        End If
    End Sub

    Private Sub Command1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Command1.Click
        Dim sw As StreamWriter

        define_opciones.bono = CheckBox3.CheckState
        define_opciones.vuelta = 0
        define_opciones.pon_medias = CheckBox5.CheckState
        define_opciones.cabecera = TextBox1.Text
        modo_prueba = CheckBox1.CheckState
        define_opciones.impri = CheckBox2.CheckState
        define_opciones.letra = Val(ComboBox1.Text)
        define_opciones.cambio_turno = CheckBox6.CheckState
        define_opciones.hora_cambio_turno = TextBox2.Text
        define_opciones.fichero = fichero
        define_opciones.ancho = Val(TextBox4.Text)
        define_opciones.tipo_letra = ComboBox2.Text
        define_opciones.coma = Asc(TextBox5.Text)
        define_opciones.espacios = Val(TextBox3.Text)
        define_opciones.separa_comida = CheckBox4.CheckState
        If (CheckBox7.CheckState) Then
            define_opciones.corte = 1
        Else
            define_opciones.corte = 0
        End If

        If File.Exists("datos.dat") Then
            'sobreescribir el texto (no añadir al final)
            sw = New StreamWriter("datos.dat", False)
        Else
            'crear un archivo vacío
            sw = File.CreateText("datos.dat")
        End If
        sw.WriteLine(define_opciones.bono)
        sw.WriteLine(define_opciones.cabecera)
        sw.WriteLine(define_opciones.impri)
        sw.WriteLine(define_opciones.vuelta)
        sw.WriteLine(define_opciones.pon_medias)
        sw.WriteLine(define_opciones.bebidas)
        sw.WriteLine(define_opciones.tapas)
        sw.WriteLine(define_opciones.raciones)
        sw.WriteLine(define_opciones.letra)
        sw.WriteLine(define_opciones.cambio_turno)
        sw.WriteLine(define_opciones.hora_cambio_turno)
        sw.WriteLine(define_opciones.fichero)
        sw.WriteLine(define_opciones.ancho)
        sw.WriteLine(define_opciones.tipo_letra)
        sw.WriteLine(define_opciones.coma)
        sw.WriteLine(define_opciones.espacios)
        sw.WriteLine(define_opciones.separa_comida)
        sw.WriteLine(define_opciones.corte)
        sw.Close()

        If define_opciones.cambio_turno = 1 And Hour(Now) < TextBox2.Text Then
            main.Timer1.Enabled = True
            main.Timer1.Start()
        End If

        Dim x, y As Integer
        Dim casilla As Control

        If modo_raciones <> define_opciones.pon_medias Then
            If define_opciones.pon_medias = 1 Then
                For Each casilla In main.Controls
                    If Mid(casilla.Name, 1, 4) = "p_ra" Then
                        x = casilla.Location.X
                        y = casilla.Location.Y
                        casilla.Location = New System.Drawing.Point(x + 80, y)
                    End If
                    If Mid(casilla.Name, 1, 4) = "p_mr" Then casilla.Visible = True
                    If Mid(casilla.Name, 1, 4) = "c_mr" Then casilla.Visible = True
                    If Mid(casilla.Name, 1, 4) = "c_ra" Then
                        x = casilla.Location.X
                        y = casilla.Location.Y
                        casilla.Location = New System.Drawing.Point(x + 80, y)
                    End If
                Next
            Else
                For Each casilla In main.Controls
                    If Mid(casilla.Name, 1, 4) = "p_ra" Then
                        x = casilla.Location.X
                        y = casilla.Location.Y
                        casilla.Location = New System.Drawing.Point(x - 80, y)
                    End If
                    If Mid(casilla.Name, 1, 4) = "p_mr" Then casilla.Visible = False
                    If Mid(casilla.Name, 1, 4) = "c_mr" Then casilla.Visible = False
                    If Mid(casilla.Name, 1, 4) = "c_mr" Then
                        x = casilla.Location.X
                        y = casilla.Location.Y
                        casilla.Location = New System.Drawing.Point(x - 80, y)
                    End If
                Next
            End If
        End If
        Me.Close()
    End Sub

    Private Sub CheckBox6_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox6.CheckedChanged
        If CheckBox6.Checked = True Then TextBox2.Enabled = True Else TextBox2.Enabled = False
    End Sub

End Class