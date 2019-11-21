Imports System.Data.OleDb
Imports System.ComponentModel
Imports System.IO
Imports Microsoft
Imports system.xml

Public Class cis_db
    Dim myreader As oledbdatareader
    Dim myconnection As New OleDbConnection("provider=msdaora;data source=cis;password=pms;user id=pmstlgh")
    Dim adapter As New oledbdataadapter
    Dim table As DataTable

    Public Function return_dataset_db(ByVal sql_string As String)
        Try
            Dim MyCommand As New OleDbCommand(sql_string, myconnection)
            myconnection.Open()
            adapter.SelectCommand = MyCommand
            table = New DataTable
            table.Locale = System.Globalization.CultureInfo.InvariantCulture
            adapter.Fill(table)
            myconnection.Close()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information)
        End Try
        Return table
    End Function

    Public Sub fill_datagridview(ByVal sql As String, ByVal now_table As DataGridView)
        Dim mycommand As New OleDbCommand(sql, myconnection)
        Try
            myconnection.Open()
            Adapter.SelectCommand = mycommand
            Table = New DataTable
            Table.Locale = System.Globalization.CultureInfo.InvariantCulture
            Adapter.Fill(Table)
            now_table.DataSource = Table
        Catch ex As Exception
        End Try
        myconnection.Close()
    End Sub


    Public Sub fill_combobox(ByVal sql_string As String, ByVal cbbox As ComboBox, ByVal displayname As String)
        Try
            Dim MyCommand As New OleDbCommand(sql_string, myconnection)
            myconnection.Open()
            adapter.SelectCommand = MyCommand
            table = New DataTable
            table.Locale = System.Globalization.CultureInfo.InvariantCulture
            adapter.Fill(table)
            cbbox.DataSource = table
            cbbox.DisplayMember = displayname
            Me.myconnection.Close()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information)
        End Try
    End Sub

    Public Function exec_procedure_lot_ins(ByVal in_reserve_no As String, ByVal in_instruction_no As String, ByVal in_item_code As String, ByVal in_vendor_code As String, ByVal in_lot_no As String, ByVal in_qty As String) As String
        Dim myCommand As New OleDbCommand("PACK_HT_INS.PROC_TRN_STOCKOUT_LOT_HT_INS", myconnection)
        myconnection.Open()
        With myCommand
            .CommandType = CommandType.StoredProcedure
            .Parameters.Add("in_ip_address", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_ip_address").Value = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName).AddressList.GetValue(0).ToString()
            .Parameters.Add("in_reserve_no", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_reserve_no").Value = in_reserve_no
            .Parameters.Add("in_instruction_no", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_instruction_no").Value = in_instruction_no
            .Parameters.Add("in_item_code", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_item_code").Value = in_item_code
            .Parameters.Add("in_vendor_code", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_vendor_code").Value = in_vendor_code
            .Parameters.Add("in_lot_no", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_lot_no").Value = in_lot_no
            .Parameters.Add("in_qty", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_qty").Value = CInt(in_qty)
            .Parameters.Add("in_pid", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_pid").Value = "PMSPDA"
            .Parameters.Add("o_sts", OleDbType.VarChar, 3).Direction = ParameterDirection.Output
            .Parameters.Add("o_msg", OleDbType.VarChar, 1000).Direction = ParameterDirection.Output
            Try
                myCommand.ExecuteReader()
            Catch ex As Exception
                MsgBox(ex.ToString())
                Me.myconnection.Close()
            End Try
        End With
        Me.myconnection.Close()
        If myCommand.Parameters("o_sts").Value = "-1" Then
            MsgBox(myCommand.Parameters("o_msg").Value)
        End If
        Return myCommand.Parameters("o_sts").Value
    End Function

    Public Function exec_procedure_ht_ins(ByVal in_reserve_no As String, ByVal in_instruction_no As String, ByVal in_item_code As String, ByVal in_vendor_code As String, ByVal in_lot_no As String, ByVal in_qty As String) As String
        Dim myCommand As New OleDbCommand("PACK_HT_INS.PROC_TRN_STOCKOUT_PICK_HT_INS", myconnection)
         myconnection.Open()
        With myCommand
            .CommandType = CommandType.StoredProcedure
            .Parameters.Add("in_ip_address", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_ip_address").Value = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName).AddressList.GetValue(0).ToString
            .Parameters.Add("in_reserve_no", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_reserve_no").Value = in_reserve_no
            .Parameters.Add("in_pid", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_pid").Value = "PMSPDA"
            .Parameters.Add("in_qty", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_qty").Value = CInt(in_qty)
            .Parameters.Add("in_ht_sts", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_ht_sts").Value = "1"
            .Parameters.Add("o_sts", OleDbType.VarChar, 3).Direction = ParameterDirection.Output
            .Parameters.Add("o_msg", OleDbType.VarChar, 1000).Direction = ParameterDirection.Output
            Try
                myCommand.ExecuteReader()
            Catch ex As Exception
                MsgBox(ex.ToString())
                Me.myconnection.Close()
            End Try
        End With
        Me.myconnection.Close()
        If myCommand.Parameters("o_sts").Value = "-1" Then
            MsgBox(myCommand.Parameters("o_msg").Value)
        End If
        Return myCommand.Parameters("o_sts").Value
    End Function

    Public Function exec_procedure_ht_complete(ByVal in_reserve_no As String, ByVal in_instruction_no As String, ByVal in_item_code As String, ByVal in_vendor_code As String, ByVal in_lot_no As String, ByVal in_qty As String) As String
        Dim myCommand As New OleDbCommand("PROC_HT_RESULT_COMPLETE", myconnection)
        myconnection.Open()
        With myCommand
            .CommandType = CommandType.StoredProcedure
            .Parameters.Add("in_ip_address", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("in_ip_address").Value = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName).AddressList.GetValue(0).ToString
            .Parameters.Add("i_instruction", OleDbType.VarChar, 50).Direction = ParameterDirection.Input
            .Parameters("i_instruction").Value = in_instruction_no
            .Parameters.Add("o_sts", OleDbType.VarChar, 3).Direction = ParameterDirection.Output
            .Parameters.Add("o_msg", OleDbType.VarChar, 1000).Direction = ParameterDirection.Output
            Try
                myCommand.ExecuteReader()
            Catch ex As Exception
                MsgBox(ex.ToString())
                Me.myconnection.Close()
            End Try
        End With
        Me.myconnection.Close()
        If myCommand.Parameters("o_sts").Value = "-1" Then
            MsgBox(myCommand.Parameters("o_msg").Value)
        End If
        Return myCommand.Parameters("o_sts").Value
    End Function

    Public Function exec_procedure_update_print_sts(ByVal i_instruction_no As String) As String
        Dim myCommand As New OleDbCommand("PROC_HT_PRINT_UPD", myconnection)
        myconnection.Open()
        With myCommand
            .CommandType = CommandType.StoredProcedure
            .Parameters.Add("i_instruction", OleDbType.VarChar, 100).Direction = ParameterDirection.Input
            .Parameters("i_instruction").Value = i_instruction_no
            .Parameters.Add("i_employ_no", OleDbType.VarChar, 100).Direction = ParameterDirection.Input
            .Parameters("i_employ_no").Value = "MATPIC1"
            .Parameters.Add("o_picking_list_no", OleDbType.VarChar, 60).Direction = ParameterDirection.Output
            .Parameters.Add("o_sts", OleDbType.VarChar, 3).Direction = ParameterDirection.Output
            .Parameters.Add("o_msg", OleDbType.VarChar, 1000).Direction = ParameterDirection.Output
            Try
                Me.myreader = myCommand.ExecuteReader
                'myCommand.ExecuteReader()
            Catch ex As Exception
                MsgBox(ex.ToString())
                Me.myconnection.Close()
            End Try
        End With
        Me.myconnection.Close()
        If myCommand.Parameters("o_sts").Value = "-1" Then
            MsgBox(myCommand.Parameters("o_msg").Value)
        End If
        If IsDBNull(myCommand.Parameters("o_picking_list_no").Value) = True Then
            Return " "
        Else
            Return myCommand.Parameters("o_picking_list_no").Value
        End If
    End Function


    Sub fill_treeview(ByVal treeviewname As TreeView, ByVal treeclass As Integer, ByVal sql As String)
        Try
            Dim MyCommand As New OleDbCommand(sql, myconnection)
            Me.myconnection.Open()
            Me.myreader = MyCommand.ExecuteReader
            While Me.myreader.Read()
                treeviewname.Nodes(0).Nodes.Add(Me.myreader.Item(0))
            End While
            Me.myconnection.Close()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information)
        End Try
    End Sub

    '按条件取出数值的值
    Public Function return_value_integer(ByVal sql_string As String) As Integer
        Dim value As Integer
        value = 0
        Dim MyCommand As New OleDbCommand(sql_string, myconnection)
        myconnection.Open()
        MyCommand.CommandText = sql_string
        MyCommand.Connection = myconnection
        myreader = MyCommand.ExecuteReader()
        If myreader.Read() Then
            value = myreader.Item(0)
        End If
        myconnection.Close()
        Return value
    End Function

    Sub upd_db(ByVal sql As String)
        Try
            Dim mycommand As New OleDbCommand(sql, myconnection)
            myconnection.Open()
            Me.myreader = mycommand.ExecuteReader
            Me.myconnection.Close()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information)
        End Try
    End Sub

End Class
