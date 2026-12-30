Imports System.Windows.Forms
Imports WidgetApi

Public Class ClockWidget
   Implements IWidget

   Public ReadOnly Property WidgetName As String Implements IWidget.WidgetName
      Get
         Return "Digital Clock"
      End Get
   End Property

   Public Function CreateWindow() As Form Implements IWidget.CreateWindow
      Return New ClockForm()
   End Function
End Class
