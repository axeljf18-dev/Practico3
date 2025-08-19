Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles LDni.Click

    End Sub

    Private Sub LModificar_Click(sender As Object, e As EventArgs) Handles LModificar.Click

    End Sub

    Private Sub TDni_TextChanged(sender As Object, e As KeyPressEventArgs) Handles TDni.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TApellido_TextChanged(sender As Object, e As KeyPressEventArgs) Handles TApellido.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsWhiteSpace(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TNombre_TextChanged(sender As Object, e As KeyPressEventArgs) Handles TNombre.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsWhiteSpace(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TGuardar_Click(sender As Object, e As EventArgs) Handles TGuardar.Click
        ' Validar si alguno de los campos está vacío
        If TDni.Text = "" Or TNombre.Text = "" Or TApellido.Text = "" Or TTelefono.Text = "" Or
           Not (CBNaranja.Checked Or CBVisa.Checked Or CBMastercard.Checked) Then
            MsgBox("Debe Completar todos los campos", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        ' Crear la variable "ask" para guardar el resultado del MsgBox
        Dim ask As MsgBoxResult

        ' Mostrar el mensaje de consulta con foco en "Sí"
        ask = MsgBox("Seguro que desea insertar un nuevo Cliente?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Confirmar Inserción")

        ' Si el usuario elige "Sí", continuar con la inserción
        If ask = MsgBoxResult.Yes Then
            Dim nombreCompleto As String = TNombre.Text & " " & TApellido.Text
            LModificar.Text = nombreCompleto

            MsgBox("El Cliente: " & nombreCompleto & " se inserto Correctamente", MsgBoxStyle.Information, "Guardar")
        End If
    End Sub

    Private Sub TEliminar_Click(sender As Object, e As EventArgs) Handles TEliminar.Click
        Dim respuesta As MsgBoxResult
        Dim nombreCompleto As String = TNombre.Text & " " & TApellido.Text

        respuesta = MsgBox("Está a punto de eliminar el Cliente: " & nombreCompleto,
                           MsgBoxStyle.YesNo + MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton2,
                          "Confirmar Eliminación")

        ' Si el usuario presiona "Sí"
        If respuesta = MsgBoxResult.Yes Then
            ' Limpiar los campos
            TDni.Clear()
            TApellido.Clear()
            TNombre.Clear()
            TTelefono.Clear()

            ' Seleccionar automáticamente el RadioButton "Varón"
            RBVaron.Checked = True

            ' Desmarcar todos los CheckBox
            CBNaranja.Checked = False
            CBVisa.Checked = False
            CBMastercard.Checked = False

            ' Limpiar el Label LModificar
            LModificar.Text = "Modificar"

            ' Mostrar mensaje
            MsgBox("El Cliente: " & nombreCompleto & " se eliminó correctamente", MsgBoxStyle.Information, "Eliminar")
        End If
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub TSalir_Click(sender As Object, e As EventArgs) Handles TSalir.Click
        Me.Close()
    End Sub

    Private Sub RBVaron_CheckedChanged(sender As Object, e As EventArgs) Handles RBVaron.CheckedChanged
        If RBVaron.Checked Then
            PictureBox1.BackgroundImage = My.Resources.Varon
            PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        End If
    End Sub

    Private Sub RBMujer_CheckedChanged(sender As Object, e As EventArgs) Handles RBMujer.CheckedChanged
        If RBMujer.Checked Then
            PictureBox1.BackgroundImage = My.Resources.Mujer
            PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        End If
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs)

    End Sub

    Private Sub TDni_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As KeyPressEventArgs) Handles TDni.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class
