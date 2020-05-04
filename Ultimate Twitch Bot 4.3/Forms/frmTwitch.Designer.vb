<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTwitch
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
        Me.lblBotName = New System.Windows.Forms.Label()
        Me.lblBroadcasterName = New System.Windows.Forms.Label()
        Me.lblLogout = New System.Windows.Forms.LinkLabel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnBot = New System.Windows.Forms.Button()
        Me.btnBroadcaster = New System.Windows.Forms.Button()
        Me.chkBotChars = New System.Windows.Forms.CheckBox()
        Me.chkBroadcasterChars = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtBotOauth = New System.Windows.Forms.TextBox()
        Me.txtBroadcasterOauth = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblBotName
        '
        Me.lblBotName.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBotName.ForeColor = System.Drawing.Color.LimeGreen
        Me.lblBotName.Location = New System.Drawing.Point(9, 263)
        Me.lblBotName.Name = "lblBotName"
        Me.lblBotName.Size = New System.Drawing.Size(275, 39)
        Me.lblBotName.TabIndex = 36
        Me.lblBotName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblBroadcasterName
        '
        Me.lblBroadcasterName.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBroadcasterName.ForeColor = System.Drawing.Color.LimeGreen
        Me.lblBroadcasterName.Location = New System.Drawing.Point(7, 63)
        Me.lblBroadcasterName.Name = "lblBroadcasterName"
        Me.lblBroadcasterName.Size = New System.Drawing.Size(275, 39)
        Me.lblBroadcasterName.TabIndex = 35
        Me.lblBroadcasterName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblLogout
        '
        Me.lblLogout.AutoSize = True
        Me.lblLogout.BackColor = System.Drawing.Color.Transparent
        Me.lblLogout.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLogout.LinkColor = System.Drawing.Color.WhiteSmoke
        Me.lblLogout.Location = New System.Drawing.Point(71, 216)
        Me.lblLogout.Name = "lblLogout"
        Me.lblLogout.Size = New System.Drawing.Size(157, 21)
        Me.lblLogout.TabIndex = 34
        Me.lblLogout.TabStop = True
        Me.lblLogout.Text = "Logout of Twitch.tv"
        Me.lblLogout.VisitedLinkColor = System.Drawing.Color.LightGray
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.PaleVioletRed
        Me.Label3.Location = New System.Drawing.Point(12, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(272, 36)
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "Both Oauths are required but" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "may be the same as broadcaster."
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnBot
        '
        Me.btnBot.BackColor = System.Drawing.Color.Green
        Me.btnBot.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnBot.FlatAppearance.MouseDownBackColor = System.Drawing.Color.ForestGreen
        Me.btnBot.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LimeGreen
        Me.btnBot.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBot.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBot.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnBot.Location = New System.Drawing.Point(209, 357)
        Me.btnBot.Name = "btnBot"
        Me.btnBot.Size = New System.Drawing.Size(75, 23)
        Me.btnBot.TabIndex = 32
        Me.btnBot.Text = "Generate"
        Me.btnBot.UseVisualStyleBackColor = False
        '
        'btnBroadcaster
        '
        Me.btnBroadcaster.BackColor = System.Drawing.Color.Green
        Me.btnBroadcaster.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnBroadcaster.FlatAppearance.MouseDownBackColor = System.Drawing.Color.ForestGreen
        Me.btnBroadcaster.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LimeGreen
        Me.btnBroadcaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBroadcaster.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBroadcaster.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnBroadcaster.Location = New System.Drawing.Point(209, 153)
        Me.btnBroadcaster.Name = "btnBroadcaster"
        Me.btnBroadcaster.Size = New System.Drawing.Size(75, 23)
        Me.btnBroadcaster.TabIndex = 31
        Me.btnBroadcaster.Text = "Generate"
        Me.btnBroadcaster.UseVisualStyleBackColor = False
        '
        'chkBotChars
        '
        Me.chkBotChars.AutoSize = True
        Me.chkBotChars.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBotChars.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.chkBotChars.Location = New System.Drawing.Point(12, 360)
        Me.chkBotChars.Name = "chkBotChars"
        Me.chkBotChars.Size = New System.Drawing.Size(114, 19)
        Me.chkBotChars.TabIndex = 29
        Me.chkBotChars.Text = "Show Characters"
        Me.chkBotChars.UseVisualStyleBackColor = True
        '
        'chkBroadcasterChars
        '
        Me.chkBroadcasterChars.AutoSize = True
        Me.chkBroadcasterChars.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBroadcasterChars.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.chkBroadcasterChars.Location = New System.Drawing.Point(12, 156)
        Me.chkBroadcasterChars.Name = "chkBroadcasterChars"
        Me.chkBroadcasterChars.Size = New System.Drawing.Size(114, 19)
        Me.chkBroadcasterChars.TabIndex = 28
        Me.chkBroadcasterChars.Text = "Show Characters"
        Me.chkBroadcasterChars.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label2.Location = New System.Drawing.Point(9, 306)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(236, 23)
        Me.Label2.TabIndex = 27
        Me.Label2.Text = "Bot Oauth:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label1.Location = New System.Drawing.Point(9, 102)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(236, 23)
        Me.Label1.TabIndex = 26
        Me.Label1.Text = "Broadcaster Oauth:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtBotOauth
        '
        Me.txtBotOauth.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtBotOauth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBotOauth.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBotOauth.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtBotOauth.Location = New System.Drawing.Point(12, 332)
        Me.txtBotOauth.Name = "txtBotOauth"
        Me.txtBotOauth.Size = New System.Drawing.Size(272, 23)
        Me.txtBotOauth.TabIndex = 25
        Me.txtBotOauth.UseSystemPasswordChar = True
        '
        'txtBroadcasterOauth
        '
        Me.txtBroadcasterOauth.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.txtBroadcasterOauth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBroadcasterOauth.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBroadcasterOauth.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.txtBroadcasterOauth.Location = New System.Drawing.Point(12, 128)
        Me.txtBroadcasterOauth.Name = "txtBroadcasterOauth"
        Me.txtBroadcasterOauth.Size = New System.Drawing.Size(272, 23)
        Me.txtBroadcasterOauth.TabIndex = 24
        Me.txtBroadcasterOauth.UseSystemPasswordChar = True
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Red
        Me.Label4.Location = New System.Drawing.Point(1, 193)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(297, 23)
        Me.Label4.TabIndex = 37
        Me.Label4.Text = "IF SECOND ACCOUNT IS DIFFERENT, LOGOUT FIRST!"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmTwitch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(298, 392)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblBotName)
        Me.Controls.Add(Me.lblBroadcasterName)
        Me.Controls.Add(Me.lblLogout)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnBot)
        Me.Controls.Add(Me.btnBroadcaster)
        Me.Controls.Add(Me.chkBotChars)
        Me.Controls.Add(Me.chkBroadcasterChars)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtBotOauth)
        Me.Controls.Add(Me.txtBroadcasterOauth)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmTwitch"
        Me.Text = "Twitch Accounts"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblBotName As Label
    Friend WithEvents lblBroadcasterName As Label
    Friend WithEvents lblLogout As LinkLabel
    Friend WithEvents Label3 As Label
    Friend WithEvents btnBot As Button
    Friend WithEvents btnBroadcaster As Button
    Friend WithEvents chkBotChars As CheckBox
    Friend WithEvents chkBroadcasterChars As CheckBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtBotOauth As TextBox
    Friend WithEvents txtBroadcasterOauth As TextBox
    Friend WithEvents Label4 As Label
End Class
