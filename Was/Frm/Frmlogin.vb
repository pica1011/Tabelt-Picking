Public Class Frmlogin
    Dim find_warehouse_sql As String
    Dim find_employ_sql As String
    Dim cis_db As New cis_db
    Dim cis_table As DataTable

    Private Sub ComboBoxmo_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ComboBoxmo.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox1.Focus()
        End If
    End Sub

    Private Sub ComboBoxmo_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBoxmo.Leave
        ComboBoxmo.Text = ComboBoxmo.Text.ToUpper()
        find_warehouse_sql = "SELECT A.WAREHOUSE_CODE FROM PMS_MST_EMPLOY_AREA A WHERE A.Owner_Code='T0761970000' AND A.DELETE_FLAG='N' AND A.EMPLOY_NO='" + Trim(ComboBoxmo.Text.ToUpper) + "' GROUP BY A.WAREHOUSE_CODE"
        cis_db.fill_combobox(find_warehouse_sql, ComboBox1, "WAREHOUSE_CODE")
    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        find_employ_sql = "SELECT COUNT(*) FROM PMS_MST_EMPLOY A WHERE A.OWNER_CODE='T0761970000' AND A.DELETE_FLAG='N' AND A.EMPLOY_NO='" + Trim(ComboBoxmo.Text.ToUpper) + "' AND A.PASSWORD='" + Trim(TextBox1.Text) + "'"
        If cis_db.return_value_integer(find_employ_sql) > 0 Then
            warehouse_code = ComboBox1.Text
            user_id = Trim(ComboBoxmo.Text.ToUpper)
            login_flg = "Yes"
            Me.Close()
        Else
            MsgBox("用户名或密码不存在!", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub Frmlogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        login_flg = "No"
        ComboBoxmo.Text = ""
        TextBox1.Text = ""
        ComboBox1.SelectedIndex = -1
        Me.Show()
        ComboBoxmo.Focus()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Application.Exit()
    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            Button1.Focus()
        End If
    End Sub
End Class