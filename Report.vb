Imports MySql.Data.MySqlClient

Public Class Report
    Private con As MySqlConnection
    Private row As MySqlConnection

    Private Sub txtGenerate_TextChanged(sender As Object, e As EventArgs)

        Dim searchKeyword As String = txtGenerate.Text

        ' Clear the ListView before performing the search'
        ListView1.Items.Clear()

        ' Connect to your database'
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")
        Dim cmd As New MySqlCommand("SELECT * FROM add_Customer WHERE Id LIKE '%" & searchKeyword & "%'", con)

        ' Open the connection and execute the command'
        con.Open()
        Dim reader As MySqlDataReader = cmd.ExecuteReader()
        txtGenerate.Clear()

        ' Loop through the results'
        While reader.Read()
            Dim item As New ListViewItem(reader("Id").ToString())
            item.SubItems.Add(reader("First_Name").ToString())
            ' Add more columns if needed'
            ListView1.Items.Add(item)
        End While



        ' Close the connection'
        txtGenerate.Clear()
        con.Close()
    End Sub

    Private Sub btnSearchCtm_Click(sender As Object, e As EventArgs) Handles btnSearchCtm.Click
        Dim searchKeyword As String = txtGenerate.Text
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
                item.SubItems.Add(reader("first_name") & " " & reader("last_name").ToString())
                item.SubItems.Add(reader("contact").ToString())
                item.SubItems.Add(reader("Address").ToString())
                item.SubItems.Add(reader("Item_Type").ToString())
                item.SubItems.Add(reader("Quantity").ToString())
                item.SubItems.Add(reader("Pick_UpDate").ToString())
                item.SubItems.Add(reader("Price").ToString())
                ' Add other subitems if needed

                ListView1.Items.Add(item)
                txtGenerate.Clear()
            End While

            If ListView1.Items.Count = 0 Then
                txtGenerate.Clear()
                MessageBox.Show("Key Not Found ")
            End If
        Catch ex As Exception
            MessageBox.Show("Error Occurred")
            con.Close()
        End Try
    End Sub
End Class