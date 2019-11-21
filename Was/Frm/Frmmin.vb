Public Class Frmmin

    Private Sub Frmmin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If print_mo = True Then
            If error_data = True Then
                Label7.Text = mo_no + "系统有紫色数据," + Chr(13) + "        请确认是否打印?"
                Label7.ForeColor = Color.Red
            Else
                Label7.Text = mo_no + "        是否打印?"
            End If

            Button3.Text = "(&X)取消"
            Label1.Visible = False
            Label2.Visible = False
            Label3.Visible = False
        Else
            is_rescan = "N"
            Label2.Text = item_code
            Label3.Text = qty
            Me.Show()
            Button2.Focus()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If print_mo = True Then
            print_mo = False
            Me.Close()
        Else
            is_rescan = "Y"
            Me.Close()
        End If
    End Sub
End Class