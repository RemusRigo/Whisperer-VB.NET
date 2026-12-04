<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRemoveLocalUserProfiles
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
      pnlProfiles = New Panel()
      lvUsers = New ListView()
      pnlBottom = New Panel()
      lblInfo = New Label()
      btnDeleteProfiles = New Button()
      pnlProfiles.SuspendLayout()
      pnlBottom.SuspendLayout()
      SuspendLayout()
      ' 
      ' pnlProfiles
      ' 
      pnlProfiles.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pnlProfiles.Controls.Add(lvUsers)
      pnlProfiles.Location = New Point(3, 3)
      pnlProfiles.Name = "pnlProfiles"
      pnlProfiles.Size = New Size(1248, 664)
      pnlProfiles.TabIndex = 1
      ' 
      ' lvUsers
      ' 
      lvUsers.Dock = DockStyle.Fill
      lvUsers.Location = New Point(0, 0)
      lvUsers.Name = "lvUsers"
      lvUsers.Size = New Size(1248, 664)
      lvUsers.TabIndex = 1
      lvUsers.UseCompatibleStateImageBehavior = False
      ' 
      ' pnlBottom
      ' 
      pnlBottom.Controls.Add(lblInfo)
      pnlBottom.Controls.Add(btnDeleteProfiles)
      pnlBottom.Dock = DockStyle.Bottom
      pnlBottom.Location = New Point(0, 673)
      pnlBottom.Name = "pnlBottom"
      pnlBottom.Size = New Size(1252, 39)
      pnlBottom.TabIndex = 3
      ' 
      ' lblInfo
      ' 
      lblInfo.AutoSize = True
      lblInfo.Location = New Point(12, 16)
      lblInfo.Name = "lblInfo"
      lblInfo.Size = New Size(28, 15)
      lblInfo.TabIndex = 4
      lblInfo.Text = "Info"
      ' 
      ' btnDeleteProfiles
      ' 
      btnDeleteProfiles.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnDeleteProfiles.Location = New Point(1129, 11)
      btnDeleteProfiles.Name = "btnDeleteProfiles"
      btnDeleteProfiles.Size = New Size(120, 25)
      btnDeleteProfiles.TabIndex = 3
      btnDeleteProfiles.Text = "Delete Selected"
      btnDeleteProfiles.UseVisualStyleBackColor = True
      ' 
      ' frmRemoveLocalUserProfiles
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(1252, 712)
      Controls.Add(pnlBottom)
      Controls.Add(pnlProfiles)
      Name = "frmRemoveLocalUserProfiles"
      StartPosition = FormStartPosition.CenterScreen
      Text = "Remove Local User Profiles"
      pnlProfiles.ResumeLayout(False)
      pnlBottom.ResumeLayout(False)
      pnlBottom.PerformLayout()
      ResumeLayout(False)
   End Sub

   Friend WithEvents pnlProfiles As Panel
    Friend WithEvents lvUsers As ListView
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents lblInfo As Label
    Friend WithEvents btnDeleteProfiles As Button

End Class
