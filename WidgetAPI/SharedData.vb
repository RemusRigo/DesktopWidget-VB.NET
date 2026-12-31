' IsOn: widgets can be moved and have a context menu; IsOff: they are locked
Public Enum EditMode
   IsOff
   IsOn
End Enum

' Data that the app and all widgets share
Public Module SharedData

   ' Set by "Edit Mode" in the tray menu, read by the widgets; always off when the app starts
   Public widgetsEditMode As EditMode = EditMode.IsOff

End Module
