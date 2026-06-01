Public Class ProcessesManager

    Dim UploadToFTP As String = "ftp://ftp.mathplusplus.altervista.org/Bestemmiatore/"
    Dim SiteTo As String = "http://mathplusplus.altervista.org/Bestemmiatore/"
    Dim Username As String = "mathplusplus"
    Dim Password As String = "corpofattiscente123A#"

    Dim WebClient As New System.Net.WebClient

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        ListBox1.Items.Clear()
        Dim Processes As String = WebClient.DownloadString(SiteTo + My.Settings.Computers.ToString() + "_PROCESSES.txt")
        Dim textboxona As New TextBox
        textboxona.Text = Processes
        ListBox1.Items.AddRange(textboxona.Lines)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Kill Process" + vbNewLine + ListBox1.SelectedItem.ToString())
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub

    Private Sub ProcessesManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            ListBox1.Items.Clear()
            Dim Processes As String = WebClient.DownloadString(SiteTo + My.Settings.Computers.ToString() + "_PROCESSES.txt")
            Dim textboxona As New TextBox
            textboxona.Text = Processes
            ListBox1.Items.AddRange(textboxona.Lines)

        Catch ex As Exception



        End Try

    End Sub

    Private Sub ProcessesManager_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Stop Get All Process")
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub
End Class