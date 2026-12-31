Imports Microsoft.Win32

Module WidgetData

   Public Const regPath As String = "Software\Remus RIGO\DesktopWidget-VB.NET\Digital Clock" ' HKCU

   Public Enum Mode
      Solid
      Opacity
      Translucent
   End Enum

   ' Below this the card is hard to see and to click
   Private Const MinOpacity As Integer = 20

   ' Current settings; these are the defaults until something is saved
   Public displayMode As Mode = Mode.Solid
   Public opacityPercent As Integer = 80

   ' Missing or invalid values in the registry are ignored
   Public Sub LoadSettings()
      Using key = Registry.CurrentUser.OpenSubKey(regPath)
         Dim savedMode = key?.GetValue("Mode")
         If TypeOf savedMode Is Integer AndAlso [Enum].IsDefined(GetType(Mode), savedMode) Then displayMode = CType(savedMode, Mode)

         Dim savedOpacity = key?.GetValue("Opacity")
         If TypeOf savedOpacity Is Integer Then opacityPercent = Math.Max(MinOpacity, Math.Min(100, CInt(savedOpacity)))
      End Using
   End Sub

   Public Sub SaveSettings(newMode As Mode, newOpacity As Integer)
      Using key = Registry.CurrentUser.CreateSubKey(regPath)
         key.SetValue("Mode", CInt(newMode), RegistryValueKind.DWord)
         key.SetValue("Opacity", newOpacity, RegistryValueKind.DWord)
      End Using
      displayMode = newMode
      opacityPercent = newOpacity
   End Sub

End Module
