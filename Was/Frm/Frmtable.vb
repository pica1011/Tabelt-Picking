Imports System.Data.OleDb
Imports System.ComponentModel
Imports System.IO
Imports Microsoft
Imports System.Threading
Imports SpeechLib
Imports gregn6Lib

Public Class Frmtable

    Dim cis_db As New cis_db
    Dim cis_table As DataTable
    Dim result_table As DataTable
    Dim print_table As DataTable
    Dim error_table As DataTable
    Dim j As Integer
    Dim MyVoice As New SpeechLib.SpVoice
    Dim tmpStr As String
    Dim three_code As String
    Dim start_time As String
    Dim end_time As String
    '定义Grid++Report报表主对象
    Protected Report As New GridppReport
    Dim pickinglist_no As String
    Dim old_printer As String
    Dim pd As New Printing.PrintDocument
    Dim print_txt As String
    'Dim X As Single = 0
    'Dim Y As Single = 0

    Private Sub Button13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button13.Click
        Frmlogin.ShowDialog()
        If login_flg = "Yes" Then
            normal_sts()
            Button13.Enabled = False
            tmpStr = "OK"
            MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
        End If
    End Sub

    Sub normal_sts()
        TextBox1.Enabled = False
        TextBox4.Enabled = False
        TextBox5.Enabled = False
        TextBox6.Enabled = False
        TextBox7.Enabled = False
        TextBox8.Enabled = False
        TextBox1.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""
        Label16.Text = ""
        Label1.Text = ""
        Label2.Text = ""
        Label10.Text = ""
        Label9.Text = ""
        Label11.Text = ""
        Label20.Text = ""
        Label24.Text = ""
        Label25.Text = ""
        Label26.Text = ""
        TextBox1.Enabled = True
        PictureBox1.Image = Nothing
        Me.Show()
        TextBox1.Focus()
    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox1.KeyDown
        Dim reserve_sql As String
        Dim picking_sql As String
        Dim get_printer_sql As String
        Dim i As Integer
        error_data = False
        If e.KeyCode = Keys.Enter Then
            TextBox1.Text = TextBox1.Text.ToUpper
            reserve_sql = "	SELECT                 PTSR.INSTRUCTION_NO	"
            'reserve_sql = reserve_sql + "	       PTSR.LOCATION_NO,"
            'reserve_sql = reserve_sql + "	       PTSR.ITEM_CODE,	"
            'reserve_sql = reserve_sql + "	       PTSR.ITEM_TYPE,	"
            'reserve_sql = reserve_sql + "	       PTSR.PICK_QTY,	"
            'reserve_sql = reserve_sql + "	       PTSR.ITEM_DESCRIPTION,"
            'reserve_sql = reserve_sql + "	       NVL(FUNC_GET_ITEM_PROCESSES(PTSR.OWNER_CODE,	"
            'reserve_sql = reserve_sql + "	                                   PTSR.WAREHOUSE_CODE,	"
            'reserve_sql = reserve_sql + "	                                   PTSR.INSTRUCTION_NO,	"
            'reserve_sql = reserve_sql + "	                                   PTSR.ITEM_CODE),	"
            'reserve_sql = reserve_sql + "	           'NULL') AS ITEM_PROCESSES,	"
            'reserve_sql = reserve_sql + "	       FUNC_GET_ITEM_INNER_QTY(PTSR.owner_code,	"
            'reserve_sql = reserve_sql + "	                               PTSR.item_code,	"
            'reserve_sql = reserve_sql + "	                               PTSR.item_type,	"
            'reserve_sql = reserve_sql + "	                               PTSR.vendor_code) as inner_qty,	"
            'reserve_sql = reserve_sql + "	       TRUNC(PTSR.PICK_QTY /	"
            'reserve_sql = reserve_sql + "	             FUNC_GET_ITEM_INNER_QTY(PTSR.owner_code,	"
            'reserve_sql = reserve_sql + "	                                     PTSR.item_code,	"
            'reserve_sql = reserve_sql + "	                                     PTSR.item_type,	"
            'reserve_sql = reserve_sql + "	                                     PTSR.vendor_code)),	"
            'reserve_sql = reserve_sql + "	       MOD(PTSR.PICK_QTY,	"
            'reserve_sql = reserve_sql + "	           FUNC_GET_ITEM_INNER_QTY(PTSR.owner_code,	"
            'reserve_sql = reserve_sql + "	                                   PTSR.item_code,	"
            'reserve_sql = reserve_sql + "	                                   PTSR.item_type,	"
            'reserve_sql = reserve_sql + "	                                   PTSR.vendor_code)),	"
            'reserve_sql = reserve_sql + "	       PTSR.reserve_no	"
            reserve_sql = reserve_sql + "	  FROM PMS_TRN_STOCKOUT_RESERVE_V PTSR, PMS_MST_EMPLOY_AREA MEA	"
            reserve_sql = reserve_sql + "	WHERE PTSR.OWNER_CODE = MEA.OWNER_CODE(+)	"
            reserve_sql = reserve_sql + "	   AND PTSR.WAREHOUSE_CODE = MEA.WAREHOUSE_CODE(+)	"
            reserve_sql = reserve_sql + "	   AND MEA.AREA_CODE IS NOT NULL	"
            reserve_sql = reserve_sql + "	   AND MEA.DELETE_FLAG(+) = 'N'	"
            reserve_sql = reserve_sql + "	   AND PTSR.AREA_CODE = MEA.AREA_CODE(+)	"
            reserve_sql = reserve_sql + "	   AND (MEA.AREA_CODE IS NOT NULL OR PTSR.LOCATION_NO = 'ZZZZZZZ')	"
            reserve_sql = reserve_sql + "	   AND MEA.EMPLOY_NO(+) = 'MATPIC1' "
            reserve_sql = reserve_sql + "	   AND PTSR.STOCKOUT_STS IN ('3','4')	"
            reserve_sql = reserve_sql + "	   AND EXISTS (SELECT *	"
            reserve_sql = reserve_sql + "	          FROM PMS_SYS_PICKING_AREA_HT H	"
            reserve_sql = reserve_sql + "	         WHERE H.OWNER_CODE = PTSR.OWNER_CODE	"
            reserve_sql = reserve_sql + "	           AND H.WAREHOUSE_CODE = PTSR.WAREHOUSE_CODE	"
            reserve_sql = reserve_sql + "	           AND H.HT_EMPLOY_NO = MEA.EMPLOY_NO	"
            reserve_sql = reserve_sql + "	           AND INSTR(PTSR.LOCATION_NO, H.LOCATION_NO) > 0)	"
            reserve_sql = reserve_sql + "	   AND EXISTS (SELECT *	"
            reserve_sql = reserve_sql + "	          FROM PMS_SYS_CODETBL B	"
            reserve_sql = reserve_sql + "	         WHERE B.DESCRIPTION LIKE '%Assembly%'	"
            reserve_sql = reserve_sql + "	           AND B.CD_KEY = 'PROCESS_CODE'	"
            reserve_sql = reserve_sql + "	           AND B.CD = PTSR.PROCESS_CODE)	"
            reserve_sql = reserve_sql + "	   AND PTSR.OWNER_CODE = 'T0761970000'	"
            reserve_sql = reserve_sql + "	   AND PTSR.WAREHOUSE_CODE = '" + warehouse_code + "' "
            reserve_sql = reserve_sql + "	   AND PTSR.INSTRUCTION_NO = '" + TextBox1.Text + "' "
            cis_table = cis_db.return_dataset_db(reserve_sql)
            reserve_sql = " SELECT PTSR.INSTRUCTION_NO "
            reserve_sql = reserve_sql + "	  FROM PMS_TRN_STOCKOUT_RESERVE_V PTSR, PMS_MST_EMPLOY_AREA MEA	"
            reserve_sql = reserve_sql + "	WHERE PTSR.OWNER_CODE = MEA.OWNER_CODE(+)	"
            reserve_sql = reserve_sql + "	   AND PTSR.WAREHOUSE_CODE = MEA.WAREHOUSE_CODE(+)	"
            reserve_sql = reserve_sql + "	   AND MEA.AREA_CODE IS NOT NULL	"
            reserve_sql = reserve_sql + "	   AND MEA.DELETE_FLAG(+) = 'N'	"
            reserve_sql = reserve_sql + "	   AND PTSR.AREA_CODE = MEA.AREA_CODE(+)	"
            reserve_sql = reserve_sql + "	   AND (MEA.AREA_CODE IS NOT NULL OR PTSR.LOCATION_NO = 'ZZZZZZZ')	"
            reserve_sql = reserve_sql + "	   AND MEA.EMPLOY_NO(+) = 'MATPIC1' "
            reserve_sql = reserve_sql + "	   AND PTSR.STOCKOUT_STS ='E'	"
            reserve_sql = reserve_sql + "	   AND EXISTS (SELECT *	"
            reserve_sql = reserve_sql + "	          FROM PMS_SYS_PICKING_AREA_HT H	"
            reserve_sql = reserve_sql + "	         WHERE H.OWNER_CODE = PTSR.OWNER_CODE	"
            reserve_sql = reserve_sql + "	           AND H.WAREHOUSE_CODE = PTSR.WAREHOUSE_CODE	"
            reserve_sql = reserve_sql + "	           AND H.HT_EMPLOY_NO = MEA.EMPLOY_NO	"
            reserve_sql = reserve_sql + "	           AND INSTR(PTSR.LOCATION_NO, H.LOCATION_NO) > 0)	"
            reserve_sql = reserve_sql + "	   AND EXISTS (SELECT *	"
            reserve_sql = reserve_sql + "	          FROM PMS_SYS_CODETBL B	"
            reserve_sql = reserve_sql + "	         WHERE B.DESCRIPTION LIKE '%Assembly%'	"
            reserve_sql = reserve_sql + "	           AND B.CD_KEY = 'PROCESS_CODE'	"
            reserve_sql = reserve_sql + "	           AND B.CD = PTSR.PROCESS_CODE)	"
            reserve_sql = reserve_sql + "	   AND PTSR.OWNER_CODE = 'T0761970000'	"
            reserve_sql = reserve_sql + "	   AND PTSR.WAREHOUSE_CODE = '" + warehouse_code + "' "
            reserve_sql = reserve_sql + "	   AND PTSR.INSTRUCTION_NO = '" + TextBox1.Text + "' "
            error_table = cis_db.return_dataset_db(reserve_sql)
            If error_table.Rows.Count > 0 Then
                error_data = True
            End If
            print_mo = True
            Dim frmnew As New Frmmin
            frmnew.ShowDialog()
            If print_mo = True Then
                If cis_table.Rows.Count > 0 Then
                    pickinglist_no = cis_db.exec_procedure_update_print_sts(TextBox1.Text)
                    '获得打印机清单
                    If pickinglist_no <> "-1" Then
                        get_printer_sql = ""
                        get_printer_sql = get_printer_sql + "SELECT MAX(RE_FLAG) AS RE_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(AX_FLAG) AS AX_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(DG_FLAG) AS DG_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(F1_FLAG) AS F1_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(FW_FLAG) AS FW_FLAG, "
                        'get_printer_sql = get_printer_sql + "       MAX(AH_FLAG) AS AH_FLAG, "  
                        'get_printer_sql = get_printer_sql + "       MAX(AZ_FLAG) AS AZ_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(AL_FLAG) AS AL_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(ALE_FLAG) AS ALE_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(MF_FLAG) AS MF_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(MD_FLAG) AS MD_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(MQ_FLAG) AS MQ_FLAG,"
                        get_printer_sql = get_printer_sql + "       MAX(MF_FLAG) AS MF_LABEL_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(MD_FLAG) AS MD_LABEL_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(FW_FLAG) AS FW_LABEL_FLAG, "
                        get_printer_sql = get_printer_sql + "       MAX(LABLE_FLAG) AS LABLE_FLAG "
                        get_printer_sql = get_printer_sql + "  FROM (SELECT (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE NOT IN "
                        get_printer_sql = get_printer_sql + "                      ('AX', 'DG', 'FW', 'F1', 'ASH', 'AL', 'ALE', 'MF','MD','MQ') THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) RE_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'AX' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) AX_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'DG' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) DG_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'F1' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) F1_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'FW' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) FW_FLAG, "
                        get_printer_sql = get_printer_sql + "                (CASE "
                        get_printer_sql = get_printer_sql + "                  WHEN STR.AREA_CODE = 'MQ' THEN "
                        get_printer_sql = get_printer_sql + "                   'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                   'N' "
                        get_printer_sql = get_printer_sql + "                   END) MQ_FLAG,"
                        'get_printer_sql = get_printer_sql + "                (CASE "
                        'get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'ASH' AND STR.WAREHOUSE_CODE = 'ASM' THEN "
                        'get_printer_sql = get_printer_sql + "                  'Y' "
                        'get_printer_sql = get_printer_sql + "                 ELSE "
                        'get_printer_sql = get_printer_sql + "                  'N' "
                        'get_printer_sql = get_printer_sql + "               END) AH_FLAG, "
                        'get_printer_sql = get_printer_sql + "               (CASE "
                        'get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE <> 'ASH' AND STR.WAREHOUSE_CODE = 'ASM' THEN "
                        'get_printer_sql = get_printer_sql + "                  'Y' "
                        'get_printer_sql = get_printer_sql + "                 ELSE "
                        'get_printer_sql = get_printer_sql + "                  'N' "
                        'get_printer_sql = get_printer_sql + "               END) AZ_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'AL' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) AL_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'ALE' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) ALE_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'MF' THEN "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "               END) MF_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'MD' THEN "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "               END) MD_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.PICK_LABEL_PRINT_FLAG = 'Y' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) LABLE_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'MF' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) MF_LABEL_FLAG, "
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'MD' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) MD_LABEL_FLAG,"
                        get_printer_sql = get_printer_sql + "               (CASE "
                        get_printer_sql = get_printer_sql + "                 WHEN STR.AREA_CODE = 'FW' THEN "
                        get_printer_sql = get_printer_sql + "                  'Y' "
                        get_printer_sql = get_printer_sql + "                 ELSE "
                        get_printer_sql = get_printer_sql + "                  'N' "
                        get_printer_sql = get_printer_sql + "               END) FW_LABEL_FLAG "
                        get_printer_sql = get_printer_sql + "          FROM PMS_TRN_STOCKOUT_RESERVE_V STR "
                        get_printer_sql = get_printer_sql + "          LEFT JOIN PMS_MST_EMPLOY_AREA MEA ON STR.OWNER_CODE = "
                        get_printer_sql = get_printer_sql + "                                               MEA.OWNER_CODE "
                        get_printer_sql = get_printer_sql + "                                           AND STR.WAREHOUSE_CODE = "
                        get_printer_sql = get_printer_sql + "                                               MEA.WAREHOUSE_CODE "
                        get_printer_sql = get_printer_sql + "                                           AND STR.AREA_CODE = MEA.AREA_CODE "
                        get_printer_sql = get_printer_sql + "                                           AND MEA.DELETE_FLAG = 'N' "
                        get_printer_sql = get_printer_sql + "                                           AND MEA.EMPLOY_NO = 'MATPIC1' "
                        get_printer_sql = get_printer_sql + "         WHERE (MEA.AREA_CODE IS NOT NULL) "
                        get_printer_sql = get_printer_sql + "           AND STR.OWNER_CODE = 'T0761970000' "
                        get_printer_sql = get_printer_sql + "           AND STR.WAREHOUSE_CODE = 'PCM' "
                        get_printer_sql = get_printer_sql + "           AND STR.PICKING_LIST_NO = '" & pickinglist_no & "' "
                        get_printer_sql = get_printer_sql + "           AND STR.STOCKOUT_STS IN ('3','4')"
                        get_printer_sql = get_printer_sql + "           AND STR.STOCKOUT_STS IN "
                        get_printer_sql = get_printer_sql + "               (SELECT CD "
                        get_printer_sql = get_printer_sql + "                  FROM PMS_SYS_CODETBL "
                        get_printer_sql = get_printer_sql + "                 WHERE CD_KEY = 'STOCKOUT_STS' "
                        get_printer_sql = get_printer_sql + "                   AND DELETE_FLAG = 'N' "
                        get_printer_sql = get_printer_sql + "                   AND ATTRIBUTE1 LIKE '%PICKING%')) "
                        result_table = cis_db.return_dataset_db(get_printer_sql)
                        old_printer = pd.PrinterSettings.PrinterName
                        For i = 0 To 11
                            If result_table.Rows.Item(0)(i) = "Y" Then
                                print_picking_list(i)
                            End If
                        Next
                        j = 0
                        TextBox1.Enabled = False
                        MsgBox("打印已完成!                " + Chr(13) + Chr(10) + print_txt, MsgBoxStyle.Information)
                        picking_sql = "	SELECT PTSR.INSTRUCTION_NO,	"
                        picking_sql = picking_sql + "	       PTSR.LOCATION_NO,"
                        picking_sql = picking_sql + "	       PTSR.ITEM_CODE,	"
                        picking_sql = picking_sql + "	       PTSR.ITEM_TYPE,	"
                        picking_sql = picking_sql + "	       PTSR.PICK_QTY,	"
                        picking_sql = picking_sql + "	       PTSR.ITEM_DESCRIPTION,"
                        picking_sql = picking_sql + "	       NVL(FUNC_GET_ITEM_PROCESSES(PTSR.OWNER_CODE,	"
                        picking_sql = picking_sql + "	                                   PTSR.WAREHOUSE_CODE,	"
                        picking_sql = picking_sql + "	                                   PTSR.INSTRUCTION_NO,	"
                        picking_sql = picking_sql + "	                                   PTSR.ITEM_CODE),	"
                        picking_sql = picking_sql + "	           'NULL') AS ITEM_PROCESSES,	"
                        picking_sql = picking_sql + "	       FUNC_GET_ITEM_INNER_QTY(PTSR.owner_code,	"
                        picking_sql = picking_sql + "	                               PTSR.item_code,	"
                        picking_sql = picking_sql + "	                               PTSR.item_type,	"
                        picking_sql = picking_sql + "	                               PTSR.vendor_code) as inner_qty,	"
                        picking_sql = picking_sql + "	       trunc(PTSR.PICK_QTY /	"
                        picking_sql = picking_sql + "	             FUNC_GET_ITEM_INNER_QTY(PTSR.owner_code,	"
                        picking_sql = picking_sql + "	                                     PTSR.item_code,	"
                        picking_sql = picking_sql + "	                                     PTSR.item_type,	"
                        picking_sql = picking_sql + "	                                     PTSR.vendor_code)),	"
                        picking_sql = picking_sql + "	       mod(PTSR.PICK_QTY,	"
                        picking_sql = picking_sql + "	           FUNC_GET_ITEM_INNER_QTY(PTSR.owner_code,	"
                        picking_sql = picking_sql + "	                                   PTSR.item_code,	"
                        picking_sql = picking_sql + "	                                   PTSR.item_type,	"
                        picking_sql = picking_sql + "	                                   PTSR.vendor_code)),	"
                        picking_sql = picking_sql + "	       PTSR.reserve_no	"
                        picking_sql = picking_sql + "	  FROM PMS_TRN_STOCKOUT_RESERVE_V PTSR, PMS_MST_EMPLOY_AREA MEA	"
                        picking_sql = picking_sql + "	WHERE PTSR.OWNER_CODE = MEA.OWNER_CODE(+)	"
                        picking_sql = picking_sql + "	   AND PTSR.WAREHOUSE_CODE = MEA.WAREHOUSE_CODE(+)	"
                        picking_sql = picking_sql + "	   AND MEA.AREA_CODE IS NOT NULL	"
                        picking_sql = picking_sql + "	   AND MEA.DELETE_FLAG(+) = 'N'	"
                        picking_sql = picking_sql + "	   AND PTSR.AREA_CODE = MEA.AREA_CODE(+)	"
                        picking_sql = picking_sql + "	   AND (MEA.AREA_CODE IS NOT NULL OR PTSR.LOCATION_NO = 'ZZZZZZZ')	"
                        picking_sql = picking_sql + "	   AND MEA.EMPLOY_NO(+) = '" + user_id + "' "
                        picking_sql = picking_sql + "	   AND PTSR.STOCKOUT_STS IN ('3','4')	"
                        picking_sql = picking_sql + "	   AND EXISTS (SELECT *	"
                        picking_sql = picking_sql + "	          FROM PMS_SYS_PICKING_AREA_HT H	"
                        picking_sql = picking_sql + "	         WHERE H.OWNER_CODE = PTSR.OWNER_CODE	"
                        picking_sql = picking_sql + "	           AND H.WAREHOUSE_CODE = PTSR.WAREHOUSE_CODE	"
                        picking_sql = picking_sql + "	           AND H.HT_EMPLOY_NO = MEA.EMPLOY_NO	"
                        picking_sql = picking_sql + "	           AND INSTR(PTSR.LOCATION_NO, H.LOCATION_NO) > 0)	"
                        picking_sql = picking_sql + "	   AND EXISTS (SELECT *	"
                        picking_sql = picking_sql + "	          FROM PMS_SYS_CODETBL B	"
                        picking_sql = picking_sql + "	         WHERE B.DESCRIPTION LIKE '%Assembly%'	"
                        picking_sql = picking_sql + "	           AND B.CD_KEY = 'PROCESS_CODE'	"
                        picking_sql = picking_sql + "	           AND B.CD = PTSR.PROCESS_CODE)	"
                        picking_sql = picking_sql + "	   AND PTSR.OWNER_CODE = 'T0761970000'	"
                        picking_sql = picking_sql + "	   AND PTSR.WAREHOUSE_CODE = '" + warehouse_code + "' "
                        picking_sql = picking_sql + "	   AND PTSR.INSTRUCTION_NO = '" + TextBox1.Text + "' "
                        picking_sql = picking_sql + "	ORDER BY PTSR.LOCATION_NO, PTSR.INSTRUCTION_NO, PTSR.ITEM_CODE	"
                        cis_table = cis_db.return_dataset_db(picking_sql)
                        If cis_table.Rows.Count > 0 Then
                            change_item_code()
                        Else
                            TextBox1.Enabled = True
                            mo_no = ""
                            TextBox1.Focus()
                            TextBox1.Text = ""
                        End If
                    Else
                        TextBox1.Text = ""
                        TextBox1.Focus()
                    End If
                Else
                    mo_no = ""
                    TextBox1.Focus()
                    TextBox1.Text = ""
                End If
            End If
        End If
        print_mo = False
    End Sub
    Sub print_picking_list(ByVal i As Integer)
        '初始化打印的判断
        Dim tf As Boolean
        tf = False
        If i = 0 Then
            print_txt = "Local print" + Chr(13) + Chr(10)
            'MsgBox("Local print", MsgBoxStyle.Information)
            Report.LoadFromFile("stockoutMonitoringSheet.grf")
            Report.ParameterByName("RP_EMPLOY_NO").AsString = "MATPIC1"
            Report.ParameterByName("RP_OWNER_CODE").AsString = "T0761970000"
            Report.ParameterByName("RP_WAREHOUSE_CODE").AsString = "PCM"
            Report.ParameterByName("RP_NEW_PICKING_LIST_NO").AsString = pickinglist_no
            If SetDefaultSystemPrinter("组装") Then
                Report.Printer.PrinterName = "组装"
                tf = True
            End If
        End If
        If i > 0 Then
            If sts_string = "3" Then
                Report.LoadFromFile("pickingList.grf")
            Else
                Report.LoadFromFile("pickingListRepeart.grf")
            End If
            Report.ParameterByName("RP_EMPLOY_NO").AsString = "MATPIC1"
            Report.ParameterByName("RP_ITEM_TYPE").AsString = ""
            Report.ParameterByName("RP_NEW_PICKING_LIST_NO").AsString = pickinglist_no
            Report.ParameterByName("RP_OWNER_CODE").AsString = "T0761970000"
            Report.ParameterByName("RP_PRINT_ERROR").AsString = ""
            Report.ParameterByName("RP_WAREHOUSE_CODE").AsString = "PCM"
            Select Case i
                Case 1
                    'MsgBox("2f print", MsgBoxStyle.Information)
                    print_txt = print_txt + "2F print" + Chr(13) + Chr(10)
                    Report.ParameterByName("RP_AREA_CODE").AsString = "AX"
                    If SetDefaultSystemPrinter("2F") Then
                        Report.Printer.PrinterName = "2F"
                        tf = True
                    End If
                Case 2
                    'MsgBox("MATGZ print", MsgBoxStyle.Information)
                    print_txt = print_txt + "MATGZ print" + Chr(13) + Chr(10)
                    Report.ParameterByName("RP_AREA_CODE").AsString = "DG"
                    If SetDefaultSystemPrinter("MATGZ") Then
                        Report.Printer.PrinterName = "MATGZ"
                        tf = True
                    End If
                Case 3
                    'MsgBox("2F print", MsgBoxStyle.Information)
                    print_txt = print_txt + "2F print" + Chr(13) + Chr(10)
                    Report.ParameterByName("RP_AREA_CODE").AsString = "F1"
                    If SetDefaultSystemPrinter("2FCOA") Then
                        Report.Printer.PrinterName = "2FCOA"
                        tf = True
                    End If
                Case 4
                    ' MsgBox("FW print", MsgBoxStyle.Information)
                    print_txt = print_txt + "FW print" + Chr(13) + Chr(10)
                    Report.ParameterByName("RP_AREA_CODE").AsString = "FW"
                    If SetDefaultSystemPrinter("FW") Then
                        Report.Printer.PrinterName = "FW"
                        tf = True
                    End If

                'Case 5
                '    'MsgBox("ASM1F print", MsgBoxStyle.Information)
                '    print_txt = print_txt + "ASM1F print" + Chr(13) + Chr(10)
                '    Report.ParameterByName("RP_AREA_CODE").AsString = "ASH"
                '    If SetDefaultSystemPrinter("ASH") Then
                '        Report.Printer.PrinterName = "ASH"
                '        tf = True
                '    End If

                'Case 6
                '    'MsgBox("ASM2F print", MsgBoxStyle.Information)
                '    print_txt = print_txt + "ASM2F print" + Chr(13) + Chr(10)
                '    Report.ParameterByName("RP_AREA_CODE").AsString = "ASA"
                '    If SetDefaultSystemPrinter("ASM2F") Then
                '        Report.Printer.PrinterName = "ASM2F"
                '        tf = True
                '    End If
                Case 5
                    'MsgBox("MATAL print", MsgBoxStyle.Information)
                    print_txt = print_txt + "MATAL print" + Chr(13) + Chr(10)
                    Report.ParameterByName("RP_AREA_CODE").AsString = "AL"
                    If SetDefaultSystemPrinter("MATAL") Then
                        Report.Printer.PrinterName = "MATAL"
                        tf = True
                    End If
                Case 6
                    'MsgBox("2FALE print", MsgBoxStyle.Information)
                    print_txt = print_txt + "2FALE print" + Chr(13) + Chr(10)
                    Report.ParameterByName("RP_AREA_CODE").AsString = "ALE"
                    If SetDefaultSystemPrinter("2FALE") Then
                        Report.Printer.PrinterName = "2FALE"
                        tf = True
                    End If
                'Case 7
                '    'MsgBox("MATMF print", MsgBoxStyle.Information)
                '    print_txt = print_txt + "MATMF print" + Chr(13) + Chr(10)
                '    Report.ParameterByName("RP_AREA_CODE").AsString = "MF"
                '    If SetDefaultSystemPrinter("MATMF") Then
                '        Report.Printer.PrinterName = "MATMF"
                '        tf = True
                '    End If
                'Case 10
                '    'MsgBox("ASM1F print", MsgBoxStyle.Information)
                '    print_txt = print_txt + "MATMQ print" + Chr(13) + Chr(10)
                '    Report.ParameterByName("RP_AREA_CODE").AsString = "MQ"
                '    If SetDefaultSystemPrinter("MATMQ") Then
                '        Report.Printer.PrinterName = "MATMQ"
                '        tf = True
                '    End If
                'Case 8
                '    'MsgBox("MATMD print", MsgBoxStyle.Information)
                '    print_txt = print_txt + "MATMD print" + Chr(13) + Chr(10)
                '    Report.ParameterByName("RP_AREA_CODE").AsString = "MD"
                '    If SetDefaultSystemPrinter("MATMD") Then
                '        Report.Printer.PrinterName = "MATMD"
                '        tf = True
                '    End If
                Case 7
                    print_txt = print_txt + "MATMQ print" + Chr(13) + Chr(10)
                    Report.ParameterByName("RP_AREA_CODE").AsString = "MQ"
                    If SetDefaultSystemPrinter("MATMQ") Then
                        Report.Printer.PrinterName = "MATMQ"
                        tf = True
                    End If
                Case 8
                    'MsgBox("MATMF label print", MsgBoxStyle.Information)
                    print_txt = print_txt + "MATMF label print" + Chr(13) + Chr(10)
                    Report.LoadFromFile("stockoutGCodeLabel.grf")
                    Report.ParameterByName("RP_EMPLOY_NO").AsString = "MATPIC1"
                    Report.ParameterByName("RP_OWNER_CODE").AsString = "T0761970000"
                    Report.ParameterByName("RP_WAREHOUSE_CODE").AsString = "PCM"
                    Report.ParameterByName("RP_NEW_PICKING_LIST_NO").AsString = pickinglist_no
                    Report.ParameterByName("RP_PRINT_ERROR").AsString = ""
                    Report.ParameterByName("RP_AREA_CODE").AsString = "MF"
                    If SetDefaultSystemPrinter("MATMF_452") Then
                        Report.Printer.PrinterName = "MATMF_452"
                        tf = True
                    End If
                Case 9
                    'MsgBox("MATMD label print", MsgBoxStyle.Information)
                    print_txt = print_txt + "MATMD label print" + Chr(13) + Chr(10)
                    Report.LoadFromFile("stockoutGCodeLabel.grf")
                    Report.ParameterByName("RP_EMPLOY_NO").AsString = "MATPIC1"
                    Report.ParameterByName("RP_OWNER_CODE").AsString = "T0761970000"
                    Report.ParameterByName("RP_WAREHOUSE_CODE").AsString = "PCM"
                    Report.ParameterByName("RP_NEW_PICKING_LIST_NO").AsString = pickinglist_no
                    Report.ParameterByName("RP_PRINT_ERROR").AsString = ""
                    Report.ParameterByName("RP_AREA_CODE").AsString = "MD"
                    If SetDefaultSystemPrinter("MATMD_452") Then
                        Report.Printer.PrinterName = "MATMD_452"
                        tf = True
                    End If
                    '----20170818增加EXP配料标签打印 START
                Case 10
                    'MsgBox("MATMD label print", MsgBoxStyle.Information)
                    print_txt = print_txt + "MATFW label print" + Chr(13) + Chr(10)
                    Report.LoadFromFile("stockoutGCodeLabel.grf")
                    Report.ParameterByName("RP_EMPLOY_NO").AsString = "MATPIC1"
                    Report.ParameterByName("RP_OWNER_CODE").AsString = "T0761970000"
                    Report.ParameterByName("RP_WAREHOUSE_CODE").AsString = "PCM"
                    Report.ParameterByName("RP_NEW_PICKING_LIST_NO").AsString = pickinglist_no
                    Report.ParameterByName("RP_PRINT_ERROR").AsString = ""
                    Report.ParameterByName("RP_AREA_CODE").AsString = "FW"
                    If SetDefaultSystemPrinter("MATFW_452") Then
                        Report.Printer.PrinterName = "MATFW_452"
                        tf = True
                    End If
                    '----20170818增加EXP配料标签打印 START
                Case Else
                    'MsgBox("label print", MsgBoxStyle.Information)
                    print_txt = print_txt + "label print" + Chr(13) + Chr(10)
                    Report.LoadFromFile("stockoutGCodeLabel.grf")
                    Report.ParameterByName("RP_AREA_CODE").AsString = "**"
                    Report.ParameterByName("RP_EMPLOY_NO").AsString = "MATPIC1"
                    Report.ParameterByName("RP_OWNER_CODE").AsString = "T0761970000"
                    Report.ParameterByName("RP_WAREHOUSE_CODE").AsString = "PCM"
                    Report.ParameterByName("RP_NEW_PICKING_LIST_NO").AsString = pickinglist_no
                    Report.ParameterByName("RP_PRINT_ERROR").AsString = ""
                    If SetDefaultSystemPrinter("TEC B-452") Then
                        Report.Printer.PrinterName = "TEC B-452"
                        tf = True
                    End If
            End Select
        End If
            '当前PC设定的打印机符合系统要求,选择打印
            If tf = True Then
                Report.Print(False)
            End If
            SetDefaultSystemPrinter(old_printer)
            'Report.Clear()
    End Sub

    Sub change_item_code()
        Dim i As Integer
        If j < cis_table.Rows.Count Then
            TextBox5.Text = (j + 1).ToString + "/" + cis_table.Rows.Count.ToString
            TextBox4.Text = cis_table.Rows.Item(j)(2)
            item_code = cis_table.Rows.Item(j)(2)
            qty = cis_table.Rows.Item(j)(4)
            Label1.Text = cis_table.Rows.Item(j)(1) '库位
            Label2.Text = cis_table.Rows.Item(j)(5) '品名
            Label10.Text = cis_table.Rows.Item(j)(4) 'qty
            Label16.Text = cis_table.Rows.Item(j)(6) '工序
            Label9.Text = cis_table.Rows.Item(j)(7) '最小包装
            Label11.Text = cis_table.Rows.Item(j)(8) '整数
            Label20.Text = cis_table.Rows.Item(j)(9) '尾数
            Label24.Text = cis_table.Rows.Item(j)(10) 'Reserve_no
            Label25.Text = cis_table.Rows.Item(j)(3) 'item_type 
            Label26.Text = cis_db.return_value_integer("SELECT SUM(T.FREE_QTY) FROM PMS_TRN_INVENTORY_V T WHERE T.ITEM_CODE='" & TextBox4.Text & "' AND T.ITEM_TYPE='" & Label25.Text & "' AND T.INV_STS='FRE' ").ToString + "PCS"
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox8.Text = ""
            TextBox6.Enabled = True
            TextBox7.Enabled = True
            TextBox8.Enabled = True
            PictureBox1.ImageLocation = "Img\" + cis_table.Rows.Item(j)(2) + ".jpg"
            Me.Show()
            TextBox6.Focus()
            tmpStr = "配料库位是"
            MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
            For i = 1 To Label1.Text.Length
                tmpStr = Mid(Label1.Text, i, 1)
                MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
            Next
        Else
            If j > 0 Then
                tmpStr = "此MO已配料结束"
                MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                Frmprogress.waitstart()
                cis_db.exec_procedure_ht_complete(Label24.Text, TextBox1.Text, TextBox4.Text, TextBox7.Text, TextBox8.Text, Label10.Text)
                Frmprogress.waitend()
                tmpStr = "本次配料总花费了" & DateDiff("n", start_time, Now.ToString) & "分钟"
                MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                normal_sts()
            Else
                normal_sts()
            End If
        End If
    End Sub

    Private Sub TextBox6_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox6.KeyDown
        '部件码输入
        Dim check_label_type As String
        Dim qa_txt As String
        If e.KeyCode = Keys.Enter Then
            TextBox6.Text = TextBox6.Text.ToUpper
            '判断部件码是否录错
            If TextBox6.Text = TextBox4.Text Or (eiaj(TextBox6.Text, "") = TextBox4.Text And Mid(TextBox6.Text, 1, 3) = "3N1") Then
                'EIAJ条码判断
                If Mid(TextBox6.Text, 1, 3) = "3N1" Then
                    TextBox6.Text = eiaj(TextBox6.Text, "")
                End If
                check_label_type = "SELECT NVL(COUNT(*),0) FROM PMS_MST_ITEM_CUSTOMER C WHERE C.OWNER_CODE='T0761970000' AND C.ITEM_CODE='" & TextBox6.Text & "' AND C.ITEM_TYPE='" & Label25.Text & "' AND C.LABEL_TYPE='NML'"
                qa_txt = "SELECT NVL(COUNT(*),0) FROM PMS_MST_ITEM_CUSTOMER C WHERE C.OWNER_CODE='T0761970000' AND C.ITEM_CODE='" & TextBox6.Text & "' AND C.ITEM_TYPE='" & Label25.Text & "' AND C.REMARKS IS NOT NULL"
                '序列号管理品和普通部品区分
                If cis_db.return_value_integer(check_label_type) > 0 Then
                    '异常情况MISS判断
                    If cis_db.return_value_integer(qa_txt) > 0 Then
                        tmpStr = "上期发现 Picking miss" + cis_db.return_value_integer("SELECT TO_NUMBER(C.REMARKS) FROM PMS_MST_ITEM_CUSTOMER C WHERE C.OWNER_CODE='T0761970000' AND C.ITEM_CODE='" & TextBox6.Text & "' AND C.ITEM_TYPE='" & Label25.Text & "' AND C.REMARKS IS NOT NULL").ToString + "期请注意"
                        MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                        Panel12.BackColor = Color.Red
                        TextBox6.Enabled = False
                        Me.Show()
                        TextBox7.Focus()
                    Else
                        tmpStr = "最小包装是" + Label9.Text + "请注意"
                        MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                        TextBox6.Enabled = False
                        Me.Show()
                        TextBox7.Focus()
                    End If

                Else
                    TextBox6.Enabled = False
                    TextBox7.Enabled = False
                    TextBox8.Enabled = False
                    j = j + 1
                    tmpStr = "拣配完成,按确定进行下一个部件"
                    MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                    Frmmin.ShowDialog()
                    cis_db.exec_procedure_ht_ins(Label24.Text, TextBox1.Text, TextBox4.Text, "", "", Label10.Text)
                    change_item_code()
                End If
            Else
                tmpStr = "你配错了!"
                MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                TextBox6.Text = ""
                TextBox6.Focus()
            End If
        End If
    End Sub

    Private Sub TextBox7_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox7.KeyDown
        Dim request_qty As Integer
        request_qty = Label11.Text
        '供应商代码输入
        If e.KeyCode = Keys.Enter Then
            TextBox7.Text = TextBox7.Text.ToUpper
            three_code = TextBox7.Text
            If TextBox6.Text <> TextBox7.Text And (Len(Trim(TextBox7.Text)) = 6 Or Len(Trim(TextBox7.Text)) = 7 Or Len(Trim(TextBox7.Text)) = 10 Or Len(Trim(TextBox7.Text)) = 11 Or Mid(Trim(TextBox7.Text), 1, 3) = "3N2") Then
                If Mid(Trim(TextBox7.Text), 1, 3) = "3N2" Then
                    TextBox7.Text = eiaj(Trim(TextBox7.Text), "vendor").ToString
                    '针对一种同一部品存在两种供应商包装
                    If Label9.Text = "1" Then
                        Label11.Text = cis_db.return_value_integer("SELECT TRUNC(" & Label11.Text & "/NVL(SUM(S.INNER_QTY),1)) FROM PMS_MST_ITEM_CUSTOMER S WHERE S.ITEM_CODE='" & TextBox6.Text & "' AND S.ITEM_TYPE='V' AND S.CUSTOMER_CODE='" & TextBox7.Text & "' AND DELETE_FLAG = 'N'")
                        Label20.Text = cis_db.return_value_integer("SELECT MOD(" & Label11.Text & ",NVL(SUM(S.INNER_QTY),1)) FROM PMS_MST_ITEM_CUSTOMER S WHERE S.ITEM_CODE='" & TextBox6.Text & "' AND S.ITEM_TYPE='V' AND S.CUSTOMER_CODE='" & TextBox7.Text & "' AND DELETE_FLAG = 'N'")
                        tmpStr = "拣数量已经更新,请注意"
                        MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                    End If
                    TextBox8.Text = eiaj(Trim(three_code), "lot").ToString
                    Frmmin.ShowDialog()
                    cis_db.exec_procedure_lot_ins(Label24.Text, TextBox1.Text, TextBox4.Text, TextBox7.Text, TextBox8.Text, Label10.Text)
                    cis_db.exec_procedure_ht_ins(Label24.Text, TextBox1.Text, TextBox4.Text, TextBox7.Text, TextBox8.Text, Label10.Text)
                    If is_rescan = "N" Then
                        j = j + 1
                        tmpStr = "拣配完成,按确定进行下一个部件"
                        MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                        change_item_code()
                    Else
                        TextBox8.Text = ""
                        Me.Show()
                        TextBox8.Enabled = True
                        TextBox8.Focus()
                    End If
                Else
                    If Label9.Text = "1" Then
                        Label11.Text = cis_db.return_value_integer("SELECT TRUNC(" & request_qty & "/NVL(SUM(S.INNER_QTY),1)) FROM PMS_MST_ITEM_CUSTOMER S WHERE S.ITEM_CODE='" & TextBox6.Text & "' AND S.ITEM_TYPE='V' AND S.CUSTOMER_CODE='" & TextBox7.Text & "' AND DELETE_FLAG = 'N'")
                        Label20.Text = cis_db.return_value_integer("SELECT MOD(" & request_qty & ",NVL(SUM(S.INNER_QTY),1)) FROM PMS_MST_ITEM_CUSTOMER S WHERE S.ITEM_CODE='" & TextBox6.Text & "' AND S.ITEM_TYPE='V' AND S.CUSTOMER_CODE='" & TextBox7.Text & "' AND DELETE_FLAG = 'N'")
                        tmpStr = "拣数量已经更新,请注意"
                        MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                    End If
                    TextBox7.Enabled = False
                    Me.Show()
                    TextBox8.Focus()
                End If
            Else
                tmpStr = "再确认一下"
                MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                TextBox7.Text = ""
                Me.Show()
                TextBox7.Focus()
            End If
        End If
    End Sub

    Private Sub TextBox8_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox8.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox8.Text = TextBox8.Text.ToUpper
            If (TextBox8.Text <> TextBox7.Text And TextBox8.Text <> TextBox6.Text) Or (Mid(Trim(TextBox8.Text), 1, 3) = "3N2") Then
                If Mid(Trim(TextBox7.Text), 1, 3) = "3N2" Then
                    TextBox8.Text = eiaj(Trim(TextBox8.Text), "lot").ToString
                End If
                TextBox8.Enabled = False
                Frmmin.ShowDialog()
                cis_db.exec_procedure_lot_ins(Label24.Text, TextBox1.Text, TextBox4.Text, TextBox7.Text, TextBox8.Text, Label10.Text)
                cis_db.exec_procedure_ht_ins(Label24.Text, TextBox1.Text, TextBox4.Text, TextBox7.Text, TextBox8.Text, Label10.Text)
                If is_rescan = "N" Then
                    j = j + 1
                    change_item_code()
                    tmpStr = "拣配完成,按确定进行下一个部件"
                    MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                    Panel12.BackColor = Color.Yellow
                Else
                    TextBox8.Text = ""
                    Me.Show()
                    TextBox8.Enabled = True
                    TextBox8.Focus()
                End If
            Else
                tmpStr = "再确认一下"
                MyVoice.Speak(tmpStr, SpeechVoiceSpeakFlags.SVSFlagsAsync)
                TextBox8.Text = ""
                Me.Show()
                TextBox8.Focus()
            End If
            End If
    End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button14.Click
        normal_sts()
    End Sub

    Private Sub Frmtable_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'X = Me.Width
        'Y = Me.Height
        'setTag(Me)
        Me.Anchor = AnchorStyles.None
        PictureBox1.Image = Nothing

    End Sub

    Public Function eiaj(ByVal eiaj_string As String, ByVal string_type As String) As String
        Dim str As String
        Dim int As Integer
        Dim times As Integer
        str = ""
        times = 0
        If Mid(eiaj_string, 1, 3) = "3N1" Then
            str = Mid(eiaj_string, 4, 12)
        End If
        If Mid(eiaj_string, 1, 3) = "3N2" Then
            For int = 4 To Len(eiaj_string)
                If Mid(eiaj_string, int, 1) = " " Then
                    times = times + 1
                End If
                If times = 1 And Mid(eiaj_string, int, 1) <> " " And string_type = "lot" Then
                    str = str + Mid(eiaj_string, int, 1)
                End If
                If times = 2 And Mid(eiaj_string, int, 1) <> " " And string_type = "vendor" Then
                    str = str + Mid(eiaj_string, int, 1)
                End If
            Next
        End If
        Return str
    End Function

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click

    End Sub

    Private Function SetDefaultSystemPrinter(ByVal strPrinterName As String) As Boolean

        Dim strOldPrinter As String
        Dim WshNetwork As Object
        Dim pd As New Printing.PrintDocument

        Try
            strOldPrinter = pd.PrinterSettings.PrinterName
            WshNetwork = Microsoft.VisualBasic.CreateObject("WScript.Network")
            WshNetwork.SetDefaultPrinter(strPrinterName)
            pd.PrinterSettings.PrinterName = strPrinterName
            If pd.PrinterSettings.IsValid Then
                Return True
            Else
                WshNetwork.SetDefaultPrinter(strOldPrinter)
                MsgBox("这个区域打印机不存在", MsgBoxStyle.Information)
                Return False
            End If
        Catch exptd As Exception
            WshNetwork.SetDefaultPrinter(strOldPrinter)
            Return False
        Finally
            WshNetwork = Nothing
            pd = Nothing
        End Try

    End Function

    Private Sub TextBox1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TextBox1.MouseDoubleClick
        Dim frmnew As New Frmmolst
        frmnew.ShowDialog()
        TextBox1.Focus()
        If mo_no <> "" Then
            SendKeys.Send(mo_no)
            SendKeys.Send("{ENTER}")
        End If
    End Sub

    'Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
    '    If login_flg = "Yes" Then
    '        FrmInventory.ShowDialog()
    '    Else
    '        MsgBox("请登录")
    '    End If
    'End Sub




    'Private Sub Frmtable_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
    '    '得到现在的窗体的大小，然后根据原始大小计算缩放比例
    '    Dim newx As Single = Me.Width / X
    '    Dim newy As Single = Me.Height / Y
    '    setControls(newx, newy, Me)
    'End Sub

    'Private Sub setTag(ByVal obj As Object)
    '    For Each con As Control In obj.Controls
    '        con.Tag = con.Width & ":" & con.Height & ":" & con.Left & ":" & con.Top & ":" & con.Font.Size
    '        '如果是容器控件，则递归继续记录
    '        If con.Controls.Count > 0 Then
    '            setTag(con)
    '        End If
    '    Next
    'End Sub
    '递归重新设定控件的大小和位置

    'Private Sub SetControls(ByVal newx As Single, ByVal newy As Single, ByVal obj As Object)
    '    For Each con As Control In obj.Controls
    '        con.AutoSize = False
    '        Dim mytag() As String = con.Tag.ToString.Split(":")
    '        con.Width = mytag(0) * newx
    '        con.Height = mytag(1) * newy
    '        con.Left = mytag(2) * newx
    '        con.Top = mytag(3) * newy
    '        '计算字体的缩放比例，缩放字体
    '        Dim currentSize As Single = newy * mytag(4)
    '        con.Font = New Font(con.Font.Name, currentSize, con.Font.Style, con.Font.Unit)
    '        '如果是容器控件，则递归继续缩放
    '        If con.Controls.Count > 0 Then
    '            SetControls(newx, newy, con)
    '        End If
    '    Next
    'End Sub
End Class