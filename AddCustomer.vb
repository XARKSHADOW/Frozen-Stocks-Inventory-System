Imports System.Collections.ObjectModel
Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class AddCustomer
    Private con As MySqlConnection
    Dim adp As MySqlDataAdapter

    Private Sub AddCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")

        ' con.Open()'
        '  Dim cmd = New MySqlCommand("SELECT (First_Name, Last_Name, Contact, Address, Emergency_Contact, Storge_Address, Perservation_Type, Pick_UpDate FROM add_customer", con)'
        ' rdr = cmd.ExecuteReader()'
        ' While rdr.Read()

        '  End While '

    End Sub

    Private Sub lblDashBoard_Click(sender As Object, e As EventArgs) Handles lblDashBoard.Click
        Threading.Thread.Sleep(1500)
        Beep()
        Me.Hide()
        DashBoard.Show()
        ListView1.Items.Clear()


    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim query As String = "SELECT ID,   First_Name, Last_Name, Contact, Address, Emergency_contact, Storage_Address, Item_Type, Quantity, Date_Received,Pick_UpDate,Price FROM add_customer"
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")
        Dim command As New MySqlCommand(query, con)
        Dim adapter As New MySqlDataAdapter(command)
        Dim dataTable As New DataTable()

        adapter.Fill(dataTable)

        ListView1.Items.Clear()
        For Each row As DataRow In dataTable.Rows
            Dim listViewItem As New ListViewItem(row("ID").ToString())
            listViewItem.SubItems.Add(row("first_name").ToString())
            listViewItem.SubItems.Add(row("last_name").ToString())
            listViewItem.SubItems.Add(row("contact").ToString())
            listViewItem.SubItems.Add(row("address").ToString())
            listViewItem.SubItems.Add(row("emergency_contact").ToString())
            listViewItem.SubItems.Add(row("Storage_address").ToString())
            listViewItem.SubItems.Add(row("Item_Type").ToString())
            listViewItem.SubItems.Add(row("Quantity").ToString())
            listViewItem.SubItems.Add(row("Date_received").ToString())
            listViewItem.SubItems.Add(row("Pick_UpDate").ToString())
            listViewItem.SubItems.Add(row("Price").ToString())

            ListView1.Items.Add(listViewItem)


        Next

        con.Close()

    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs)

        Dim searchKeyword As String = txtSearch.Text

        ' Clear the ListView before performing the search'
        ListView1.Items.Clear()

        ' Connect to your database'
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")
        Dim cmd As New MySqlCommand("SELECT * FROM add_Customer WHERE Id LIKE '%" & searchKeyword & "%'", con)

        ' Open the connection and execute the command'
        con.Open()
        Dim reader As MySqlDataReader = cmd.ExecuteReader()
        txtSearch.Clear()

        ' Loop through the results'
        While reader.Read()
            Dim item As New ListViewItem(reader("Id").ToString())
            item.SubItems.Add(reader("First_Name").ToString())
            ' Add more columns if needed'
            ListView1.Items.Add(item)
        End While



        ' Close the connection'
        txtSearch.Clear()
        con.Close()

    End Sub

    Private Sub btnSearchCtm_Click(sender As Object, e As EventArgs) Handles btnSearchCtm.Click

        Dim searchKeyword As String = txtSearch.Text
        Try

            ' Connect to your database
            Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food';Allow Zero Datetime=True")
            con.Open()
            ' Create a SQL command to select the customer's information
            Dim cmd As New MySqlCommand("SELECT * FROM add_Customer WHERE id LIKE '%' + @searchKeyword + '%'", con)
            cmd.Parameters.AddWithValue("@searchKeyword", searchKeyword)

            ' Execute the command and retrieve the data
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            ' Clear the existing items in the ListView
            ListView1.Items.Clear()

            ' Loop through the result set and add each row to the ListView
            While reader.Read()
                Dim item As New ListViewItem(reader("Id").ToString())
                item.SubItems.Add(reader("First_Name").ToString())
                item.SubItems.Add(reader("Last_Name").ToString())
                item.SubItems.Add(reader("contact").ToString())
                item.SubItems.Add(reader("Address").ToString())
                item.SubItems.Add(reader("Emergency_Contact").ToString())
                item.SubItems.Add(reader("Storage_Address").ToString())
                item.SubItems.Add(reader("Item_Type").ToString())
                item.SubItems.Add(reader("Quantity").ToString())
                item.SubItems.Add(reader("Date_Received").ToString())
                item.SubItems.Add(reader("Pick_UpDate").ToString()) '
                item.SubItems.Add(reader("Price").ToString())
                ' Add other subitems if needed

                ListView1.Items.Add(item)
                txtSearch.Clear()
            End While

            If ListView1.Items.Count = 0 Then
                txtSearch.Clear()
                MessageBox.Show("Key Not Found ")
            End If
        Catch ex As Exception
            MessageBox.Show("Error Occurred")
            con.Close()
        End Try

    End Sub

    Private Sub btnFstocks_Click(sender As Object, e As EventArgs) Handles btnFstocks.Click
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")
        con.Open()
        Dim cmd As New MySqlCommand("SELECT * FROM add_Customer WHERE Item_Type = 'Frozen Stocks'", con)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()
        ListView1.Items.Clear()
        If reader.HasRows Then
            While reader.Read()
                Dim item As New ListViewItem(reader("id").ToString())
                item.SubItems.Add(reader("First_name").ToString())
                item.SubItems.Add(reader("Last_name").ToString())
                item.SubItems.Add(reader("Contact").ToString())
                item.SubItems.Add(reader("Address").ToString())
                item.SubItems.Add(reader("Emergency_Contact").ToString())
                item.SubItems.Add(reader("Storage_Address").ToString())
                item.SubItems.Add(reader("Item_Type").ToString())
                item.SubItems.Add(reader("Quantity").ToString())
                item.SubItems.Add(reader("Date_Received").ToString())
                item.SubItems.Add(reader("Pick_UpDate").ToString())
                item.SubItems.Add(reader("Price").ToString())
                ListView1.Items.Add(item)
            End While
        Else
            Beep()
            MsgBox("NO DATA FOUND!!!")
        End If
        con.Close()
    End Sub

    Private Sub btnSeafood_Click(sender As Object, e As EventArgs) Handles btnSeafood.Click
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'; Allow Zero Datetime=True")
        con.Open()
        Dim cmd As New MySqlCommand("SELECT * FROM add_Customer WHERE Item_Type = 'Sea Food'", con)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()
        ListView1.Items.Clear()
        If reader.HasRows Then
            While reader.Read()
                Dim item As New ListViewItem(reader("id").ToString())
                item.SubItems.Add(reader("First_name").ToString())
                item.SubItems.Add(reader("Last_name").ToString())
                item.SubItems.Add(reader("Contact").ToString())
                item.SubItems.Add(reader("Address").ToString())
                item.SubItems.Add(reader("Emergency_Contact").ToString())
                item.SubItems.Add(reader("Storge_Address").ToString())
                item.SubItems.Add(reader("Item_Type").ToString())
                item.SubItems.Add(reader("Quantity").ToString())
                item.SubItems.Add(reader("Date_Received").ToString())
                item.SubItems.Add(reader("Pick_UpDate").ToString())
                item.SubItems.Add(reader("Price").ToString())
                ListView1.Items.Add(item)
            End While
        Else
            Beep()
            MsgBox("NO DATA FOUND!!!" )
        End If


        con.Close()
    End Sub

    Private Sub btnFruits_Click(sender As Object, e As EventArgs) Handles btnFruits.Click
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'; Allow Zero Datetime=True")
        con.Open()
        Dim cmd As New MySqlCommand("SELECT * FROM add_Customer WHERE Item_Type = 'Fruits'", con)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()
        ListView1.Items.Clear()
        If reader.HasRows Then
            While reader.Read()
                Dim item As New ListViewItem(reader("id").ToString())
                item.SubItems.Add(reader("First_name").ToString())
                item.SubItems.Add(reader("Last_name").ToString())
                item.SubItems.Add(reader("Contact").ToString())
                item.SubItems.Add(reader("Address").ToString())
                item.SubItems.Add(reader("Emergency_Contact").ToString())
                item.SubItems.Add(reader("Storage_Address").ToString())
                item.SubItems.Add(reader("Item_Type").ToString())
                item.SubItems.Add(reader("Quantity").ToString())
                item.SubItems.Add(reader.GetDateTime(reader.GetOrdinal("Date_Received")).ToString("d"))
                item.SubItems.Add(reader("Pick_UpDate").ToString())
                item.SubItems.Add(reader("Price").ToString())
                ListView1.Items.Add(item)
            End While
        Else
            Beep()
            MsgBox("NO DATA FOUND!!!")
        End If


        con.Close()
    End Sub

    Private Sub btnVeggi_Click(sender As Object, e As EventArgs) Handles btnVeggi.Click
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food';Allow Zero Datetime=True")
        con.Open()
        Dim cmd As New MySqlCommand("SELECT * FROM add_Customer WHERE Item_Type = 'Vegetables'", con)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()
        ListView1.Items.Clear()
        If reader.HasRows Then
            While reader.Read()
                Dim item As New ListViewItem(reader("id").ToString())
                item.SubItems.Add(reader("First_name").ToString())
                item.SubItems.Add(reader("Last_name").ToString())
                item.SubItems.Add(reader("Contact").ToString())
                item.SubItems.Add(reader("Address").ToString())
                item.SubItems.Add(reader("Emergency_Contact").ToString())
                item.SubItems.Add(reader("Storage_Address").ToString())
                item.SubItems.Add(reader("Item_Type").ToString())
                item.SubItems.Add(reader("Quantity").ToString())
                item.SubItems.Add(reader.GetDateTime(reader.GetOrdinal("Date_Received")).ToString("d"))
                item.SubItems.Add(reader("Pick_UpDate").ToString())
                item.SubItems.Add(reader("Price").ToString())
                ListView1.Items.Add(item)
            End While
        Else
            Beep()
            MsgBox("NO DATA FOUND!!!")

        End If
        con.Close()
    End Sub

    Private Sub btnSum_Click(sender As Object, e As EventArgs)


        Dim sum As Integer = 0
        For Each item As ListViewItem In ListView1.Items
            sum += CInt(item.SubItems(9).Text)
        Next
        MsgBox("Sum: " & sum)

    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Me.Refresh()
        ListView1.Items.Clear()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food';Allow Zero Datetime=True")
        con.Open()
        If ListView1.SelectedIndices.Count > 0 Then
            Dim SelectedID As String = ListView1.Items(ListView1.SelectedIndices(0)).Text
            Dim command As New MySqlCommand("DELETE FROM add_Customer WHERE ID = " & SelectedID, con)
            command.ExecuteNonQuery()
        Else
            MsgBox("No Row Selected,  Please Make Sure to Select a row")
        End If
        con.Close()
    End Sub
End Class