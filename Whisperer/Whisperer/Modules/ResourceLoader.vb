Imports System.Drawing
Imports System.Reflection

Public Module ResourceLoader

   Public Function LoadIcon(name As String) As Icon
      Dim asm = Assembly.GetExecutingAssembly()
      Using stream = asm.GetManifestResourceStream(name)
         If stream Is Nothing Then
            Throw New InvalidOperationException($"Resource not found: {name}")
         End If
         Return New Icon(stream)
      End Using
   End Function

   Public Function LoadImage(name As String) As Image
      Using stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
         If stream Is Nothing Then Throw New InvalidOperationException($"Resource not found: {name}")
         Using img = Image.FromStream(stream)
            Return New Bitmap(img)   ' copy, so the stream can be closed
         End Using
      End Using
   End Function

End Module