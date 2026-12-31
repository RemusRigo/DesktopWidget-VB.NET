Imports System.Windows.Forms
Imports WidgetApi

Public Class ClockWidget
   Implements IWidget

   Public ReadOnly Property WidgetName As String Implements IWidget.WidgetName
      Get
         Return "Digital Clock"
      End Get
   End Property

   Public ReadOnly Property Title As String Implements IWidget.Title
      Get
         Return "Digital Clock"
      End Get
   End Property

   Public ReadOnly Property Description As String Implements IWidget.Description
      Get
         Return "Shows the current time"
      End Get
   End Property

   Public Property Locked As Boolean = True Implements IWidget.Locked

   Public Function CreateWindow() As Form Implements IWidget.CreateWindow
      Return New ClockForm(Me)
   End Function
End Class
