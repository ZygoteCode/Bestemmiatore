Public Class Monitor

    Dim UploadToFTP As String = "ftp://ftp.mathplusplus.altervista.org/Bestemmiatore/"
    Dim SiteTo As String = "http://mathplusplus.altervista.org/Bestemmiatore/"
    Dim Username As String = "mathplusplus"
    Dim Password As String = "corpofattiscente123A#"

    Private Sub Monitor_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Refresh()
        PictureBox1.Refresh()
        PictureBox1.ImageLocation = "http://mathplusplus.altervista.org/Bestemmiatore/" + My.Settings.Computers.ToString() + "_MONITOR.png"
        Me.Refresh()
        PictureBox1.Refresh()
        Timer1.Start()
        Me.Refresh()
        PictureBox1.Refresh()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        PictureBox1.ImageLocation = "http://mathplusplus.altervista.org/Bestemmiatore/" + My.Settings.Computers.ToString() + "_MONITOR.png"

    End Sub

    Private Sub Monitor_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "MonitorSpyOFF" + vbNewLine + "Stop")
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub
End Class