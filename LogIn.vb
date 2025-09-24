
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient


Public Class LogIn
    Dim cmd As MySqlCommand
    Dim dr As MySqlDataReader
    Dim con As New MySqlConnection("host=localhost;user=root;password='';database='food'")

    Private Sub btnLogIn_Click(sender As Object, e As EventArgs) Handles btnLogIn.Click
        con.Open()
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MsgBox("Please fill the fields")
        ElseIf Not (Regex.Match(txtUsername.Text, "^[a-zA-Z]+$").Success And Regex.Match(txtPassword.Text, "^[a-zA-Z]+$").Success) Then
            MsgBox("Invalid input")
        Else
            ' rest of your code
            Dim cmd As New MySqlCommand("SELECT COUNT(*)  FROM admin_login_tb WHERE BINARY username=@username AND BINARY password=@password", con)
                cmd.Parameters.AddWithValue("username", txtUsername.Text)
                cmd.Parameters.AddWithValue("password", txtPassword.Text)
                Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                If count = 1 Then
                    MessageBox.Show("login successful", "information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Beep()
                    Threading.Thread.Sleep(2000)
                    Me.Hide()
                    DashBoard.Show()
                Else
                    MessageBox.Show("Invalid Logins", "information", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

        con.Close()
        txtUsername.Clear()
        txtPassword.Clear()

    End Sub



    Private Sub btnCreateAccount_Click(sender As Object, e As EventArgs) Handles btnCreateAccount.Click
        Me.Hide()
        Threading.Thread.Sleep(2000)
        Create_Account.Show()
    End Sub

    Private Sub RememberMe_CheckedChanged(sender As Object, e As EventArgs) Handles RememberMe.CheckedChanged

        If RememberMe.Checked Then
            My.Settings.username = txtUsername.Text
            My.Settings.password = txtPassword.Text
        Else
            My.Settings.username = ""
            My.Settings.password = ""

        End If
        My.Settings.Save()

        'RememberMe.Checked = False
    End Sub
End Class