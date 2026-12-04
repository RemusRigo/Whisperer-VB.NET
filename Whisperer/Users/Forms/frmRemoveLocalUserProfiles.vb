'--------------------------------------------------------------------------------------------------
' Whisperer: frmRemoveLocalUserProfiles.vb: Form to remove local user profiles from the system
'    © Remus Rigo
'       v1.0.20261203
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.IO
Imports System.Management
Imports SharedInterfaces

Public Class frmRemoveLocalUserProfiles

   Implements IModuleForm
   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property MainForm As IMainForm Implements IModuleForm.MainForm

   Private Const regProfilesPath = "SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList"

    Public Class UserProfile
        Public Property Name As String
        Public Property Path As String
        Public Property SID As String
        Public Property IsLoaded As Boolean
        Public Property LastUseTime As DateTime?
        Public Property IsProtected As Boolean
    End Class


    Private Sub InitData()
        lvUsers.Items.Clear()

        lvUsers.View = View.Details
        lvUsers.FullRowSelect = True
        lvUsers.CheckBoxes = True

        lvUsers.Columns.Add("User", 150)
        lvUsers.Columns.Add("Path", 300)
        lvUsers.Columns.Add("SID", 400)
        lvUsers.Columns.Add("Loaded", 75)
        lvUsers.Columns.Add("Last Used", 150)
    End Sub

    Private Sub LoadUsers()
        lvUsers.Items.Clear()

        Dim systemProfiles As String() = {
       "Administrator",
       "Default",
       "DefaultAppPool",
       "LocalService",
       "Guest",
       "NetworkService",
       "Public",
       "SplunkForwarder",
       "SystemProfile",
       "WDAGUtilityAccount",
       "WSIAccount"
    }

        Dim searcher As New ManagementObjectSearcher("SELECT * FROM Win32_UserProfile")

        For Each obj As ManagementObject In searcher.Get()

            Dim profilePath As String =
            If(obj("LocalPath"), "").ToString()

            If String.IsNullOrWhiteSpace(profilePath) Then Continue For

            Dim userName As String = IO.Path.GetFileName(profilePath)
            Dim sid As String = If(obj("SID"), "").ToString()
            Dim isLoaded As Boolean = CBool(obj("Loaded"))
            Dim lastUseTime As DateTime? = Nothing
            Dim lastUsed As DateTime? = Nothing

            'If obj("LastUseTime") IsNot Nothing Then
            '    lastUseTime = ManagementDateTimeConverter.ToDateTime(obj("LastUseTime").ToString())
            'End If

            If Directory.Exists(profilePath) Then
                lastUsed = Directory.GetLastWriteTime(profilePath)
            End If

            Dim isProtected As Boolean = systemProfiles.Any(Function(x) x.Equals(userName, StringComparison.OrdinalIgnoreCase))

            Dim profile As New UserProfile With {
            .Name = userName,
            .Path = profilePath,
            .SID = sid,
            .IsLoaded = isLoaded,
            .LastUseTime = lastUsed,
            .IsProtected = isProtected
        }

            Dim item As New ListViewItem(profile.Name)
            item.SubItems.Add(profile.Path)
            item.SubItems.Add(profile.SID)
            item.SubItems.Add(If(profile.IsLoaded, "Yes", "No"))
            'item.SubItems.Add(If(profile.LastUseTime.HasValue, profile.LastUseTime.Value.ToString("yyyy-MM-dd HH:mm"), ""))
            item.SubItems.Add(If(lastUsed.HasValue, lastUsed.Value.ToString("yyyy-MM-dd HH:mm"), ""))
            item.Tag = profile

            If profile.IsProtected Then
                item.BackColor = Color.LightGray
                item.ForeColor = Color.Black
            End If

            lvUsers.Items.Add(item)

        Next
        lblInfo.Text = lvUsers.Items.Count & " users found"
    End Sub


    Private Function DeleteProfile(profile As UserProfile) As Boolean
      Try
         If profile.IsProtected Then Return False
         If profile.IsLoaded Then Return False

         Dim options As New ConnectionOptions With {
               .Impersonation = ImpersonationLevel.Impersonate,
               .EnablePrivileges = True
            }

         Dim scope As New ManagementScope("\\.\root\cimv2", options)
         scope.Connect()

         Dim query As New ObjectQuery($"SELECT * FROM Win32_UserProfile WHERE SID='{profile.SID}'")
         Using searcher As New ManagementObjectSearcher(scope, query)
            For Each obj As ManagementObject In searcher.Get()
               obj.Delete()
               Return True
            Next
         End Using

      Catch mEx As ManagementException
         Dim errDetails As String = $"Error Code: {mEx.ErrorCode}" & Environment.NewLine & $"Message: {mEx.Message}"
         If mEx.ErrorInformation IsNot Nothing Then
            errDetails &= Environment.NewLine & $"Description: {mEx.ErrorInformation("Description")}"
         End If
         MessageBox.Show(errDetails, "WMI Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

      Catch ex As Exception
         MessageBox.Show(ex.Message, "Delete Profile", MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try

      Return False
    End Function

   Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      If MainForm IsNot Nothing Then MainForm.SetTitle("Whisperer: Remove Local User Profiles v1.0.20261203")

      InitData()
      LoadUsers()
   End Sub

   Private Sub btnDeleteProfiles_Click(sender As Object, e As EventArgs) Handles btnDeleteProfiles.Click
      If lvUsers.CheckedItems.Count = 0 Then Exit Sub

      If MessageBox.Show($"Delete {lvUsers.CheckedItems.Count} profile(s)?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Exit Sub

      For Each item As ListViewItem In lvUsers.CheckedItems
         Dim profile = DirectCast(item.Tag, UserProfile)
         DeleteProfile(profile)
      Next
      LoadUsers()
   End Sub


End Class
