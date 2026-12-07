'--------------------------------------------------------------------------------------------------
' Whisperer: frmUserShellFolders.vb: Show and change the current user's shell folders
'    © 2026 Remus Rigo
'       v1.0.20261207
'--------------------------------------------------------------------------------------------------
Imports System.ComponentModel
Imports Microsoft.Win32
Imports SharedInterfaces

Public Class frmUserShellFolders

   Implements IModuleForm
   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property MainForm As IMainForm Implements IModuleForm.MainForm

   ' Read: the expanded paths Windows publishes for old programs (HKCU)
   Private Const ShellFoldersKey As String = "Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders"
   ' Write: the values Windows really uses (HKCU), applied at the next sign-in
   Private Const UserShellFoldersKey As String = "Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders"
   ' Display names for {GUID} value names (HKLM)
   Private Const FolderDescriptionsKey As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\FolderDescriptions"

   Private Const RowTop As Integer = 13
   Private Const RowHeight As Integer = 30
   Private Const EdgeMargin As Integer = 13
   ' Theme draws a skinned textbox inside a rounded field 6 px wider / 4 px taller on each side
   ' (Theme.FieldPadX / FieldPadY); the rows leave that much room around every textbox
   Private Const FieldPadX As Integer = 6
   Private Const FieldPadY As Integer = 4

   Private Enum FolderGroup
      UserFolder     ' Desktop, Documents, Downloads, ...    shown by chkBoxUserFolders
      AppData        ' anything under the profile's AppData  shown by chkBoxAppData
      Hidden         ' anything under the Windows folder (Fonts): never shown
   End Enum

   Private Class FolderRow
      Public Label As Label
      Public Box As TextBox
      Public Group As FolderGroup
   End Class

   Private ReadOnly folderRows As New List(Of FolderRow)
   Private contentHeight As Integer = 0                    ' height of the visible rows (LayoutRows)

   Private Sub frmUserShellFolders_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      LoadShellFolders()
   End Sub

   Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click
      LoadShellFolders()
   End Sub

   Private Sub chkBoxFilter_CheckedChanged(sender As Object, e As EventArgs) Handles chkBoxUserFolders.CheckedChanged, chkBoxAppData.CheckedChanged
      LayoutRows()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' One label + textbox per value under Shell Folders, in registry order.
   ' textbox.Tag = registry value name (e.g. "Personal" or "{7D1D3A04-...}")

   Private Sub LoadShellFolders()
      pnlShellFolders.SuspendLayout()
      For Each c In pnlShellFolders.Controls.Cast(Of Control)().ToList()
         c.Dispose()
      Next
      folderRows.Clear()

      Dim rows As New List(Of (Name As String, Display As String, Path As String, Group As FolderGroup))
      Using key = Registry.CurrentUser.OpenSubKey(ShellFoldersKey)
         If key IsNot Nothing Then
            For Each valueName In key.GetValueNames()
               If valueName.StartsWith("!") Then Continue For         ' "!Do not use this registry key"
               Dim path = TryCast(key.GetValue(valueName), String)
               If path Is Nothing Then Continue For
               Dim group = GetFolderGroup(path)
               If group = FolderGroup.Hidden Then Continue For
               rows.Add((valueName, GetDisplayName(valueName), path, group))
            Next
         End If
      End Using

      ' textboxes start after the widest label (of all rows, so the column doesn't move when filtering)
      Dim labelWidth = 0
      For Each r In rows
         labelWidth = Math.Max(labelWidth, TextRenderer.MeasureText(r.Display, pnlShellFolders.Font).Width)
      Next
      Dim boxLeft = EdgeMargin + labelWidth + 10 + FieldPadX

      For Each r In rows
         Dim lbl As New Label With {
            .AutoSize = True,
            .Text = r.Display
         }
         Dim txt As New TextBox With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .Left = boxLeft,
            .Width = Math.Max(100, pnlShellFolders.ClientSize.Width - boxLeft - EdgeMargin - FieldPadX),
            .Text = r.Path,
            .Tag = r.Name
         }
         pnlShellFolders.Controls.Add(lbl)
         pnlShellFolders.Controls.Add(txt)
         folderRows.Add(New FolderRow With {.Label = lbl, .Box = txt, .Group = r.Group})
      Next

      ' new rows: colours + rounded textbox skin from the main window's theme (when embedded)
      MainForm?.ApplyTheme(pnlShellFolders)

      pnlShellFolders.ResumeLayout()
      LayoutRows()
   End Sub

   ' Shows the rows of the checked groups, one under the other (hidden rows keep their edits)
   Private Sub LayoutRows()
      pnlShellFolders.SuspendLayout()
      pnlShellFolders.AutoScrollPosition = New Point(0, 0)

      Dim y = RowTop
      Dim lastBottom = 0
      For Each r In folderRows
         Dim show = (r.Group = FolderGroup.UserFolder AndAlso chkBoxUserFolders.Checked) OrElse
                    (r.Group = FolderGroup.AppData AndAlso chkBoxAppData.Checked)
         r.Label.Visible = show
         r.Box.Visible = show
         If show Then
            ' a skinned (borderless) box sits inside its rounded field; a plain box is the field
            Dim padY = If(r.Box.BorderStyle = BorderStyle.None, FieldPadY, 0)
            Dim fieldHeight = r.Box.Height + 2 * padY
            r.Box.Top = y + padY
            r.Label.Location = New Point(EdgeMargin, y + (fieldHeight - r.Label.Height) \ 2)
            lastBottom = y + fieldHeight
            y += Math.Max(RowHeight, fieldHeight + 6)
         End If
      Next
      ' bottom of the last visible row + the same margin as above the first row
      contentHeight = If(lastBottom = 0, RowTop, lastBottom + RowTop)

      pnlShellFolders.ResumeLayout()
      SizePanel()
   End Sub

   ' Panel as tall as its rows, but not over the checkboxes/buttons; AutoScroll adds a scrollbar
   ' when the rows don't fit
   Private Sub SizePanel()
      If pnlShellFolders Is Nothing OrElse btnRead Is Nothing OrElse chkBoxUserFolders Is Nothing Then Return   ' still in InitializeComponent

      Dim border = pnlShellFolders.Height - pnlShellFolders.ClientSize.Height
      Dim maxHeight = Math.Min(btnRead.Top, chkBoxUserFolders.Top) - 6 - pnlShellFolders.Top
      pnlShellFolders.Height = Math.Max(0, Math.Min(contentHeight + border, maxHeight))
   End Sub

   Private Sub frmUserShellFolders_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
      SizePanel()
   End Sub

   ' Group by path: under the Windows folder -> Hidden, under the profile's AppData -> AppData,
   ' anything else -> UserFolder
   Private Function GetFolderGroup(path As String) As FolderGroup
      Dim p = WithSlash(path)
      Dim windowsDir = WithSlash(Environment.GetFolderPath(Environment.SpecialFolder.Windows))
      ' LocalApplicationData = ...\AppData\Local, its parent = ...\AppData (Roaming, Local, LocalLow)
      Dim appDataDir = WithSlash(IO.Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).TrimEnd("\"c)))

      If p.StartsWith(windowsDir, StringComparison.OrdinalIgnoreCase) Then Return FolderGroup.Hidden
      If p.StartsWith(appDataDir, StringComparison.OrdinalIgnoreCase) Then Return FolderGroup.AppData
      Return FolderGroup.UserFolder
   End Function

   Private Shared Function WithSlash(path As String) As String
      Return path.Trim().TrimEnd("\"c) & "\"
   End Function

   ' "{7D1D3A04-...}" -> "Searches" (FolderDescriptions\{GUID}\Name); other names unchanged
   Private Function GetDisplayName(valueName As String) As String
      If Not valueName.StartsWith("{") Then Return valueName
      Try
         Using hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64),
               key = hklm.OpenSubKey(FolderDescriptionsKey & "\" & valueName)
            Dim folderName = TryCast(key?.GetValue("Name"), String)
            If Not String.IsNullOrEmpty(folderName) Then Return folderName
         End Using
      Catch ex As Exception
      End Try
      Return valueName
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Writes every changed path to User Shell Folders (same value name); Windows uses it after
   ' the next sign-in and then updates Shell Folders itself.

   Private Sub btnSet_Click(sender As Object, e As EventArgs) Handles btnSet.Click
      Dim changed = 0
      Dim errors As New List(Of String)

      Using current = Registry.CurrentUser.OpenSubKey(ShellFoldersKey),
            target = Registry.CurrentUser.CreateSubKey(UserShellFoldersKey)
         For Each txt In pnlShellFolders.Controls.OfType(Of TextBox)()
            Dim valueName = CStr(txt.Tag)
            Dim newPath = txt.Text.Trim()
            Dim oldPath = TryCast(current?.GetValue(valueName), String)
            If newPath = "" OrElse String.Equals(newPath, oldPath, StringComparison.OrdinalIgnoreCase) Then Continue For

            Try
               Dim expanded = Environment.ExpandEnvironmentVariables(newPath)
               If Not IO.Directory.Exists(expanded) Then IO.Directory.CreateDirectory(expanded)
               target.SetValue(valueName, newPath, RegistryValueKind.ExpandString)
               changed += 1
            Catch ex As Exception
               errors.Add($"{GetDisplayName(valueName)}: {ex.Message}")
            End Try
         Next
      End Using

      If errors.Count > 0 Then
         MessageBox.Show(Me, $"{changed} folder(s) changed, {errors.Count} failed:" & vbCrLf & vbCrLf & String.Join(vbCrLf, errors), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      ElseIf changed > 0 Then
         MessageBox.Show(Me, $"{changed} folder(s) changed." & vbCrLf & "Sign out and sign in again to apply the changes.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
      Else
         MessageBox.Show(Me, "Nothing changed.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
      End If
   End Sub

End Class
