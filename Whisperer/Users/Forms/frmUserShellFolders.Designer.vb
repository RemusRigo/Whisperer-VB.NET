<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmUserShellFolders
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
      btnRead = New Button()
      btnSet = New Button()
      pnlShellFolders = New Panel()
      chkBoxUserFolders = New CheckBox()
      chkBoxAppData = New CheckBox()
      SuspendLayout()
      ' 
      ' btnRead
      ' 
      btnRead.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnRead.Location = New Point(415, 384)
      btnRead.Name = "btnRead"
      btnRead.Size = New Size(75, 23)
      btnRead.TabIndex = 1
      btnRead.Text = "Read"
      btnRead.UseVisualStyleBackColor = True
      ' 
      ' btnSet
      ' 
      btnSet.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnSet.Location = New Point(496, 384)
      btnSet.Name = "btnSet"
      btnSet.Size = New Size(75, 23)
      btnSet.TabIndex = 2
      btnSet.Text = "Set"
      btnSet.UseVisualStyleBackColor = True
      ' 
      ' pnlShellFolders
      ' 
      pnlShellFolders.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pnlShellFolders.AutoScroll = True
      pnlShellFolders.BorderStyle = BorderStyle.FixedSingle
      pnlShellFolders.Location = New Point(0, 0)
      pnlShellFolders.Name = "pnlShellFolders"
      pnlShellFolders.Size = New Size(584, 378)
      pnlShellFolders.TabIndex = 0
      ' 
      ' chkBoxUserFolders
      ' 
      chkBoxUserFolders.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      chkBoxUserFolders.AutoSize = True
      chkBoxUserFolders.Checked = True
      chkBoxUserFolders.CheckState = CheckState.Checked
      chkBoxUserFolders.Location = New Point(12, 388)
      chkBoxUserFolders.Name = "chkBoxUserFolders"
      chkBoxUserFolders.Size = New Size(90, 19)
      chkBoxUserFolders.TabIndex = 3
      chkBoxUserFolders.Text = "User Folders"
      chkBoxUserFolders.UseVisualStyleBackColor = True
      ' 
      ' chkBoxAppData
      ' 
      chkBoxAppData.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      chkBoxAppData.AutoSize = True
      chkBoxAppData.Checked = True
      chkBoxAppData.CheckState = CheckState.Checked
      chkBoxAppData.Location = New Point(120, 388)
      chkBoxAppData.Name = "chkBoxAppData"
      chkBoxAppData.Size = New Size(72, 19)
      chkBoxAppData.TabIndex = 4
      chkBoxAppData.Text = "AppData"
      chkBoxAppData.UseVisualStyleBackColor = True
      ' 
      ' frmUserShellFolders
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(584, 411)
      Controls.Add(chkBoxAppData)
      Controls.Add(chkBoxUserFolders)
      Controls.Add(pnlShellFolders)
      Controls.Add(btnSet)
      Controls.Add(btnRead)
      Name = "frmUserShellFolders"
      Text = "Shell Folders"
      ResumeLayout(False)
      PerformLayout()
   End Sub
   Friend WithEvents btnRead As Button
   Friend WithEvents btnSet As Button
   Friend WithEvents pnlShellFolders As Panel
   Friend WithEvents chkBoxUserFolders As CheckBox
   Friend WithEvents chkBoxAppData As CheckBox
End Class
