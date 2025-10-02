Option Explicit On

Imports System.Management
Imports System.IO

Public Class Turno

    Private Sub ListView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ListView1.MouseClick
        If ListView1.SelectedItems.Count = 0 Then
            MsgBox("Debe seleccionar un turno de la lista desplegable", , "Atención")
            Exit Sub
        End If

        dia = ListView1.Items(ListView1.SelectedIndices(0)).SubItems(0).Text
        If turno_actual <> 99 Then cierra_turno(turno_actual)
        turno_actual = ListView1.SelectedIndices(0)

        If principal = 0 Then
            cambio_turno = 0
            If Hour(Now) >= define_opciones.hora_cambio_turno Then
                Main.Timer1.Stop()
                Main.Timer1.Enabled = False
            Else
                Main.Timer1.Enabled = True
                Main.Timer1.Start()
            End If
        Else
            cambio_turno = 1
            If Hour(Now) >= define_opciones.hora_cambio_turno Then
                Main.Timer1.Stop()
                Main.Timer1.Enabled = False
            Else
                Main.Timer1.Enabled = True
                Main.Timer1.Start()
            End If
        End If
        If define_opciones.cambio_turno = 0 Or cambio_turno = 1 Then
            Main.Timer1.Stop()
            Main.Timer1.Enabled = False
        End If
        Main.Text = "Tickets Caseta Calle Cabo 2013 v" & n_version
        calculo_cambio_turno()
        Main.Label4.Text = "Ticket " & no_tiket
        Main.LabelTurno.Text = dia
        Me.Close()
    End Sub

End Class