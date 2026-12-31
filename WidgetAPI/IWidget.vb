Imports System.Windows.Forms

Public Interface IWidget
   ReadOnly Property WidgetName As String
   ReadOnly Property Title As String
   ReadOnly Property Description As String
   Property Locked As Boolean
   Function CreateWindow() As Form

End Interface
