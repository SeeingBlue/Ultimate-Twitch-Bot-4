<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCommands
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
        Me.components = New System.ComponentModel.Container()
        Dim ListViewGroup1 As System.Windows.Forms.ListViewGroup = New System.Windows.Forms.ListViewGroup("Admin Commands", System.Windows.Forms.HorizontalAlignment.Left)
        Dim ListViewGroup2 As System.Windows.Forms.ListViewGroup = New System.Windows.Forms.ListViewGroup("Mod Commands", System.Windows.Forms.HorizontalAlignment.Left)
        Dim ListViewGroup3 As System.Windows.Forms.ListViewGroup = New System.Windows.Forms.ListViewGroup("Viewer Commands", System.Windows.Forms.HorizontalAlignment.Left)
        Dim ListViewGroup4 As System.Windows.Forms.ListViewGroup = New System.Windows.Forms.ListViewGroup("Custom", System.Windows.Forms.HorizontalAlignment.Left)
        Me.lvCommands = New System.Windows.Forms.ListView()
        Me.colName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.mnuLVCommands = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuLvDel = New System.Windows.Forms.ToolStripMenuItem()
        Me.txtKeyword = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.txtpResponse = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ttMain = New System.Windows.Forms.ToolTip(Me.components)
        Me.lbPerms = New System.Windows.Forms.ListBox()
        Me.mnulbPerms = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnulbDel = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnPermAdd = New System.Windows.Forms.Button()
        Me.btnVariables = New System.Windows.Forms.Button()
        Me.txtnResponse = New System.Windows.Forms.TextBox()
        Me.txteResponse = New System.Windows.Forms.TextBox()
        Me.numCost = New System.Windows.Forms.NumericUpDown()
        Me.numGlobalCd = New System.Windows.Forms.NumericUpDown()
        Me.numCooldown = New System.Windows.Forms.NumericUpDown()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtPerms = New System.Windows.Forms.TextBox()
        Me.chkEnabled = New System.Windows.Forms.CheckBox()
        Me.mnuLVCommands.SuspendLayout()
        Me.mnulbPerms.SuspendLayout()
        CType(Me.numCost, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numGlobalCd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numCooldown, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lvCommands
        '
        Me.lvCommands.BackColor = System.Drawing.Color.FromArgb(CType(CType(75, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.lvCommands.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colName})
        Me.lvCommands.ContextMenuStrip = Me.mnuLVCommands
        Me.lvCommands.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lvCommands.FullRowSelect = True
        ListViewGroup1.Header = "Admin Commands"
        ListViewGroup1.Name = "lvgAdmin"
        ListViewGroup2.Header = "Mod Commands"
        ListViewGroup2.Name = "lvgMods"
        ListViewGroup3.Header = "Viewer Commands"
        ListViewGroup3.Name = "lvgViewers"
        ListViewGroup4.Header = "Custom"
        ListViewGroup4.Name = "lvgCustom"
        Me.lvCommands.Groups.AddRange(New System.Windows.Forms.ListViewGroup() {ListViewGroup1, ListViewGroup2, ListViewGroup3, ListViewGroup4})
        Me.lvCommands.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None
        Me.lvCommands.HideSelection = False
        Me.lvCommands.Location = New System.Drawing.Point(12, 28)
        Me.lvCommands.MultiSelect = False
        Me.lvCommands.Name = "lvCommands"
        Me.lvCommands.Size = New System.Drawing.Size(174, 512)
        Me.lvCommands.Sorting = System.Windows.Forms.SortOrder.Ascending
        Me.lvCommands.TabIndex = 0
        Me.ttMain.SetToolTip(Me.lvCommands, "List of available commands." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Right-click to delete.")
        Me.lvCommands.UseCompatibleStateImageBehavior = False
        Me.lvCommands.View = System.Windows.Forms.View.Details
        '
        'colName
        '
        Me.colName.Text = "Name"
        Me.colName.Width = 152
        '
        'mnuLVCommands
        '
        Me.mnuLVCommands.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuLvDel})
        Me.mnuLVCommands.Name = "mnuLVCommands"
        Me.mnuLVCommands.Size = New System.Drawing.Size(108, 26)
        '
        'mnuLvDel
        '
        Me.mnuLvDel.Name = "mnuLvDel"
        Me.mnuLvDel.Size = New System.Drawing.Size(107, 22)
        Me.mnuLvDel.Text = "Delete"
        '
        'txtKeyword
        '
        Me.txtKeyword.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtKeyword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKeyword.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKeyword.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtKeyword.Location = New System.Drawing.Point(192, 44)
        Me.txtKeyword.MaxLength = 500
        Me.txtKeyword.Name = "txtKeyword"
        Me.txtKeyword.Size = New System.Drawing.Size(143, 21)
        Me.txtKeyword.TabIndex = 1
        Me.ttMain.SetToolTip(Me.txtKeyword, "Keyword of selected command or new command.")
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label15.Location = New System.Drawing.Point(189, 28)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(53, 13)
        Me.Label15.TabIndex = 59
        Me.Label15.Text = "Keyword:"
        '
        'txtDescription
        '
        Me.txtDescription.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescription.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescription.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtDescription.Location = New System.Drawing.Point(192, 93)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(379, 104)
        Me.txtDescription.TabIndex = 2
        Me.ttMain.SetToolTip(Me.txtDescription, "Description of selected command or new command.")
        '
        'txtpResponse
        '
        Me.txtpResponse.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtpResponse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtpResponse.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpResponse.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtpResponse.Location = New System.Drawing.Point(192, 225)
        Me.txtpResponse.MaxLength = 500
        Me.txtpResponse.Multiline = True
        Me.txtpResponse.Name = "txtpResponse"
        Me.txtpResponse.Size = New System.Drawing.Size(379, 37)
        Me.txtpResponse.TabIndex = 3
        Me.ttMain.SetToolTip(Me.txtpResponse, "Positive Response of selected command or new command." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Returns when command is ex" &
        "ecuted successfully.")
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label1.Location = New System.Drawing.Point(285, 477)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 11)
        Me.Label1.TabIndex = 65
        Me.Label1.Text = "Seconds"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label2.Location = New System.Drawing.Point(285, 527)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 11)
        Me.Label2.TabIndex = 66
        Me.Label2.Text = "Seconds:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label3.Location = New System.Drawing.Point(189, 77)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 13)
        Me.Label3.TabIndex = 67
        Me.Label3.Text = "Description:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label4.Location = New System.Drawing.Point(189, 209)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(98, 13)
        Me.Label4.TabIndex = 68
        Me.Label4.Text = "Positive Response:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label5.Location = New System.Drawing.Point(189, 404)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(33, 13)
        Me.Label5.TabIndex = 69
        Me.Label5.Text = "Cost:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label6.Location = New System.Drawing.Point(189, 452)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(58, 13)
        Me.Label6.TabIndex = 70
        Me.Label6.Text = "Cooldown:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label7.Location = New System.Drawing.Point(189, 501)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(90, 13)
        Me.Label7.TabIndex = 72
        Me.Label7.Text = "Global Cooldown:"
        '
        'lbPerms
        '
        Me.lbPerms.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.lbPerms.ContextMenuStrip = Me.mnulbPerms
        Me.lbPerms.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lbPerms.FormattingEnabled = True
        Me.lbPerms.Location = New System.Drawing.Point(577, 28)
        Me.lbPerms.Name = "lbPerms"
        Me.lbPerms.Size = New System.Drawing.Size(178, 485)
        Me.lbPerms.TabIndex = 78
        Me.ttMain.SetToolTip(Me.lbPerms, "List of individual viewers with permission to use selected or new command." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Right" &
        "-click to delete.")
        '
        'mnulbPerms
        '
        Me.mnulbPerms.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnulbDel})
        Me.mnulbPerms.Name = "mnuLVCommands"
        Me.mnulbPerms.Size = New System.Drawing.Size(108, 26)
        '
        'mnulbDel
        '
        Me.mnulbDel.Name = "mnulbDel"
        Me.mnulbDel.Size = New System.Drawing.Size(107, 22)
        Me.mnulbDel.Text = "Delete"
        '
        'btnPermAdd
        '
        Me.btnPermAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnPermAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPermAdd.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPermAdd.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnPermAdd.Location = New System.Drawing.Point(734, 519)
        Me.btnPermAdd.Name = "btnPermAdd"
        Me.btnPermAdd.Size = New System.Drawing.Size(21, 21)
        Me.btnPermAdd.TabIndex = 11
        Me.btnPermAdd.Text = "+"
        Me.ttMain.SetToolTip(Me.btnPermAdd, "Addition are saved instantly.")
        Me.btnPermAdd.UseVisualStyleBackColor = False
        '
        'btnVariables
        '
        Me.btnVariables.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnVariables.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVariables.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVariables.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnVariables.Location = New System.Drawing.Point(475, 417)
        Me.btnVariables.Name = "btnVariables"
        Me.btnVariables.Size = New System.Drawing.Size(96, 23)
        Me.btnVariables.TabIndex = 9
        Me.btnVariables.Text = "Variables"
        Me.ttMain.SetToolTip(Me.btnVariables, "List of variables for selected command.")
        Me.btnVariables.UseVisualStyleBackColor = False
        '
        'txtnResponse
        '
        Me.txtnResponse.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtnResponse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnResponse.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnResponse.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtnResponse.Location = New System.Drawing.Point(192, 290)
        Me.txtnResponse.MaxLength = 500
        Me.txtnResponse.Multiline = True
        Me.txtnResponse.Name = "txtnResponse"
        Me.txtnResponse.Size = New System.Drawing.Size(379, 37)
        Me.txtnResponse.TabIndex = 4
        Me.ttMain.SetToolTip(Me.txtnResponse, "Negative Response of selected command or new command." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Returns when command is no" &
        "t executed.")
        '
        'txteResponse
        '
        Me.txteResponse.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txteResponse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txteResponse.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txteResponse.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txteResponse.Location = New System.Drawing.Point(192, 355)
        Me.txteResponse.MaxLength = 500
        Me.txteResponse.Multiline = True
        Me.txteResponse.Name = "txteResponse"
        Me.txteResponse.Size = New System.Drawing.Size(379, 37)
        Me.txteResponse.TabIndex = 5
        Me.ttMain.SetToolTip(Me.txteResponse, "Error Response of selected command or new command." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Returns when command usage is" &
        " incorrect.")
        '
        'numCost
        '
        Me.numCost.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.numCost.DecimalPlaces = 2
        Me.numCost.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.numCost.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.numCost.Location = New System.Drawing.Point(192, 420)
        Me.numCost.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.numCost.Name = "numCost"
        Me.numCost.Size = New System.Drawing.Size(86, 20)
        Me.numCost.TabIndex = 8
        Me.ttMain.SetToolTip(Me.numCost, "Cost of selected command or new command.")
        '
        'numGlobalCd
        '
        Me.numGlobalCd.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.numGlobalCd.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.numGlobalCd.Location = New System.Drawing.Point(192, 517)
        Me.numGlobalCd.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numGlobalCd.Name = "numGlobalCd"
        Me.numGlobalCd.Size = New System.Drawing.Size(86, 20)
        Me.numGlobalCd.TabIndex = 7
        Me.ttMain.SetToolTip(Me.numGlobalCd, "Global cooldown time of selected command or new command.")
        '
        'numCooldown
        '
        Me.numCooldown.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.numCooldown.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.numCooldown.Location = New System.Drawing.Point(193, 468)
        Me.numCooldown.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numCooldown.Name = "numCooldown"
        Me.numCooldown.Size = New System.Drawing.Size(86, 20)
        Me.numCooldown.TabIndex = 6
        Me.ttMain.SetToolTip(Me.numCooldown, "Cooldown time of selected command or new command.")
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label9.Location = New System.Drawing.Point(12, 12)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(63, 13)
        Me.Label9.TabIndex = 76
        Me.Label9.Text = "Commands:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label10.Location = New System.Drawing.Point(574, 12)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(115, 13)
        Me.Label10.TabIndex = 77
        Me.Label10.Text = "Individual Permissions:"
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.Green
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnSave.Location = New System.Drawing.Point(525, 517)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(46, 23)
        Me.btnSave.TabIndex = 12
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.DarkRed
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnClear.Location = New System.Drawing.Point(525, 28)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(46, 23)
        Me.btnClear.TabIndex = 13
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label11.Location = New System.Drawing.Point(189, 274)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(104, 13)
        Me.Label11.TabIndex = 88
        Me.Label11.Text = "Negative Response:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label12.Location = New System.Drawing.Point(189, 339)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(85, 13)
        Me.Label12.TabIndex = 90
        Me.Label12.Text = "Error Response:"
        '
        'txtPerms
        '
        Me.txtPerms.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtPerms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPerms.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPerms.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtPerms.Location = New System.Drawing.Point(586, 519)
        Me.txtPerms.Name = "txtPerms"
        Me.txtPerms.Size = New System.Drawing.Size(142, 21)
        Me.txtPerms.TabIndex = 10
        '
        'chkEnabled
        '
        Me.chkEnabled.AutoSize = True
        Me.chkEnabled.Checked = True
        Me.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkEnabled.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.chkEnabled.Location = New System.Drawing.Point(350, 45)
        Me.chkEnabled.Name = "chkEnabled"
        Me.chkEnabled.Size = New System.Drawing.Size(65, 17)
        Me.chkEnabled.TabIndex = 91
        Me.chkEnabled.Text = "Enabled"
        Me.chkEnabled.UseVisualStyleBackColor = True
        '
        'frmCommands
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(767, 552)
        Me.Controls.Add(Me.chkEnabled)
        Me.Controls.Add(Me.numCooldown)
        Me.Controls.Add(Me.numGlobalCd)
        Me.Controls.Add(Me.numCost)
        Me.Controls.Add(Me.txtPerms)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txteResponse)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtnResponse)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnVariables)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnPermAdd)
        Me.Controls.Add(Me.lbPerms)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtpResponse)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.txtKeyword)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.lvCommands)
        Me.Name = "frmCommands"
        Me.Text = "Commands"
        Me.mnuLVCommands.ResumeLayout(False)
        Me.mnulbPerms.ResumeLayout(False)
        CType(Me.numCost, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numGlobalCd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numCooldown, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lvCommands As ListView
    Friend WithEvents txtKeyword As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents txtpResponse As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents ttMain As ToolTip
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents lbPerms As ListBox
    Friend WithEvents btnPermAdd As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnVariables As Button
    Friend WithEvents mnuLVCommands As ContextMenuStrip
    Friend WithEvents mnuLvDel As ToolStripMenuItem
    Friend WithEvents btnClear As Button
    Friend WithEvents Label11 As Label
    Friend WithEvents txtnResponse As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txteResponse As TextBox
    Friend WithEvents colName As ColumnHeader
    Friend WithEvents mnulbPerms As ContextMenuStrip
    Friend WithEvents mnulbDel As ToolStripMenuItem
    Friend WithEvents txtPerms As TextBox
    Friend WithEvents numCost As NumericUpDown
    Friend WithEvents numGlobalCd As NumericUpDown
    Friend WithEvents numCooldown As NumericUpDown
    Friend WithEvents chkEnabled As CheckBox
End Class
