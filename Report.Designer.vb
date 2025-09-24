<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Report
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
        Me.btnSearchCtm = New Guna.UI2.WinForms.Guna2Button()
        Me.GunaPanel1 = New Guna.UI.WinForms.GunaPanel()
        Me.txtGenerate = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2Panel5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblReport = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ID = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Full_Name = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Contact = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Adderss = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Item_Type = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Quantity = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Pick_UpDate = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Total_Price = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Guna2Panel2.SuspendLayout()
        Me.GunaPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Guna2Panel2
        '
        Me.Guna2Panel2.BackColor = System.Drawing.Color.Black
        Me.Guna2Panel2.Controls.Add(Me.btnSearchCtm)
        Me.Guna2Panel2.Controls.Add(Me.GunaPanel1)
        Me.Guna2Panel2.Controls.Add(Me.Guna2Panel5)
        Me.Guna2Panel2.Controls.Add(Me.lblReport)
        Me.Guna2Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Guna2Panel2.Location = New System.Drawing.Point(311, 0)
        Me.Guna2Panel2.Name = "Guna2Panel2"
        Me.Guna2Panel2.ShadowDecoration.BorderRadius = 10
        Me.Guna2Panel2.ShadowDecoration.Color = System.Drawing.Color.LightGray
        Me.Guna2Panel2.ShadowDecoration.Enabled = True
        Me.Guna2Panel2.ShadowDecoration.Parent = Me.Guna2Panel2
        Me.Guna2Panel2.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0)
        Me.Guna2Panel2.Size = New System.Drawing.Size(2718, 98)
        Me.Guna2Panel2.TabIndex = 2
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
        Me.btnSearchCtm.Location = New System.Drawing.Point(2423, 12)
        Me.btnSearchCtm.Name = "btnSearchCtm"
        Me.btnSearchCtm.ShadowDecoration.Parent = Me.btnSearchCtm
        Me.btnSearchCtm.Size = New System.Drawing.Size(176, 70)
        Me.btnSearchCtm.TabIndex = 12
        Me.btnSearchCtm.Text = "Search"
        '
        'GunaPanel1
        '
        Me.GunaPanel1.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.GunaPanel1.Controls.Add(Me.txtGenerate)
        Me.GunaPanel1.Location = New System.Drawing.Point(1935, 12)
        Me.GunaPanel1.Name = "GunaPanel1"
        Me.GunaPanel1.Size = New System.Drawing.Size(458, 71)
        Me.GunaPanel1.TabIndex = 11
        '
        'txtGenerate
        '
        Me.txtGenerate.AutoRoundedCorners = True
        Me.txtGenerate.BackColor = System.Drawing.Color.Transparent
        Me.txtGenerate.BorderRadius = 34
        Me.txtGenerate.BorderThickness = 2
        Me.txtGenerate.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtGenerate.DefaultText = ""
        Me.txtGenerate.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtGenerate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtGenerate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtGenerate.DisabledState.Parent = Me.txtGenerate
        Me.txtGenerate.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtGenerate.Dock = System.Windows.Forms.DockStyle.Right
        Me.txtGenerate.FillColor = System.Drawing.Color.Black
        Me.txtGenerate.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtGenerate.FocusedState.Parent = Me.txtGenerate
        Me.txtGenerate.Font = New System.Drawing.Font("Segoe UI", 9.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.txtGenerate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtGenerate.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtGenerate.HoverState.Parent = Me.txtGenerate
        Me.txtGenerate.Location = New System.Drawing.Point(34, 0)
        Me.txtGenerate.Margin = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.txtGenerate.Name = "txtGenerate"
        Me.txtGenerate.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtGenerate.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtGenerate.PlaceholderText = "Generate"
        Me.txtGenerate.SelectedText = ""
        Me.txtGenerate.ShadowDecoration.Parent = Me.txtGenerate
        Me.txtGenerate.Size = New System.Drawing.Size(424, 71)
        Me.txtGenerate.TabIndex = 9
        '
        'Guna2Panel5
        '
        Me.Guna2Panel5.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Guna2Panel5.BorderRadius = 20
        Me.Guna2Panel5.Dock = System.Windows.Forms.DockStyle.Right
        Me.Guna2Panel5.Location = New System.Drawing.Point(2618, 0)
        Me.Guna2Panel5.Name = "Guna2Panel5"
        Me.Guna2Panel5.ShadowDecoration.Parent = Me.Guna2Panel5
        Me.Guna2Panel5.Size = New System.Drawing.Size(100, 98)
        Me.Guna2Panel5.TabIndex = 4
        '
        'lblReport
        '
        Me.lblReport.AutoSize = True
        Me.lblReport.BackColor = System.Drawing.Color.Transparent
        Me.lblReport.Font = New System.Drawing.Font("Segoe UI", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblReport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblReport.Location = New System.Drawing.Point(1086, 11)
        Me.lblReport.Name = "lblReport"
        Me.lblReport.Size = New System.Drawing.Size(236, 72)
        Me.lblReport.TabIndex = 1
        Me.lblReport.Text = "REPORT"
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.Guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(311, 1591)
        Me.Guna2GradientPanel1.TabIndex = 11
        '
        'ListView1
        '
        Me.ListView1.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ID, Me.Full_Name, Me.Contact, Me.Adderss, Me.Item_Type, Me.Quantity, Me.Pick_UpDate, Me.Total_Price})
        Me.ListView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ListView1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListView1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ListView1.FullRowSelect = True
        Me.ListView1.GridLines = True
        Me.ListView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(311, 98)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(2718, 1493)
        Me.ListView1.TabIndex = 14
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ID
        '
        Me.ID.Text = "ID"
        Me.ID.Width = 100
        '
        'Full_Name
        '
        Me.Full_Name.Text = "Full_Name"
        Me.Full_Name.Width = 200
        '
        'Contact
        '
        Me.Contact.Text = "Contact"
        Me.Contact.Width = 200
        '
        'Adderss
        '
        Me.Adderss.Text = "Adderss"
        Me.Adderss.Width = 250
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
        'Report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16.0!, 31.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(3029, 1591)
        Me.Controls.Add(Me.ListView1)
        Me.Controls.Add(Me.Guna2Panel2)
        Me.Controls.Add(Me.Guna2GradientPanel1)
        Me.Name = "Report"
        Me.Text = "Report"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Guna2Panel2.ResumeLayout(False)
        Me.Guna2Panel2.PerformLayout()
        Me.GunaPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2Panel2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Panel5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblReport As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents ListView1 As ListView
    Friend WithEvents ID As ColumnHeader
    Friend WithEvents Full_Name As ColumnHeader
    Friend WithEvents Contact As ColumnHeader
    Friend WithEvents Adderss As ColumnHeader
    Friend WithEvents Item_Type As ColumnHeader
    Friend WithEvents Quantity As ColumnHeader
    Friend WithEvents Pick_UpDate As ColumnHeader
    Friend WithEvents Total_Price As ColumnHeader
    Friend WithEvents GunaPanel1 As Guna.UI.WinForms.GunaPanel
    Friend WithEvents txtGenerate As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSearchCtm As Guna.UI2.WinForms.Guna2Button
End Class
