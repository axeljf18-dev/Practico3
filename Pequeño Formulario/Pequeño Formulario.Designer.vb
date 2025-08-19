<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LDni = New System.Windows.Forms.Label()
        Me.LNombre = New System.Windows.Forms.Label()
        Me.LApellido = New System.Windows.Forms.Label()
        Me.LNya = New System.Windows.Forms.Label()
        Me.LModificar = New System.Windows.Forms.Label()
        Me.TDni = New System.Windows.Forms.TextBox()
        Me.TApellido = New System.Windows.Forms.TextBox()
        Me.TNombre = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CBMastercard = New System.Windows.Forms.CheckBox()
        Me.CBVisa = New System.Windows.Forms.CheckBox()
        Me.CBNaranja = New System.Windows.Forms.CheckBox()
        Me.LTdC = New System.Windows.Forms.Label()
        Me.LTelefono = New System.Windows.Forms.Label()
        Me.TTelefono = New System.Windows.Forms.TextBox()
        Me.RBVaron = New System.Windows.Forms.RadioButton()
        Me.RBMujer = New System.Windows.Forms.RadioButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TSalir = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.TGuardar = New System.Windows.Forms.Button()
        Me.TEliminar = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LDni
        '
        Me.LDni.AutoSize = True
        Me.LDni.Location = New System.Drawing.Point(15, 42)
        Me.LDni.Name = "LDni"
        Me.LDni.Size = New System.Drawing.Size(30, 16)
        Me.LDni.TabIndex = 0
        Me.LDni.Text = "DNI"
        '
        'LNombre
        '
        Me.LNombre.AutoSize = True
        Me.LNombre.Location = New System.Drawing.Point(15, 135)
        Me.LNombre.Name = "LNombre"
        Me.LNombre.Size = New System.Drawing.Size(56, 16)
        Me.LNombre.TabIndex = 1
        Me.LNombre.Text = "Nombre"
        '
        'LApellido
        '
        Me.LApellido.AutoSize = True
        Me.LApellido.Location = New System.Drawing.Point(15, 86)
        Me.LApellido.Name = "LApellido"
        Me.LApellido.Size = New System.Drawing.Size(57, 16)
        Me.LApellido.TabIndex = 2
        Me.LApellido.Text = "Apellido"
        '
        'LNya
        '
        Me.LNya.AutoSize = True
        Me.LNya.Location = New System.Drawing.Point(15, 11)
        Me.LNya.Name = "LNya"
        Me.LNya.Size = New System.Drawing.Size(119, 16)
        Me.LNya.TabIndex = 3
        Me.LNya.Text = "Nombre y Apellido"
        '
        'LModificar
        '
        Me.LModificar.AutoSize = True
        Me.LModificar.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.LModificar.ForeColor = System.Drawing.Color.Red
        Me.LModificar.Location = New System.Drawing.Point(154, 11)
        Me.LModificar.Name = "LModificar"
        Me.LModificar.Size = New System.Drawing.Size(62, 16)
        Me.LModificar.TabIndex = 4
        Me.LModificar.Text = "Modificar"
        '
        'TDni
        '
        Me.TDni.Location = New System.Drawing.Point(134, 42)
        Me.TDni.Name = "TDni"
        Me.TDni.Size = New System.Drawing.Size(100, 22)
        Me.TDni.TabIndex = 5
        '
        'TApellido
        '
        Me.TApellido.Location = New System.Drawing.Point(134, 86)
        Me.TApellido.Name = "TApellido"
        Me.TApellido.Size = New System.Drawing.Size(100, 22)
        Me.TApellido.TabIndex = 6
        '
        'TNombre
        '
        Me.TNombre.Location = New System.Drawing.Point(134, 135)
        Me.TNombre.Name = "TNombre"
        Me.TNombre.Size = New System.Drawing.Size(100, 22)
        Me.TNombre.TabIndex = 7
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.Panel1.Controls.Add(Me.TDni)
        Me.Panel1.Controls.Add(Me.LDni)
        Me.Panel1.Controls.Add(Me.LNombre)
        Me.Panel1.Controls.Add(Me.LApellido)
        Me.Panel1.Controls.Add(Me.LNya)
        Me.Panel1.Controls.Add(Me.LModificar)
        Me.Panel1.Controls.Add(Me.CBMastercard)
        Me.Panel1.Controls.Add(Me.TApellido)
        Me.Panel1.Controls.Add(Me.CBVisa)
        Me.Panel1.Controls.Add(Me.TNombre)
        Me.Panel1.Controls.Add(Me.CBNaranja)
        Me.Panel1.Controls.Add(Me.LTdC)
        Me.Panel1.Controls.Add(Me.LTelefono)
        Me.Panel1.Controls.Add(Me.TTelefono)
        Me.Panel1.Location = New System.Drawing.Point(76, 48)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(299, 313)
        Me.Panel1.TabIndex = 10
        '
        'CBMastercard
        '
        Me.CBMastercard.AutoSize = True
        Me.CBMastercard.Location = New System.Drawing.Point(157, 285)
        Me.CBMastercard.Name = "CBMastercard"
        Me.CBMastercard.Size = New System.Drawing.Size(97, 20)
        Me.CBMastercard.TabIndex = 16
        Me.CBMastercard.Text = "Mastercard"
        Me.CBMastercard.UseVisualStyleBackColor = True
        '
        'CBVisa
        '
        Me.CBVisa.AutoSize = True
        Me.CBVisa.Location = New System.Drawing.Point(157, 255)
        Me.CBVisa.Name = "CBVisa"
        Me.CBVisa.Size = New System.Drawing.Size(56, 20)
        Me.CBVisa.TabIndex = 15
        Me.CBVisa.Text = "Visa"
        Me.CBVisa.UseVisualStyleBackColor = True
        '
        'CBNaranja
        '
        Me.CBNaranja.AutoSize = True
        Me.CBNaranja.Location = New System.Drawing.Point(157, 229)
        Me.CBNaranja.Name = "CBNaranja"
        Me.CBNaranja.Size = New System.Drawing.Size(77, 20)
        Me.CBNaranja.TabIndex = 14
        Me.CBNaranja.Text = "Naranja"
        Me.CBNaranja.UseVisualStyleBackColor = True
        '
        'LTdC
        '
        Me.LTdC.AutoSize = True
        Me.LTdC.Location = New System.Drawing.Point(15, 229)
        Me.LTdC.Name = "LTdC"
        Me.LTdC.Size = New System.Drawing.Size(123, 16)
        Me.LTdC.TabIndex = 13
        Me.LTdC.Text = "Tarjeta de creditos:"
        '
        'LTelefono
        '
        Me.LTelefono.AutoSize = True
        Me.LTelefono.Location = New System.Drawing.Point(15, 187)
        Me.LTelefono.Name = "LTelefono"
        Me.LTelefono.Size = New System.Drawing.Size(61, 16)
        Me.LTelefono.TabIndex = 11
        Me.LTelefono.Text = "Telefono"
        '
        'TTelefono
        '
        Me.TTelefono.Location = New System.Drawing.Point(134, 184)
        Me.TTelefono.Name = "TTelefono"
        Me.TTelefono.Size = New System.Drawing.Size(100, 22)
        Me.TTelefono.TabIndex = 12
        '
        'RBVaron
        '
        Me.RBVaron.AutoSize = True
        Me.RBVaron.Checked = True
        Me.RBVaron.Location = New System.Drawing.Point(521, 197)
        Me.RBVaron.Name = "RBVaron"
        Me.RBVaron.Size = New System.Drawing.Size(64, 20)
        Me.RBVaron.TabIndex = 20
        Me.RBVaron.TabStop = True
        Me.RBVaron.Text = "Varon"
        Me.RBVaron.UseVisualStyleBackColor = True
        '
        'RBMujer
        '
        Me.RBMujer.AutoSize = True
        Me.RBMujer.Location = New System.Drawing.Point(663, 197)
        Me.RBMujer.Name = "RBMujer"
        Me.RBMujer.Size = New System.Drawing.Size(61, 20)
        Me.RBMujer.TabIndex = 21
        Me.RBMujer.Text = "Mujer"
        Me.RBMujer.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Blue
        Me.Label3.Location = New System.Drawing.Point(308, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(165, 29)
        Me.Label3.TabIndex = 24
        Me.Label3.Text = "Nuevo Cliente"
        '
        'TSalir
        '
        Me.TSalir.Cursor = System.Windows.Forms.Cursors.Default
        Me.TSalir.Image = Global.Practico3.My.Resources.Resources.Salir
        Me.TSalir.Location = New System.Drawing.Point(604, 370)
        Me.TSalir.Name = "TSalir"
        Me.TSalir.Size = New System.Drawing.Size(125, 70)
        Me.TSalir.TabIndex = 23
        Me.TSalir.Text = "Salir"
        Me.TSalir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.TSalir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.TSalir.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(521, 48)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(203, 117)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 22
        Me.PictureBox1.TabStop = False
        '
        'TGuardar
        '
        Me.TGuardar.Image = Global.Practico3.My.Resources.Resources.Guardar
        Me.TGuardar.Location = New System.Drawing.Point(94, 370)
        Me.TGuardar.Name = "TGuardar"
        Me.TGuardar.Size = New System.Drawing.Size(125, 70)
        Me.TGuardar.TabIndex = 8
        Me.TGuardar.Text = "Guardar"
        Me.TGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.TGuardar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.TGuardar.UseVisualStyleBackColor = True
        '
        'TEliminar
        '
        Me.TEliminar.Image = Global.Practico3.My.Resources.Resources.Eliminar
        Me.TEliminar.Location = New System.Drawing.Point(233, 370)
        Me.TEliminar.Name = "TEliminar"
        Me.TEliminar.Size = New System.Drawing.Size(125, 70)
        Me.TEliminar.TabIndex = 9
        Me.TEliminar.Text = "Eliminar"
        Me.TEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.TEliminar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.TEliminar.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(802, 453)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TSalir)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.RBMujer)
        Me.Controls.Add(Me.RBVaron)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.TGuardar)
        Me.Controls.Add(Me.TEliminar)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Pequeño Formulario"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LDni As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents LNya As Label
    Friend WithEvents LModificar As Label
    Friend WithEvents TDni As TextBox
    Friend WithEvents TApellido As TextBox
    Friend WithEvents TNombre As TextBox
    Friend WithEvents TGuardar As Button
    Friend WithEvents TEliminar As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents LTelefono As Label
    Friend WithEvents TTelefono As TextBox
    Friend WithEvents LTdC As Label
    Friend WithEvents CBNaranja As CheckBox
    Friend WithEvents CBVisa As CheckBox
    Friend WithEvents CBMastercard As CheckBox
    Friend WithEvents RBVaron As RadioButton
    Friend WithEvents RBMujer As RadioButton
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TSalir As Button
    Friend WithEvents Label3 As Label
End Class
