'--------------------------------------------------------------------------------------------------
' Whisperer: AppSettings
'    Per-user settings (theme, splitter width) in HKCU\Software\Remus RIGO\Whisperer-VB.NET
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

Public Module AppSettings

   Public Const RegKey As String = "Software\Remus RIGO\Whisperer-VB.NET"

   Public Function GetInt(name As String, defaultValue As Integer) As Integer
      Dim v As Object = GetValue(name)
      Return If(TypeOf v Is Integer, CInt(v), defaultValue)
   End Function

   Public Sub SetInt(name As String, value As Integer)
      SetValue(name, value, RegistryValueKind.DWord)
   End Sub

   Public Function GetString(name As String, defaultValue As String) As String
      Dim v As String = TryCast(GetValue(name), String)
      Return If(v, defaultValue)
   End Function

   Public Sub SetString(name As String, value As String)
      SetValue(name, value, RegistryValueKind.String)
   End Sub

   Private Function GetValue(name As String) As Object
      Try
         Using k As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKey)
            Return k?.GetValue(name)
         End Using
      Catch
         Return Nothing
      End Try
   End Function

   Private Sub SetValue(name As String, value As Object, kind As RegistryValueKind)
      Try
         Using k As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKey)
            k.SetValue(name, value, kind)
         End Using
      Catch
      End Try
   End Sub

End Module
