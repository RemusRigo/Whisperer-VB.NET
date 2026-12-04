'--------------------------------------------------------------------------------------------------
' Whisperer: UserInfo
'    The signed-in user and the privilege Whisperer runs with (shown in the sidebar card).
'--------------------------------------------------------------------------------------------------

Imports System.Security.Principal

Public Enum UserPrivilege
   StandardUser            ' not a member of Administrators
   AdminNotElevated        ' member of Administrators, but UAC gave this process a limited token
   AdminElevated           ' running as administrator
End Enum

Public Module UserInfo

   Private Const TokenElevationType As Integer = 18
   Private Const TokenElevationTypeLimited As Integer = 3

   Private Declare Function GetTokenInformation Lib "advapi32.dll" (TokenHandle As IntPtr, TokenInformationClass As Integer,
                                                                    ByRef TokenInformation As Integer, TokenInformationLength As Integer,
                                                                    ByRef ReturnLength As Integer) As Boolean

   ''' <summary>User name without the domain (e.g. "Remus").</summary>
   Public Function CurrentUserName() As String
      Return Environment.UserName
   End Function

   ''' <summary>DOMAIN\User (or COMPUTER\User for local accounts).</summary>
   Public Function CurrentAccountName() As String
      Using id As WindowsIdentity = WindowsIdentity.GetCurrent()
         Return id.Name
      End Using
   End Function

   Public Function CurrentPrivilege() As UserPrivilege
      Using id As WindowsIdentity = WindowsIdentity.GetCurrent()
         If New WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator) Then Return UserPrivilege.AdminElevated
         Try
            Dim elevationType As Integer = 0
            Dim size As Integer = 0
            If GetTokenInformation(id.Token, TokenElevationType, elevationType, 4, size) AndAlso
               elevationType = TokenElevationTypeLimited Then Return UserPrivilege.AdminNotElevated
         Catch
         End Try
      End Using
      Return UserPrivilege.StandardUser
   End Function

   Public Function PrivilegeText(privilege As UserPrivilege) As String
      Select Case privilege
         Case UserPrivilege.AdminElevated : Return "Administrator"
         Case UserPrivilege.AdminNotElevated : Return "Admin, not elevated"
         Case Else : Return "Standard user"
      End Select
   End Function

End Module
