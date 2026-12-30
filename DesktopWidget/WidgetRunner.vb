Imports WidgetApi

' One loaded widget: opens and closes its window and remembers the position
Public Class WidgetRunner

   Private ReadOnly widget As IWidget
   Private ReadOnly positions As WidgetPositions
   Private window As Form

   Public Sub New(widget As IWidget, positions As WidgetPositions)
      Me.widget = widget
      Me.positions = positions
   End Sub

   Public ReadOnly Property Name As String
      Get
         Return widget.WidgetName
      End Get
   End Property

   Public ReadOnly Property IsOpen As Boolean
      Get
         Return window IsNot Nothing
      End Get
   End Property

   Public Sub Open()
      If IsOpen Then Return

      Dim newWindow = widget.CreateWindow()
      positions.Restore(Name, newWindow)
      AddHandler newWindow.FormClosed, AddressOf Window_FormClosed
      newWindow.Show()
      window = newWindow
   End Sub

   Public Sub Close()
      window?.Close()
   End Sub

   ' Runs however the window was closed: its own menu, the tray menu or Exit
   Private Sub Window_FormClosed(sender As Object, e As FormClosedEventArgs)
      positions.Save(Name, DirectCast(sender, Form))
      window = Nothing
   End Sub

End Class
