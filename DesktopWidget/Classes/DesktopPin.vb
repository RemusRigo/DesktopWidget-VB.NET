Imports System.Runtime.InteropServices

' Keeps a window behind all other windows, so that it stays on the desktop
Public Class DesktopPin
   Inherits NativeWindow

   Private Const WM_WINDOWPOSCHANGING As Integer = &H46
   Private Shared ReadOnly HWND_BOTTOM As New IntPtr(1)

   Public Sub New(window As Form)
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
   End Sub

End Class
