Imports System.Windows.Forms
Imports WidgetAPI

Public Class CpuWidget
   Implements IWidget

   Public ReadOnly Property WidgetName As String Implements IWidget.WidgetName
      Get
         Return "CPU"
      End Get
   End Property

   Public ReadOnly Property Title As String Implements IWidget.Title
      Get
         Return "CPU"
      End Get
   End Property

   Public ReadOnly Property Description As String Implements IWidget.Description
      Get
         Return "Shows the CPU load, in total and per core"
      End Get
   End Property

   Public Function CreateWindow() As Form Implements IWidget.CreateWindow
      Return New frmCPU()
   End Function
End Class
