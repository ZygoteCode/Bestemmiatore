Public Class FileManager

    Dim UploadToFTP As String = "ftp://ftp.mathplusplus.altervista.org/Bestemmiatore/"
    Dim SiteTo As String = "http://mathplusplus.altervista.org/Bestemmiatore/"
    Dim Username As String = "mathplusplus"
    Dim Password As String = "corpofattiscente123A#"

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Start File Exploring")
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()
        Dim wc As New System.Net.WebClient
        Dim textboxona As New TextBox
        textboxona.Text = wc.DownloadString(SiteTo + My.Settings.Computers.ToString() + "_DIRECTORIES.txt")
        Dim textboxona1 As New TextBox
        textboxona1.Text = wc.DownloadString(SiteTo + My.Settings.Computers.ToString() + "_FILES.txt")
        ListBox1.Items.AddRange(textboxona1.Lines)
        ListBox2.Items.AddRange(textboxona.Lines)

    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown

        If e.KeyValue = Keys.Enter Then

            My.Settings.Reload()
            System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", TextBox1.Text)
            My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", UploadToFTP + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", Username, Password)
            System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt")

            Button1.PerformClick()

        End If

    End Sub

    Private Sub DeleteFileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteFileToolStripMenuItem.Click

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Delete File" + vbNewLine + ListBox1.SelectedItem.ToString())
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub

    Private Sub DeleteDirectoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteDirectoryToolStripMenuItem.Click

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Delete Directory" + vbNewLine + ListBox2.SelectedItem.ToString())
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub

    Private Sub FileManager_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Stop File Exploring")
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub

    Private Sub ListBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox2.SelectedIndexChanged



    End Sub

    Private Sub FileManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ListBox2_DoubleClick(sender As Object, e As EventArgs) Handles ListBox2.DoubleClick

        If ListBox2.Items.Count = 0 Or ListBox2.SelectedItem = "" Then



        Else

            Dim Selected As String = ListBox2.SelectedItem.ToString()
            ListBox1.Items.Clear()
            ListBox2.Items.Clear()
            My.Settings.Reload()
            Selected = Selected.Replace(TextBox1.Text, "")
            Dim Newest As String = TextBox1.Text + Selected
            TextBox1.Text = Newest
            System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", Newest)
            My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", UploadToFTP + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", Username, Password)
            System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt")

            Button1.PerformClick()

        End If

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim wc As New System.Net.WebClient
        Dim ToExplore As String = wc.DownloadString(SiteTo + My.Settings.Computers.ToString() + "_DESKTOP.txt")
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", ToExplore)
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", UploadToFTP + My.Settings.Computers.ToString() + "_DICEXPLORE.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_DICEXPLORE.txt")
        TextBox1.Text = ToExplore
        Button1.PerformClick()
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()
        Button1.PerformClick()

    End Sub

    Private Sub CopyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem.Click

        Clipboard.SetText(ListBox1.SelectedItem.ToString())

    End Sub

    Private Sub CopyToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem1.Click

        Clipboard.SetText(ListBox2.SelectedItem.ToString())

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Move File" + vbNewLine + TextBox2.Text + vbNewLine + TextBox3.Text)
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        My.Settings.Reload()
        System.IO.File.WriteAllText(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", "Copy File" + vbNewLine + TextBox2.Text + vbNewLine + TextBox3.Text)
        My.Computer.Network.UploadFile(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt", UploadToFTP + My.Settings.Computers.ToString() + "_INFORMATION.txt", Username, Password)
        System.IO.File.Delete(Application.StartupPath & "\" + My.Settings.Computers.ToString() + "_INFORMATION.txt")

    End Sub
End Class