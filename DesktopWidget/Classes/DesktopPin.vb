Imports System.Runtime.InteropServices
Imports WidgetAPI

' Keeps a window behind all other windows, so that it stays on the desktop,
' and lets the user resize it at its edges in Edit Mode
Public Class DesktopPin
   Inherits NativeWindow

   Private Const WM_WINDOWPOSCHANGING As Integer = &H46
   Private Const WM_NCHITTEST As Integer = &H84
   Private Const HTCLIENT As Integer = 1
   Private Shared ReadOnly HWND_BOTTOM As New IntPtr(1)

   ' Size in pixels of the areas where the mouse resizes the window
   Private Const EdgeSize As Integer = 8
   Private Const CornerSize As Integer = 20

   Private ReadOnly window As Form

   Public Sub New(window As Form)
      Me.window = window
      AddHandler window.HandleCreated, Sub() AssignHandle(window.Handle)
      AddHandler window.HandleDestroyed, Sub() ReleaseHandle()
   End Sub

   ' Windows sends this before it moves or reorders the window; the order is always changed to "bottom"
   Protected Overrides Sub WndProc(ByRef m As Message)
      If m.Msg = WM_WINDOWPOSCHANGING Then
         ' LParam points to a WINDOWPOS structure: hwnd, then hwndInsertAfter
         Marshal.WriteIntPtr(m.LParam, IntPtr.Size, HWND_BOTTOM)
      End If
      MyBase.WndProc(m)

      ' Windows asks which part of the window is under the mouse; for an edge or corner it does the resizing itself
      If m.Msg = WM_NCHITTEST AndAlso m.Result = New IntPtr(HTCLIENT) AndAlso widgetsEditMode = EditMode.IsOn Then
         m.Result = New IntPtr(HitTest(window.PointToClient(ScreenPoint(m.LParam))))
      End If
   End Sub

   ' LParam holds x in the low 16 bits and y in the high 16 bits; both can be negative on a second monitor
   Private Shared Function ScreenPoint(lParam As IntPtr) As Point
      Dim bytes = BitConverter.GetBytes(lParam.ToInt64())
      Return New Point(BitConverter.ToInt16(bytes, 0), BitConverter.ToInt16(bytes, 2))
   End Function

   ' Returns the Windows code (HTLEFT to HTBOTTOMRIGHT) for the edge or corner at this point, or HTCLIENT
   Private Function HitTest(p As Point) As Integer
      Dim w = window.ClientSize.Width
      Dim h = window.ClientSize.Height
      If p.X >= EdgeSize AndAlso p.X < w - EdgeSize AndAlso p.Y >= EdgeSize AndAlso p.Y < h - EdgeSize Then Return HTCLIENT

      Dim atLeft = p.X < CornerSize
      Dim atRight = p.X >= w - CornerSize
      Dim atTop = p.Y < CornerSize
      Dim atBottom = p.Y >= h - CornerSize

      If atTop AndAlso atLeft Then Return 13
      If atTop AndAlso atRight Then Return 14
      If atBottom AndAlso atLeft Then Return 16
      If atBottom AndAlso atRight Then Return 17
      If atLeft Then Return 10
      If atRight Then Return 11
      If atTop Then Return 12
      Return 15
   End Function

End Class
