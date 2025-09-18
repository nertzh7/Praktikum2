Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Latihan menampilkan nilai object"

        '-- text label
        Me.Lnim.Text = "Nim"
        Me.Lname.Text = "Nama Mahasiswa"
        Me.Lmajor.Text = "Jurusan"
        Me.Ldesc.Text = "Deskripsi jurusan"
        Me.Llecturer.Text = "Dosen PA"

        '-- text button
        Me.Bexit.Text = "E&xit"
        Me.Bclear.Text = "&Clear"
        Me.Blist.Text = "&List"

    End Sub

    Private Sub Blist_Click(sender As Object, e As EventArgs) Handles Blist.Click
        Me.Tnim.Text = "062340833095"
        Me.Tname.Text = "Muhammad Hafizh Ryadi"
        Me.Tmajor.Text = "Manajemen Informatika"
        Me.Tdesc.Text = "Manajemen Informatika adalah jurusan yang mempelajari tentang pengelolaan informasi dengan menggunakan teknologi komputer."
        Me.Tlecturer.Text = "M.Arief Rahman"
    End Sub

    Private Sub Bclear_Click(sender As Object, e As EventArgs) Handles Bclear.Click
        Me.Tnim.Clear()
        Me.Tname.Clear()
        Me.Tmajor.Clear()
        Me.Tdesc.Clear()
        Me.Tlecturer.Clear()
        Me.Tnim.Focus()
    End Sub

    Private Sub Bexit_Click(sender As Object, e As EventArgs) Handles Bexit.Click
        Me.Close()
    End Sub
End Class
