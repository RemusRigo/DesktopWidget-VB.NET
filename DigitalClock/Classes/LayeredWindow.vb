Imports System.ComponentModel
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

' Shows a bitmap with transparency as the content of a window that has the style WS_EX_LAYERED
Public Class LayeredWindow

   Private Const AC_SRC_ALPHA As Byte = 1
   Private Const ULW_ALPHA As Integer = 2

   <StructLayout(LayoutKind.Sequential, Pack:=1)>
   Private Structure BLENDFUNCTION
      Public BlendOp As Byte
      Public BlendFlags As Byte
      Public SourceConstantAlpha As Byte
      Public AlphaFormat As Byte
   End Structure

   <DllImport("user32.dll", SetLastError:=True)>
   Private Shared Function UpdateLayeredWindow(hwnd As IntPtr, hdcDst As IntPtr, pptDst As IntPtr, ByRef psize As Size,
                                               hdcSrc As IntPtr, ByRef pptSrc As Point, crKey As Integer,
                                               ByRef pblend As BLENDFUNCTION, dwFlags As Integer) As Boolean
   End Function

   <DllImport("gdi32.dll")>
   Private Shared Function CreateCompatibleDC(hdc As IntPtr) As IntPtr
   End Function

   <DllImport("gdi32.dll")>
   Private Shared Function DeleteDC(hdc As IntPtr) As Boolean
   End Function

   <DllImport("gdi32.dll")>
   Private Shared Function SelectObject(hdc As IntPtr, hObject As IntPtr) As IntPtr
   End Function

   <DllImport("gdi32.dll")>
   Private Shared Function DeleteObject(hObject As IntPtr) As Boolean
   End Function

   Public Shared Sub SetBitmap(window As Form, bmp As Bitmap)
      Dim memoryDC = CreateCompatibleDC(IntPtr.Zero)
      Dim hBitmap = bmp.GetHbitmap(Color.FromArgb(0))
      Dim oldBitmap = SelectObject(memoryDC, hBitmap)
      Try
         Dim size = bmp.Size
         Dim source = Point.Empty
         Dim blend As New BLENDFUNCTION With {.SourceConstantAlpha = 255, .AlphaFormat = AC_SRC_ALPHA}
         If Not UpdateLayeredWindow(window.Handle, IntPtr.Zero, IntPtr.Zero, size, memoryDC, source, 0, blend, ULW_ALPHA) Then
            Throw New Win32Exception(Marshal.GetLastWin32Error())
         End If
      Finally
         ' Windows keeps its own copy; without this, GDI objects would be lost every second
         SelectObject(memoryDC, oldBitmap)
         DeleteObject(hBitmap)
         DeleteDC(memoryDC)
      End Try
   End Sub

End Class
