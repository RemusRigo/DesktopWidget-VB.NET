Imports Microsoft.Win32

' Remembers where each widget was and whether it runs at the start, in the registry:
' HKEY_CURRENT_USER\Software\Remus RIGO\DesktopWidget-VB.NET\<WidgetName>
Public Class WidgetPositions

   Private Const AppKey As String = "Software\Remus RIGO\DesktopWidget-VB.NET"

   Public Sub Save(widgetName As String, window As Form)
      Using key = Registry.CurrentUser.CreateSubKey(WidgetKey(widgetName))
         key.SetValue("Left", window.Left, RegistryValueKind.DWord)
         key.SetValue("Top", window.Top, RegistryValueKind.DWord)
      End Using
   End Sub

   ' Moves the window to its saved position, unless its center would be off the screen
   ' (for example because a monitor was removed)
   Public Sub Restore(widgetName As String, window As Form)
      Using key = Registry.CurrentUser.OpenSubKey(WidgetKey(widgetName))
         If key Is Nothing Then Return

         Dim savedLeft = key.GetValue("Left")
         Dim savedTop = key.GetValue("Top")
         If TypeOf savedLeft IsNot Integer OrElse TypeOf savedTop IsNot Integer Then Return

         Dim saved = New Point(CInt(savedLeft), CInt(savedTop))
         Dim center = New Point(saved.X + window.Width \ 2, saved.Y + window.Height \ 2)
         For Each scr In Screen.AllScreens
            If scr.WorkingArea.Contains(center) Then
               window.StartPosition = FormStartPosition.Manual
               window.Location = saved
               Return
            End If
         Next
      End Using
   End Sub

   Public Sub SaveRunAtStart(widgetName As String, run As Boolean)
      Using key = Registry.CurrentUser.CreateSubKey(WidgetKey(widgetName))
         key.SetValue("RunAtStart", If(run, 1, 0), RegistryValueKind.DWord)
      End Using
   End Sub

   ' A widget without a saved choice runs
   Public Function LoadRunAtStart(widgetName As String) As Boolean
      Using key = Registry.CurrentUser.OpenSubKey(WidgetKey(widgetName))
         Dim saved = key?.GetValue("RunAtStart")
         Return TypeOf saved IsNot Integer OrElse CInt(saved) <> 0
      End Using
   End Function

   ' A backslash in the name would create an extra level of keys
   Private Shared Function WidgetKey(widgetName As String) As String
      Return AppKey & "\" & widgetName.Replace("\", "_")
   End Function

End Class
