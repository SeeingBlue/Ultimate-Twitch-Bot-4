<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmOmlineAccounts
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
        Me.lstViewers = New System.Windows.Forms.ListView()
        Me.colLogin = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colDisplayName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colCurrency = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colLiveTime = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colOfflineTime = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colHostTime = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colType = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colMod = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colSub = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colVIP = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colBits = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colFollower = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colPrime = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colTurbo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colDonation = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.mnuRClick = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCount = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lstViewers
        '
        Me.lstViewers.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lstViewers.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colLogin, Me.colDisplayName, Me.colCurrency, Me.colLiveTime, Me.colOfflineTime, Me.colHostTime, Me.colType, Me.colMod, Me.colSub, Me.colVIP, Me.colBits, Me.colFollower, Me.colPrime, Me.colTurbo, Me.colDonation})
        Me.lstViewers.ContextMenuStrip = Me.mnuRClick
        Me.lstViewers.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lstViewers.FullRowSelect = True
        Me.lstViewers.Location = New System.Drawing.Point(12, 12)
        Me.lstViewers.Name = "lstViewers"
        Me.lstViewers.Size = New System.Drawing.Size(970, 426)
        Me.lstViewers.TabIndex = 0
        Me.lstViewers.UseCompatibleStateImageBehavior = False
        Me.lstViewers.View = System.Windows.Forms.View.Details
        Me.lstViewers.VirtualMode = True
        '
        'colLogin
        '
        Me.colLogin.Text = "Login"
        Me.colLogin.Width = 81
        '
        'colDisplayName
        '
        Me.colDisplayName.Text = "Display Name"
        Me.colDisplayName.Width = 92
        '
        'colCurrency
        '
        Me.colCurrency.Text = "Currency"
        '
        'colLiveTime
        '
        Me.colLiveTime.Text = "Live Time"
        Me.colLiveTime.Width = 76
        '
        'colOfflineTime
        '
        Me.colOfflineTime.Text = "Offline Time"
        Me.colOfflineTime.Width = 80
        '
        'colHostTime
        '
        Me.colHostTime.Text = "Host Time"
        Me.colHostTime.Width = 77
        '
        'colType
        '
        Me.colType.Text = "User Type"
        Me.colType.Width = 67
        '
        'colMod
        '
        Me.colMod.Text = "Mod"
        Me.colMod.Width = 51
        '
        'colSub
        '
        Me.colSub.Text = "Sub"
        Me.colSub.Width = 47
        '
        'colVIP
        '
        Me.colVIP.Text = "VIP"
        Me.colVIP.Width = 42
        '
        'colBits
        '
        Me.colBits.Text = "Bits"
        Me.colBits.Width = 51
        '
        'colFollower
        '
        Me.colFollower.Text = "Follower"
        Me.colFollower.Width = 58
        '
        'colPrime
        '
        Me.colPrime.Text = "Prime"
        Me.colPrime.Width = 47
        '
        'colTurbo
        '
        Me.colTurbo.Text = "Turbo"
        Me.colTurbo.Width = 46
        '
        'colDonation
        '
        Me.colDonation.Text = "Donations"
        Me.colDonation.Width = 66
        '
        'mnuRClick
        '
        Me.mnuRClick.Name = "mnuRClick"
        Me.mnuRClick.Size = New System.Drawing.Size(61, 4)
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnRefresh.Location = New System.Drawing.Point(907, 444)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(75, 23)
        Me.btnRefresh.TabIndex = 1
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label1.Location = New System.Drawing.Point(12, 449)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Count:"
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblCount.Location = New System.Drawing.Point(51, 449)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(13, 13)
        Me.lblCount.TabIndex = 3
        Me.lblCount.Text = "0"
        '
        'frmOmlineAccounts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(994, 478)
        Me.Controls.Add(Me.lblCount)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.lstViewers)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmOmlineAccounts"
        Me.Text = "Accounts"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstViewers As ListView
    Friend WithEvents colLogin As ColumnHeader
    Friend WithEvents colDisplayName As ColumnHeader
    Friend WithEvents colCurrency As ColumnHeader
    Friend WithEvents colLiveTime As ColumnHeader
    Friend WithEvents colOfflineTime As ColumnHeader
    Friend WithEvents colHostTime As ColumnHeader
    Friend WithEvents colType As ColumnHeader
    Friend WithEvents colMod As ColumnHeader
    Friend WithEvents colSub As ColumnHeader
    Friend WithEvents colVIP As ColumnHeader
    Friend WithEvents colBits As ColumnHeader
    Friend WithEvents colFollower As ColumnHeader
    Friend WithEvents colPrime As ColumnHeader
    Friend WithEvents colTurbo As ColumnHeader
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCount As Label
    Friend WithEvents mnuRClick As ContextMenuStrip
    Friend WithEvents colDonation As ColumnHeader
End Class
