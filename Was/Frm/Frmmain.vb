Public Class Frmmain
    Dim mo_no As String
    Dim cis_db As New cis_db
    Dim cis_table As DataTable
    Dim i As Integer

    Private Sub ComboBoxmo_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ComboBoxmo.KeyDown
        Dim new_issue_sql As String
        Dim old_issue_sql As String
        Dim inssql As String

        If e.KeyCode = Keys.Enter Then
            mo_no = Trim(ComboBoxmo.Text)
            new_issue_sql = "SELECT S.DATA_TYPE,S.LINE_CODE,S.PROCESS_CODE,S.ITEM_TYPE,S.ITEM_CODE,S.PICK_COMP_QTY"
            new_issue_sql = new_issue_sql + "  FROM PMS_TRN_STOCKOUT_RESERVE_V S"
            new_issue_sql = new_issue_sql + " WHERE S.OWNER_CODE = 'T0761970000'"
            new_issue_sql = new_issue_sql + "   AND S.WAREHOUSE_CODE = '" + warehouse_code + "'"
            new_issue_sql = new_issue_sql + "   AND S.INSTRUCTION_NO = '" + Trim(ComboBoxmo.Text) + "'"
            new_issue_sql = new_issue_sql + "   AND EXISTS (SELECT A.AREA_CODE, A.WAREHOUSE_CODE"
            new_issue_sql = new_issue_sql + "          FROM PMS_MST_EMPLOY E, PMS_MST_EMPLOY_AREA A"
            new_issue_sql = new_issue_sql + "         WHERE E.OWNER_CODE = 'T0761970000'"
            new_issue_sql = new_issue_sql + "           AND E.EMPLOY_NO = '" + user_id + "'"
            new_issue_sql = new_issue_sql + "           AND E.EMPLOY_NO = A.EMPLOY_NO"
            new_issue_sql = new_issue_sql + "           AND E.OWNER_CODE = A.OWNER_CODE"
            new_issue_sql = new_issue_sql + "           AND E.OWNER_CODE = S.OWNER_CODE"
            new_issue_sql = new_issue_sql + "           AND A.WAREHOUSE_CODE = S.WAREHOUSE_CODE"
            new_issue_sql = new_issue_sql + "           AND A.AREA_CODE = S.AREA_CODE"
            new_issue_sql = new_issue_sql + "           AND A.WAREHOUSE_CODE = '" + warehouse_code + "')"
            new_issue_sql = new_issue_sql + "   AND NOT EXISTS"
            new_issue_sql = new_issue_sql + " (SELECT *"
            new_issue_sql = new_issue_sql + "          FROM PMS_TRN_STOCKOUT_CHK CK"
            new_issue_sql = new_issue_sql + "         WHERE CK.INSTRUCTION_NO = '" + Trim(ComboBoxmo.Text) + "'"
            new_issue_sql = new_issue_sql + "           AND CK.WAREHOUSE_CODE = '" + warehouse_code + "' AND CK.INSTRUCTION_NO=S.INSTRUCTION_NO )"
            old_issue_sql = "SELECT S.DATA_TYPE,S.LINE_CODE,S.PROCESS_CODE,S.ITEM_TYPE,S.ITEM_CODE,S.PICK_COMP_QTY"
            old_issue_sql = old_issue_sql + "  FROM PMS_TRN_STOCKOUT_RESERVE_V S"
            old_issue_sql = old_issue_sql + " WHERE S.OWNER_CODE = 'T0761970000'"
            old_issue_sql = old_issue_sql + "   AND S.WAREHOUSE_CODE = '" + warehouse_code + "'"
            old_issue_sql = old_issue_sql + "   AND S.INSTRUCTION_NO = '" + Trim(ComboBoxmo.Text) + "'"
            old_issue_sql = old_issue_sql + "   AND EXISTS (SELECT A.AREA_CODE, A.WAREHOUSE_CODE"
            old_issue_sql = old_issue_sql + "          FROM PMS_MST_EMPLOY E, PMS_MST_EMPLOY_AREA A"
            old_issue_sql = old_issue_sql + "         WHERE E.OWNER_CODE = 'T0761970000'"
            old_issue_sql = old_issue_sql + "           AND E.EMPLOY_NO = '" + user_id + "'"
            old_issue_sql = old_issue_sql + "           AND E.EMPLOY_NO = A.EMPLOY_NO"
            old_issue_sql = old_issue_sql + "           AND E.OWNER_CODE = A.OWNER_CODE"
            old_issue_sql = old_issue_sql + "           AND E.OWNER_CODE = S.OWNER_CODE"
            old_issue_sql = old_issue_sql + "           AND A.WAREHOUSE_CODE = S.WAREHOUSE_CODE"
            old_issue_sql = old_issue_sql + "           AND A.AREA_CODE = S.AREA_CODE"
            old_issue_sql = old_issue_sql + "           AND A.WAREHOUSE_CODE = '" + warehouse_code + "')"
            old_issue_sql = old_issue_sql + "   AND EXISTS"
            old_issue_sql = old_issue_sql + " (SELECT *"
            old_issue_sql = old_issue_sql + "          FROM PMS_TRN_STOCKOUT_CHK CK"
            old_issue_sql = old_issue_sql + "         WHERE CK.INSTRUCTION_NO = '" + Trim(ComboBoxmo.Text) + "'"
            old_issue_sql = old_issue_sql + "           AND CK.WAREHOUSE_CODE = '" + warehouse_code + "' AND CK.PROCESS_FLAG='0')"
            cis_table = cis_db.return_dataset_db(new_issue_sql)
            If cis_table.Rows.Count > 0 Then
                For i = 0 To cis_table.Rows.Count - 1
                    ListBox1.Items.Add(cis_table.Rows(i)(4).ToString)
                    inssql = "insert into pms_trn_stockout_chk values('T0761970000','" + warehouse_code + "','" + mo_no + "','" + cis_table.Rows(i)(0).ToString + "','" + cis_table.Rows(i)(1).ToString + "','" + cis_table.Rows(i)(2).ToString + "','" + cis_table.Rows(i)(3).ToString + "','" + cis_table.Rows(i)(4).ToString + "','" + cis_table.Rows(i)(5).ToString + "','0','" + warehouse_code + "','" + user_id + "','','','','','','','','','',sysdate,'WAS','" + user_id + "','','','','N')"
                    cis_db.upd_db(inssql)
                Next
                ComboBoxmo.Enabled = False
                TextBic.Enabled = True
                TextBic.Focus()
            Else
                cis_table = cis_db.return_dataset_db(old_issue_sql)
                If cis_table.Rows.Count > 0 Then
                    MsgBox("此MO号还有未完成确认部件!", MsgBoxStyle.OkOnly)
                    For i = 0 To cis_table.Rows.Count - 1
                        ListBox1.Items.Add(cis_table.Rows(i)(4).ToString)
                    Next
                    ComboBoxmo.Enabled = False
                    Label7.Text = Trim(ComboBoxmo.Text)
                    Label8.Text = cis_table.Rows(0)(2).ToString()
                    Label9.Text = cis_table.Rows(0)(1).ToString()
                    TextBic.Enabled = True
                    TextBic.Focus()
                Else
                    MsgBox("此MO号对应扫描数据不存在,请重新输入!", MsgBoxStyle.OkOnly)
                    ComboBoxmo.Text = ""
                    ComboBoxmo.Focus()
                End If
            End If
        End If
    End Sub

    Private Sub TextBic_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBic.KeyDown
        Dim upd_sts_sql As String
        Dim count_sts_sql As String
        Dim j As Integer
        j = 0
        If e.KeyCode = Keys.Enter Then
            count_sts_sql = "SELECT CK.ITEM_CODE,CK.QTY FROM PMS_TRN_STOCKOUT_CHK CK WHERE CK.WAREHOUSE_CODE = '" + warehouse_code + "' AND CK.INSTRUCTION_NO = '" + Trim(ComboBoxmo.Text) + "' AND CK.ITEM_CODE = '" + Trim(TextBic.Text) + "' AND CK.PROCESS_FLAG='0'"
            cis_table = cis_db.return_dataset_db(count_sts_sql)
            For i = 0 To ListBox1.Items.Count - 1
                If ListBox1.Items(i).ToString = Trim(TextBic.Text) Then
                    j = 1
                    Exit For
                End If
            Next
            If cis_table.Rows.Count > 0 And j = 1 Then
                upd_sts_sql = "UPDATE PMS_TRN_STOCKOUT_CHK CK SET CK.PROCESS_FLAG='9',CK.UPD_DATE=SYSDATE,CK.UPD_PID='WAS',CK.UPD_EMPOLYEE_NO='" + user_id + "' WHERE CK.WAREHOUSE_CODE = '" + warehouse_code + "' AND CK.INSTRUCTION_NO = '" + Trim(ComboBoxmo.Text) + "' AND CK.ITEM_CODE = '" + Trim(TextBic.Text) + "'"
                cis_db.upd_db(upd_sts_sql)
                ListBox1.Items.Remove(Trim(TextBic.Text))
                ListBox2.Items.Add(Trim(TextBic.Text))
                MsgBox("此部件的配料数量是:" + cis_table.Rows(0)(1).ToString, MsgBoxStyle.Information)
                TextBic.Clear()
                TextBic.Focus()
                If ListBox1.Items.Count = 0 Then
                    MsgBox("已全部扫描完成!", MsgBoxStyle.OkOnly)
                    scan_sts()
                End If
            Else
                MsgBox("此部件码对应数据不存在,请重新输入!", MsgBoxStyle.OkOnly)
                TextBic.Text = ""
            End If
        End If
    End Sub

    Private Sub Frmmain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        rest_sts()
    End Sub

    Sub rest_sts()
        TextBic.Enabled = False
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()
        ComboBoxmo.Enabled = False
        Button1.Enabled = True
        Button2.Enabled = False
        login_flg = "No"
        ComboBoxmo.Text = ""
        TextBic.Text = ""
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()
        Label7.Text = ""
        Label8.Text = ""
        Label9.Text = ""
    End Sub

    Sub scan_sts()
        Button1.Enabled = False
        Button2.Enabled = True
        ComboBoxmo.Enabled = True
        TextBic.Enabled = False
        ComboBoxmo.Focus()
        ComboBoxmo.Text = ""
        TextBic.Text = ""
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()
        Label7.Text = ""
        Label8.Text = ""
        Label9.Text = ""
    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Frmlogin.ShowDialog()
        If login_flg = "Yes" Then
            scan_sts()
        Else
            rest_sts()
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        rest_sts()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Application.Exit()
    End Sub

End Class
