<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Me.components = New System.ComponentModel.Container()
        Me.lblNotificationCount = New System.Windows.Forms.Label()
        Me.flpAlerts = New System.Windows.Forms.FlowLayoutPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.lblUptime = New System.Windows.Forms.Label()
        Me.lblChatters = New System.Windows.Forms.Label()
        Me.lblViewers = New System.Windows.Forms.Label()
        Me.lblGame = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.bgMain = New System.ComponentModel.BackgroundWorker()
        Me.MainSystemStatus = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel3 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblSystemStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ConnectToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuConnect = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDisconnect = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuTwitchAccs = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChannelsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAccounts = New System.Windows.Forms.ToolStripMenuItem()
        Me.OptionsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCurrencyRates = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCommands = New System.Windows.Forms.ToolStripMenuItem()
        Me.NotificationsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AllNotiticationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNotiAllOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNotiAllOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuAllColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRestoreDefault = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator10 = New System.Windows.Forms.ToolStripSeparator()
        Me.FollowerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFollowerOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFollowerOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator11 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuFollowerColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.HostToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHostOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHostOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator15 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuHostSetColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.SubToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSubOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSubOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuSubColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.ResubToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuResubOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuResubOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuResubColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.GIftedSubToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGiftSubOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGiftSubOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator8 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuGiftColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDonation = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDonationOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDonationOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator14 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuDonationColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.NewChatterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNewOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNewOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator13 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuNewColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.RaidToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRaidOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRaidOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator12 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuRaidColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.CommunityGiftToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCommunityGiftsOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCommunityGIftsOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator17 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuCommunityGiftsColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.BitsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBitsOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBitsOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator16 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuBitsColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.BitsTierUpgradeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBitsTierOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBitsTierOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator18 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuBitsTierColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.GiftRenewalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGiftUpdateOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGiftUpgradeOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator19 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuGiftUpgradeColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator9 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuNotiClearAll = New System.Windows.Forms.ToolStripMenuItem()
        Me.FollowerCheckToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFollowCheckOn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFollowCheckOff = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator20 = New System.Windows.Forms.ToolStripSeparator()
        Me.ModToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTimeout = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuUnban = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuHost = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRaid = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSubOnly = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSlowMode = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFollowerOnly = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuR9KMode = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEmoteOnly = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuClearChat = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHomePage = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDiscord = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.DevMenuToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTestNotify = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSetCustomChannel = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDevDash = New System.Windows.Forms.ToolStripMenuItem()
        Me.MainMenu = New System.Windows.Forms.MenuStrip()
        Me.mnuStream = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStreamInfo = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStreamHealth = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStreamPreview = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStreamMarkers = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStreamStats = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStreamChat = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStreamRaidHost = New System.Windows.Forms.ToolStripMenuItem()
        Me.MainBotStatus = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblCasterStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblBotStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ttMain = New System.Windows.Forms.ToolTip(Me.components)
        Me.dlgColor = New System.Windows.Forms.ColorDialog()
        Me.bgFullLoad = New System.ComponentModel.BackgroundWorker()
        Me.bgMsgs = New System.ComponentModel.BackgroundWorker()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MainSystemStatus.SuspendLayout()
        Me.MainMenu.SuspendLayout()
        Me.MainBotStatus.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblNotificationCount
        '
        Me.lblNotificationCount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNotificationCount.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblNotificationCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblNotificationCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblNotificationCount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNotificationCount.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblNotificationCount.Location = New System.Drawing.Point(263, 193)
        Me.lblNotificationCount.Name = "lblNotificationCount"
        Me.lblNotificationCount.Size = New System.Drawing.Size(36, 17)
        Me.lblNotificationCount.TabIndex = 103
        Me.lblNotificationCount.Text = "0"
        Me.lblNotificationCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'flpAlerts
        '
        Me.flpAlerts.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpAlerts.AutoScroll = True
        Me.flpAlerts.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.flpAlerts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flpAlerts.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpAlerts.Location = New System.Drawing.Point(12, 217)
        Me.flpAlerts.Name = "flpAlerts"
        Me.flpAlerts.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.flpAlerts.Size = New System.Drawing.Size(296, 149)
        Me.flpAlerts.TabIndex = 98
        Me.flpAlerts.WrapContents = False
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(12, 190)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(296, 24)
        Me.Label1.TabIndex = 97
        Me.Label1.Text = "Notifications"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picLogo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picLogo.Location = New System.Drawing.Point(12, 97)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(91, 90)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picLogo.TabIndex = 94
        Me.picLogo.TabStop = False
        '
        'Label30
        '
        Me.Label30.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.Label30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label30.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label30.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label30.Location = New System.Drawing.Point(104, 157)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(71, 30)
        Me.Label30.TabIndex = 92
        Me.Label30.Text = "Uptime:"
        Me.Label30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label28
        '
        Me.Label28.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.Label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label28.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label28.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label28.Location = New System.Drawing.Point(104, 127)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(71, 30)
        Me.Label28.TabIndex = 90
        Me.Label28.Text = "Chatters:"
        Me.Label28.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label26
        '
        Me.Label26.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.Label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label26.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label26.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label26.Location = New System.Drawing.Point(104, 97)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(71, 30)
        Me.Label26.TabIndex = 86
        Me.Label26.Text = "Viewers:"
        Me.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblUptime
        '
        Me.lblUptime.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUptime.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblUptime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblUptime.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblUptime.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUptime.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblUptime.Location = New System.Drawing.Point(172, 157)
        Me.lblUptime.Name = "lblUptime"
        Me.lblUptime.Size = New System.Drawing.Size(136, 30)
        Me.lblUptime.TabIndex = 93
        Me.lblUptime.Tag = ""
        Me.lblUptime.Text = "00 Hr(s) 00 Min(s)"
        Me.lblUptime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblChatters
        '
        Me.lblChatters.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblChatters.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblChatters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblChatters.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblChatters.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChatters.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblChatters.Location = New System.Drawing.Point(172, 127)
        Me.lblChatters.Name = "lblChatters"
        Me.lblChatters.Size = New System.Drawing.Size(136, 30)
        Me.lblChatters.TabIndex = 91
        Me.lblChatters.Text = "0"
        Me.lblChatters.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblViewers
        '
        Me.lblViewers.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblViewers.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblViewers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblViewers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblViewers.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblViewers.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblViewers.Location = New System.Drawing.Point(172, 97)
        Me.lblViewers.Name = "lblViewers"
        Me.lblViewers.Size = New System.Drawing.Size(136, 30)
        Me.lblViewers.TabIndex = 89
        Me.lblViewers.Text = "0"
        Me.lblViewers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblGame
        '
        Me.lblGame.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblGame.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblGame.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblGame.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGame.ForeColor = System.Drawing.Color.ForestGreen
        Me.lblGame.Location = New System.Drawing.Point(12, 63)
        Me.lblGame.Name = "lblGame"
        Me.lblGame.Size = New System.Drawing.Size(296, 30)
        Me.lblGame.TabIndex = 88
        Me.lblGame.Text = "-- No Game --"
        Me.lblGame.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(12, 33)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(296, 30)
        Me.lblTitle.TabIndex = 85
        Me.lblTitle.Text = "-- No Title  --"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bgMain
        '
        Me.bgMain.WorkerReportsProgress = True
        Me.bgMain.WorkerSupportsCancellation = True
        '
        'MainSystemStatus
        '
        Me.MainSystemStatus.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel3, Me.lblSystemStatus})
        Me.MainSystemStatus.Location = New System.Drawing.Point(0, 397)
        Me.MainSystemStatus.Name = "MainSystemStatus"
        Me.MainSystemStatus.Size = New System.Drawing.Size(320, 24)
        Me.MainSystemStatus.TabIndex = 107
        Me.MainSystemStatus.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel3
        '
        Me.ToolStripStatusLabel3.BorderSides = CType(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.ToolStripStatusLabel3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel3.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        Me.ToolStripStatusLabel3.Size = New System.Drawing.Size(49, 19)
        Me.ToolStripStatusLabel3.Text = "Status:"
        '
        'lblSystemStatus
        '
        Me.lblSystemStatus.ActiveLinkColor = System.Drawing.Color.Red
        Me.lblSystemStatus.BorderSides = CType(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Top Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.lblSystemStatus.ForeColor = System.Drawing.Color.LimeGreen
        Me.lblSystemStatus.Name = "lblSystemStatus"
        Me.lblSystemStatus.Size = New System.Drawing.Size(256, 19)
        Me.lblSystemStatus.Spring = True
        Me.lblSystemStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ConnectToolStripMenuItem
        '
        Me.ConnectToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuConnect, Me.mnuDisconnect, Me.ToolStripSeparator4, Me.mnuTwitchAccs, Me.ToolStripSeparator5, Me.mnuExit})
        Me.ConnectToolStripMenuItem.Name = "ConnectToolStripMenuItem"
        Me.ConnectToolStripMenuItem.Size = New System.Drawing.Size(53, 20)
        Me.ConnectToolStripMenuItem.Text = "&Twitch"
        '
        'mnuConnect
        '
        Me.mnuConnect.Name = "mnuConnect"
        Me.mnuConnect.Size = New System.Drawing.Size(180, 22)
        Me.mnuConnect.Text = "&Connect"
        '
        'mnuDisconnect
        '
        Me.mnuDisconnect.Name = "mnuDisconnect"
        Me.mnuDisconnect.Size = New System.Drawing.Size(180, 22)
        Me.mnuDisconnect.Text = "&Disconnect"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(177, 6)
        '
        'mnuTwitchAccs
        '
        Me.mnuTwitchAccs.Name = "mnuTwitchAccs"
        Me.mnuTwitchAccs.Size = New System.Drawing.Size(180, 22)
        Me.mnuTwitchAccs.Text = "Twitch &Accounts"
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(177, 6)
        '
        'mnuExit
        '
        Me.mnuExit.Name = "mnuExit"
        Me.mnuExit.Size = New System.Drawing.Size(180, 22)
        Me.mnuExit.Text = "E&xit"
        '
        'ChannelsToolStripMenuItem
        '
        Me.ChannelsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAccounts, Me.OptionsToolStripMenuItem})
        Me.ChannelsToolStripMenuItem.Name = "ChannelsToolStripMenuItem"
        Me.ChannelsToolStripMenuItem.Size = New System.Drawing.Size(61, 20)
        Me.ChannelsToolStripMenuItem.Text = "Settings"
        '
        'mnuAccounts
        '
        Me.mnuAccounts.Name = "mnuAccounts"
        Me.mnuAccounts.Size = New System.Drawing.Size(180, 22)
        Me.mnuAccounts.Text = "Online Accounts"
        '
        'OptionsToolStripMenuItem
        '
        Me.OptionsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuCurrencyRates, Me.mnuCommands, Me.NotificationsToolStripMenuItem, Me.FollowerCheckToolStripMenuItem})
        Me.OptionsToolStripMenuItem.Name = "OptionsToolStripMenuItem"
        Me.OptionsToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.OptionsToolStripMenuItem.Text = "Options"
        '
        'mnuCurrencyRates
        '
        Me.mnuCurrencyRates.Name = "mnuCurrencyRates"
        Me.mnuCurrencyRates.Size = New System.Drawing.Size(180, 22)
        Me.mnuCurrencyRates.Text = "Currency Rates"
        '
        'mnuCommands
        '
        Me.mnuCommands.Name = "mnuCommands"
        Me.mnuCommands.Size = New System.Drawing.Size(180, 22)
        Me.mnuCommands.Text = "Commands"
        '
        'NotificationsToolStripMenuItem
        '
        Me.NotificationsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AllNotiticationToolStripMenuItem, Me.ToolStripSeparator10, Me.FollowerToolStripMenuItem, Me.HostToolStripMenuItem, Me.SubToolStripMenuItem, Me.ResubToolStripMenuItem, Me.GIftedSubToolStripMenuItem, Me.mnuDonation, Me.NewChatterToolStripMenuItem, Me.RaidToolStripMenuItem, Me.CommunityGiftToolStripMenuItem, Me.BitsToolStripMenuItem, Me.BitsTierUpgradeToolStripMenuItem, Me.GiftRenewalToolStripMenuItem, Me.ToolStripSeparator9, Me.mnuNotiClearAll})
        Me.NotificationsToolStripMenuItem.Name = "NotificationsToolStripMenuItem"
        Me.NotificationsToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.NotificationsToolStripMenuItem.Text = "&Notifications"
        '
        'AllNotiticationToolStripMenuItem
        '
        Me.AllNotiticationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuNotiAllOn, Me.mnuNotiAllOff, Me.ToolStripSeparator3, Me.mnuAllColor, Me.mnuRestoreDefault})
        Me.AllNotiticationToolStripMenuItem.Name = "AllNotiticationToolStripMenuItem"
        Me.AllNotiticationToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.AllNotiticationToolStripMenuItem.Text = "All Notifications"
        '
        'mnuNotiAllOn
        '
        Me.mnuNotiAllOn.Name = "mnuNotiAllOn"
        Me.mnuNotiAllOn.Size = New System.Drawing.Size(180, 22)
        Me.mnuNotiAllOn.Text = "On"
        '
        'mnuNotiAllOff
        '
        Me.mnuNotiAllOff.Name = "mnuNotiAllOff"
        Me.mnuNotiAllOff.Size = New System.Drawing.Size(180, 22)
        Me.mnuNotiAllOff.Text = "Off"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(177, 6)
        '
        'mnuAllColor
        '
        Me.mnuAllColor.Name = "mnuAllColor"
        Me.mnuAllColor.Size = New System.Drawing.Size(180, 22)
        Me.mnuAllColor.Text = "Set Color"
        '
        'mnuRestoreDefault
        '
        Me.mnuRestoreDefault.Name = "mnuRestoreDefault"
        Me.mnuRestoreDefault.Size = New System.Drawing.Size(180, 22)
        Me.mnuRestoreDefault.Text = "Restore Defaults"
        '
        'ToolStripSeparator10
        '
        Me.ToolStripSeparator10.Name = "ToolStripSeparator10"
        Me.ToolStripSeparator10.Size = New System.Drawing.Size(177, 6)
        '
        'FollowerToolStripMenuItem
        '
        Me.FollowerToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFollowerOn, Me.mnuFollowerOff, Me.ToolStripSeparator11, Me.mnuFollowerColor})
        Me.FollowerToolStripMenuItem.Name = "FollowerToolStripMenuItem"
        Me.FollowerToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.FollowerToolStripMenuItem.Text = "Follower"
        '
        'mnuFollowerOn
        '
        Me.mnuFollowerOn.Name = "mnuFollowerOn"
        Me.mnuFollowerOn.Size = New System.Drawing.Size(180, 22)
        Me.mnuFollowerOn.Text = "On"
        '
        'mnuFollowerOff
        '
        Me.mnuFollowerOff.Name = "mnuFollowerOff"
        Me.mnuFollowerOff.Size = New System.Drawing.Size(180, 22)
        Me.mnuFollowerOff.Text = "Off"
        '
        'ToolStripSeparator11
        '
        Me.ToolStripSeparator11.Name = "ToolStripSeparator11"
        Me.ToolStripSeparator11.Size = New System.Drawing.Size(177, 6)
        '
        'mnuFollowerColor
        '
        Me.mnuFollowerColor.Name = "mnuFollowerColor"
        Me.mnuFollowerColor.Size = New System.Drawing.Size(180, 22)
        Me.mnuFollowerColor.Text = "Set Color"
        '
        'HostToolStripMenuItem
        '
        Me.HostToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuHostOn, Me.mnuHostOff, Me.ToolStripSeparator15, Me.mnuHostSetColor})
        Me.HostToolStripMenuItem.Name = "HostToolStripMenuItem"
        Me.HostToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.HostToolStripMenuItem.Text = "Host"
        '
        'mnuHostOn
        '
        Me.mnuHostOn.Name = "mnuHostOn"
        Me.mnuHostOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuHostOn.Text = "On"
        '
        'mnuHostOff
        '
        Me.mnuHostOff.Name = "mnuHostOff"
        Me.mnuHostOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuHostOff.Text = "Off"
        '
        'ToolStripSeparator15
        '
        Me.ToolStripSeparator15.Name = "ToolStripSeparator15"
        Me.ToolStripSeparator15.Size = New System.Drawing.Size(119, 6)
        '
        'mnuHostSetColor
        '
        Me.mnuHostSetColor.Name = "mnuHostSetColor"
        Me.mnuHostSetColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuHostSetColor.Text = "Set Color"
        '
        'SubToolStripMenuItem
        '
        Me.SubToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuSubOn, Me.mnuSubOff, Me.ToolStripSeparator6, Me.mnuSubColor})
        Me.SubToolStripMenuItem.Name = "SubToolStripMenuItem"
        Me.SubToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.SubToolStripMenuItem.Text = "Sub"
        '
        'mnuSubOn
        '
        Me.mnuSubOn.Name = "mnuSubOn"
        Me.mnuSubOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuSubOn.Text = "On"
        '
        'mnuSubOff
        '
        Me.mnuSubOff.Name = "mnuSubOff"
        Me.mnuSubOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuSubOff.Text = "Off"
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(119, 6)
        '
        'mnuSubColor
        '
        Me.mnuSubColor.Name = "mnuSubColor"
        Me.mnuSubColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuSubColor.Text = "Set Color"
        '
        'ResubToolStripMenuItem
        '
        Me.ResubToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuResubOn, Me.mnuResubOff, Me.ToolStripSeparator7, Me.mnuResubColor})
        Me.ResubToolStripMenuItem.Name = "ResubToolStripMenuItem"
        Me.ResubToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ResubToolStripMenuItem.Text = "Resub"
        '
        'mnuResubOn
        '
        Me.mnuResubOn.Name = "mnuResubOn"
        Me.mnuResubOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuResubOn.Text = "On"
        '
        'mnuResubOff
        '
        Me.mnuResubOff.Name = "mnuResubOff"
        Me.mnuResubOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuResubOff.Text = "Off"
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(119, 6)
        '
        'mnuResubColor
        '
        Me.mnuResubColor.Name = "mnuResubColor"
        Me.mnuResubColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuResubColor.Text = "Set Color"
        '
        'GIftedSubToolStripMenuItem
        '
        Me.GIftedSubToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGiftSubOn, Me.mnuGiftSubOff, Me.ToolStripSeparator8, Me.mnuGiftColor})
        Me.GIftedSubToolStripMenuItem.Name = "GIftedSubToolStripMenuItem"
        Me.GIftedSubToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.GIftedSubToolStripMenuItem.Text = "Gifted Sub"
        '
        'mnuGiftSubOn
        '
        Me.mnuGiftSubOn.Name = "mnuGiftSubOn"
        Me.mnuGiftSubOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuGiftSubOn.Text = "On"
        '
        'mnuGiftSubOff
        '
        Me.mnuGiftSubOff.Name = "mnuGiftSubOff"
        Me.mnuGiftSubOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuGiftSubOff.Text = "Off"
        '
        'ToolStripSeparator8
        '
        Me.ToolStripSeparator8.Name = "ToolStripSeparator8"
        Me.ToolStripSeparator8.Size = New System.Drawing.Size(119, 6)
        '
        'mnuGiftColor
        '
        Me.mnuGiftColor.Name = "mnuGiftColor"
        Me.mnuGiftColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuGiftColor.Text = "Set Color"
        '
        'mnuDonation
        '
        Me.mnuDonation.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuDonationOn, Me.mnuDonationOff, Me.ToolStripSeparator14, Me.mnuDonationColor})
        Me.mnuDonation.Name = "mnuDonation"
        Me.mnuDonation.Size = New System.Drawing.Size(180, 22)
        Me.mnuDonation.Text = "Donation"
        '
        'mnuDonationOn
        '
        Me.mnuDonationOn.Name = "mnuDonationOn"
        Me.mnuDonationOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuDonationOn.Text = "On"
        '
        'mnuDonationOff
        '
        Me.mnuDonationOff.Name = "mnuDonationOff"
        Me.mnuDonationOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuDonationOff.Text = "Off"
        '
        'ToolStripSeparator14
        '
        Me.ToolStripSeparator14.Name = "ToolStripSeparator14"
        Me.ToolStripSeparator14.Size = New System.Drawing.Size(119, 6)
        '
        'mnuDonationColor
        '
        Me.mnuDonationColor.Name = "mnuDonationColor"
        Me.mnuDonationColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuDonationColor.Text = "Set Color"
        '
        'NewChatterToolStripMenuItem
        '
        Me.NewChatterToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuNewOn, Me.mnuNewOff, Me.ToolStripSeparator13, Me.mnuNewColor})
        Me.NewChatterToolStripMenuItem.Name = "NewChatterToolStripMenuItem"
        Me.NewChatterToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.NewChatterToolStripMenuItem.Text = "New Chatter"
        '
        'mnuNewOn
        '
        Me.mnuNewOn.Name = "mnuNewOn"
        Me.mnuNewOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuNewOn.Text = "On"
        '
        'mnuNewOff
        '
        Me.mnuNewOff.Name = "mnuNewOff"
        Me.mnuNewOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuNewOff.Text = "Off"
        '
        'ToolStripSeparator13
        '
        Me.ToolStripSeparator13.Name = "ToolStripSeparator13"
        Me.ToolStripSeparator13.Size = New System.Drawing.Size(119, 6)
        '
        'mnuNewColor
        '
        Me.mnuNewColor.Name = "mnuNewColor"
        Me.mnuNewColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuNewColor.Text = "Set Color"
        '
        'RaidToolStripMenuItem
        '
        Me.RaidToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuRaidOn, Me.mnuRaidOff, Me.ToolStripSeparator12, Me.mnuRaidColor})
        Me.RaidToolStripMenuItem.Name = "RaidToolStripMenuItem"
        Me.RaidToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.RaidToolStripMenuItem.Text = "Raid"
        '
        'mnuRaidOn
        '
        Me.mnuRaidOn.Name = "mnuRaidOn"
        Me.mnuRaidOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuRaidOn.Text = "On"
        '
        'mnuRaidOff
        '
        Me.mnuRaidOff.Name = "mnuRaidOff"
        Me.mnuRaidOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuRaidOff.Text = "Off"
        '
        'ToolStripSeparator12
        '
        Me.ToolStripSeparator12.Name = "ToolStripSeparator12"
        Me.ToolStripSeparator12.Size = New System.Drawing.Size(119, 6)
        '
        'mnuRaidColor
        '
        Me.mnuRaidColor.Name = "mnuRaidColor"
        Me.mnuRaidColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuRaidColor.Text = "Set Color"
        '
        'CommunityGiftToolStripMenuItem
        '
        Me.CommunityGiftToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuCommunityGiftsOn, Me.mnuCommunityGIftsOff, Me.ToolStripSeparator17, Me.mnuCommunityGiftsColor})
        Me.CommunityGiftToolStripMenuItem.Name = "CommunityGiftToolStripMenuItem"
        Me.CommunityGiftToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.CommunityGiftToolStripMenuItem.Text = "Community Gift"
        '
        'mnuCommunityGiftsOn
        '
        Me.mnuCommunityGiftsOn.Name = "mnuCommunityGiftsOn"
        Me.mnuCommunityGiftsOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuCommunityGiftsOn.Text = "On"
        '
        'mnuCommunityGIftsOff
        '
        Me.mnuCommunityGIftsOff.Name = "mnuCommunityGIftsOff"
        Me.mnuCommunityGIftsOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuCommunityGIftsOff.Text = "Off"
        '
        'ToolStripSeparator17
        '
        Me.ToolStripSeparator17.Name = "ToolStripSeparator17"
        Me.ToolStripSeparator17.Size = New System.Drawing.Size(119, 6)
        '
        'mnuCommunityGiftsColor
        '
        Me.mnuCommunityGiftsColor.Name = "mnuCommunityGiftsColor"
        Me.mnuCommunityGiftsColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuCommunityGiftsColor.Text = "Set Color"
        '
        'BitsToolStripMenuItem
        '
        Me.BitsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuBitsOn, Me.mnuBitsOff, Me.ToolStripSeparator16, Me.mnuBitsColor})
        Me.BitsToolStripMenuItem.Name = "BitsToolStripMenuItem"
        Me.BitsToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.BitsToolStripMenuItem.Text = "Bits"
        '
        'mnuBitsOn
        '
        Me.mnuBitsOn.Name = "mnuBitsOn"
        Me.mnuBitsOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuBitsOn.Text = "On"
        '
        'mnuBitsOff
        '
        Me.mnuBitsOff.Name = "mnuBitsOff"
        Me.mnuBitsOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuBitsOff.Text = "Off"
        '
        'ToolStripSeparator16
        '
        Me.ToolStripSeparator16.Name = "ToolStripSeparator16"
        Me.ToolStripSeparator16.Size = New System.Drawing.Size(119, 6)
        '
        'mnuBitsColor
        '
        Me.mnuBitsColor.Name = "mnuBitsColor"
        Me.mnuBitsColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuBitsColor.Text = "Set Color"
        '
        'BitsTierUpgradeToolStripMenuItem
        '
        Me.BitsTierUpgradeToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuBitsTierOn, Me.mnuBitsTierOff, Me.ToolStripSeparator18, Me.mnuBitsTierColor})
        Me.BitsTierUpgradeToolStripMenuItem.Name = "BitsTierUpgradeToolStripMenuItem"
        Me.BitsTierUpgradeToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.BitsTierUpgradeToolStripMenuItem.Text = "Bits Tier Upgrade"
        '
        'mnuBitsTierOn
        '
        Me.mnuBitsTierOn.Name = "mnuBitsTierOn"
        Me.mnuBitsTierOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuBitsTierOn.Text = "On"
        '
        'mnuBitsTierOff
        '
        Me.mnuBitsTierOff.Name = "mnuBitsTierOff"
        Me.mnuBitsTierOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuBitsTierOff.Text = "Off"
        '
        'ToolStripSeparator18
        '
        Me.ToolStripSeparator18.Name = "ToolStripSeparator18"
        Me.ToolStripSeparator18.Size = New System.Drawing.Size(119, 6)
        '
        'mnuBitsTierColor
        '
        Me.mnuBitsTierColor.Name = "mnuBitsTierColor"
        Me.mnuBitsTierColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuBitsTierColor.Text = "Set Color"
        '
        'GiftRenewalToolStripMenuItem
        '
        Me.GiftRenewalToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGiftUpdateOn, Me.mnuGiftUpgradeOff, Me.ToolStripSeparator19, Me.mnuGiftUpgradeColor})
        Me.GiftRenewalToolStripMenuItem.Name = "GiftRenewalToolStripMenuItem"
        Me.GiftRenewalToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.GiftRenewalToolStripMenuItem.Text = "Gift Renewal"
        '
        'mnuGiftUpdateOn
        '
        Me.mnuGiftUpdateOn.Name = "mnuGiftUpdateOn"
        Me.mnuGiftUpdateOn.Size = New System.Drawing.Size(122, 22)
        Me.mnuGiftUpdateOn.Text = "On"
        '
        'mnuGiftUpgradeOff
        '
        Me.mnuGiftUpgradeOff.Name = "mnuGiftUpgradeOff"
        Me.mnuGiftUpgradeOff.Size = New System.Drawing.Size(122, 22)
        Me.mnuGiftUpgradeOff.Text = "Off"
        '
        'ToolStripSeparator19
        '
        Me.ToolStripSeparator19.Name = "ToolStripSeparator19"
        Me.ToolStripSeparator19.Size = New System.Drawing.Size(119, 6)
        '
        'mnuGiftUpgradeColor
        '
        Me.mnuGiftUpgradeColor.Name = "mnuGiftUpgradeColor"
        Me.mnuGiftUpgradeColor.Size = New System.Drawing.Size(122, 22)
        Me.mnuGiftUpgradeColor.Text = "Set Color"
        '
        'ToolStripSeparator9
        '
        Me.ToolStripSeparator9.Name = "ToolStripSeparator9"
        Me.ToolStripSeparator9.Size = New System.Drawing.Size(177, 6)
        '
        'mnuNotiClearAll
        '
        Me.mnuNotiClearAll.Name = "mnuNotiClearAll"
        Me.mnuNotiClearAll.Size = New System.Drawing.Size(180, 22)
        Me.mnuNotiClearAll.Text = "Clear All"
        '
        'FollowerCheckToolStripMenuItem
        '
        Me.FollowerCheckToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFollowCheckOn, Me.mnuFollowCheckOff, Me.ToolStripSeparator20})
        Me.FollowerCheckToolStripMenuItem.Name = "FollowerCheckToolStripMenuItem"
        Me.FollowerCheckToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.FollowerCheckToolStripMenuItem.Text = "&Follower Check"
        '
        'mnuFollowCheckOn
        '
        Me.mnuFollowCheckOn.Name = "mnuFollowCheckOn"
        Me.mnuFollowCheckOn.Size = New System.Drawing.Size(180, 22)
        Me.mnuFollowCheckOn.Text = "&On"
        '
        'mnuFollowCheckOff
        '
        Me.mnuFollowCheckOff.Name = "mnuFollowCheckOff"
        Me.mnuFollowCheckOff.Size = New System.Drawing.Size(180, 22)
        Me.mnuFollowCheckOff.Text = "O&ff"
        '
        'ToolStripSeparator20
        '
        Me.ToolStripSeparator20.Name = "ToolStripSeparator20"
        Me.ToolStripSeparator20.Size = New System.Drawing.Size(177, 6)
        '
        'ModToolStripMenuItem
        '
        Me.ModToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuTimeout, Me.mnuBan, Me.mnuUnban, Me.ToolStripSeparator1, Me.mnuHost, Me.mnuRaid, Me.mnuSubOnly, Me.mnuSlowMode, Me.mnuFollowerOnly, Me.mnuR9KMode, Me.mnuEmoteOnly, Me.ToolStripSeparator2, Me.mnuClearChat})
        Me.ModToolStripMenuItem.Name = "ModToolStripMenuItem"
        Me.ModToolStripMenuItem.Size = New System.Drawing.Size(44, 20)
        Me.ModToolStripMenuItem.Text = "Mod"
        '
        'mnuTimeout
        '
        Me.mnuTimeout.Name = "mnuTimeout"
        Me.mnuTimeout.Size = New System.Drawing.Size(180, 22)
        Me.mnuTimeout.Text = "Timeout by Name"
        '
        'mnuBan
        '
        Me.mnuBan.Name = "mnuBan"
        Me.mnuBan.Size = New System.Drawing.Size(180, 22)
        Me.mnuBan.Text = "Ban by Name"
        '
        'mnuUnban
        '
        Me.mnuUnban.Name = "mnuUnban"
        Me.mnuUnban.Size = New System.Drawing.Size(180, 22)
        Me.mnuUnban.Text = "Unban by Name"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(177, 6)
        '
        'mnuHost
        '
        Me.mnuHost.Name = "mnuHost"
        Me.mnuHost.Size = New System.Drawing.Size(180, 22)
        Me.mnuHost.Text = "Host by Name"
        '
        'mnuRaid
        '
        Me.mnuRaid.Name = "mnuRaid"
        Me.mnuRaid.Size = New System.Drawing.Size(180, 22)
        Me.mnuRaid.Text = "Raid by Name"
        '
        'mnuSubOnly
        '
        Me.mnuSubOnly.Name = "mnuSubOnly"
        Me.mnuSubOnly.Size = New System.Drawing.Size(180, 22)
        Me.mnuSubOnly.Text = "Sub Only Toggle"
        '
        'mnuSlowMode
        '
        Me.mnuSlowMode.Name = "mnuSlowMode"
        Me.mnuSlowMode.Size = New System.Drawing.Size(180, 22)
        Me.mnuSlowMode.Text = "Slow Mode Toggle"
        '
        'mnuFollowerOnly
        '
        Me.mnuFollowerOnly.Name = "mnuFollowerOnly"
        Me.mnuFollowerOnly.Size = New System.Drawing.Size(180, 22)
        Me.mnuFollowerOnly.Text = "Follower Mode"
        '
        'mnuR9KMode
        '
        Me.mnuR9KMode.Name = "mnuR9KMode"
        Me.mnuR9KMode.Size = New System.Drawing.Size(180, 22)
        Me.mnuR9KMode.Text = "R9K Toggle"
        '
        'mnuEmoteOnly
        '
        Me.mnuEmoteOnly.Name = "mnuEmoteOnly"
        Me.mnuEmoteOnly.Size = New System.Drawing.Size(180, 22)
        Me.mnuEmoteOnly.Text = "Emote Only Toggle"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(177, 6)
        '
        'mnuClearChat
        '
        Me.mnuClearChat.Name = "mnuClearChat"
        Me.mnuClearChat.Size = New System.Drawing.Size(180, 22)
        Me.mnuClearChat.Text = "Clear Chat"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuHomePage, Me.mnuDiscord, Me.mnuAbout, Me.DevMenuToolStripMenuItem})
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(44, 20)
        Me.HelpToolStripMenuItem.Text = "&Help"
        '
        'mnuHomePage
        '
        Me.mnuHomePage.Name = "mnuHomePage"
        Me.mnuHomePage.Size = New System.Drawing.Size(180, 22)
        Me.mnuHomePage.Text = "&Homepage"
        '
        'mnuDiscord
        '
        Me.mnuDiscord.Name = "mnuDiscord"
        Me.mnuDiscord.Size = New System.Drawing.Size(180, 22)
        Me.mnuDiscord.Text = "&Discord"
        '
        'mnuAbout
        '
        Me.mnuAbout.Name = "mnuAbout"
        Me.mnuAbout.Size = New System.Drawing.Size(180, 22)
        Me.mnuAbout.Text = "&About"
        '
        'DevMenuToolStripMenuItem
        '
        Me.DevMenuToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuTestNotify, Me.mnuSetCustomChannel, Me.mnuDevDash})
        Me.DevMenuToolStripMenuItem.Name = "DevMenuToolStripMenuItem"
        Me.DevMenuToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.DevMenuToolStripMenuItem.Text = "Dev Menu"
        '
        'mnuTestNotify
        '
        Me.mnuTestNotify.Name = "mnuTestNotify"
        Me.mnuTestNotify.Size = New System.Drawing.Size(182, 22)
        Me.mnuTestNotify.Text = "Test Notification"
        '
        'mnuSetCustomChannel
        '
        Me.mnuSetCustomChannel.Name = "mnuSetCustomChannel"
        Me.mnuSetCustomChannel.Size = New System.Drawing.Size(182, 22)
        Me.mnuSetCustomChannel.Text = "Set Custom Channel"
        '
        'mnuDevDash
        '
        Me.mnuDevDash.Name = "mnuDevDash"
        Me.mnuDevDash.Size = New System.Drawing.Size(182, 22)
        Me.mnuDevDash.Text = "Dev Dash"
        '
        'MainMenu
        '
        Me.MainMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ConnectToolStripMenuItem, Me.mnuStream, Me.ChannelsToolStripMenuItem, Me.ModToolStripMenuItem, Me.HelpToolStripMenuItem})
        Me.MainMenu.Location = New System.Drawing.Point(0, 0)
        Me.MainMenu.Name = "MainMenu"
        Me.MainMenu.Size = New System.Drawing.Size(320, 24)
        Me.MainMenu.TabIndex = 105
        Me.MainMenu.Text = "MainMenu"
        '
        'mnuStream
        '
        Me.mnuStream.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuStreamInfo, Me.mnuStreamHealth, Me.mnuStreamPreview, Me.mnuStreamMarkers, Me.mnuStreamStats, Me.mnuStreamChat, Me.mnuStreamRaidHost})
        Me.mnuStream.Name = "mnuStream"
        Me.mnuStream.Size = New System.Drawing.Size(56, 20)
        Me.mnuStream.Text = "Stream"
        '
        'mnuStreamInfo
        '
        Me.mnuStreamInfo.Name = "mnuStreamInfo"
        Me.mnuStreamInfo.Size = New System.Drawing.Size(180, 22)
        Me.mnuStreamInfo.Text = "Information"
        '
        'mnuStreamHealth
        '
        Me.mnuStreamHealth.Name = "mnuStreamHealth"
        Me.mnuStreamHealth.Size = New System.Drawing.Size(180, 22)
        Me.mnuStreamHealth.Text = "Health"
        '
        'mnuStreamPreview
        '
        Me.mnuStreamPreview.Name = "mnuStreamPreview"
        Me.mnuStreamPreview.Size = New System.Drawing.Size(180, 22)
        Me.mnuStreamPreview.Text = "Preview"
        '
        'mnuStreamMarkers
        '
        Me.mnuStreamMarkers.Name = "mnuStreamMarkers"
        Me.mnuStreamMarkers.Size = New System.Drawing.Size(180, 22)
        Me.mnuStreamMarkers.Text = "Markers"
        '
        'mnuStreamStats
        '
        Me.mnuStreamStats.Name = "mnuStreamStats"
        Me.mnuStreamStats.Size = New System.Drawing.Size(180, 22)
        Me.mnuStreamStats.Text = "Stats"
        '
        'mnuStreamChat
        '
        Me.mnuStreamChat.Name = "mnuStreamChat"
        Me.mnuStreamChat.Size = New System.Drawing.Size(180, 22)
        Me.mnuStreamChat.Text = "Chat"
        '
        'mnuStreamRaidHost
        '
        Me.mnuStreamRaidHost.Name = "mnuStreamRaidHost"
        Me.mnuStreamRaidHost.Size = New System.Drawing.Size(180, 22)
        Me.mnuStreamRaidHost.Text = "Raid and Host"
        '
        'MainBotStatus
        '
        Me.MainBotStatus.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel2, Me.lblCasterStatus, Me.ToolStripStatusLabel1, Me.lblBotStatus})
        Me.MainBotStatus.Location = New System.Drawing.Point(0, 373)
        Me.MainBotStatus.Name = "MainBotStatus"
        Me.MainBotStatus.Size = New System.Drawing.Size(320, 24)
        Me.MainBotStatus.TabIndex = 108
        Me.MainBotStatus.Text = "MainStatus"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.BorderSides = CType(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.ToolStripStatusLabel2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel2.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(49, 19)
        Me.ToolStripStatusLabel2.Text = "Caster:"
        '
        'lblCasterStatus
        '
        Me.lblCasterStatus.BorderSides = CType(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Top Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.lblCasterStatus.ForeColor = System.Drawing.Color.Red
        Me.lblCasterStatus.Name = "lblCasterStatus"
        Me.lblCasterStatus.Size = New System.Drawing.Size(111, 19)
        Me.lblCasterStatus.Spring = True
        Me.lblCasterStatus.Text = "Disconnected"
        Me.lblCasterStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.BorderSides = CType(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.ToolStripStatusLabel1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel1.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(34, 19)
        Me.ToolStripStatusLabel1.Text = "Bot:"
        '
        'lblBotStatus
        '
        Me.lblBotStatus.BorderSides = CType(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Top Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.lblBotStatus.ForeColor = System.Drawing.Color.Red
        Me.lblBotStatus.Name = "lblBotStatus"
        Me.lblBotStatus.Size = New System.Drawing.Size(111, 19)
        Me.lblBotStatus.Spring = True
        Me.lblBotStatus.Text = "Disconnected"
        Me.lblBotStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'bgFullLoad
        '
        Me.bgFullLoad.WorkerReportsProgress = True
        Me.bgFullLoad.WorkerSupportsCancellation = True
        '
        'bgMsgs
        '
        Me.bgMsgs.WorkerSupportsCancellation = True
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(320, 421)
        Me.Controls.Add(Me.MainBotStatus)
        Me.Controls.Add(Me.MainSystemStatus)
        Me.Controls.Add(Me.MainMenu)
        Me.Controls.Add(Me.lblNotificationCount)
        Me.Controls.Add(Me.flpAlerts)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.picLogo)
        Me.Controls.Add(Me.Label30)
        Me.Controls.Add(Me.Label28)
        Me.Controls.Add(Me.Label26)
        Me.Controls.Add(Me.lblUptime)
        Me.Controls.Add(Me.lblChatters)
        Me.Controls.Add(Me.lblViewers)
        Me.Controls.Add(Me.lblGame)
        Me.Controls.Add(Me.lblTitle)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.Name = "frmMain"
        Me.Text = "Ultimate Twitch Bot"
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MainSystemStatus.ResumeLayout(False)
        Me.MainSystemStatus.PerformLayout()
        Me.MainMenu.ResumeLayout(False)
        Me.MainMenu.PerformLayout()
        Me.MainBotStatus.ResumeLayout(False)
        Me.MainBotStatus.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblNotificationCount As Label
    Friend WithEvents flpAlerts As FlowLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents Label30 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents lblUptime As Label
    Friend WithEvents lblChatters As Label
    Friend WithEvents lblViewers As Label
    Friend WithEvents lblGame As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents bgMain As System.ComponentModel.BackgroundWorker
    Friend WithEvents MainSystemStatus As StatusStrip
    Friend WithEvents ToolStripStatusLabel3 As ToolStripStatusLabel
    Friend WithEvents lblSystemStatus As ToolStripStatusLabel
    Friend WithEvents ConnectToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuConnect As ToolStripMenuItem
    Friend WithEvents mnuDisconnect As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents mnuTwitchAccs As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents mnuExit As ToolStripMenuItem
    Friend WithEvents ChannelsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ModToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuTimeout As ToolStripMenuItem
    Friend WithEvents mnuBan As ToolStripMenuItem
    Friend WithEvents mnuUnban As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents mnuHost As ToolStripMenuItem
    Friend WithEvents mnuRaid As ToolStripMenuItem
    Friend WithEvents mnuSubOnly As ToolStripMenuItem
    Friend WithEvents mnuSlowMode As ToolStripMenuItem
    Friend WithEvents mnuFollowerOnly As ToolStripMenuItem
    Friend WithEvents mnuR9KMode As ToolStripMenuItem
    Friend WithEvents mnuEmoteOnly As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents mnuClearChat As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuHomePage As ToolStripMenuItem
    Friend WithEvents mnuDiscord As ToolStripMenuItem
    Friend WithEvents mnuAbout As ToolStripMenuItem
    Friend WithEvents MainMenu As MenuStrip
    Friend WithEvents MainBotStatus As StatusStrip
    Friend WithEvents ToolStripStatusLabel2 As ToolStripStatusLabel
    Friend WithEvents lblCasterStatus As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents lblBotStatus As ToolStripStatusLabel
    Friend WithEvents ttMain As ToolTip
    Friend WithEvents DevMenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuTestNotify As ToolStripMenuItem
    Friend WithEvents dlgColor As ColorDialog
    Friend WithEvents mnuSetCustomChannel As ToolStripMenuItem
    Friend WithEvents mnuAccounts As ToolStripMenuItem
    Friend WithEvents bgFullLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents mnuStream As ToolStripMenuItem
    Friend WithEvents mnuStreamInfo As ToolStripMenuItem
    Friend WithEvents mnuStreamHealth As ToolStripMenuItem
    Friend WithEvents mnuStreamPreview As ToolStripMenuItem
    Friend WithEvents mnuStreamMarkers As ToolStripMenuItem
    Friend WithEvents mnuStreamStats As ToolStripMenuItem
    Friend WithEvents mnuStreamChat As ToolStripMenuItem
    Friend WithEvents mnuStreamRaidHost As ToolStripMenuItem
    Friend WithEvents mnuDevDash As ToolStripMenuItem
    Friend WithEvents OptionsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuCurrencyRates As ToolStripMenuItem
    Friend WithEvents mnuCommands As ToolStripMenuItem
    Friend WithEvents NotificationsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AllNotiticationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuNotiAllOn As ToolStripMenuItem
    Friend WithEvents mnuNotiAllOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents mnuAllColor As ToolStripMenuItem
    Friend WithEvents mnuRestoreDefault As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator10 As ToolStripSeparator
    Friend WithEvents FollowerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuFollowerOn As ToolStripMenuItem
    Friend WithEvents mnuFollowerOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator11 As ToolStripSeparator
    Friend WithEvents mnuFollowerColor As ToolStripMenuItem
    Friend WithEvents HostToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuHostOn As ToolStripMenuItem
    Friend WithEvents mnuHostOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator15 As ToolStripSeparator
    Friend WithEvents mnuHostSetColor As ToolStripMenuItem
    Friend WithEvents SubToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuSubOn As ToolStripMenuItem
    Friend WithEvents mnuSubOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator6 As ToolStripSeparator
    Friend WithEvents mnuSubColor As ToolStripMenuItem
    Friend WithEvents ResubToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuResubOn As ToolStripMenuItem
    Friend WithEvents mnuResubOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator7 As ToolStripSeparator
    Friend WithEvents mnuResubColor As ToolStripMenuItem
    Friend WithEvents GIftedSubToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuGiftSubOn As ToolStripMenuItem
    Friend WithEvents mnuGiftSubOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator8 As ToolStripSeparator
    Friend WithEvents mnuGiftColor As ToolStripMenuItem
    Friend WithEvents mnuDonation As ToolStripMenuItem
    Friend WithEvents mnuDonationOn As ToolStripMenuItem
    Friend WithEvents mnuDonationOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator14 As ToolStripSeparator
    Friend WithEvents mnuDonationColor As ToolStripMenuItem
    Friend WithEvents NewChatterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuNewOn As ToolStripMenuItem
    Friend WithEvents mnuNewOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator13 As ToolStripSeparator
    Friend WithEvents mnuNewColor As ToolStripMenuItem
    Friend WithEvents RaidToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuRaidOn As ToolStripMenuItem
    Friend WithEvents mnuRaidOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator12 As ToolStripSeparator
    Friend WithEvents mnuRaidColor As ToolStripMenuItem
    Friend WithEvents CommunityGiftToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuCommunityGiftsOn As ToolStripMenuItem
    Friend WithEvents mnuCommunityGIftsOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator17 As ToolStripSeparator
    Friend WithEvents mnuCommunityGiftsColor As ToolStripMenuItem
    Friend WithEvents BitsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuBitsOn As ToolStripMenuItem
    Friend WithEvents mnuBitsOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator16 As ToolStripSeparator
    Friend WithEvents mnuBitsColor As ToolStripMenuItem
    Friend WithEvents BitsTierUpgradeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuBitsTierOn As ToolStripMenuItem
    Friend WithEvents mnuBitsTierOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator18 As ToolStripSeparator
    Friend WithEvents mnuBitsTierColor As ToolStripMenuItem
    Friend WithEvents GiftRenewalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuGiftUpdateOn As ToolStripMenuItem
    Friend WithEvents mnuGiftUpgradeOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator19 As ToolStripSeparator
    Friend WithEvents mnuGiftUpgradeColor As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator9 As ToolStripSeparator
    Friend WithEvents mnuNotiClearAll As ToolStripMenuItem
    Friend WithEvents FollowerCheckToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuFollowCheckOn As ToolStripMenuItem
    Friend WithEvents mnuFollowCheckOff As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator20 As ToolStripSeparator
    Friend WithEvents bgMsgs As System.ComponentModel.BackgroundWorker
End Class
