<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class devDash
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
        Me.txtRemaining = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtLimit = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.chkError = New System.Windows.Forms.CheckBox()
        Me.chkInfo = New System.Windows.Forms.CheckBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtGlobalIDList = New System.Windows.Forms.TextBox()
        Me.txtAPICalls = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lstLogs = New System.Windows.Forms.ListBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.tmrMain = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'txtRemaining
        '
        Me.txtRemaining.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtRemaining.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemaining.Enabled = False
        Me.txtRemaining.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemaining.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtRemaining.Location = New System.Drawing.Point(344, 33)
        Me.txtRemaining.Name = "txtRemaining"
        Me.txtRemaining.ReadOnly = True
        Me.txtRemaining.Size = New System.Drawing.Size(59, 21)
        Me.txtRemaining.TabIndex = 68
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label6.Location = New System.Drawing.Point(233, 35)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(105, 13)
        Me.Label6.TabIndex = 67
        Me.Label6.Text = "Ratelimit-Remaining:"
        '
        'txtLimit
        '
        Me.txtLimit.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtLimit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLimit.Enabled = False
        Me.txtLimit.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLimit.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtLimit.Location = New System.Drawing.Point(344, 7)
        Me.txtLimit.Name = "txtLimit"
        Me.txtLimit.ReadOnly = True
        Me.txtLimit.Size = New System.Drawing.Size(59, 21)
        Me.txtLimit.TabIndex = 66
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label4.Location = New System.Drawing.Point(261, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 13)
        Me.Label4.TabIndex = 65
        Me.Label4.Text = "Ratelimit-Limit:"
        '
        'chkError
        '
        Me.chkError.AutoSize = True
        Me.chkError.Checked = True
        Me.chkError.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkError.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkError.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.chkError.Location = New System.Drawing.Point(69, 66)
        Me.chkError.Name = "chkError"
        Me.chkError.Size = New System.Drawing.Size(50, 17)
        Me.chkError.TabIndex = 64
        Me.chkError.Text = "Error"
        Me.chkError.UseVisualStyleBackColor = True
        '
        'chkInfo
        '
        Me.chkInfo.AutoSize = True
        Me.chkInfo.Checked = True
        Me.chkInfo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkInfo.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkInfo.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.chkInfo.Location = New System.Drawing.Point(17, 66)
        Me.chkInfo.Name = "chkInfo"
        Me.chkInfo.Size = New System.Drawing.Size(46, 17)
        Me.chkInfo.TabIndex = 63
        Me.chkInfo.Text = "Info"
        Me.chkInfo.UseVisualStyleBackColor = True
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnRefresh.Enabled = False
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnRefresh.Location = New System.Drawing.Point(328, 60)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(75, 23)
        Me.btnRefresh.TabIndex = 62
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        Me.btnRefresh.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label5.Location = New System.Drawing.Point(158, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(23, 13)
        Me.Label5.TabIndex = 61
        Me.Label5.Text = "/50"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label1.Location = New System.Drawing.Point(158, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 13)
        Me.Label1.TabIndex = 60
        Me.Label1.Text = "/60 per minutes"
        '
        'txtGlobalIDList
        '
        Me.txtGlobalIDList.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtGlobalIDList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGlobalIDList.Enabled = False
        Me.txtGlobalIDList.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGlobalIDList.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtGlobalIDList.Location = New System.Drawing.Point(93, 33)
        Me.txtGlobalIDList.Name = "txtGlobalIDList"
        Me.txtGlobalIDList.ReadOnly = True
        Me.txtGlobalIDList.Size = New System.Drawing.Size(59, 21)
        Me.txtGlobalIDList.TabIndex = 59
        '
        'txtAPICalls
        '
        Me.txtAPICalls.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtAPICalls.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAPICalls.Enabled = False
        Me.txtAPICalls.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPICalls.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtAPICalls.Location = New System.Drawing.Point(93, 7)
        Me.txtAPICalls.Name = "txtAPICalls"
        Me.txtAPICalls.ReadOnly = True
        Me.txtAPICalls.Size = New System.Drawing.Size(59, 21)
        Me.txtAPICalls.TabIndex = 58
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label3.Location = New System.Drawing.Point(14, 35)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(74, 13)
        Me.Label3.TabIndex = 57
        Me.Label3.Text = "Unknown List:"
        '
        'lstLogs
        '
        Me.lstLogs.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.lstLogs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lstLogs.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstLogs.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lstLogs.FormattingEnabled = True
        Me.lstLogs.Location = New System.Drawing.Point(17, 89)
        Me.lstLogs.Name = "lstLogs"
        Me.lstLogs.Size = New System.Drawing.Size(386, 145)
        Me.lstLogs.TabIndex = 56
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnClear.Location = New System.Drawing.Point(328, 240)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 55
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label15.Location = New System.Drawing.Point(34, 9)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(53, 13)
        Me.Label15.TabIndex = 54
        Me.Label15.Text = "API Calls:"
        '
        'tmrMain
        '
        Me.tmrMain.Enabled = True
        Me.tmrMain.Interval = 1000
        '
        'devDash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(416, 275)
        Me.Controls.Add(Me.txtRemaining)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtLimit)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.chkError)
        Me.Controls.Add(Me.chkInfo)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtGlobalIDList)
        Me.Controls.Add(Me.txtAPICalls)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lstLogs)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.Label15)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "devDash"
        Me.Text = "Developer Dashboard"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtRemaining As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtLimit As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents chkError As CheckBox
    Friend WithEvents chkInfo As CheckBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtGlobalIDList As TextBox
    Friend WithEvents txtAPICalls As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lstLogs As ListBox
    Friend WithEvents btnClear As Button
    Friend WithEvents Label15 As Label
    Friend WithEvents tmrMain As Timer
End Class
