Public Class Frmmolst
    Dim database As New cis_db
    Dim sql As String
    Dim line_code_string As String
    Dim start_date_string As String
    Dim end_date_string As String

    Private Sub Frmmolst_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        database.fill_combobox("SELECT CD FROM PMS_SYS_CODETBL WHERE (OWNER_CODE = 'T0761970000' OR OWNER_CODE = '*') AND CD_KEY = 'LINE_CODE' AND Attribute1 LIKE 'PCM%' AND DELETE_FLAG = 'N' ORDER BY DSP_ORDER, CD ASC", ComboBox2, "CD")
        ComboBox1.SelectedIndex = 0
        ComboBox2.SelectedIndex = -1
        DateTimePicker1.Value = Now.AddDays(-1)
        DateTimePicker2.Value = Convert.ToDateTime("2002-01-01 00:00:00")
        DateTimePicker4.Value = Now
        DateTimePicker3.Value = Convert.ToDateTime("2002-01-01 23:59:59")
        fill_sql(sts_string, line_code_string, start_date_string, end_date_string)
    End Sub

    Sub fill_sql(ByVal sts As String, ByVal line_code As String, ByVal start_date As String, ByVal end_date As String)
        sql = "SELECT *  "
        sql = sql + "  FROM (SELECT TO_CHAR(STR.REQUEST_DATE, 'MM-DD-YYYY HH24:MI') AS 需求时间,  "
        sql = sql + "               STR.DATA_TYPE AS DATA_TYPE,  "
        sql = sql + "               STR.DATA_TYPE_NAME AS DATA_TYPE_NAME,  "
        sql = sql + "               STR.INSTRUCTION_NO AS 指令号,  "
        sql = sql + "               STR.PROCESS_CODE AS PROCESS_CODE,  "
        sql = sql + "               STR.PROCESS_NAME AS PROCESS_NAME,  "
        sql = sql + "               STR.LINE_CODE AS 线别,  "
        sql = sql + "               FUNC_GET_CODETBL_DESCRIPTION('LINE_CODE', STR.LINE_CODE) AS LINE_NAME,  "
        sql = sql + "               (SELECT NVL(SUM(MO_QTY),0) FROM LCS_MO_1DAY_INF@FATMICS WHERE ATTRIBUTE1 IS NOT NULL AND LINE_CODE = STR.LINE_CODE AND ATTRIBUTE1 = STR.INSTRUCTION_NO) AS 台数,"
        'sql = sql + "               COUNT(STR.RESERVE_NO) AS 台数,  "
        sql = sql + "               STR.PICKING_LIST_NO AS 打印单号,  "
        sql = sql + "               STR.PICKING_LIST_LINE PICKING_COUNT,  "
        sql = sql + "               NVL(STR.SHIP_TO_CODE, TO_SUBINV_CODE) SHIP_TO,  "
        sql = sql + "               TO_CHAR(MIN(STR.PRINT_DATE), 'MM-DD-YYYY HH24:MI') AS PRINT_DATE,  "
        sql = sql + "               CASE  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 2 THEN  "
        sql = sql + "                  'E'  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 3 AND  "
        sql = sql + "                      MAX(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) <= 4 THEN  "
        sql = sql + "                  '3'  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 4 AND  "
        sql = sql + "                      MAX(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 4 THEN  "
        sql = sql + "                  '4'  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) >= 3 AND  "
        sql = sql + "                      MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) <= 8 AND  "
        sql = sql + "                      MAX(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) >= 8 THEN  "
        sql = sql + "                  '8'  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 9 THEN  "
        sql = sql + "                  '9'  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 10 THEN  "
        sql = sql + "                  'A'  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 11 THEN  "
        sql = sql + "                  'Z'  "
        sql = sql + "                 WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                 'E',  "
        sql = sql + "                                 2,  "
        sql = sql + "                                 'A',  "
        sql = sql + "                                 10,  "
        sql = sql + "                                 'Z',  "
        sql = sql + "                                 11,  "
        sql = sql + "                                 'C',  "
        sql = sql + "                                 12,  "
        sql = sql + "                                 STR.STOCKOUT_STS)) = 12 THEN  "
        sql = sql + "                  'C'  "
        sql = sql + "                 ELSE  "
        sql = sql + "                  'E'  "
        sql = sql + "               END STOCKOUT_STS,  "
        sql = sql + "               FUNC_GET_CODETBL_DESCRIPTION('STOCKOUT_STS',  "
        sql = sql + "                                            (CASE  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 2 THEN  "
        sql = sql + "                                               'E'  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 3 AND  "
        sql = sql + "                                                   MAX(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) <= 4 THEN  "
        sql = sql + "                                               '3'  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 4 AND  "
        sql = sql + "                                                   MAX(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 4 THEN  "
        sql = sql + "                                               '4'  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) >= 3 AND  "
        sql = sql + "                                                   MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) <= 8 AND  "
        sql = sql + "                                                   MAX(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) >= 8 THEN  "
        sql = sql + "                                               '8'  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 9 THEN  "
        sql = sql + "                                               '9'  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 10 THEN  "
        sql = sql + "                                               'A'  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 11 THEN  "
        sql = sql + "                                               'Z'  "
        sql = sql + "                                              WHEN MIN(DECODE(STR.STOCKOUT_STS,  "
        sql = sql + "                                                              'E',  "
        sql = sql + "                                                              2,  "
        sql = sql + "                                                              'A',  "
        sql = sql + "                                                              10,  "
        sql = sql + "                                                              'Z',  "
        sql = sql + "                                                              11,  "
        sql = sql + "                                                              'C',  "
        sql = sql + "                                                              12,  "
        sql = sql + "                                                              STR.STOCKOUT_STS)) = 12 THEN  "
        sql = sql + "                                               'C'  "
        sql = sql + "                                              ELSE  "
        sql = sql + "                                               'E'  "
        sql = sql + "                                            END)) AS 状态"
        sql = sql + "          FROM PMS_TRN_STOCKOUT_RESERVE_V STR, PMS_MST_EMPLOY_AREA MEA  "
        sql = sql + "         WHERE STR.OWNER_CODE = MEA.OWNER_CODE(+)  "
        sql = sql + "           AND STR.WAREHOUSE_CODE = MEA.WAREHOUSE_CODE(+)  "
        sql = sql + "           AND MEA.DELETE_FLAG(+) = 'N'  "
        sql = sql + "           AND STR.AREA_CODE = MEA.AREA_CODE(+)  "
        sql = sql + "           AND STR.OWNER_CODE(+) = 'T0761970000'  "
        sql = sql + "           AND STR.WAREHOUSE_CODE(+) = 'PCM' "
        sql = sql + "           AND STR.DATA_TYPE IN ('NML','REQ','SHT') "
        sql = sql + "           AND MEA.AREA_CODE IS NOT NULL  "
        sql = sql + "           AND MEA.EMPLOY_NO(+) = 'MATPIC1' "
        sql = sql + "	        AND EXISTS (SELECT *	"
        sql = sql + "	            FROM PMS_SYS_PICKING_AREA_HT H	"
        sql = sql + "	         WHERE H.OWNER_CODE = STR.OWNER_CODE	"
        sql = sql + "	           AND H.WAREHOUSE_CODE = STR.WAREHOUSE_CODE	"
        sql = sql + "	           AND H.HT_EMPLOY_NO = MEA.EMPLOY_NO	"
        sql = sql + "	           AND INSTR(STR.LOCATION_NO, H.LOCATION_NO) > 0)	"
        If sts_string = "" Then
            sql = sql + "           AND STR.STOCKOUT_STS IN ('3', '4','8')  "
        Else
            sql = sql + "           AND STR.STOCKOUT_STS='" + sts_string + "'"
        End If
        If line_code <> "" Then
            sql = sql + " AND STR.LINE_CODE='" + line_code + "'"
        End If
        sql = sql + "           AND EXISTS  "
        sql = sql + "         (SELECT *  "
        sql = sql + "                  FROM PMS_SYS_CODETBL B  "
        sql = sql + "                 WHERE B.DESCRIPTION LIKE '%Assembly%'  "
        sql = sql + "                   AND B.CD_KEY = 'PROCESS_CODE'  "
        sql = sql + "                   AND B.CD = STR.PROCESS_CODE)  "
        If start_date <> "" Then
            sql = sql + "           AND STR.REQUEST_DATE >=  "
            sql = sql + "               TO_DATE('" + start_date + "', 'YYYY-MM-DD HH24:MI:SS')"
        End If
        If end_date <> "" Then
            sql = sql + "           AND STR.REQUEST_DATE <=  "
            sql = sql + "               TO_DATE('" + end_date + "', 'YYYY-MM-DD HH24:MI:SS')"
        End If
        sql = sql + "         GROUP BY TO_CHAR(STR.REQUEST_DATE, 'MM-DD-YYYY HH24:MI'),  "
        sql = sql + "                  STR.DATA_TYPE,  "
        sql = sql + "                  STR.DATA_TYPE_NAME,  "
        sql = sql + "                  STR.INSTRUCTION_NO,  "
        sql = sql + "                  STR.PROCESS_CODE,  "
        sql = sql + "                  STR.PROCESS_NAME,  "
        sql = sql + "                  STR.LINE_CODE,  "
        sql = sql + "                  STR.PICKING_LIST_NO,  "
        sql = sql + "                  STR.PICKING_LIST_LINE,  "
        sql = sql + "                  NVL(STR.SHIP_TO_CODE, TO_SUBINV_CODE)) STOS  "
        sql = sql + " WHERE STOS.STOCKOUT_STS IN  "
        sql = sql + "       (SELECT CD  "
        sql = sql + "          FROM PMS_SYS_CODETBL  "
        sql = sql + "         WHERE CD_KEY = 'STOCKOUT_STS'  "
        sql = sql + "           AND DELETE_FLAG = 'N'  "
        sql = sql + "           AND ATTRIBUTE1 LIKE '%PICKING%')  "
        sql = sql + " ORDER BY DECODE(STOCKOUT_STS, 'E', '1', STOCKOUT_STS),  "
        sql = sql + "          DECODE(DATA_TYPE, 'REC', '1', 'SHT', '2', DATA_TYPE),  "
        sql = sql + "          需求时间,  "
        sql = sql + "          指令号,  "
        sql = sql + "          PROCESS_CODE  "
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ' Frmprogress.waitstart()
        fill_sql(sts_string, line_code_string, start_date_string, end_date_string)
        database.fill_datagridview(sql, DataGridView1)
        Frmprogress.waitend()
        With DataGridView1
            .Columns(0).Width = 500
            .Columns(1).Visible = False
            .Columns(2).Visible = False
            .Columns(3).Width = 380
            .Columns(4).Visible = False
            .Columns(5).Visible = False
            .Columns(6).Width = 130
            .Columns(7).Visible = False
            .Columns(8).Width = 130
            .Columns(9).Width = 300
            .Columns(10).Visible = False
            .Columns(11).Visible = False
            .Columns(12).Visible = False
            .Columns(13).Visible = False
            .Columns(14).Width = 200
            .AllowUserToResizeRows = False
            .AllowUserToResizeColumns = False
            .AllowUserToAddRows = False
            .AutoGenerateColumns = False
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        End With
        If ComboBox1.SelectedIndex = 0 Then
            DataGridView1.DefaultCellStyle.BackColor = Color.DeepPink
            DataGridView1.DefaultCellStyle.SelectionBackColor = Color.DeepPink
        End If
        If ComboBox1.SelectedIndex = 1 Then
            DataGridView1.DefaultCellStyle.BackColor = Color.LightGreen
            DataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightGreen
        End If
        If ComboBox1.SelectedIndex = 2 Then
            DataGridView1.DefaultCellStyle.BackColor = Color.Yellow
            DataGridView1.DefaultCellStyle.SelectionBackColor = Color.Yellow
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex = 0 Then
            sts_string = "3"
        End If
        If ComboBox1.SelectedIndex = 1 Then
            sts_string = "4"
        End If
        If ComboBox1.SelectedIndex = 2 Then
            sts_string = "8"
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged
        line_code_string = ComboBox2.Text
    End Sub

    Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker1.ValueChanged
        start_date_string = Strings.Left(DateTimePicker1.Value.ToString, 11) + Strings.Right(DateTimePicker2.Value.ToString, 8)
    End Sub

    Private Sub DateTimePicker2_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker2.ValueChanged
        start_date_string = Strings.Left(DateTimePicker1.Value.ToString, 11) + Strings.Right(DateTimePicker2.Value.ToString, 8)
    End Sub

    Private Sub DateTimePicker4_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker4.ValueChanged
        end_date_string = Strings.Left(DateTimePicker4.Value.ToString, 11) + Strings.Right(DateTimePicker3.Value.ToString, 8)
    End Sub

    Private Sub DateTimePicker3_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker3.ValueChanged
        end_date_string = Strings.Left(DateTimePicker4.Value.ToString, 11) + Strings.Right(DateTimePicker3.Value.ToString, 8)
    End Sub

    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        mo_no = DataGridView1.CurrentRow.Cells(3).Value
        Me.Close()
    End Sub
End Class