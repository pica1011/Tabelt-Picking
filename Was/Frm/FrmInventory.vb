Public Class FrmInventory
    Dim database As New cis_db
    Dim sql As String
    Dim item_type_string As String

    Private Sub FrmInventory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        database.fill_combobox("SELECT T.DESCRIPTION  FROM PMS_SYS_CODETBL T  WHERE (T.OWNER_CODE = 'T0761970000' OR T.OWNER_CODE = '*') AND T.CD_KEY='ITEM_TYPE' AND T.DELETE_FLAG = 'N' ORDER BY T.DSP_ORDER, CD ASC", ComboBox1, "DESCRIPTION")
        ComboBox1.SelectedIndex = 0
        fill_sql(item_type_string)
    End Sub
    Sub fill_sql(ByVal item_type As String)
        If ComboBox1.Text = "None" Then
            sql = "SELECT ROWNUM AS 序号,T.LOCATION_NO as 库位,T.ITEM_TYPE as 部件类型,T.ALL_QTY as 合计数量,T.FREE_QTY as 自有库存数,T.RESERVE_QTY as 预约数量,T.AREA_CODE as 区域,T.INV_DATE as 入库预计日 "
            sql = sql + "FROM PMS_TRN_INVENTORY_V T  WHERE T.OWNER_CODE = 'T0761970000' AND T.WAREHOUSE_CODE = 'PCM' AND T.INV_STS = 'FRE'"
            sql = sql + "AND T.ITEM_CODE = '" & TextBox1.Text & "'"

        Else
            sql = "SELECT ROWNUM AS 序号,T.LOCATION_NO as 库位,T.ITEM_TYPE as 部件类型,T.ALL_QTY as 合计数量,T.FREE_QTY as 自有库存数,T.RESERVE_QTY as 预约数量,T.AREA_CODE as 区域,T.INV_DATE as 入库预计日 "
            sql = sql + "FROM PMS_TRN_INVENTORY_V T  WHERE T.OWNER_CODE = 'T0761970000' AND T.WAREHOUSE_CODE = 'PCM' AND T.INV_STS = 'FRE'"
            sql = sql + "AND T.ITEM_CODE = '" & TextBox1.Text & "'"
            sql = sql + "AND T.ITEM_TYPE = DECODE('" + item_type + "','VMI Parts','V','MAT Parts','P')"
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Frmprogress.waitstart()
        fill_sql(item_type_string)
        database.fill_datagridview(sql, DataGridView1)
        Frmprogress.waitend()
        With DataGridView1
            .Columns(0).Width = 80
            .Columns(1).Width = 180
            .Columns(2).Width = 180
            .Columns(3).Width = 180
            .Columns(4).Width = 180
            .Columns(5).Width = 180
            .Columns(6).Width = 100
            .Columns(7).Width = 200
            .AllowUserToResizeRows = False
            .AllowUserToResizeColumns = False
            .AllowUserToAddRows = False
            .AutoGenerateColumns = False
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders
        End With
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        item_type_string = ComboBox1.Text
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(13) Then
            Me.Button1.PerformClick()
        End If
    End Sub

   
End Class


