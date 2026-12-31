Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports WidgetApi

' A borderless window with rounded corners that looks like a card
Public Class ClockForm
   Inherits Form

   Private Const CornerRadius As Integer = 16

   Private WithEvents lblTime As New Label()
   Private WithEvents tmrClock As New System.Windows.Forms.Timer()
   Private ReadOnly mnuCard As New ContextMenuStrip()

   Private ReadOnly widget As IWidget
   Private isDragging As Boolean
   Private dragStart As Point

   Public Sub New(widget As IWidget)
      Me.widget = widget
      Text = "Digital Clock"
      FormBorderStyle = FormBorderStyle.None
      ShowInTaskbar = False
      StartPosition = FormStartPosition.CenterScreen
      ClientSize = New Size(240, 110)
      BackColor = Color.FromArgb(32, 34, 40)
      DoubleBuffered = True

      lblTime.Dock = DockStyle.Fill
      lblTime.TextAlign = ContentAlignment.MiddleCenter
      lblTime.Font = New Font("Segoe UI", 28.0F)
      lblTime.ForeColor = Color.White
      lblTime.BackColor = Color.Transparent
      Controls.Add(lblTime)

      ' Leaves room around the label for the card's border
      Padding = New Padding(6)

      mnuCard.Items.Add("&Close", Nothing, Sub() Close())
      AddHandler mnuCard.Opening, Sub(sender, e) e.Cancel = widget.Locked
      ContextMenuStrip = mnuCard
      lblTime.ContextMenuStrip = mnuCard

      UpdateTime()
      tmrClock.Start()
   End Sub

   Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
      UpdateTime()
   End Sub

   ' Shows the current time and sets the timer to fire when the next second starts
   Private Sub UpdateTime()
      Dim currentTime = DateTime.Now
      lblTime.Text = currentTime.ToString("HH:mm:ss")
      tmrClock.Interval = 1000 - currentTime.Millisecond
   End Sub

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then
         tmrClock.Dispose()
         mnuCard.Dispose()
      End If
      MyBase.Dispose(disposing)
   End Sub

   ' Remembers where the card was grabbed; the label covers most of the card, so both are handled
   Private Sub Card_MouseDown(sender As Object, e As MouseEventArgs) Handles MyBase.MouseDown, lblTime.MouseDown
      If widget.Locked OrElse e.Button <> MouseButtons.Left Then Return
      isDragging = True
      dragStart = e.Location
   End Sub

   ' Moves the card by the distance from the point where it was grabbed
   Private Sub Card_MouseMove(sender As Object, e As MouseEventArgs) Handles MyBase.MouseMove, lblTime.MouseMove
      If Not isDragging Then Return
      Location = New Point(Left + e.X - dragStart.X, Top + e.Y - dragStart.Y)
   End Sub

   ' Fires when the button is released, and also when another window interrupts the drag
   Private Sub Card_MouseCaptureChanged(sender As Object, e As EventArgs) Handles MyBase.MouseCaptureChanged, lblTime.MouseCaptureChanged
      isDragging = False
   End Sub

   ' Cuts the window to the card's shape
   Protected Overrides Sub OnSizeChanged(e As EventArgs)
      MyBase.OnSizeChanged(e)
      If ClientSize.Width = 0 OrElse ClientSize.Height = 0 Then Return

      Dim oldRegion = Region
      Using path = CreateCardPath(New Rectangle(Point.Empty, ClientSize))
         Region = New Region(path)
      End Using
      oldRegion?.Dispose()
   End Sub

   ' Draws the card's border
   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      MyBase.OnPaint(e)
      e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
      Using path = CreateCardPath(New Rectangle(1, 1, ClientSize.Width - 3, ClientSize.Height - 3))
         Using pen As New Pen(Color.FromArgb(80, 84, 96), 2)
            e.Graphics.DrawPath(pen, path)
         End Using
      End Using
   End Sub

   Private Shared Function CreateCardPath(r As Rectangle) As GraphicsPath
      Dim d = CornerRadius * 2
      Dim path As New GraphicsPath()
      path.AddArc(r.Left, r.Top, d, d, 180, 90)
      path.AddArc(r.Right - d, r.Top, d, d, 270, 90)
      path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
      path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function
End Class
