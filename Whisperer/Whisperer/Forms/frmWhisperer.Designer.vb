<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmWhisperer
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
      Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmWhisperer))
      splitContainer = New SplitContainer()
      tvItems = New TreeView()
      txtBoxSearch = New TextBox()
      CType(splitContainer, ComponentModel.ISupportInitialize).BeginInit()
      splitContainer.Panel1.SuspendLayout()
      splitContainer.SuspendLayout()
      SuspendLayout()
      ' 
      ' splitContainer
      ' 
      splitContainer.Dock = DockStyle.Fill
      splitContainer.FixedPanel = FixedPanel.Panel1
      splitContainer.Location = New Point(0, 0)
      splitContainer.Name = "splitContainer"
      ' 
      ' splitContainer.Panel1
      ' 
      splitContainer.Panel1.Controls.Add(tvItems)
      splitContainer.Panel1.Controls.Add(txtBoxSearch)
      splitContainer.Size = New Size(959, 511)
      splitContainer.SplitterDistance = 175
      splitContainer.TabIndex = 0
      ' 
      ' tvItems
      ' 
      tvItems.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      tvItems.Location = New Point(12, 73)
      tvItems.Name = "tvItems"
      tvItems.Size = New Size(157, 180)
      tvItems.TabIndex = 1
      ' 
      ' txtBoxSearch
      ' 
      txtBoxSearch.Location = New Point(13, 44)
      txtBoxSearch.Name = "txtBoxSearch"
      txtBoxSearch.Size = New Size(159, 23)
      txtBoxSearch.TabIndex = 0
      ' 
      ' frmWhisperer
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(959, 511)
      Controls.Add(splitContainer)
      Icon = CType(resources.GetObject("$this.Icon"), Icon)
      Name = "frmWhisperer"
      StartPosition = FormStartPosition.CenterScreen
      Text = "Whisperer"
      splitContainer.Panel1.ResumeLayout(False)
      splitContainer.Panel1.PerformLayout()
      CType(splitContainer, ComponentModel.ISupportInitialize).EndInit()
      splitContainer.ResumeLayout(False)
      ResumeLayout(False)
   End Sub

   Friend WithEvents splitContainer As SplitContainer
   Friend WithEvents tvItems As TreeView
   Friend WithEvents txtBoxSearch As TextBox

End Class
