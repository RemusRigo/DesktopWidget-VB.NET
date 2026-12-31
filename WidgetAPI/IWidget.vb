Imports System.Windows.Forms

Public Interface IWidget
   ReadOnly Property WidgetName As String
   ReadOnly Property Title As String
   ReadOnly Property Description As String
   Function CreateWindow() As Form

End Interface
