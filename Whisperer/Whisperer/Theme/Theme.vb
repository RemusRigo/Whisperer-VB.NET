'--------------------------------------------------------------------------------------------------
' Whisperer: Theme
'    Palette (light / dark), fonts, glyphs and drawing helpers used by the main window.
'    Embedded module forms are coloured with ApplyTo().
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D
Imports Microsoft.Win32

'==================================================================================================
' Palette
'==================================================================================================
Public Class Palette
   Public Property IsDark As Boolean
   Public Property Window As Color        ' content background
   Public Property Surface As Color       ' top bar, rail, cards
   Public Property Hover As Color         ' hovered items
   Public Property Border As Color
   Public Property Input As Color         ' search box
   Public Property Text As Color
   Public Property TextDim As Color
   Public Property TextFaint As Color
   Public Property Accent As Color
   Public Property AccentSoft As Color    ' selected rail item, icon tiles
   Public Property AccentText As Color    ' text on Accent
   Public Property Bad As Color           ' "no match"
End Class

''' <summary>Marks controls that paint themselves from Theme.Current (ApplyTo leaves them alone).</summary>
Public Interface IThemedControl
End Interface

'==================================================================================================
' Theme
'==================================================================================================
Public Module Theme

   Public ReadOnly Light As New Palette With {
      .IsDark = False,
      .Window = Col(&HF5F6F8), .Surface = Col(&HFFFFFF), .Hover = Col(&HECEEF2), .Border = Col(&HE1E3E8),
      .Input = Col(&HF0F1F4),
      .Text = Col(&H1D1F24), .TextDim = Col(&H5B606B), .TextFaint = Col(&H8C919B),
      .Accent = Col(&H5B4BDB), .AccentSoft = Col(&HECE9FD), .AccentText = Col(&HFFFFFF),
      .Bad = Col(&HD13438)
   }

   Public ReadOnly Dark As New Palette With {
      .IsDark = True,
      .Window = Col(&H1B1C20), .Surface = Col(&H24252A), .Hover = Col(&H2E3036), .Border = Col(&H35373D),
      .Input = Col(&H1E1F24),
      .Text = Col(&HECEDEF), .TextDim = Col(&HA6A9B1), .TextFaint = Col(&H70747D),
      .Accent = Col(&H8B7CFF), .AccentSoft = Col(&H312C55), .AccentText = Col(&H120F24),
      .Bad = Col(&HFF6B6B)
   }

   Private Function Col(rgb As Integer) As Color
      Return Color.FromArgb(255, Color.FromArgb(rgb))
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Current palette

   Private _current As Palette = Light

   ''' <summary>Raised after Current changes: controls repaint, the main form recolours its panels.</summary>
   Public Event Changed As EventHandler

   Public Property Current As Palette
      Get
         Return _current
      End Get
      Set(value As Palette)
         If value Is Nothing OrElse value Is _current Then Return
         _current = value
         RaiseEvent Changed(Nothing, EventArgs.Empty)
      End Set
   End Property

   ''' <summary>The saved theme; when none is saved yet, follows Windows' app mode.</summary>
   Public Function LoadSaved() As Palette
      Try
         Dim saved As String = AppSettings.GetString("Theme", "")
         If saved = "Dark" Then Return Dark
         If saved = "Light" Then Return Light
         Using k As RegistryKey = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
            Dim appsUseLight As Object = k?.GetValue("AppsUseLightTheme")
            If appsUseLight IsNot Nothing AndAlso CInt(appsUseLight) = 0 Then Return Dark
         End Using
      Catch
      End Try
      Return Light
   End Function

   Public Sub Save(p As Palette)
      AppSettings.SetString("Theme", If(p.IsDark, "Dark", "Light"))
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Fonts (cached; GDI fonts are not disposed while the app runs)

   Private ReadOnly fontCache As New Dictionary(Of String, Font)
   Private _uiFamily As String
   Private _displayFamily As String
   Private _iconFamily As String

   Private Function FirstInstalled(ParamArray names() As String) As String
      For Each n In names
         Using f As New Font(n, 10)
            If String.Equals(f.Name, n, StringComparison.OrdinalIgnoreCase) Then Return n
         End Using
      Next
      Return names(names.Length - 1)
   End Function

   Private Function GetFont(family As String, size As Single, style As FontStyle) As Font
      Dim key As String = family & "|" & size.ToString(Globalization.CultureInfo.InvariantCulture) & "|" & CInt(style).ToString()
      Dim f As Font = Nothing
      If Not fontCache.TryGetValue(key, f) Then
         f = New Font(family, size, style)
         fontCache(key) = f
      End If
      Return f
   End Function

   Public Function UiFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
      If _uiFamily Is Nothing Then _uiFamily = FirstInstalled("Segoe UI", "Tahoma")
      Return GetFont(_uiFamily, size, style)
   End Function

   Public Function DisplayFont(size As Single) As Font
      If _displayFamily Is Nothing Then _displayFamily = FirstInstalled("Segoe UI Semibold", "Segoe UI", "Tahoma")
      Return GetFont(_displayFamily, size, FontStyle.Regular)
   End Function

   ''' <summary>Segoe Fluent Icons (Windows 11), else Segoe MDL2 Assets (Windows 10).</summary>
   Public Function IconFont(size As Single) As Font
      If _iconFamily Is Nothing Then _iconFamily = FirstInstalled("Segoe Fluent Icons", "Segoe MDL2 Assets")
      Return GetFont(_iconFamily, size, FontStyle.Regular)
   End Function

   Public Const TextLeft As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis
   Public Const TextCenter As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis
   Public Const TextWrap As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.Top Or TextFormatFlags.Left Or TextFormatFlags.WordBreak Or TextFormatFlags.EndEllipsis Or TextFormatFlags.TextBoxControl

   '-----------------------------------------------------------------------------------------------
   ' DPI: Dp(px) scales a 96-DPI pixel size to the screen (no-op while the app is DPI unaware)

   Private _dpiScale As Single = 0

   Public Function Dp(px As Integer) As Integer
      If _dpiScale = 0 Then
         Using g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
            _dpiScale = g.DpiX / 96.0F
         End Using
      End If
      Return CInt(Math.Round(px * _dpiScale))
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Drawing helpers

   Public Function RoundedPath(r As RectangleF, radius As Single) As GraphicsPath
      Dim path As New GraphicsPath()
      Dim d As Single = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
      If d <= 0 Then
         path.AddRectangle(r)
         Return path
      End If
      path.AddArc(r.X, r.Y, d, d, 180, 90)
      path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
      path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
      path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function

   Public Sub FillRounded(g As Graphics, c As Color, r As RectangleF, radius As Single)
      Using path As GraphicsPath = RoundedPath(r, radius), b As New SolidBrush(c)
         g.FillPath(b, path)
      End Using
   End Sub

   Public Sub DrawRounded(g As Graphics, c As Color, r As RectangleF, radius As Single, Optional width As Single = 1)
      Using path As GraphicsPath = RoundedPath(r, radius), pen As New Pen(c, width)
         g.DrawPath(pen, path)
      End Using
   End Sub

   Public Sub DrawGlyph(g As Graphics, glyph As String, size As Single, c As Color, r As Rectangle)
      If String.IsNullOrEmpty(glyph) Then Return
      ' no ellipsis / padding: an icon is one character and must never be shortened to "…"
      TextRenderer.DrawText(g, glyph, IconFont(size), r, c, GlyphFlags)
   End Sub

   Private Const GlyphFlags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                                                 TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding Or TextFormatFlags.NoClipping

   '-----------------------------------------------------------------------------------------------
   ' Windows integration (silently ignored where not supported)

   Private Declare Function DwmSetWindowAttribute Lib "dwmapi.dll" (hwnd As IntPtr, attr As Integer, ByRef attrValue As Integer, attrSize As Integer) As Integer
   Private Declare Unicode Function SetWindowTheme Lib "uxtheme.dll" (hWnd As IntPtr, pszSubAppName As String, pszSubIdList As String) As Integer

   ''' <summary>Dark / light title bar (Windows 10 20H1+ and Windows 11).</summary>
   Public Sub ThemeTitleBar(f As Form)
      Try
         Dim v As Integer = If(_current.IsDark, 1, 0)
         If DwmSetWindowAttribute(f.Handle, 20, v, 4) <> 0 Then DwmSetWindowAttribute(f.Handle, 19, v, 4)
      Catch
      End Try
   End Sub

   ''' <summary>Dark / light scrollbars and headers on a native control.</summary>
   Public Sub ThemeScrollbars(c As Control)
      Try
         SetWindowTheme(c.Handle, If(_current.IsDark, "DarkMode_Explorer", "Explorer"), Nothing)
      Catch
      End Try
   End Sub

   ''' <summary>
   ''' ListView: "ItemsView" theme (as Explorer's file list), no 3D border, dark column header in dark mode.
   ''' The border is removed on the native window, so the module's ListView isn't re-created; the hook
   ''' re-applies this when the ListView re-creates its window itself (e.g. CheckBoxes changes) and
   ''' erases the background itself, because the themed ListView draws column lines through the list.
   ''' </summary>
   Public Sub ThemeListView(lv As ListView)
      ApplyListViewTheme(lv)
      ThemeListViewHeader(lv)
   End Sub

   Friend Sub ApplyListViewTheme(lv As ListView)
      Try
         RemoveNativeBorder(lv.Handle)
         SetWindowTheme(lv.Handle, If(_current.IsDark, "DarkMode_ItemsView", "ItemsView"), Nothing)
      Catch
      End Try
   End Sub

   Private Const GWL_STYLE As Integer = -16
   Private Const GWL_EXSTYLE As Integer = -20
   Private Const WS_BORDER As Long = &H800000
   Private Const WS_EX_CLIENTEDGE As Long = &H200
   Private Const SWP_FRAMECHANGED_NOMOVE_NOSIZE_NOZORDER As Integer = &H27   ' SWP_NOSIZE|NOMOVE|NOZORDER|FRAMECHANGED
   Private Declare Function GetWindowLong32 Lib "user32.dll" Alias "GetWindowLongW" (hWnd As IntPtr, index As Integer) As Integer
   Private Declare Function SetWindowLong32 Lib "user32.dll" Alias "SetWindowLongW" (hWnd As IntPtr, index As Integer, value As Integer) As Integer
   Private Declare Function GetWindowLong64 Lib "user32.dll" Alias "GetWindowLongPtrW" (hWnd As IntPtr, index As Integer) As IntPtr
   Private Declare Function SetWindowLong64 Lib "user32.dll" Alias "SetWindowLongPtrW" (hWnd As IntPtr, index As Integer, value As IntPtr) As IntPtr
   Private Declare Function SetWindowPos Lib "user32.dll" (hWnd As IntPtr, after As IntPtr, x As Integer, y As Integer, cx As Integer, cy As Integer, flags As Integer) As Boolean

   Private Function GetStyle(hWnd As IntPtr, index As Integer) As Long
      Return If(IntPtr.Size = 8, GetWindowLong64(hWnd, index).ToInt64(), CLng(GetWindowLong32(hWnd, index)))
   End Function

   Private Sub SetStyle(hWnd As IntPtr, index As Integer, value As Long)
      If IntPtr.Size = 8 Then SetWindowLong64(hWnd, index, New IntPtr(value)) Else SetWindowLong32(hWnd, index, CInt(value))
   End Sub

   ' removes WS_EX_CLIENTEDGE (Fixed3D) and WS_BORDER (FixedSingle) without re-creating the window
   Private Sub RemoveNativeBorder(hWnd As IntPtr)
      Dim ex As Long = GetStyle(hWnd, GWL_EXSTYLE)
      Dim st As Long = GetStyle(hWnd, GWL_STYLE)
      If (ex And WS_EX_CLIENTEDGE) = 0 AndAlso (st And WS_BORDER) = 0 Then Return
      If (ex And WS_EX_CLIENTEDGE) <> 0 Then SetStyle(hWnd, GWL_EXSTYLE, ex And Not WS_EX_CLIENTEDGE)
      If (st And WS_BORDER) <> 0 Then SetStyle(hWnd, GWL_STYLE, st And Not WS_BORDER)
      SetWindowPos(hWnd, IntPtr.Zero, 0, 0, 0, 0, SWP_FRAMECHANGED_NOMOVE_NOSIZE_NOZORDER)
   End Sub

#If NETFRAMEWORK Then
   Private Const EM_SETCUEBANNER As Integer = &H1501
   Private Declare Unicode Function SendMessage Lib "user32.dll" Alias "SendMessageW" (hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
#End If

   ''' <summary>Grey hint text in an empty TextBox (net48 has no PlaceholderText: uses the Win32 cue banner).</summary>
   Public Sub SetPlaceholder(tb As TextBox, text As String)
#If NETFRAMEWORK Then
      If tb.IsHandleCreated Then SendMessage(tb.Handle, EM_SETCUEBANNER, New IntPtr(1), If(text, ""))
#Else
      tb.PlaceholderText = text
#End If
   End Sub

   ''' <summary>
   ''' Colours a standard control tree (an embedded module form) from Current.
   ''' Controls implementing IThemedControl paint themselves and are skipped.
   ''' </summary>
   Public Sub ApplyTo(c As Control)
      Dim p As Palette = _current
      If TypeOf c Is IThemedControl Then Return

      If TypeOf c Is TextBox AndAlso Not DirectCast(c, TextBox).Multiline Then
         SkinTextBox(DirectCast(c, TextBox), p)
      ElseIf TypeOf c Is TextBoxBase OrElse TypeOf c Is ListControl OrElse TypeOf c Is ListView OrElse
         TypeOf c Is TreeView OrElse TypeOf c Is DataGridView OrElse TypeOf c Is NumericUpDown Then
         c.BackColor = p.Surface
         c.ForeColor = p.Text
         If TypeOf c Is ListView Then
            ThemeListView(DirectCast(c, ListView))
         Else
            ThemeScrollbars(c)
         End If
      ElseIf TypeOf c Is ButtonBase AndAlso Not (TypeOf c Is CheckBox OrElse TypeOf c Is RadioButton) Then
         Dim b = DirectCast(c, ButtonBase)
         b.FlatStyle = FlatStyle.Flat
         b.FlatAppearance.BorderColor = p.Border
         b.FlatAppearance.MouseOverBackColor = p.Hover
         b.BackColor = p.Surface
         b.ForeColor = p.Text
      Else
         c.BackColor = p.Window
         c.ForeColor = p.Text
      End If

      For Each child As Control In c.Controls
         ApplyTo(child)
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Single-line TextBox skin (as the search box): borderless, Input background, inside a rounded
   ' field drawn by the parent; the outline turns Accent while the box has focus.
   ' The field is the TextBox bounds grown by FieldPadX / FieldPadY: modules leave that much room.

   Public Const FieldPadX As Integer = 6
   Public Const FieldPadY As Integer = 4
   Private Const FieldRadius As Single = 6

   Private ReadOnly skinnedBoxes As New HashSet(Of TextBox)
   Private ReadOnly skinnedParents As New HashSet(Of Control)

   Private Sub SkinTextBox(tb As TextBox, p As Palette)
      tb.BorderStyle = BorderStyle.None
      tb.BackColor = p.Input
      tb.ForeColor = p.Text

      If skinnedBoxes.Add(tb) Then
         ' the field is drawn outside the box, so the parent repaints when the box moves or changes
         AddHandler tb.GotFocus, AddressOf SkinnedBox_Changed
         AddHandler tb.LostFocus, AddressOf SkinnedBox_Changed
         AddHandler tb.LocationChanged, AddressOf SkinnedBox_Changed
         AddHandler tb.SizeChanged, AddressOf SkinnedBox_Changed
         AddHandler tb.VisibleChanged, AddressOf SkinnedBox_Changed
         AddHandler tb.Disposed, Sub() skinnedBoxes.Remove(tb)
      End If

      Dim parent = tb.Parent
      If parent IsNot Nothing Then
         If skinnedParents.Add(parent) Then
            AddHandler parent.Paint, AddressOf SkinnedParent_Paint
            AddHandler parent.Disposed, Sub() skinnedParents.Remove(parent)
         End If
         parent.Invalidate()
      End If
   End Sub

   Private Sub SkinnedBox_Changed(sender As Object, e As EventArgs)
      DirectCast(sender, Control).Parent?.Invalidate()
   End Sub

   Private Sub SkinnedParent_Paint(sender As Object, e As PaintEventArgs)
      Dim p As Palette = _current
      Dim g = e.Graphics
      g.SmoothingMode = SmoothingMode.AntiAlias

      For Each c As Control In DirectCast(sender, Control).Controls
         Dim tb = TryCast(c, TextBox)
         If tb Is Nothing OrElse Not tb.Visible OrElse Not skinnedBoxes.Contains(tb) Then Continue For

         Dim field As New RectangleF(tb.Left - FieldPadX, tb.Top - FieldPadY, tb.Width + 2 * FieldPadX - 1, tb.Height + 2 * FieldPadY - 1)
         If Not e.ClipRectangle.IntersectsWith(Rectangle.Ceiling(field)) Then Continue For

         FillRounded(g, p.Input, field, FieldRadius)
         Dim focused = tb.Focused
         DrawRounded(g, If(focused, p.Accent, p.Border), field, FieldRadius, If(focused, 1.5F, 1.0F))
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ListView column headers: the native header has no dark theme, so a ListViewHeaderHook
   ' paints it in dark mode (one hook per ListView, attached on first use).

   Private ReadOnly headerHooks As New Dictionary(Of ListView, ListViewHeaderHook)

   Private Const LVM_GETHEADER As Integer = &H101F
   Private Declare Function InvalidateRect Lib "user32.dll" (hWnd As IntPtr, lpRect As IntPtr, bErase As Boolean) As Boolean
   Friend Declare Function SendMessagePtr Lib "user32.dll" Alias "SendMessageW" (hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr

   Friend Function GetListViewHeader(lv As ListView) As IntPtr
      Return SendMessagePtr(lv.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
   End Function

   Public Sub ThemeListViewHeader(lv As ListView)
      If Not headerHooks.ContainsKey(lv) Then
         headerHooks(lv) = New ListViewHeaderHook(lv)
         AddHandler lv.Disposed, Sub()
                                    headerHooks(lv).ReleaseHandle()
                                    headerHooks.Remove(lv)
                                 End Sub
      End If
      Dim header As IntPtr = GetListViewHeader(lv)
      If header <> IntPtr.Zero Then InvalidateRect(header, IntPtr.Zero, True)
   End Sub

End Module

'==================================================================================================
' ListViewHeaderHook: listens to a ListView's messages and, in dark mode, answers the header's
' NM_CUSTOMDRAW notifications by painting the header background and column titles itself.
' In light mode the header is left to Windows. In both modes it erases the list background itself,
' which removes the vertical column lines the themed ListView would draw.
'==================================================================================================
Friend Class ListViewHeaderHook
   Inherits NativeWindow

   Private Const WM_NOTIFY As Integer = &H4E
   Private Const WM_ERASEBKGND As Integer = &H14
   Private Const NM_CUSTOMDRAW As Integer = -12
   Private Const CDDS_PREPAINT As Integer = &H1
   Private Const CDDS_POSTPAINT As Integer = &H2
   Private Const CDDS_ITEMPREPAINT As Integer = &H10001
   Private Const CDRF_NOTIFYPOSTPAINT As Integer = &H10
   Private Const CDRF_NOTIFYITEMDRAW As Integer = &H20
   Private Const CDRF_SKIPDEFAULT As Integer = &H4
   Private Const CDIS_SELECTED As Integer = &H1
   Private Const CDIS_HOT As Integer = &H40

   <Runtime.InteropServices.StructLayout(Runtime.InteropServices.LayoutKind.Sequential)>
   Private Structure NMHDR
      Public hwndFrom As IntPtr
      Public idFrom As IntPtr
      Public code As Integer
   End Structure

   <Runtime.InteropServices.StructLayout(Runtime.InteropServices.LayoutKind.Sequential)>
   Private Structure RECT
      Public Left, Top, Right, Bottom As Integer
   End Structure

   <Runtime.InteropServices.StructLayout(Runtime.InteropServices.LayoutKind.Sequential)>
   Private Structure NMCUSTOMDRAW
      Public hdr As NMHDR
      Public dwDrawStage As Integer
      Public hdc As IntPtr
      Public rc As RECT
      Public dwItemSpec As IntPtr
      Public uItemState As Integer
      Public lItemlParam As IntPtr
   End Structure

   Private ReadOnly lv As ListView
   Private lastRight As Integer   ' right edge of the last painted column (the rest is filled in post-paint)

   Public Sub New(lv As ListView)
      Me.lv = lv
      ' handles can be re-created (View / CheckBoxes changes): follow the new one and re-theme it
      AddHandler lv.HandleCreated, Sub()
                                      AssignHandle(lv.Handle)
                                      Theme.ApplyListViewTheme(lv)
                                   End Sub
      AddHandler lv.HandleDestroyed, Sub() ReleaseHandle()
      If lv.IsHandleCreated Then AssignHandle(lv.Handle)
   End Sub

   Protected Overrides Sub WndProc(ByRef m As Message)
      ' A themed ListView (Explorer / ItemsView, dark or light) draws vertical column lines
      ' (LVP_COLUMNDETAIL) through the whole list while erasing its background: erase it ourselves.
      If m.Msg = WM_ERASEBKGND AndAlso lv.View = View.Details Then
         Using g As Graphics = Graphics.FromHdc(m.WParam)
            Using b As New SolidBrush(lv.BackColor)
               g.FillRectangle(b, lv.ClientRectangle)
            End Using
         End Using
         m.Result = New IntPtr(1)
         Return
      End If

      If m.Msg = WM_NOTIFY AndAlso Theme.Current.IsDark Then
         Dim hdr = Runtime.InteropServices.Marshal.PtrToStructure(Of NMHDR)(m.LParam)
         If hdr.code = NM_CUSTOMDRAW AndAlso hdr.hwndFrom = GetListViewHeader(lv) Then
            Dim cd = Runtime.InteropServices.Marshal.PtrToStructure(Of NMCUSTOMDRAW)(m.LParam)
            Select Case cd.dwDrawStage
               Case CDDS_PREPAINT
                  lastRight = 0
                  m.Result = New IntPtr(CDRF_NOTIFYITEMDRAW Or CDRF_NOTIFYPOSTPAINT)
                  Return
               Case CDDS_ITEMPREPAINT
                  PaintColumn(cd)
                  m.Result = New IntPtr(CDRF_SKIPDEFAULT)
                  Return
               Case CDDS_POSTPAINT
                  PaintRest(cd)
                  m.Result = IntPtr.Zero
                  Return
            End Select
         End If
      End If
      MyBase.WndProc(m)
   End Sub

   Private Sub PaintColumn(cd As NMCUSTOMDRAW)
      Dim p As Palette = Theme.Current
      Dim r As Rectangle = Rectangle.FromLTRB(cd.rc.Left, cd.rc.Top, cd.rc.Right, cd.rc.Bottom)
      lastRight = Math.Max(lastRight, r.Right)
      Dim active As Boolean = (cd.uItemState And (CDIS_SELECTED Or CDIS_HOT)) <> 0

      Using g As Graphics = Graphics.FromHdc(cd.hdc)
         Using b As New SolidBrush(If(active, p.Hover, p.Surface))
            g.FillRectangle(b, r)
         End Using
         Using pen As New Pen(p.Border)
            g.DrawLine(pen, r.Right - 1, r.Top + Dp(4), r.Right - 1, r.Bottom - Dp(5))   ' column separator
            g.DrawLine(pen, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1)                ' bottom line
         End Using

         Dim index As Integer = cd.dwItemSpec.ToInt32()
         If index >= 0 AndAlso index < lv.Columns.Count Then
            Dim col As ColumnHeader = lv.Columns(index)
            Dim flags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis
            Select Case col.TextAlign
               Case HorizontalAlignment.Center : flags = flags Or TextFormatFlags.HorizontalCenter
               Case HorizontalAlignment.Right : flags = flags Or TextFormatFlags.Right
            End Select
            TextRenderer.DrawText(g, col.Text, lv.Font, New Rectangle(r.X + Dp(6), r.Y, Math.Max(0, r.Width - Dp(12)), r.Height), p.TextDim, flags)
         End If
      End Using
   End Sub

   ' the empty part of the header, right of the last column
   Private Sub PaintRest(cd As NMCUSTOMDRAW)
      Dim p As Palette = Theme.Current
      Dim r As Rectangle = Rectangle.FromLTRB(lastRight, cd.rc.Top, Math.Max(lastRight, cd.rc.Right), cd.rc.Bottom)
      If r.Width <= 0 Then Return
      Using g As Graphics = Graphics.FromHdc(cd.hdc)
         Using b As New SolidBrush(p.Surface)
            g.FillRectangle(b, r)
         End Using
         Using pen As New Pen(p.Border)
            g.DrawLine(pen, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1)
         End Using
      End Using
   End Sub

End Class


