Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms
Imports WidgetAPI

' A card with the total CPU load as a number and one bar per core
' (it uses Size, because ClientSize is wrong until the window exists)
Public Class frmCPU
   Inherits Form

   Private Const CornerRadius As Integer = 16
   Private Shared ReadOnly OriginalSize As New Size(240, 150)

   Private WithEvents tmrCpu As New System.Windows.Forms.Timer() With {.Interval = 1000}
   Private ReadOnly mnuCard As New ContextMenuStrip()
   Private ReadOnly cpu As New CpuLoad()

   Private loads As Double()
   Private isDragging As Boolean
   Private dragStart As Point

   Public Sub New()
      Text = "CPU"
      FormBorderStyle = FormBorderStyle.None
      ShowInTaskbar = False
      StartPosition = FormStartPosition.CenterScreen
      Size = OriginalSize
      MinimumSize = New Size(120, 75)
      BackColor = Color.FromArgb(32, 34, 40)
      DoubleBuffered = True
      ResizeRedraw = True

      mnuCard.Items.Add("&Reset Size", Nothing, Sub() Size = OriginalSize)
      mnuCard.Items.Add("&Close", Nothing, Sub() Close())
      AddHandler mnuCard.Opening, Sub(sender, e) e.Cancel = (widgetsEditMode = EditMode.IsOff)
      ContextMenuStrip = mnuCard

      loads = cpu.Read()
      tmrCpu.Start()
   End Sub

   Private Sub tmrCpu_Tick(sender As Object, e As EventArgs) Handles tmrCpu.Tick
      loads = cpu.Read()
      Invalidate()
   End Sub

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then
         tmrCpu.Dispose()
         mnuCard.Dispose()
      End If
      MyBase.Dispose(disposing)
   End Sub

#Region "Drawing"

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      MyBase.OnPaint(e)
      Dim g = e.Graphics
      Dim scale = CSng(Math.Min(Width / OriginalSize.Width, Height / OriginalSize.Height))
      Dim margin = 14 * scale
      Dim header = 36 * scale

      g.SmoothingMode = SmoothingMode.AntiAlias
      Using path = CreateCardPath(New Rectangle(1, 1, Width - 3, Height - 3)), pen As New Pen(Color.FromArgb(80, 84, 96), 2)
         g.DrawPath(pen, path)
      End Using

      DrawHeader(g, New RectangleF(margin, margin / 2, Width - 2 * margin, header), scale)
      DrawBars(g, New RectangleF(margin, margin / 2 + header, Width - 2 * margin, Height - header - 1.5F * margin), scale)
   End Sub

   ' "CPU" on the left, the average load of all cores on the right
   Private Sub DrawHeader(g As Graphics, area As RectangleF, scale As Single)
      Using titleFont As New Font("Segoe UI", 12 * scale), valueFont As New Font("Segoe UI", 18 * scale),
            titleBrush As New SolidBrush(Color.FromArgb(160, 165, 180)),
            format As New StringFormat() With {.LineAlignment = StringAlignment.Center}
         g.DrawString("CPU", titleFont, titleBrush, area, format)
         format.Alignment = StringAlignment.Far
         g.DrawString(loads.Average().ToString("0") & "%", valueFont, Brushes.White, area, format)
      End Using
   End Sub

   ' One bar per core, with its load below it if there is enough room for the number
   Private Sub DrawBars(g As Graphics, area As RectangleF, scale As Single)
      Dim cell = area.Width / loads.Length
      Dim gap = Math.Min(4 * scale, cell / 4)

      Using font As New Font("Segoe UI", 7 * scale), textBrush As New SolidBrush(Color.FromArgb(160, 165, 180)),
            backBrush As New SolidBrush(Color.FromArgb(52, 55, 64)), loadBrush As New SolidBrush(Color.FromArgb(80, 160, 240)),
            format As New StringFormat(StringFormatFlags.NoWrap) With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Far}
         Dim showNumbers = g.MeasureString("100", font).Width <= cell + gap
         Dim barHeight = area.Height - If(showNumbers, 14 * scale, 0)

         g.SmoothingMode = SmoothingMode.None
         For i = 0 To loads.Length - 1
            Dim x = area.X + i * cell + gap / 2
            Dim loadHeight = CSng(barHeight * loads(i) / 100)
            g.FillRectangle(backBrush, x, area.Y, cell - gap, barHeight)
            g.FillRectangle(loadBrush, x, area.Y + barHeight - loadHeight, cell - gap, loadHeight)
            If showNumbers Then g.DrawString(loads(i).ToString("0"), font, textBrush, New RectangleF(x - gap, area.Y, cell + gap, area.Height), format)
         Next
      End Using
   End Sub

   ' Cuts the window to the card's shape
   Protected Overrides Sub OnSizeChanged(e As EventArgs)
      MyBase.OnSizeChanged(e)
      If Width = 0 OrElse Height = 0 Then Return

      Dim oldRegion = Region
      Using path = CreateCardPath(New Rectangle(Point.Empty, Size))
         Region = New Region(path)
      End Using
      oldRegion?.Dispose()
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

#End Region

#Region "Dragging"

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      MyBase.OnMouseDown(e)
      If widgetsEditMode = EditMode.IsOff OrElse e.Button <> MouseButtons.Left Then Return
      isDragging = True
      dragStart = e.Location
   End Sub

   Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
      MyBase.OnMouseMove(e)
      If isDragging Then Location = New Point(Left + e.X - dragStart.X, Top + e.Y - dragStart.Y)
   End Sub

   ' Fires when the button is released, and also when another window interrupts the drag
   Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
      MyBase.OnMouseCaptureChanged(e)
      isDragging = False
   End Sub

#End Region

End Class
