Public Interface IMainForm

   Sub SetTitle(text As String)

   ' Colours/skins controls a module created after it was shown (e.g. rows rebuilt on Read)
   Sub ApplyTheme(c As Control)

End Interface