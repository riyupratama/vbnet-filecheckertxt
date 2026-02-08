Public Class Form1
    Private Sub ContextMenuStrip1_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs)
        ' Method dummy untuk mencegah error designer
    End Sub

    Dim selectedFilePath As String = ""

    Sub BacaFileMahasiswa(path As String)
        dgvMahasiswa.Rows.Clear()
        dgvMahasiswa.Columns.Clear()

        dgvMahasiswa.Columns.Add("Nama", "Nama")
        dgvMahasiswa.Columns.Add("Nilai", "Nilai")
        dgvMahasiswa.Columns.Add("Status", "Status")

        If Not IO.File.Exists(path) Then
            MessageBox.Show("File tidak ditemukan")
            Exit Sub
        End If

        Dim lines() As String = IO.File.ReadAllLines(path)

        For Each line As String In lines
            Dim data() As String = line.Split(","c)
            Dim nama As String = data(0)
            Dim nilai As Integer = CInt(data(1))
            Dim status As String

            If nilai >= 75 Then
                status = "Lulus"
            Else
                status = "Tidak Lulus"
            End If

            dgvMahasiswa.Rows.Add(nama, nilai, status)
        Next
    End Sub

    Private Sub btnPilihFile_Click(sender As Object, e As EventArgs) Handles btnPilihFile.Click
        OpenFileDialog1.Filter = "Text Files (*.txt)|*.txt"
        OpenFileDialog1.Title = "Pilih File Data Mahasiswa"

        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            selectedFilePath = OpenFileDialog1.FileName
            infoFileName.Text = IO.Path.GetFileName(selectedFilePath)
        End If
    End Sub

    Private Sub btnBaca_Click(sender As Object, e As EventArgs) Handles btnBaca.Click
        If selectedFilePath = "" Then
            MessageBox.Show("Silakan pilih file terlebih dahulu")
            Exit Sub
        End If

        BacaFileMahasiswa(selectedFilePath)
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        dgvMahasiswa.Rows.Clear()
        dgvMahasiswa.Columns.Clear()

        selectedFilePath = ""
        infoFileName.Clear()
    End Sub
End Class
