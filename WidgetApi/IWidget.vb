Imports System.Windows.Forms

Public Interface IWidget
   ReadOnly Property WidgetName As String
   Function CreateWindow() As Form

End Interface
