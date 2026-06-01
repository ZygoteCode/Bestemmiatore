Public Class Webcam

    Dim UploadToFTP As String = "ftp://ftp.mathplusplus.altervista.org/Bestemmiatore/"
    Dim SiteTo As String = "http://mathplusplus.altervista.org/Bestemmiatore/"
    Dim Username As String = "mathplusplus"
    Dim Password As String = "corpofattiscente123A#"

    Private Sub Webcam_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        PictureBox1.ImageLocation = "http://mathplusplus.altervista.org/Bestemmiatore/" + My.Settings.Computers.ToString() + "_WEBCAM.bmp"
        Timer1.Start()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        PictureBox1.ImageLocation = "http://mathplusplus.altervista.org/Bestemmiatore/" + My.Settings.Computers.ToString() + "_WEBCAM.bmp"
        Me.Refresh()
        PictureBox1.Refresh()

    End Sub

    Private Sub Webcam_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Webcam" + vbNewLine + "Stop")
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub
End Class