
Imports Components
Imports Users
Imports Personalization
Imports SharedInterfaces
'Imports System.Windows.Forms.Design.Behavior

Public Class frmWhisperer

#Region "IMainForm"

   Implements IMainForm

   Public Sub SetTitle(text As String) Implements IMainForm.SetTitle
      Me.Text = text
   End Sub

   Public Sub ApplyTheme(c As Control) Implements IMainForm.ApplyTheme
      Theme.ApplyTo(c)
   End Sub

#End Region

#Region "Navigation & Search"

   Private firstMatchPath As String ' First item whose own name or keyword matches the search; Enter in the search box opens it.
   Private currentPath As String    ' the open page
   Private ReadOnly matchPaths As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)   ' items whose name matches the search (highlighted)

   ' Path, AdminOnly, Keywords, Glyph, CreateForm
   Private ReadOnly navItems As (Path As String, AdminOnly As Boolean, Keywords As String, Glyph As String, CreateForm As Func(Of Form))() = {
      ("Users", False, "accounts", Glyphs.People, Nothing),
      ("Users\Shell Folders", False, "Desktop,Documents,Pictures,Downloads", Glyphs.Folder, Function() New frmUserShellFolders()),
      ("Users\Remove local user profiles", True, "delete,cleanup,accounts", Glyphs.People, Function() New frmRemoveLocalUserProfiles()),
      ("Personalization", False, "customization", Glyphs.Personalize, Nothing),
      ("Personalization\Themes", False, "theme,customization,dark mode,light mode,colors", Glyphs.Color, Function() New frmTheme),
      ("Personalization\Wallpapers", False, "background,desktop", Emoji.FramedPicture, Nothing),
      ("Components", False, Nothing, Glyphs.Component, Nothing),
      ("Components\Start Menu", False, "start,pins,launcher", Glyphs.Tiles, Function() New frmStartMenu()),
      ("Components\TaskBar", False, "taskbar,tray,notification area", Glyphs.DockBottom, Function() New frmTaskBar())
   }

   '-----------------------------------------------------------------------------------------------
   ' FindItem: Returns the item for a path, or an empty item if not found (implicit folders).
   Private Function FindItem(path As String) As (Path As String, AdminOnly As Boolean, Keywords As String, Glyph As String, CreateForm As Func(Of Form))
      Return navItems.FirstOrDefault(Function(i) String.Equals(i.Path, path, StringComparison.OrdinalIgnoreCase))
   End Function

   '-----------------------------------------------------------------------------------------------
   ' IsAllowed: False if the item, or one of its parent folders, is AdminOnly and the app is not elevated.
   Private Function IsAllowed(path As String) As Boolean
      If userPrivilege = UserPrivilege.AdminElevated Then Return True
      Dim p As String = path
      Do
         If FindItem(p).AdminOnly Then Return False
         Dim sep As Integer = p.LastIndexOf("\"c)
         If sep < 0 Then Return True
         p = p.Substring(0, sep)
      Loop
   End Function

   '-----------------------------------------------------------------------------------------------
   ' KeywordHit: True if one of the item's keywords contains the search term.
   Private Shared Function KeywordHit(keywords As String, term As String) As Boolean
      If String.IsNullOrEmpty(keywords) Then Return False
      Return keywords.Split(","c).Any(Function(k) k.Trim().IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
   End Function

   '-----------------------------------------------------------------------------------------------
   ' BuildItems: Fills tvItems, showing only items that match the search text (in their name, a parent's name
   ' or their keywords). Parents of matches stay visible; items whose own name or keyword matches are highlighted.
   Private Sub BuildItems()
      Dim term As String = txtBoxSearch.Text.Trim()
      Dim filtering As Boolean = term.Length > 0
      Dim hit = Function(s As String) s.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0

      ' every item (folders included, even empty ones) that matches, plus every parent path of them
      Dim shown As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
      ' For Each item In navItems.Where(Function(i) i.CreateForm IsNot Nothing) ' show only items that open a form (no folders)
      For Each item In navItems ' show all items, including folders (folders are created automatically in AddNode)
         If Not IsAllowed(item.Path) Then Continue For   ' admin-only and not elevated
         If filtering AndAlso Not (item.Path.Split("\"c).Any(hit) OrElse KeywordHit(item.Keywords, term)) Then Continue For
         Dim p As String = item.Path
         Do
            shown.Add(p)
            Dim sep As Integer = p.LastIndexOf("\"c)
            If sep < 0 Then Exit Do
            p = p.Substring(0, sep)
         Loop
      Next

      firstMatchPath = Nothing
      matchPaths.Clear()
      tvItems.BeginUpdate()
      Try
         tvItems.Nodes.Clear()
         For Each item In navItems
            If Not shown.Contains(item.Path) Then Continue For
            Dim node As TreeNode = AddNode(item.Path)
            If filtering AndAlso item.CreateForm IsNot Nothing AndAlso (hit(node.Text) OrElse KeywordHit(item.Keywords, term)) Then
               matchPaths.Add(item.Path)
               If firstMatchPath Is Nothing Then firstMatchPath = item.Path
            End If
         Next
         tvItems.ExpandAll()

         ' keep the open page selected
         If currentPath IsNot Nothing Then
            Dim found = tvItems.Nodes.Find(currentPath, True)
            If found.Length > 0 Then tvItems.SelectedNode = found(0)
         End If
         If tvItems.Nodes.Count > 0 Then tvItems.Nodes(0).EnsureVisible()
      Finally
         tvItems.EndUpdate()
      End Try

      ' no match: red border around the search box
      searchNoMatch = filtering AndAlso tvItems.Nodes.Count = 0
      splitContainer.Panel1.Invalidate()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' AddNode: Finds/creates the node for every segment of path; each node's Name (key) is its full path.
   Private Function AddNode(path As String) As TreeNode
      Dim nodes As TreeNodeCollection = tvItems.Nodes
      Dim node As TreeNode = Nothing
      Dim fullPath As String = ""

      For Each part In path.Split({"\"c}, StringSplitOptions.RemoveEmptyEntries)
         fullPath = If(fullPath.Length = 0, part, fullPath & "\" & part)
         node = If(nodes.ContainsKey(fullPath), nodes(fullPath), nodes.Add(fullPath, part))
         nodes = node.Nodes
      Next
      Return node
   End Function

   '-----------------------------------------------------------------------------------------------
   ' ShowModuleForm: Creates the form for a path and embeds it in the right panel. Folders are ignored
   Public Sub ShowModuleForm(path As String)
      Dim item = FindItem(path)
      If item.CreateForm Is Nothing OrElse Not IsAllowed(item.Path) Then Return   ' folder, or admin-only and not elevated

      ' close the previous page
      Dim content As Control = splitContainer.Panel2
      For Each old As Control In content.Controls.Cast(Of Control)().ToList()
         content.Controls.Remove(old)
         old.Dispose()
      Next

      currentPath = item.Path
      Me.Text = "Whisperer"

      Dim frmChild As Form = item.CreateForm.Invoke()

      Dim moduleForm As IModuleForm = TryCast(frmChild, IModuleForm)
      If moduleForm IsNot Nothing Then moduleForm.MainForm = Me

      ' embed the form inside the content area
      frmChild.TopLevel = False
      frmChild.FormBorderStyle = FormBorderStyle.None
      frmChild.Dock = DockStyle.Fill
      content.Controls.Add(frmChild)
      frmChild.Show()
      Theme.ApplyTo(frmChild)

      Dim found = tvItems.Nodes.Find(item.Path, True)
      If found.Length > 0 Then tvItems.SelectedNode = found(0)
      tvItems.Invalidate()
   End Sub

#End Region

#Region "Look: theme, search box, owner-drawn tree"

   Private searchNoMatch As Boolean
   Private hoverNode As TreeNode
   Private userName As String = ""                          ' shown in the user card
   Private userPrivilege As UserPrivilege
   Private userAccount As String = ""                       ' DOMAIN\User, tooltip of the user card
   Private ReadOnly userCardTip As New ToolTip()
   Private hoverThemeButton As Boolean

   Private Const TVM_SETEXTENDEDSTYLE As Integer = &H112C
   Private Const TVS_EX_DOUBLEBUFFER As Integer = &H4
   Private Declare Function SendMessage Lib "user32.dll" Alias "SendMessageW" (hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr

   '-----------------------------------------------------------------------------------------------
   ' StyleControls: one-time setup of the designer controls for the modern look
   Private Sub StyleControls()
      Font = UiFont(9)

      ' search box: borderless, drawn inside a rounded field (Panel1_Paint)
      txtBoxSearch.BorderStyle = BorderStyle.None
      txtBoxSearch.Font = UiFont(10)
      txtBoxSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left
      Theme.SetPlaceholder(txtBoxSearch, "Search (Ctrl+K)")

      ' tree: owner-drawn rows, no lines / plus-minus
      tvItems.BorderStyle = BorderStyle.None
      tvItems.Anchor = AnchorStyles.Top Or AnchorStyles.Left
      tvItems.DrawMode = TreeViewDrawMode.OwnerDrawAll
      tvItems.FullRowSelect = True
      tvItems.ShowLines = False
      tvItems.ShowPlusMinus = False
      tvItems.ShowRootLines = False
      tvItems.HideSelection = False
      tvItems.ItemHeight = Dp(32)
      tvItems.Indent = Dp(16)
      SendMessage(tvItems.Handle, TVM_SETEXTENDEDSTYLE, New IntPtr(TVS_EX_DOUBLEBUFFER), New IntPtr(TVS_EX_DOUBLEBUFFER))

      ' the sidebar paints the search field and its right border
      Dim pnl As SplitterPanel = splitContainer.Panel1
      GetType(Control).GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic).SetValue(pnl, True, Nothing)
      AddHandler pnl.Paint, AddressOf Panel1_Paint
      AddHandler pnl.Resize, Sub() LayoutSidebar()
      AddHandler txtBoxSearch.GotFocus, Sub() pnl.Invalidate()
      AddHandler txtBoxSearch.LostFocus, Sub() pnl.Invalidate()
      splitContainer.Panel2.Padding = New Padding(Dp(8))

      ' user card: who is signed in and with which rights (full DOMAIN\User as tooltip),
      ' with the light / dark switch on its right
      userName = CurrentUserName()
      userPrivilege = CurrentPrivilege()
      userAccount = CurrentAccountName()
      AddHandler pnl.MouseMove, AddressOf Panel1_MouseMove
      AddHandler pnl.MouseLeave, AddressOf Panel1_MouseLeave
      AddHandler pnl.MouseClick, AddressOf Panel1_MouseClick

      ' splitter: restore the width the user dragged it to (saved in FormClosing; FixedPanel is set in Load)
      splitContainer.Panel1MinSize = Dp(180)
      Dim saved As Integer = AppSettings.GetInt("SplitterDistance", splitContainer.SplitterDistance)
      Dim maxDistance As Integer = splitContainer.Width - splitContainer.Panel2MinSize - splitContainer.SplitterWidth
      splitContainer.SplitterDistance = Math.Max(splitContainer.Panel1MinSize, Math.Min(saved, maxDistance))

      LayoutSidebar()
   End Sub

   ' ApplyTheme: colours from Theme.Current (also re-colours the open page)
   Private Sub ApplyTheme()
      Dim p As Palette = Theme.Current
      BackColor = p.Window
      splitContainer.BackColor = p.Window          ' the splitter
      splitContainer.Panel1.BackColor = p.Surface
      splitContainer.Panel2.BackColor = p.Window
      txtBoxSearch.BackColor = p.Input
      txtBoxSearch.ForeColor = p.Text
      tvItems.BackColor = p.Surface
      tvItems.ForeColor = p.Text
      Theme.ThemeScrollbars(tvItems)
      For Each c As Control In splitContainer.Panel2.Controls
         Theme.ApplyTo(c)
      Next
      Theme.ThemeTitleBar(Me)
      Invalidate(True)
   End Sub

   Private ReadOnly Property SearchRect As Rectangle
      Get
         Return New Rectangle(Dp(10), Dp(10), Math.Max(Dp(60), splitContainer.Panel1.Width - Dp(21)), Dp(34))
      End Get
   End Property

   ' user card at the bottom of the sidebar
   Private ReadOnly Property UserCardRect As Rectangle
      Get
         Dim h As Integer = Dp(58)
         Return New Rectangle(Dp(10), splitContainer.Panel1.Height - Dp(10) - h, SearchRect.Width, h)
      End Get
   End Property

   ' light / dark switch inside the user card
   Private ReadOnly Property ThemeButtonRect As Rectangle
      Get
         Dim c As Rectangle = UserCardRect
         Dim s As Integer = Dp(30)
         Return New Rectangle(c.Right - Dp(6) - s, c.Y + (c.Height - s) \ 2, s, s)
      End Get
   End Property

   ' ToggleTheme: light <-> dark, remembered for the next start (theme button / Ctrl+T)
   Private Sub ToggleTheme()
      Theme.Current = If(Theme.Current.IsDark, Theme.Light, Theme.Dark)
      Theme.Save(Theme.Current)
      ApplyTheme()
   End Sub

   ' LayoutSidebar: search field on top, user card at the bottom, tree in between
   Private Sub LayoutSidebar()
      Dim pnl As SplitterPanel = splitContainer.Panel1
      Dim r As Rectangle = SearchRect
      Dim h As Integer = txtBoxSearch.PreferredHeight
      txtBoxSearch.SetBounds(r.X + Dp(34), r.Y + (r.Height - h) \ 2 + 1, Math.Max(Dp(20), r.Width - Dp(46)), h)
      Dim treeTop As Integer = r.Bottom + Dp(10)
      tvItems.SetBounds(0, treeTop, Math.Max(0, pnl.Width - 1), Math.Max(0, UserCardRect.Top - Dp(10) - treeTop))
      pnl.Invalidate()
   End Sub

   Private Sub PaintUserCard(g As Graphics, p As Palette)
      Dim c As Rectangle = UserCardRect
      Dim box As New RectangleF(c.X + 0.5F, c.Y + 0.5F, c.Width - 1, c.Height - 1)
      Theme.FillRounded(g, p.Window, box, 10)
      Theme.DrawRounded(g, p.Border, box, 10)

      ' theme switch on the right: sun in dark mode (switch to light), moon in light mode
      Dim tb As Rectangle = ThemeButtonRect
      If hoverThemeButton Then
         Theme.FillRounded(g, p.Hover, New RectangleF(tb.X, tb.Y, tb.Width - 1, tb.Height - 1), (tb.Height - 1) / 2.0F)
      End If
      Theme.DrawGlyph(g, If(p.IsDark, Glyphs.Brightness, Glyphs.QuietHours), 11, If(hoverThemeButton, p.Text, p.TextDim), tb)

      ' name + privilege (left of the theme switch)
      Dim x As Integer = c.X + Dp(14)
      Dim w As Integer = Math.Max(0, tb.Left - Dp(2) - x)
      TextRenderer.DrawText(g, userName, UiFont(9.5F, FontStyle.Bold), New Rectangle(x, c.Y + Dp(9), w, Dp(20)), p.Text, TextLeft)
      Dim elevated As Boolean = userPrivilege = UserPrivilege.AdminElevated
      Dim privColor As Color = If(elevated, p.Accent, p.TextDim)
      Theme.DrawGlyph(g, Glyphs.Shield, 8, privColor, New Rectangle(x, c.Y + Dp(30), Dp(12), Dp(18)))
      TextRenderer.DrawText(g, PrivilegeText(userPrivilege), UiFont(8.25F), New Rectangle(x + Dp(15), c.Y + Dp(30), Math.Max(0, w - Dp(15)), Dp(18)), privColor, TextLeft)
   End Sub

   ' sidebar mouse: hover + tooltip for the theme switch and the user card
   Private Sub Panel1_MouseMove(sender As Object, e As MouseEventArgs)
      Dim pnl As SplitterPanel = splitContainer.Panel1
      Dim overButton As Boolean = ThemeButtonRect.Contains(e.Location)
      If overButton <> hoverThemeButton Then
         hoverThemeButton = overButton
         pnl.Cursor = If(overButton, Cursors.Hand, Cursors.Default)
         pnl.Invalidate(UserCardRect)
      End If

      Dim tipText As String = ""
      If overButton Then
         tipText = If(Theme.Current.IsDark, "Switch to light theme (Ctrl+T)", "Switch to dark theme (Ctrl+T)")
      ElseIf UserCardRect.Contains(e.Location) Then
         tipText = userAccount & Environment.NewLine & PrivilegeText(userPrivilege)
      End If
      If userCardTip.GetToolTip(pnl) <> tipText Then userCardTip.SetToolTip(pnl, tipText)
   End Sub

   Private Sub Panel1_MouseLeave(sender As Object, e As EventArgs)
      If hoverThemeButton Then
         hoverThemeButton = False
         splitContainer.Panel1.Cursor = Cursors.Default
         splitContainer.Panel1.Invalidate(UserCardRect)
      End If
   End Sub

   Private Sub Panel1_MouseClick(sender As Object, e As MouseEventArgs)
      If e.Button = MouseButtons.Left AndAlso ThemeButtonRect.Contains(e.Location) Then ToggleTheme()
   End Sub

   Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)
      Dim p As Palette = Theme.Current
      Dim g As Graphics = e.Graphics
      Dim pnl As SplitterPanel = splitContainer.Panel1
      g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

      ' rounded search field
      Dim r As Rectangle = SearchRect
      Dim box As New RectangleF(r.X + 0.5F, r.Y + 0.5F, r.Width - 1, r.Height - 1)
      Theme.FillRounded(g, p.Input, box, box.Height / 2)
      Dim focused As Boolean = txtBoxSearch.Focused
      Theme.DrawRounded(g, If(searchNoMatch, p.Bad, If(focused, p.Accent, p.Border)), box, box.Height / 2, If(focused OrElse searchNoMatch, 1.5F, 1.0F))
      Theme.DrawGlyph(g, Glyphs.Search, 10, If(focused, p.Accent, p.TextFaint), New Rectangle(r.X + Dp(10), r.Y, Dp(20), r.Height))

      PaintUserCard(g, p)

      ' right border of the sidebar
      Using pen As New Pen(p.Border)
         g.DrawLine(pen, pnl.Width - 1, 0, pnl.Width - 1, pnl.Height)
      End Using
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tvItems_DrawNode: folders as small captions with a chevron, items with an icon;
   ' the open page gets an accent pill, the hovered row a soft one.
   Private Sub tvItems_DrawNode(sender As Object, e As DrawTreeNodeEventArgs) Handles tvItems.DrawNode
      If e.Bounds.Height <= 0 OrElse e.Bounds.Width <= 0 Then Return
      Dim p As Palette = Theme.Current
      Dim g As Graphics = e.Graphics
      Dim row As New Rectangle(0, e.Bounds.Y, tvItems.ClientSize.Width, e.Bounds.Height)
      Using b As New SolidBrush(p.Surface)
         g.FillRectangle(b, row)
      End Using
      g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

      Dim item = FindItem(e.Node.Name)
      Dim isFolder As Boolean = item.CreateForm Is Nothing
      Dim isOpen As Boolean = String.Equals(e.Node.Name, currentPath, StringComparison.OrdinalIgnoreCase)
      Dim isMatch As Boolean = matchPaths.Contains(e.Node.Name)
      Dim pill As New RectangleF(row.X + Dp(6), row.Y + 2, row.Width - Dp(12), row.Height - 4)

      If isOpen Then
         Theme.FillRounded(g, p.AccentSoft, pill, 6)
         Theme.FillRounded(g, p.Accent, New RectangleF(pill.X, pill.Y + Dp(7), Dp(3), pill.Height - Dp(14)), 1.5F)
      ElseIf e.Node Is hoverNode Then
         Theme.FillRounded(g, p.Hover, pill, 6)
      End If
      If e.Node Is tvItems.SelectedNode AndAlso tvItems.Focused AndAlso Not isOpen Then
         Theme.DrawRounded(g, p.Accent, pill, 6)
      End If

      Dim x As Integer = row.X + Dp(14) + e.Node.Level * tvItems.Indent
      Dim text As String = e.Node.Text
      Dim font As Font
      Dim color As Color
      If isFolder AndAlso e.Node.Nodes.Count > 0 Then
         ' folder: its own glyph if it has one, else a chevron showing expanded / collapsed
         If item.Glyph IsNot Nothing Then
            Theme.DrawGlyph(g, item.Glyph, 10.5F, p.TextDim, New Rectangle(x, row.Y, Dp(20), row.Height))
            x += Dp(28)
         Else
            Theme.DrawGlyph(g, If(e.Node.IsExpanded, Glyphs.ChevronDown, Glyphs.ChevronRight), 7, p.TextFaint, New Rectangle(x, row.Y, Dp(16), row.Height))
            x += Dp(20)
         End If
         font = UiFont(9, FontStyle.Bold)
         color = p.TextDim
      Else
         Dim glyph As String = If(item.Glyph, Glyphs.Page)
         Theme.DrawGlyph(g, glyph, 10.5F, If(isOpen, p.Accent, If(isFolder, p.TextFaint, p.TextDim)), New Rectangle(x, row.Y, Dp(20), row.Height))
         x += Dp(28)
         font = UiFont(9.5F, If(isOpen OrElse isMatch, FontStyle.Bold, FontStyle.Regular))
         color = If(isMatch, p.Accent, If(isFolder, p.TextFaint, p.Text))
      End If
      TextRenderer.DrawText(g, text, font, New Rectangle(x, row.Y, Math.Max(0, row.Right - x - Dp(8)), row.Height), color, TextLeft)
   End Sub

   Private Sub tvItems_MouseMove(sender As Object, e As MouseEventArgs) Handles tvItems.MouseMove
      Dim node As TreeNode = tvItems.GetNodeAt(0, e.Y)
      If node Is hoverNode Then Return
      Dim old As TreeNode = hoverNode
      hoverNode = node
      If old IsNot Nothing Then tvItems.Invalidate(New Rectangle(0, old.Bounds.Y, tvItems.ClientSize.Width, old.Bounds.Height))
      If node IsNot Nothing Then tvItems.Invalidate(New Rectangle(0, node.Bounds.Y, tvItems.ClientSize.Width, node.Bounds.Height))
      tvItems.Cursor = If(node IsNot Nothing, Cursors.Hand, Cursors.Default)
   End Sub

   Private Sub tvItems_MouseLeave(sender As Object, e As EventArgs) Handles tvItems.MouseLeave
      hoverNode = Nothing
      tvItems.Invalidate()
   End Sub

   Private Sub tvItems_FocusChanged(sender As Object, e As EventArgs) Handles tvItems.GotFocus, tvItems.LostFocus
      tvItems.Invalidate()
   End Sub

#End Region

#Region "Form life cycle"
   Private Sub frmWhisperer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Me.Icon = LoadIcon("Whisperer.ico")   ' embedded Res\Whisperer2.ico (all sizes)

      ' the navigation panel keeps its width (set before resizing, so it doesn't grow with the window)
      splitContainer.FixedPanel = FixedPanel.Panel1

      ' resize to 75% of the screen and center
      ' (same screen CenterToScreen uses: the one with the mouse)
      Dim area As Rectangle = Screen.FromPoint(Cursor.Position).WorkingArea
      Me.Size = New Size(CInt(area.Width * 0.75), CInt(area.Height * 0.75))
      Me.CenterToScreen()

      Theme.Current = Theme.LoadSaved()   ' saved choice, else the Windows app mode
      StyleControls()

      ApplyTheme()
      BuildItems()
   End Sub

   Private Sub frmWhisperer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
      AppSettings.SetInt("SplitterDistance", splitContainer.SplitterDistance)
   End Sub
#End Region

#Region "Events"
   '-----------------------------------------------------------------------------------------------
   ' Events
   Private Sub txtBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles txtBoxSearch.TextChanged
      BuildItems()
   End Sub

   Private Sub txtBoxSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBoxSearch.KeyDown
      Select Case e.KeyCode
         Case Keys.Down
            If tvItems.Nodes.Count > 0 Then
               If tvItems.SelectedNode Is Nothing Then tvItems.SelectedNode = tvItems.Nodes(0)
               tvItems.Focus()
            End If
            e.SuppressKeyPress = True
         Case Keys.Enter
            ' open the first matching item (or, without a search, the first item)
            Dim path As String = If(firstMatchPath, navItems.FirstOrDefault(Function(i) i.CreateForm IsNot Nothing AndAlso IsAllowed(i.Path) AndAlso
                                                       (txtBoxSearch.Text.Trim().Length = 0 OrElse i.Path.IndexOf(txtBoxSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)).Path)
            If path IsNot Nothing Then ShowModuleForm(path)
            e.SuppressKeyPress = True
         Case Keys.Escape
            txtBoxSearch.Clear()
            e.SuppressKeyPress = True
      End Select
   End Sub

   ' click: open an item / expand-collapse a folder
   Private Sub tvItems_NodeMouseClick(sender As Object, e As TreeNodeMouseClickEventArgs) Handles tvItems.NodeMouseClick
      If e.Button <> MouseButtons.Left Then Return
      If FindItem(e.Node.Name).CreateForm Is Nothing Then
         e.Node.Toggle()
      Else
         ShowModuleForm(e.Node.Name)
      End If
   End Sub

   Private Sub tvItems_KeyDown(sender As Object, e As KeyEventArgs) Handles tvItems.KeyDown
      If e.KeyCode = Keys.Enter AndAlso tvItems.SelectedNode IsNot Nothing Then
         If FindItem(tvItems.SelectedNode.Name).CreateForm Is Nothing Then
            tvItems.SelectedNode.Toggle()
         Else
            ShowModuleForm(tvItems.SelectedNode.Name)
         End If
         e.SuppressKeyPress = True
      End If
   End Sub

   Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
      Select Case keyData
         Case Keys.Control Or Keys.K, Keys.Control Or Keys.E
            txtBoxSearch.Focus()
            txtBoxSearch.SelectAll()
            Return True
         Case Keys.Control Or Keys.T   ' toggle light / dark
            ToggleTheme()
            Return True
         Case Keys.F5
            If currentPath IsNot Nothing Then ShowModuleForm(currentPath)
            Return True
      End Select
      Return MyBase.ProcessCmdKey(msg, keyData)
   End Function

#End Region

End Class
