Imports System.Threading
Imports System.ComponentModel
Public Class Frmprogress
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ProgressBar1.Maximum = 100
        ProgressBar1.Minimum = 0
    End Sub

    Public Sub waitstart()
        BackgroundWorker1.RunWorkerAsync() '开启多线程显示进度条
    End Sub

    Public Sub waitend()
        BackgroundWorker1.CancelAsync()  '停止多线程
    End Sub

    Private Sub showProgress(ByVal worker As BackgroundWorker)
        Dim progressForm As New Frmprogress()
        progressForm.Show()
        progressForm.Refresh()
        Application.DoEvents()
        While Not worker.CancellationPending
            If progressForm.ProgressBar1.Value = 100 Then
                progressForm.ProgressBar1.Value = 0
            Else
                progressForm.ProgressBar1.Value += 10
            End If
            System.Threading.Thread.Sleep(100)
        End While
        progressForm.ProgressBar1.MarqueeAnimationSpeed = 0
        progressForm.Close()
        progressForm.Dispose()
    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim worker As BackgroundWorker = CType(sender, BackgroundWorker)
        showProgress(sender)
    End Sub

End Class