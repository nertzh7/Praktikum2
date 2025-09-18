<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Tnim = New System.Windows.Forms.TextBox()
        Me.Bexit = New System.Windows.Forms.Button()
        Me.Bclear = New System.Windows.Forms.Button()
        Me.Blist = New System.Windows.Forms.Button()
        Me.Tname = New System.Windows.Forms.TextBox()
        Me.Tmajor = New System.Windows.Forms.TextBox()
        Me.Tlecturer = New System.Windows.Forms.TextBox()
        Me.Tdesc = New System.Windows.Forms.TextBox()
        Me.Lnim = New System.Windows.Forms.Label()
        Me.Llecturer = New System.Windows.Forms.Label()
        Me.Ldesc = New System.Windows.Forms.Label()
        Me.Lmajor = New System.Windows.Forms.Label()
        Me.Lname = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Tnim
        '
        Me.Tnim.Location = New System.Drawing.Point(158, 57)
        Me.Tnim.Name = "Tnim"
        Me.Tnim.Size = New System.Drawing.Size(258, 20)
        Me.Tnim.TabIndex = 0
        '
        'Bexit
        '
        Me.Bexit.Location = New System.Drawing.Point(341, 325)
        Me.Bexit.Name = "Bexit"
        Me.Bexit.Size = New System.Drawing.Size(75, 23)
        Me.Bexit.TabIndex = 1
        Me.Bexit.Text = "E&xit"
        Me.Bexit.UseVisualStyleBackColor = True
        '
        'Bclear
        '
        Me.Bclear.Location = New System.Drawing.Point(250, 325)
        Me.Bclear.Name = "Bclear"
        Me.Bclear.Size = New System.Drawing.Size(75, 23)
        Me.Bclear.TabIndex = 2
        Me.Bclear.Text = "&Clear"
        Me.Bclear.UseVisualStyleBackColor = True
        '
        'Blist
        '
        Me.Blist.Location = New System.Drawing.Point(158, 325)
        Me.Blist.Name = "Blist"
        Me.Blist.Size = New System.Drawing.Size(75, 23)
        Me.Blist.TabIndex = 3
        Me.Blist.Text = "&List"
        Me.Blist.UseVisualStyleBackColor = True
        '
        'Tname
        '
        Me.Tname.Location = New System.Drawing.Point(158, 97)
        Me.Tname.Name = "Tname"
        Me.Tname.Size = New System.Drawing.Size(258, 20)
        Me.Tname.TabIndex = 4
        '
        'Tmajor
        '
        Me.Tmajor.Location = New System.Drawing.Point(158, 137)
        Me.Tmajor.Name = "Tmajor"
        Me.Tmajor.Size = New System.Drawing.Size(258, 20)
        Me.Tmajor.TabIndex = 5
        '
        'Tlecturer
        '
        Me.Tlecturer.Location = New System.Drawing.Point(158, 280)
        Me.Tlecturer.Name = "Tlecturer"
        Me.Tlecturer.Size = New System.Drawing.Size(258, 20)
        Me.Tlecturer.TabIndex = 6
        '
        'Tdesc
        '
        Me.Tdesc.Location = New System.Drawing.Point(158, 176)
        Me.Tdesc.Multiline = True
        Me.Tdesc.Name = "Tdesc"
        Me.Tdesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.Tdesc.Size = New System.Drawing.Size(258, 86)
        Me.Tdesc.TabIndex = 7
        '
        'Lnim
        '
        Me.Lnim.AutoSize = True
        Me.Lnim.Location = New System.Drawing.Point(45, 60)
        Me.Lnim.Name = "Lnim"
        Me.Lnim.Size = New System.Drawing.Size(27, 13)
        Me.Lnim.TabIndex = 8
        Me.Lnim.Text = "NIM"
        '
        'Llecturer
        '
        Me.Llecturer.AutoSize = True
        Me.Llecturer.Location = New System.Drawing.Point(45, 283)
        Me.Llecturer.Name = "Llecturer"
        Me.Llecturer.Size = New System.Drawing.Size(55, 13)
        Me.Llecturer.TabIndex = 9
        Me.Llecturer.Text = "Dosen PA"
        '
        'Ldesc
        '
        Me.Ldesc.AutoSize = True
        Me.Ldesc.Location = New System.Drawing.Point(45, 179)
        Me.Ldesc.Name = "Ldesc"
        Me.Ldesc.Size = New System.Drawing.Size(90, 13)
        Me.Ldesc.TabIndex = 10
        Me.Ldesc.Text = "Deskripsi Jurusan"
        '
        'Lmajor
        '
        Me.Lmajor.AutoSize = True
        Me.Lmajor.Location = New System.Drawing.Point(45, 140)
        Me.Lmajor.Name = "Lmajor"
        Me.Lmajor.Size = New System.Drawing.Size(44, 13)
        Me.Lmajor.TabIndex = 11
        Me.Lmajor.Text = "Jurusan"
        '
        'Lname
        '
        Me.Lname.AutoSize = True
        Me.Lname.Location = New System.Drawing.Point(45, 100)
        Me.Lname.Name = "Lname"
        Me.Lname.Size = New System.Drawing.Size(91, 13)
        Me.Lname.TabIndex = 12
        Me.Lname.Text = "Nama Mahasiswa"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(450, 379)
        Me.Controls.Add(Me.Lname)
        Me.Controls.Add(Me.Lmajor)
        Me.Controls.Add(Me.Ldesc)
        Me.Controls.Add(Me.Llecturer)
        Me.Controls.Add(Me.Lnim)
        Me.Controls.Add(Me.Tdesc)
        Me.Controls.Add(Me.Tlecturer)
        Me.Controls.Add(Me.Tmajor)
        Me.Controls.Add(Me.Tname)
        Me.Controls.Add(Me.Blist)
        Me.Controls.Add(Me.Bclear)
        Me.Controls.Add(Me.Bexit)
        Me.Controls.Add(Me.Tnim)
        Me.Name = "Form1"
        Me.Text = "Praktikum 2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Tnim As TextBox
    Friend WithEvents Bexit As Button
    Friend WithEvents Bclear As Button
    Friend WithEvents Blist As Button
    Friend WithEvents Tname As TextBox
    Friend WithEvents Tmajor As TextBox
    Friend WithEvents Tlecturer As TextBox
    Friend WithEvents Tdesc As TextBox
    Friend WithEvents Lnim As Label
    Friend WithEvents Llecturer As Label
    Friend WithEvents Ldesc As Label
    Friend WithEvents Lmajor As Label
    Friend WithEvents Lname As Label
End Class
