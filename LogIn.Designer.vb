<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LogIn
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LogIn))
        Me.lblLogIn = New Guna.UI.WinForms.GunaLabel()
        Me.RememberMe = New Guna.UI2.WinForms.Guna2ToggleSwitch()
        Me.lblRememberMe = New Guna.UI.WinForms.GunaLabel()
        Me.btnLogIn = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblForgot = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnCreateAccount = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtUsername = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2PictureBox1 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2GradientPanel1.SuspendLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblLogIn
        '
        Me.lblLogIn.AutoSize = True
        Me.lblLogIn.BackColor = System.Drawing.Color.Transparent
        Me.lblLogIn.Font = New System.Drawing.Font("Segoe UI", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblLogIn.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblLogIn.Location = New System.Drawing.Point(239, 87)
        Me.lblLogIn.Name = "lblLogIn"
        Me.lblLogIn.Size = New System.Drawing.Size(197, 72)
        Me.lblLogIn.TabIndex = 1
        Me.lblLogIn.Text = "LOGIN"
        '
        'RememberMe
        '
        Me.RememberMe.AutoRoundedCorners = True
        Me.RememberMe.BackColor = System.Drawing.Color.Transparent
        Me.RememberMe.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RememberMe.CheckedState.BorderRadius = 28
        Me.RememberMe.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RememberMe.CheckedState.InnerBorderColor = System.Drawing.Color.White
        Me.RememberMe.CheckedState.InnerBorderRadius = 24
        Me.RememberMe.CheckedState.InnerColor = System.Drawing.Color.White
        Me.RememberMe.CheckedState.Parent = Me.RememberMe
        Me.RememberMe.Location = New System.Drawing.Point(53, 467)
        Me.RememberMe.Name = "RememberMe"
        Me.RememberMe.ShadowDecoration.Parent = Me.RememberMe
        Me.RememberMe.Size = New System.Drawing.Size(135, 59)
        Me.RememberMe.TabIndex = 4
        Me.RememberMe.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.RememberMe.UncheckedState.BorderRadius = 28
        Me.RememberMe.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.RememberMe.UncheckedState.InnerBorderColor = System.Drawing.Color.White
        Me.RememberMe.UncheckedState.InnerBorderRadius = 24
        Me.RememberMe.UncheckedState.InnerColor = System.Drawing.Color.White
        Me.RememberMe.UncheckedState.Parent = Me.RememberMe
        '
        'lblRememberMe
        '
        Me.lblRememberMe.AutoSize = True
        Me.lblRememberMe.BackColor = System.Drawing.Color.Transparent
        Me.lblRememberMe.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblRememberMe.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblRememberMe.Location = New System.Drawing.Point(214, 481)
        Me.lblRememberMe.Name = "lblRememberMe"
        Me.lblRememberMe.Size = New System.Drawing.Size(235, 45)
        Me.lblRememberMe.TabIndex = 5
        Me.lblRememberMe.Text = "Remember Me"
        '
        'btnLogIn
        '
        Me.btnLogIn.AutoRoundedCorners = True
        Me.btnLogIn.BackColor = System.Drawing.Color.Transparent
        Me.btnLogIn.BorderRadius = 42
        Me.btnLogIn.CheckedState.Parent = Me.btnLogIn
        Me.btnLogIn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogIn.CustomImages.Parent = Me.btnLogIn
        Me.btnLogIn.FillColor = System.Drawing.Color.SlateGray
        Me.btnLogIn.FillColor2 = System.Drawing.Color.Black
        Me.btnLogIn.Font = New System.Drawing.Font("Segoe UI", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnLogIn.ForeColor = System.Drawing.Color.White
        Me.btnLogIn.HoverState.FillColor = System.Drawing.Color.Black
        Me.btnLogIn.HoverState.FillColor2 = System.Drawing.Color.SlateGray
        Me.btnLogIn.HoverState.Parent = Me.btnLogIn
        Me.btnLogIn.Location = New System.Drawing.Point(130, 590)
        Me.btnLogIn.Name = "btnLogIn"
        Me.btnLogIn.ShadowDecoration.Parent = Me.btnLogIn
        Me.btnLogIn.Size = New System.Drawing.Size(414, 86)
        Me.btnLogIn.TabIndex = 6
        Me.btnLogIn.Text = "LOGIN"
        '
        'lblForgot
        '
        Me.lblForgot.AutoSize = True
        Me.lblForgot.BackColor = System.Drawing.Color.Transparent
        Me.lblForgot.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblForgot.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblForgot.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblForgot.Location = New System.Drawing.Point(96, 726)
        Me.lblForgot.Name = "lblForgot"
        Me.lblForgot.Size = New System.Drawing.Size(482, 45)
        Me.lblForgot.TabIndex = 5
        Me.lblForgot.Text = "Forgot Username or Password?"
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guna2GradientPanel1.Controls.Add(Me.btnCreateAccount)
        Me.Guna2GradientPanel1.Controls.Add(Me.btnLogIn)
        Me.Guna2GradientPanel1.Controls.Add(Me.lblForgot)
        Me.Guna2GradientPanel1.Controls.Add(Me.lblRememberMe)
        Me.Guna2GradientPanel1.Controls.Add(Me.RememberMe)
        Me.Guna2GradientPanel1.Controls.Add(Me.txtPassword)
        Me.Guna2GradientPanel1.Controls.Add(Me.txtUsername)
        Me.Guna2GradientPanel1.Controls.Add(Me.lblLogIn)
        Me.Guna2GradientPanel1.FillColor = System.Drawing.Color.Black
        Me.Guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(869, -3)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(734, 1127)
        Me.Guna2GradientPanel1.TabIndex = 7
        '
        'btnCreateAccount
        '
        Me.btnCreateAccount.AutoRoundedCorners = True
        Me.btnCreateAccount.BackColor = System.Drawing.Color.Transparent
        Me.btnCreateAccount.BorderRadius = 42
        Me.btnCreateAccount.CheckedState.Parent = Me.btnCreateAccount
        Me.btnCreateAccount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCreateAccount.CustomImages.Parent = Me.btnCreateAccount
        Me.btnCreateAccount.FillColor = System.Drawing.Color.Black
        Me.btnCreateAccount.FillColor2 = System.Drawing.Color.SlateGray
        Me.btnCreateAccount.Font = New System.Drawing.Font("Segoe UI", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnCreateAccount.ForeColor = System.Drawing.Color.White
        Me.btnCreateAccount.HoverState.FillColor = System.Drawing.Color.SlateGray
        Me.btnCreateAccount.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnCreateAccount.HoverState.Parent = Me.btnCreateAccount
        Me.btnCreateAccount.Image = Global.Foods_I_Like.My.Resources.Resources.icons8_login_50
        Me.btnCreateAccount.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnCreateAccount.Location = New System.Drawing.Point(110, 821)
        Me.btnCreateAccount.Name = "btnCreateAccount"
        Me.btnCreateAccount.ShadowDecoration.Parent = Me.btnCreateAccount
        Me.btnCreateAccount.Size = New System.Drawing.Size(454, 86)
        Me.btnCreateAccount.TabIndex = 6
        Me.btnCreateAccount.Text = "Create Account"
        Me.btnCreateAccount.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'txtPassword
        '
        Me.txtPassword.Animated = True
        Me.txtPassword.AutoRoundedCorners = True
        Me.txtPassword.BackColor = System.Drawing.Color.Transparent
        Me.txtPassword.BorderRadius = 45
        Me.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPassword.DefaultText = ""
        Me.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.DisabledState.Parent = Me.txtPassword
        Me.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtPassword.FocusedState.BorderColor = System.Drawing.Color.Black
        Me.txtPassword.FocusedState.Parent = Me.txtPassword
        Me.txtPassword.FocusedState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtPassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.1!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtPassword.HoverState.BorderColor = System.Drawing.Color.Black
        Me.txtPassword.HoverState.ForeColor = System.Drawing.Color.Black
        Me.txtPassword.HoverState.Parent = Me.txtPassword
        Me.txtPassword.HoverState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtPassword.IconLeft = Global.Foods_I_Like.My.Resources.Resources.lock
        Me.txtPassword.IconLeftOffset = New System.Drawing.Point(10, 0)
        Me.txtPassword.Location = New System.Drawing.Point(43, 352)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtPassword.PlaceholderText = "Password"
        Me.txtPassword.SelectedText = ""
        Me.txtPassword.ShadowDecoration.Parent = Me.txtPassword
        Me.txtPassword.Size = New System.Drawing.Size(589, 93)
        Me.txtPassword.TabIndex = 3
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'txtUsername
        '
        Me.txtUsername.Animated = True
        Me.txtUsername.AutoRoundedCorners = True
        Me.txtUsername.BackColor = System.Drawing.Color.Transparent
        Me.txtUsername.BorderRadius = 45
        Me.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtUsername.DefaultText = ""
        Me.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.DisabledState.Parent = Me.txtUsername
        Me.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtUsername.FocusedState.BorderColor = System.Drawing.Color.Black
        Me.txtUsername.FocusedState.Parent = Me.txtUsername
        Me.txtUsername.FocusedState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtUsername.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.1!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtUsername.HoverState.BorderColor = System.Drawing.Color.Black
        Me.txtUsername.HoverState.ForeColor = System.Drawing.Color.Black
        Me.txtUsername.HoverState.Parent = Me.txtUsername
        Me.txtUsername.HoverState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtUsername.IconLeft = Global.Foods_I_Like.My.Resources.Resources.icons8_male_user_50
        Me.txtUsername.IconLeftOffset = New System.Drawing.Point(10, 0)
        Me.txtUsername.Location = New System.Drawing.Point(43, 209)
        Me.txtUsername.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtUsername.PlaceholderText = "Username"
        Me.txtUsername.SelectedText = ""
        Me.txtUsername.ShadowDecoration.Parent = Me.txtUsername
        Me.txtUsername.Size = New System.Drawing.Size(589, 93)
        Me.txtUsername.TabIndex = 3
        '
        'Guna2PictureBox1
        '
        Me.Guna2PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guna2PictureBox1.Image = CType(resources.GetObject("Guna2PictureBox1.Image"), System.Drawing.Image)
        Me.Guna2PictureBox1.Location = New System.Drawing.Point(1, 3)
        Me.Guna2PictureBox1.Name = "Guna2PictureBox1"
        Me.Guna2PictureBox1.ShadowDecoration.Parent = Me.Guna2PictureBox1
        Me.Guna2PictureBox1.Size = New System.Drawing.Size(844, 1104)
        Me.Guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Guna2PictureBox1.TabIndex = 2
        Me.Guna2PictureBox1.TabStop = False
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guna2Panel1.Location = New System.Drawing.Point(1, 3)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Parent = Me.Guna2Panel1
        Me.Guna2Panel1.Size = New System.Drawing.Size(1848, 1125)
        Me.Guna2Panel1.TabIndex = 8
        '
        'LogIn
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16.0!, 31.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1849, 1111)
        Me.Controls.Add(Me.Guna2GradientPanel1)
        Me.Controls.Add(Me.Guna2PictureBox1)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.Name = "LogIn"
        Me.Text = "LogIn"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Guna2GradientPanel1.ResumeLayout(False)
        Me.Guna2GradientPanel1.PerformLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblLogIn As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2PictureBox1 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents txtUsername As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents RememberMe As Guna.UI2.WinForms.Guna2ToggleSwitch
    Friend WithEvents lblRememberMe As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btnLogIn As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblForgot As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btnCreateAccount As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
End Class
