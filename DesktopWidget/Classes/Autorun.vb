Imports Microsoft.Win32

' Starts the app when the current user logs in to Windows:
' HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
Public Class Autorun

   Private Const RunKey As String = "Software\Microsoft\Windows\CurrentVersion\Run"
   Private Const ApprovedKey As String = "Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run"
   Private Const ValueName As String = "DesktopWidget-VB.NET"

   Public Shared Property Enabled As Boolean
      Get
         Using key = Registry.CurrentUser.OpenSubKey(RunKey)
            Return key?.GetValue(ValueName) IsNot Nothing AndAlso Not DisabledInTaskManager()
         End Using
      End Get
      Set(value As Boolean)
         Using key = Registry.CurrentUser.CreateSubKey(RunKey)
            If value Then
               ' The quotes are needed because the path can contain spaces
               key.SetValue(ValueName, """" & Application.ExecutablePath & """")
               ClearTaskManagerMark()
            Else
               key.DeleteValue(ValueName, throwOnMissingValue:=False)
            End If
         End Using
      End Set
   End Property

   ' Task Manager keeps its own mark: an odd first byte means disabled
   Private Shared Function DisabledInTaskManager() As Boolean
      Using key = Registry.CurrentUser.OpenSubKey(ApprovedKey)
         Dim mark = TryCast(key?.GetValue(ValueName), Byte())
         Return mark IsNot Nothing AndAlso mark.Length > 0 AndAlso (mark(0) And 1) = 1
      End Using
   End Function

   ' Without a mark, Windows treats the entry as enabled
   Private Shared Sub ClearTaskManagerMark()
      Using key = Registry.CurrentUser.OpenSubKey(ApprovedKey, writable:=True)
         key?.DeleteValue(ValueName, throwOnMissingValue:=False)
      End Using
   End Sub

End Class