Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient

Public Class Create_Account
    Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")

    Private Sub btnLogIn_Click(sender As Object, e As EventArgs) Handles btnLogIn.Click
        Me.Hide()
        Threading.Thread.Sleep(2000)
        LogIn.Show()
    End Sub

    Private Sub btnCreateAccount_Click(sender As Object, e As EventArgs) Handles btnCreateAccount.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtUserName.Text = "" Or txtPassword.Text = "" Then
            MsgBox("Please fill all fields")
        ElseIf Not (Regex.Match(txtFirstName.Text, "^[a-zA-Z]+$").Success And Regex.Match(txtLastName.Text, "^[a-zA-Z]+$").Success And Regex.Match(txtUserName.Text,
                                                                                                                                                   "^[a-zA-Z0-9]+$").Success And Regex.Match(txtPassword.Text,
                                                                                                                                                                                             "^[a-zA-Z0-9]+$").Success) Then
            MsgBox("Invalid input")
        Else

            Dim cmd As New MySqlCommand("INSERT INTO admin_login_tb (first_name, last_name, username,password)
            values(@first_name, @last_name, @username, @password)", con)

            cmd.Parameters.AddWithValue("@first_name", txtFirstName.Text)
            cmd.Parameters.AddWithValue("@last_name", txtLastName.Text)
            cmd.Parameters.AddWithValue("@username", txtUserName.Text)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text)

            con.Open()
            If cmd.ExecuteNonQuery() = 1 Then
                MessageBox.Show("Data Inserted")
                Me.Hide()
                DashBoard.Show()
                txtFirstName.Clear()
                txtLastName.Clear()
                txtUserName.Clear()
                txtPassword.Clear()
            Else
                MessageBox.Show("Error")
            End If
            con.Close()
        End If





    End Sub
End Class