Imports System.Text.RegularExpressions
Imports Guna.UI2.HtmlRenderer
Imports MySql.Data.MySqlClient
Public Class DashBoard
    Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")

    Private Sub DashBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Enabled = True

        'Your code to calculate total here
        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")
        con.Open()
        Using cmd As New MySqlCommand("SELECT COUNT(*) FROM add_Customer", con)
            Dim Count As Int32 = CType(cmd.ExecuteScalar(), Int32)
            txtTotalCustomer.Text = String.Format("{0}", Count)
        End Using
        con.Close()
    End Sub


    Private Sub btnDate_Click(sender As Object, e As EventArgs)
        pickDate.Format = DateTimePickerFormat.Custom

        pickDate.CustomFormat = "YYYY/MM/DD"
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        txtTime.Text = Date.Now.ToString("dd  MMM  yyyy  hh:mm:ss")
    End Sub

    Private Sub btnEC_Click(sender As Object, e As EventArgs) Handles btnEC.Click
        Me.Hide()
        AddCustomer.Show()
    End Sub

    Private Sub btnAddcustomer_Click(sender As Object, e As EventArgs) Handles btnAddcustomer.Click
        If txtFirst_Name.Text = "" And txtLast_Name.Text = "" And txtContact.Text = "" And txtAddress.Text = "" And txtEmergency_Contact.Text = "" And txtTotal.Text = "" And txtPriceKg.Text = "" Then
            MsgBox("Enter all fields")
        Else
            Dim cmd As New MySqlCommand("INSERT INTO add_customer(First_Name, Last_Name, Contact, Address, Emergency_Contact, Storage_Address, Item_Type, Quantity,Pick_UpDate, Price) VALUES 
                                   (@First_Name, @Last_Name, @Contact, @Address, @Emergency_Contact, @Storage_Address, @Item_Type, @Quantity, @Pick_UpDate, @Price)", con)

            cmd.Parameters.AddWithValue("@First_Name", txtFirst_Name.Text)
            cmd.Parameters.AddWithValue("@Last_Name", txtLast_Name.Text)
            cmd.Parameters.AddWithValue("@Contact", txtContact.Text)
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text)
            cmd.Parameters.AddWithValue("@Emergency_Contact", txtEmergency_Contact.Text)
            cmd.Parameters.AddWithValue("@Storage_Address", comStorage_Address.Text)
            cmd.Parameters.AddWithValue("@Item_Type", txtItemType.Text)
            cmd.Parameters.AddWithValue("@Quantity", comQuantity.Text)
            cmd.Parameters.AddWithValue("@Pick_UpDate", pickDate.Text)
            cmd.Parameters.AddWithValue("@Price", txtTotal.Text)


            con.Open()
            If cmd.ExecuteNonQuery() = 1 Then
                MsgBox("Successfully Added")

                txtFirst_Name.Clear()
                txtLast_Name.Clear()
                txtContact.Clear()
                txtAddress.Clear()
                txtEmergency_Contact.Clear()
                comStorage_Address.ResetText()
                txtItemType.ResetText()
                comQuantity.Clear()
                txtTotal.Clear()
                txtPriceKg.Clear()
                Me.Hide()
            Else
                MsgBox("Error")

            End If
            con.Close()
            Me.Hide()
            AddCustomer.Show()
        End If

    End Sub

    Private Sub txtFirst_Name_TextChanged(sender As Object, e As EventArgs) Handles txtFirst_Name.TextChanged
        If Not Regex.Match(txtFirst_Name.Text, "^[a-zA-Z]+$").Success Then
            txtFirst_Name.Text = ""
        End If
        Return
    End Sub

    Private Sub txtLast_Name_TextChanged(sender As Object, e As EventArgs) Handles txtLast_Name.TextChanged
        If Not Regex.Match(txtLast_Name.Text, "^[a-zA-Z]+$").Success Then
            txtLast_Name.Text = ""
        End If
    End Sub

    Private Sub txtContact_TextChanged(sender As Object, e As EventArgs) Handles txtContact.TextChanged

        If IsNumeric(txtContact.Text) Then

        Else
            txtContact.Text = ""
            'MsgBox("Invalid phone number!")
        End If



    End Sub

    Private Sub txtEmergency_Contact_TextChanged(sender As Object, e As EventArgs) Handles txtEmergency_Contact.TextChanged

        If IsNumeric(txtEmergency_Contact.Text) Then

        Else
            txtEmergency_Contact.Text = ""
            'MsgBox("Invalid phone number!")
        End If
    End Sub

    Private Sub pickDate_ValueChanged(sender As Object, e As EventArgs) Handles pickDate.ValueChanged

    End Sub


    Private Sub txtItemType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtItemType.SelectedIndexChanged

        Dim selectedItem As String = txtItemType.SelectedItem.ToString()
        Dim P As Double
        Dim Q As Double
        Dim T As Double


        Select Case selectedItem
            Case "Frozen Stocks"
                txtPriceKg.Text = "15.0"
            Case "Sea Food"
                txtPriceKg.Text = "10.0"
            Case "Fruits"
                txtPriceKg.Text = "8.0"
            Case "Vegetables"
                txtPriceKg.Text = "4.0"
        End Select

        If Double.TryParse(txtPriceKg.Text, P) And Double.TryParse(comQuantity.Text, Q) Then
            T = P * Q
            txtTotal.Text = T.ToString()
        End If

    End Sub



    Private Sub txtTotal_TextChanged(sender As Object, e As EventArgs)


    End Sub

    Private Sub btnLogOut_Click(sender As Object, e As EventArgs) Handles btnLogOut.Click

        If MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            ' Logout code here
            Me.Hide()
            LogIn.Show()

        End If


    End Sub

    Private Sub txtLoadCus_Click(sender As Object, e As EventArgs) Handles txtLoadCus.Click
        LoadCus()
    End Sub

    Sub LoadCus()

        Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")
        con.Open()
        Using cmd As New MySqlCommand("SELECT COUNT(*) FROM add_Customer", con)
            Dim Count As Int32 = CType(cmd.ExecuteScalar(), Int32)
            txtTotalCustomer.Text = String.Format("{0}", Count)
        End Using
        con.Close()

    End Sub

    Private Sub lblViewReport_Click(sender As Object, e As EventArgs) Handles lblViewReport.Click
        Me.Hide()
        Threading.Thread.Sleep(2000)
        Report.Show()
    End Sub
End Class