Public Class VBSScript

    Dim UploadToFTP As String = "ftp://ftp.mathplusplus.altervista.org/Bestemmiatore/"
    Dim SiteTo As String = "http://mathplusplus.altervista.org/Bestemmiatore/"
    Dim Username As String = "mathplusplus"
    Dim Password As String = "corpofattiscente123A#"

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_VBSCRIPT.vbs", TextBox1.Text)
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "ExecuteVBScript")
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_VBSCRIPT.vbs", UploadToFTP + My.Settings.Computers.ToString() + "_VBSCRIPT.vbs", Username, Password)
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_VBSCRIPT.vbs")

    End Sub
End Class