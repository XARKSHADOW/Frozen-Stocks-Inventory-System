<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Create_Account
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Create_Account))
        Me.Guna2ShadowPanel1 = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnCreateAccount = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnLogIn = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtUserName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtLastName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtFirstName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblCreateAccount = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2ShadowPanel1.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Guna2ShadowPanel1
        '
        Me.Guna2ShadowPanel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guna2ShadowPanel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ShadowPanel1.Controls.Add(Me.btnCreateAccount)
        Me.Guna2ShadowPanel1.Controls.Add(Me.btnLogIn)
        Me.Guna2ShadowPanel1.Controls.Add(Me.txtPassword)
        Me.Guna2ShadowPanel1.Controls.Add(Me.txtUserName)
        Me.Guna2ShadowPanel1.Controls.Add(Me.txtLastName)
        Me.Guna2ShadowPanel1.Controls.Add(Me.txtFirstName)
        Me.Guna2ShadowPanel1.Controls.Add(Me.lblCreateAccount)
        Me.Guna2ShadowPanel1.FillColor = System.Drawing.Color.Black
        Me.Guna2ShadowPanel1.Location = New System.Drawing.Point(661, 155)
        Me.Guna2ShadowPanel1.Name = "Guna2ShadowPanel1"
        Me.Guna2ShadowPanel1.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Guna2ShadowPanel1.ShadowShift = 40
        Me.Guna2ShadowPanel1.Size = New System.Drawing.Size(874, 1162)
        Me.Guna2ShadowPanel1.TabIndex = 10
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
        Me.btnCreateAccount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCreateAccount.HoverState.FillColor = System.Drawing.Color.SlateGray
        Me.btnCreateAccount.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnCreateAccount.HoverState.Parent = Me.btnCreateAccount
        Me.btnCreateAccount.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnCreateAccount.Location = New System.Drawing.Point(202, 844)
        Me.btnCreateAccount.Name = "btnCreateAccount"
        Me.btnCreateAccount.ShadowDecoration.Parent = Me.btnCreateAccount
        Me.btnCreateAccount.Size = New System.Drawing.Size(454, 86)
        Me.btnCreateAccount.TabIndex = 13
        Me.btnCreateAccount.Text = "Create Account"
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
        Me.btnLogIn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnLogIn.HoverState.FillColor = System.Drawing.Color.Black
        Me.btnLogIn.HoverState.FillColor2 = System.Drawing.Color.SlateGray
        Me.btnLogIn.HoverState.Parent = Me.btnLogIn
        Me.btnLogIn.Location = New System.Drawing.Point(539, 954)
        Me.btnLogIn.Name = "btnLogIn"
        Me.btnLogIn.ShadowDecoration.Parent = Me.btnLogIn
        Me.btnLogIn.Size = New System.Drawing.Size(185, 86)
        Me.btnLogIn.TabIndex = 14
        Me.btnLogIn.Text = "LOGIN"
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
        Me.txtPassword.FillColor = System.Drawing.Color.Transparent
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
        Me.txtPassword.Location = New System.Drawing.Point(135, 705)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtPassword.PlaceholderText = "Password"
        Me.txtPassword.SelectedText = ""
        Me.txtPassword.ShadowDecoration.Parent = Me.txtPassword
        Me.txtPassword.Size = New System.Drawing.Size(589, 93)
        Me.txtPassword.TabIndex = 8
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'txtUserName
        '
        Me.txtUserName.Animated = True
        Me.txtUserName.AutoRoundedCorners = True
        Me.txtUserName.BackColor = System.Drawing.Color.Transparent
        Me.txtUserName.BorderRadius = 45
        Me.txtUserName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtUserName.DefaultText = ""
        Me.txtUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUserName.DisabledState.Parent = Me.txtUserName
        Me.txtUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUserName.FillColor = System.Drawing.Color.Transparent
        Me.txtUserName.FocusedState.BorderColor = System.Drawing.Color.Black
        Me.txtUserName.FocusedState.Parent = Me.txtUserName
        Me.txtUserName.FocusedState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.1!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtUserName.HoverState.BorderColor = System.Drawing.Color.Black
        Me.txtUserName.HoverState.ForeColor = System.Drawing.Color.Black
        Me.txtUserName.HoverState.Parent = Me.txtUserName
        Me.txtUserName.HoverState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtUserName.IconLeft = CType(resources.GetObject("txtUserName.IconLeft"), System.Drawing.Image)
        Me.txtUserName.IconLeftOffset = New System.Drawing.Point(10, 0)
        Me.txtUserName.Location = New System.Drawing.Point(135, 566)
        Me.txtUserName.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtUserName.PlaceholderText = "Username"
        Me.txtUserName.SelectedText = ""
        Me.txtUserName.ShadowDecoration.Parent = Me.txtUserName
        Me.txtUserName.Size = New System.Drawing.Size(589, 93)
        Me.txtUserName.TabIndex = 9
        '
        'txtLastName
        '
        Me.txtLastName.Animated = True
        Me.txtLastName.AutoRoundedCorners = True
        Me.txtLastName.BackColor = System.Drawing.Color.Transparent
        Me.txtLastName.BorderRadius = 45
        Me.txtLastName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtLastName.DefaultText = ""
        Me.txtLastName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtLastName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtLastName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLastName.DisabledState.Parent = Me.txtLastName
        Me.txtLastName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLastName.FillColor = System.Drawing.Color.Transparent
        Me.txtLastName.FocusedState.BorderColor = System.Drawing.Color.Black
        Me.txtLastName.FocusedState.Parent = Me.txtLastName
        Me.txtLastName.FocusedState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.1!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLastName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtLastName.HoverState.BorderColor = System.Drawing.Color.Black
        Me.txtLastName.HoverState.ForeColor = System.Drawing.Color.Black
        Me.txtLastName.HoverState.Parent = Me.txtLastName
        Me.txtLastName.HoverState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtLastName.IconLeft = CType(resources.GetObject("txtLastName.IconLeft"), System.Drawing.Image)
        Me.txtLastName.IconLeftOffset = New System.Drawing.Point(10, 0)
        Me.txtLastName.Location = New System.Drawing.Point(135, 427)
        Me.txtLastName.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtLastName.PlaceholderText = "LastName"
        Me.txtLastName.SelectedText = ""
        Me.txtLastName.ShadowDecoration.Parent = Me.txtLastName
        Me.txtLastName.Size = New System.Drawing.Size(589, 93)
        Me.txtLastName.TabIndex = 9
        '
        'txtFirstName
        '
        Me.txtFirstName.Animated = True
        Me.txtFirstName.AutoRoundedCorners = True
        Me.txtFirstName.BackColor = System.Drawing.Color.Transparent
        Me.txtFirstName.BorderRadius = 45
        Me.txtFirstName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFirstName.DefaultText = ""
        Me.txtFirstName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFirstName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFirstName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFirstName.DisabledState.Parent = Me.txtFirstName
        Me.txtFirstName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFirstName.FillColor = System.Drawing.Color.Transparent
        Me.txtFirstName.FocusedState.BorderColor = System.Drawing.Color.Black
        Me.txtFirstName.FocusedState.Parent = Me.txtFirstName
        Me.txtFirstName.FocusedState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtFirstName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.1!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFirstName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtFirstName.HoverState.BorderColor = System.Drawing.Color.Black
        Me.txtFirstName.HoverState.ForeColor = System.Drawing.Color.Black
        Me.txtFirstName.HoverState.Parent = Me.txtFirstName
        Me.txtFirstName.HoverState.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtFirstName.IconLeft = CType(resources.GetObject("txtFirstName.IconLeft"), System.Drawing.Image)
        Me.txtFirstName.IconLeftOffset = New System.Drawing.Point(10, 0)
        Me.txtFirstName.Location = New System.Drawing.Point(135, 288)
        Me.txtFirstName.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtFirstName.PlaceholderText = "FirstName"
        Me.txtFirstName.SelectedText = ""
        Me.txtFirstName.ShadowDecoration.Parent = Me.txtFirstName
        Me.txtFirstName.Size = New System.Drawing.Size(589, 93)
        Me.txtFirstName.TabIndex = 9
        '
        'lblCreateAccount
        '
        Me.lblCreateAccount.AutoSize = True
        Me.lblCreateAccount.BackColor = System.Drawing.Color.Transparent
        Me.lblCreateAccount.Font = New System.Drawing.Font("Segoe UI", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblCreateAccount.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblCreateAccount.Location = New System.Drawing.Point(223, 170)
        Me.lblCreateAccount.Name = "lblCreateAccount"
        Me.lblCreateAccount.Size = New System.Drawing.Size(412, 72)
        Me.lblCreateAccount.TabIndex = 7
        Me.lblCreateAccount.Text = "Create Account"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guna2Panel1.BackColor = System.Drawing.Color.Black
        Me.Guna2Panel1.Controls.Add(Me.Guna2ShadowPanel1)
        Me.Guna2Panel1.Location = New System.Drawing.Point(-6, -2)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Parent = Me.Guna2Panel1
        Me.Guna2Panel1.Size = New System.Drawing.Size(2106, 1512)
        Me.Guna2Panel1.TabIndex = 11
        '
        'Create_Account
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16.0!, 31.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SlateGray
        Me.ClientSize = New System.Drawing.Size(2096, 1522)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.Name = "Create_Account"
        Me.Text = "Create_Account"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Guna2ShadowPanel1.ResumeLayout(False)
        Me.Guna2ShadowPanel1.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Guna2ShadowPanel1 As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnCreateAccount As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnLogIn As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtUserName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtLastName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtFirstName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblCreateAccount As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
End Class
