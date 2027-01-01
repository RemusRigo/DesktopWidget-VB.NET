Imports System.ComponentModel
Imports System.Runtime.InteropServices

' Measures the load of each logical processor (a core with two threads counts as two)
Public Class CpuLoad

   Private Const SystemProcessorPerformanceInformation As Integer = 8
   Private Const MaxProcessors As Integer = 64   ' Windows reports one group of up to 64 processors

   ' Times since Windows started, in units of 100 ns
   <StructLayout(LayoutKind.Sequential)>
   Private Structure ProcessorTimes
      Public Idle As Long
      Public Kernel As Long   ' includes Idle
      Public User As Long
      Public Dpc As Long
      Public Interrupt As Long
      Public InterruptCount As Integer
   End Structure

   <DllImport("ntdll.dll")>
   Private Shared Function NtQuerySystemInformation(infoClass As Integer, <Out> info As ProcessorTimes(),
                                                    length As Integer, ByRef returnLength As Integer) As Integer
   End Function

   Private previous As ProcessorTimes() = ReadTimes()

   ' Returns the load in % of each processor since the last call
   Public Function Read() As Double()
      Dim current = ReadTimes()
      Dim loads(current.Length - 1) As Double
      For i = 0 To current.Length - 1
         Dim idle = current(i).Idle - previous(i).Idle
         Dim total = current(i).Kernel - previous(i).Kernel + current(i).User - previous(i).User
         If total > 0 Then loads(i) = Math.Max(0, Math.Min(100, 100 * (1 - idle / total)))
      Next
      previous = current
      Return loads
   End Function

   Private Shared Function ReadTimes() As ProcessorTimes()
      Dim times(MaxProcessors - 1) As ProcessorTimes
      Dim itemSize = Marshal.SizeOf(GetType(ProcessorTimes))
      Dim returnLength As Integer
      Dim status = NtQuerySystemInformation(SystemProcessorPerformanceInformation, times, itemSize * times.Length, returnLength)
      If status <> 0 Then Throw New Win32Exception("The CPU load can't be read (0x" & status.ToString("X8") & ").")

      Array.Resize(times, returnLength \ itemSize)
      Return times
   End Function

End Class
