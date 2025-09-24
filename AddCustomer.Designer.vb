<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AddCustomer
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
        Me.Guna2Panel2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.GunaPanel1 = New Guna.UI.WinForms.GunaPanel()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSearchCtm = New Guna.UI2.WinForms.Guna2Button()
        Me.lblDashBoard = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2Panel3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblProfile1 = New Guna.UI.WinForms.GunaLabel()
        Me.btnSearch = New Guna.UI2.WinForms.Guna2GradientTileButton()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ID = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.First_Name = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Last_Name = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Contact = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Adderss = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Emergency_Contact = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Storage_Address = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Item_Type = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Quantity = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Date_Recieved = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Pick_UpDate = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Total_Price = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Panel4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnEdit = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnSeafood = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnFstocks = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnVeggi = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnFruits = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2Panel2.SuspendLayout()
        Me.GunaPanel1.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        Me.Guna2GradientPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Guna2Panel2
        '
        Me.Guna2Panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Guna2Panel2.Controls.Add(Me.GunaPanel1)
        Me.Guna2Panel2.Controls.Add(Me.btnSearchCtm)
        Me.Guna2Panel2.Controls.Add(Me.lblDashBoard)
        Me.Guna2Panel2.Controls.Add(Me.Guna2Panel3)
        Me.Guna2Panel2.Controls.Add(Me.lblProfile1)
        Me.Guna2Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Guna2Panel2.Location = New System.Drawing.Point(311, 0)
        Me.Guna2Panel2.Name = "Guna2Panel2"
        Me.Guna2Panel2.ShadowDecoration.BorderRadius = 10
        Me.Guna2Panel2.ShadowDecoration.Color = System.Drawing.Color.LightGray
        Me.Guna2Panel2.ShadowDecoration.Enabled = True
        Me.Guna2Panel2.ShadowDecoration.Parent = Me.Guna2Panel2
        Me.Guna2Panel2.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0)
        Me.Guna2Panel2.Size = New System.Drawing.Size(2703, 98)
        Me.Guna2Panel2.TabIndex = 2
        '
        'GunaPanel1
        '
        Me.GunaPanel1.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.GunaPanel1.Controls.Add(Me.txtSearch)
        Me.GunaPanel1.Location = New System.Drawing.Point(1967, 12)
        Me.GunaPanel1.Name = "GunaPanel1"
        Me.GunaPanel1.Size = New System.Drawing.Size(458, 71)
        Me.GunaPanel1.TabIndex = 10
        '
        'txtSearch
        '
        Me.txtSearch.AutoRoundedCorners = True
        Me.txtSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtSearch.BorderRadius = 34
        Me.txtSearch.BorderThickness = 2
        Me.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSearch.DefaultText = ""
        Me.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.DisabledState.Parent = Me.txtSearch
        Me.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.Dock = System.Windows.Forms.DockStyle.Right
        Me.txtSearch.FillColor = System.Drawing.Color.Black
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.FocusedState.Parent = Me.txtSearch
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.HoverState.Parent = Me.txtSearch
        Me.txtSearch.Location = New System.Drawing.Point(34, 0)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtSearch.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtSearch.PlaceholderText = "Search Here"
        Me.txtSearch.SelectedText = ""
        Me.txtSearch.ShadowDecoration.Parent = Me.txtSearch
        Me.txtSearch.Size = New System.Drawing.Size(424, 71)
        Me.txtSearch.TabIndex = 9
        '
        'btnSearchCtm
        '
        Me.btnSearchCtm.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnSearchCtm.Animated = True
        Me.btnSearchCtm.AutoRoundedCorners = True
        Me.btnSearchCtm.BorderRadius = 34
        Me.btnSearchCtm.CheckedState.Parent = Me.btnSearchCtm
        Me.btnSearchCtm.CustomImages.Parent = Me.btnSearchCtm
        Me.btnSearchCtm.FillColor = System.Drawing.Color.Black
        Me.btnSearchCtm.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnSearchCtm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSearchCtm.HoverState.Parent = Me.btnSearchCtm
        Me.btnSearchCtm.Location = New System.Drawing.Point(2437, 12)
        Me.btnSearchCtm.Name = "btnSearchCtm"
        Me.btnSearchCtm.ShadowDecoration.Parent = Me.btnSearchCtm
        Me.btnSearchCtm.Size = New System.Drawing.Size(176, 70)
        Me.btnSearchCtm.TabIndex = 10
        Me.btnSearchCtm.Text = "Search"
        '
        'lblDashBoard
        '
        Me.lblDashBoard.AutoSize = True
        Me.lblDashBoard.BackColor = System.Drawing.Color.Transparent
        Me.lblDashBoard.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblDashBoard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblDashBoard.Location = New System.Drawing.Point(305, 29)
        Me.lblDashBoard.Name = "lblDashBoard"
        Me.lblDashBoard.Size = New System.Drawing.Size(195, 45)
        Me.lblDashBoard.TabIndex = 1
        Me.lblDashBoard.Text = "Dash Board"
        '
        'Guna2Panel3
        '
        Me.Guna2Panel3.Location = New System.Drawing.Point(2935, 0)
        Me.Guna2Panel3.Name = "Guna2Panel3"
        Me.Guna2Panel3.ShadowDecoration.Parent = Me.Guna2Panel3
        Me.Guna2Panel3.Size = New System.Drawing.Size(76, 92)
        Me.Guna2Panel3.TabIndex = 8
        '
        'lblProfile1
        '
        Me.lblProfile1.AutoSize = True
        Me.lblProfile1.BackColor = System.Drawing.Color.Transparent
        Me.lblProfile1.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblProfile1.ForeColor = System.Drawing.SystemColors.ActiveBorder
        Me.lblProfile1.Location = New System.Drawing.Point(24, 29)
        Me.lblProfile1.Name = "lblProfile1"
        Me.lblProfile1.Size = New System.Drawing.Size(264, 45)
        Me.lblProfile1.TabIndex = 1
        Me.lblProfile1.Text = "Add Customer  /"
        '
        'btnSearch
        '
        Me.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnSearch.Animated = True
        Me.btnSearch.AutoRoundedCorners = True
        Me.btnSearch.BorderRadius = 40
        Me.btnSearch.CheckedState.Parent = Me.btnSearch
        Me.btnSearch.CustomImages.Parent = Me.btnSearch
        Me.btnSearch.FillColor = System.Drawing.Color.Black
        Me.btnSearch.FillColor2 = System.Drawing.Color.Black
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType(((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic) _
                Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.btnSearch.ForeColor = System.Drawing.Color.Snow
        Me.btnSearch.HoverState.FillColor = System.Drawing.Color.Black
        Me.btnSearch.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnSearch.HoverState.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.HoverState.Parent = Me.btnSearch
        Me.btnSearch.Location = New System.Drawing.Point(2366, 23)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.ShadowDecoration.Parent = Me.btnSearch
        Me.btnSearch.Size = New System.Drawing.Size(185, 82)
        Me.btnSearch.TabIndex = 7
        Me.btnSearch.Text = "Load"
        '
        'ListView1
        '
        Me.ListView1.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ID, Me.First_Name, Me.Last_Name, Me.Contact, Me.Adderss, Me.Emergency_Contact, Me.Storage_Address, Me.Item_Type, Me.Quantity, Me.Date_Recieved, Me.Pick_UpDate, Me.Total_Price})
        Me.ListView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ListView1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListView1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ListView1.FullRowSelect = True
        Me.ListView1.GridLines = True
        Me.ListView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(311, 98)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(2703, 1361)
        Me.ListView1.TabIndex = 8
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ID
        '
        Me.ID.Text = "ID"
        Me.ID.Width = 100
        '
        'First_Name
        '
        Me.First_Name.Text = "First_Name"
        Me.First_Name.Width = 200
        '
        'Last_Name
        '
        Me.Last_Name.Text = "Last_Name"
        Me.Last_Name.Width = 200
        '
        'Contact
        '
        Me.Contact.Text = "Contact"
        Me.Contact.Width = 200
        '
        'Adderss
        '
        Me.Adderss.Text = "Adderss"
        Me.Adderss.Width = 200
        '
        'Emergency_Contact
        '
        Me.Emergency_Contact.Text = "Emergency_Contact"
        Me.Emergency_Contact.Width = 200
        '
        'Storage_Address
        '
        Me.Storage_Address.Text = "Storage_Address"
        Me.Storage_Address.Width = 200
        '
        'Item_Type
        '
        Me.Item_Type.Text = "Item_Type"
        Me.Item_Type.Width = 300
        '
        'Quantity
        '
        Me.Quantity.Text = "Quantity"
        Me.Quantity.Width = 100
        '
        'Date_Recieved
        '
        Me.Date_Recieved.Text = "Date_Recieved"
        Me.Date_Recieved.Width = 250
        '
        'Pick_UpDate
        '
        Me.Pick_UpDate.Text = "Pick_UpDate"
        Me.Pick_UpDate.Width = 250
        '
        'Total_Price
        '
        Me.Total_Price.Text = "Price"
        Me.Total_Price.Width = 100
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.Color.Black
        Me.Guna2Panel1.Controls.Add(Me.btnDelete)
        Me.Guna2Panel1.Controls.Add(Me.Guna2Panel4)
        Me.Guna2Panel1.Controls.Add(Me.btnSearch)
        Me.Guna2Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Guna2Panel1.Location = New System.Drawing.Point(311, 1459)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Parent = Me.Guna2Panel1
        Me.Guna2Panel1.Size = New System.Drawing.Size(2703, 129)
        Me.Guna2Panel1.TabIndex = 9
        '
        'Guna2Panel4
        '
        Me.Guna2Panel4.Dock = System.Windows.Forms.DockStyle.Right
        Me.Guna2Panel4.Location = New System.Drawing.Point(2556, 0)
        Me.Guna2Panel4.Name = "Guna2Panel4"
        Me.Guna2Panel4.ShadowDecoration.Parent = Me.Guna2Panel4
        Me.Guna2Panel4.Size = New System.Drawing.Size(147, 129)
        Me.Guna2Panel4.TabIndex = 8
        '
        'btnEdit
        '
        Me.btnEdit.AutoRoundedCorners = True
        Me.btnEdit.BorderRadius = 45
        Me.btnEdit.CheckedState.Parent = Me.btnEdit
        Me.btnEdit.CustomImages.Parent = Me.btnEdit
        Me.btnEdit.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnEdit.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnEdit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnEdit.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnEdit.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnEdit.HoverState.Font = New System.Drawing.Font("Segoe UI", 9.900001!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.HoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnEdit.HoverState.Parent = Me.btnEdit
        Me.btnEdit.Location = New System.Drawing.Point(12, 1472)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.ShadowDecoration.Parent = Me.btnEdit
        Me.btnEdit.Size = New System.Drawing.Size(267, 92)
        Me.btnEdit.TabIndex = 9
        Me.btnEdit.Text = "Clear"
        Me.btnEdit.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.Guna2GradientPanel1.Controls.Add(Me.btnEdit)
        Me.Guna2GradientPanel1.Controls.Add(Me.btnSeafood)
        Me.Guna2GradientPanel1.Controls.Add(Me.btnFstocks)
        Me.Guna2GradientPanel1.Controls.Add(Me.btnVeggi)
        Me.Guna2GradientPanel1.Controls.Add(Me.btnFruits)
        Me.Guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(311, 1588)
        Me.Guna2GradientPanel1.TabIndex = 10
        '
        'btnSeafood
        '
        Me.btnSeafood.Animated = True
        Me.btnSeafood.AutoRoundedCorners = True
        Me.btnSeafood.BorderRadius = 45
        Me.btnSeafood.CheckedState.Parent = Me.btnSeafood
        Me.btnSeafood.CustomImages.Parent = Me.btnSeafood
        Me.btnSeafood.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnSeafood.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnSeafood.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSeafood.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSeafood.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnSeafood.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnSeafood.HoverState.Font = New System.Drawing.Font("Segoe UI", 9.900001!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSeafood.HoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSeafood.HoverState.Parent = Me.btnSeafood
        Me.btnSeafood.Location = New System.Drawing.Point(12, 658)
        Me.btnSeafood.Name = "btnSeafood"
        Me.btnSeafood.ShadowDecoration.Parent = Me.btnSeafood
        Me.btnSeafood.Size = New System.Drawing.Size(267, 92)
        Me.btnSeafood.TabIndex = 11
        Me.btnSeafood.Text = "Sea Food"
        Me.btnSeafood.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase
        '
        'btnFstocks
        '
        Me.btnFstocks.Animated = True
        Me.btnFstocks.AutoRoundedCorners = True
        Me.btnFstocks.BorderRadius = 45
        Me.btnFstocks.CheckedState.Parent = Me.btnFstocks
        Me.btnFstocks.CustomImages.Parent = Me.btnFstocks
        Me.btnFstocks.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnFstocks.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnFstocks.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnFstocks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnFstocks.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnFstocks.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnFstocks.HoverState.Font = New System.Drawing.Font("Segoe UI", 9.900001!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFstocks.HoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnFstocks.HoverState.Parent = Me.btnFstocks
        Me.btnFstocks.Location = New System.Drawing.Point(12, 560)
        Me.btnFstocks.Name = "btnFstocks"
        Me.btnFstocks.ShadowDecoration.Parent = Me.btnFstocks
        Me.btnFstocks.Size = New System.Drawing.Size(267, 92)
        Me.btnFstocks.TabIndex = 11
        Me.btnFstocks.Text = "Frozen Stocks"
        Me.btnFstocks.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase
        '
        'btnVeggi
        '
        Me.btnVeggi.Animated = True
        Me.btnVeggi.AutoRoundedCorners = True
        Me.btnVeggi.BorderRadius = 45
        Me.btnVeggi.CheckedState.Parent = Me.btnVeggi
        Me.btnVeggi.CustomImages.Parent = Me.btnVeggi
        Me.btnVeggi.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnVeggi.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnVeggi.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnVeggi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnVeggi.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnVeggi.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnVeggi.HoverState.Font = New System.Drawing.Font("Segoe UI", 9.900001!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVeggi.HoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnVeggi.HoverState.Parent = Me.btnVeggi
        Me.btnVeggi.Location = New System.Drawing.Point(12, 854)
        Me.btnVeggi.Name = "btnVeggi"
        Me.btnVeggi.ShadowDecoration.Parent = Me.btnVeggi
        Me.btnVeggi.Size = New System.Drawing.Size(267, 92)
        Me.btnVeggi.TabIndex = 11
        Me.btnVeggi.Text = "Vegetables"
        Me.btnVeggi.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase
        '
        'btnFruits
        '
        Me.btnFruits.Animated = True
        Me.btnFruits.AutoRoundedCorners = True
        Me.btnFruits.BorderRadius = 45
        Me.btnFruits.CheckedState.Parent = Me.btnFruits
        Me.btnFruits.CustomImages.Parent = Me.btnFruits
        Me.btnFruits.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnFruits.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnFruits.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnFruits.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnFruits.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnFruits.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnFruits.HoverState.Font = New System.Drawing.Font("Segoe UI", 9.900001!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFruits.HoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnFruits.HoverState.Parent = Me.btnFruits
        Me.btnFruits.Location = New System.Drawing.Point(12, 756)
        Me.btnFruits.Name = "btnFruits"
        Me.btnFruits.ShadowDecoration.Parent = Me.btnFruits
        Me.btnFruits.Size = New System.Drawing.Size(267, 92)
        Me.btnFruits.TabIndex = 11
        Me.btnFruits.Text = "Fruits"
        Me.btnFruits.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase
        '
        'btnDelete
        '
        Me.btnDelete.AutoRoundedCorners = True
        Me.btnDelete.BorderRadius = 40
        Me.btnDelete.CheckedState.Parent = Me.btnDelete
        Me.btnDelete.CustomImages.Parent = Me.btnDelete
        Me.btnDelete.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnDelete.FillColor2 = System.Drawing.Color.Black
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnDelete.ForeColor = System.Drawing.Color.Red
        Me.btnDelete.HoverState.FillColor = System.Drawing.Color.Black
        Me.btnDelete.HoverState.FillColor2 = System.Drawing.Color.Black
        Me.btnDelete.HoverState.Font = New System.Drawing.Font("Segoe UI", 11.1!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.HoverState.ForeColor = System.Drawing.Color.Red
        Me.btnDelete.HoverState.Parent = Me.btnDelete
        Me.btnDelete.Location = New System.Drawing.Point(67, 23)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.ShadowDecoration.Parent = Me.btnDelete
        Me.btnDelete.Size = New System.Drawing.Size(279, 82)
        Me.btnDelete.TabIndex = 9
        Me.btnDelete.Text = "Delete"
        '
        'AddCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16.0!, 31.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(3014, 1588)
        Me.Controls.Add(Me.ListView1)
        Me.Controls.Add(Me.Guna2Panel2)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.Controls.Add(Me.Guna2GradientPanel1)
        Me.Name = "AddCustomer"
        Me.Text = "AddCustomer"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Guna2Panel2.ResumeLayout(False)
        Me.Guna2Panel2.PerformLayout()
        Me.GunaPanel1.ResumeLayout(False)
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2GradientPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2Panel2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblDashBoard As Guna.UI.WinForms.GunaLabel
    Friend WithEvents lblProfile1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btnSearch As Guna.UI2.WinForms.Guna2GradientTileButton
    Friend WithEvents ListView1 As ListView
    Friend WithEvents ID As ColumnHeader
    Friend WithEvents First_Name As ColumnHeader
    Friend WithEvents Last_Name As ColumnHeader
    Friend WithEvents Contact As ColumnHeader
    Friend WithEvents Adderss As ColumnHeader
    Friend WithEvents Emergency_Contact As ColumnHeader
    Friend WithEvents Storage_Address As ColumnHeader
    Friend WithEvents Item_Type As ColumnHeader
    Friend WithEvents Date_Recieved As ColumnHeader
    Friend WithEvents Pick_UpDate As ColumnHeader
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Panel3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaPanel1 As Guna.UI.WinForms.GunaPanel
    Friend WithEvents btnSearchCtm As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Panel4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnEdit As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents btnSeafood As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnFstocks As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnVeggi As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnFruits As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Quantity As ColumnHeader
    Friend WithEvents Total_Price As ColumnHeader
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2GradientButton
End Class
