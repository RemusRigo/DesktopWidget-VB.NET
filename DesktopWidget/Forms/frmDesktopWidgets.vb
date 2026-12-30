Imports System.IO
Imports System.Reflection
Imports WidgetApi

' The main form is never shown: it owns the tray icon and runs the widgets
Public Class frmDesktopWidgets

   Private ReadOnly positions As New WidgetPositions()
   Private ReadOnly runners As New List(Of WidgetRunner)
   Private WithEvents mnuTray As ContextMenuStrip
   Private trayIcon As NotifyIcon
   Private started As Boolean

   ' Called when the application wants to show the form; keeps it hidden and starts the widgets once
   Protected Overrides Sub SetVisibleCore(value As Boolean)
      If Not started Then
         started = True
         CreateHandle()
         BeginInvoke(New Action(AddressOf StartWidgets))
      End If
      MyBase.SetVisibleCore(False)
   End Sub

   Private Sub StartWidgets()
      mnuTray = New ContextMenuStrip(components)
      trayIcon = New NotifyIcon(components) With {
         .Icon = SystemIcons.Application,
         .Text = "DesktopWidget",
         .ContextMenuStrip = mnuTray,
         .Visible = True
      }

      Dim errors As New List(Of String)
      LoadWidgets(Path.Combine(Application.StartupPath, "Widgets"), errors)

      For Each runner In runners
         mnuTray.Items.Add(New ToolStripMenuItem(runner.Name, Nothing, AddressOf WidgetItem_Click) With {.Tag = runner})
      Next
      If runners.Count > 0 Then mnuTray.Items.Add(New ToolStripSeparator())
      mnuTray.Items.Add("E&xit", Nothing, Sub() Close())

      If errors.Count > 0 Then ShowError(String.Join(Environment.NewLine, errors))
   End Sub

   ' Loads every *.widget file in the folder; a broken file does not stop the others
   Private Sub LoadWidgets(folder As String, errors As List(Of String))
      If Not Directory.Exists(folder) Then Return

      For Each fileName In Directory.GetFiles(folder, "*.widget")
         Try
            RunWidget(fileName)
         Catch ex As Exception
            errors.Add(Path.GetFileName(fileName) & ": " & ex.Message)
         End Try
      Next
   End Sub

   ' Finds the classes that implement IWidget and opens their windows
   Private Sub RunWidget(fileName As String)
      Dim found = False
      For Each t In Assembly.LoadFrom(fileName).GetTypes()
         If t.IsClass AndAlso Not t.IsAbstract AndAlso GetType(IWidget).IsAssignableFrom(t) Then
            Dim runner As New WidgetRunner(DirectCast(Activator.CreateInstance(t), IWidget), positions)
            runner.Open()
            runners.Add(runner)
            found = True
         End If
      Next
      If Not found Then Throw New InvalidOperationException("No class implements IWidget.")
   End Sub

   ' Puts a check mark on the widgets that are open
   Private Sub mnuTray_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles mnuTray.Opening
      For Each item In mnuTray.Items.OfType(Of ToolStripMenuItem)()
         Dim runner = TryCast(item.Tag, WidgetRunner)
         If runner IsNot Nothing Then item.Checked = runner.IsOpen
      Next
   End Sub

   ' Closes the widget if it is open, opens it again if it is closed
   Private Sub WidgetItem_Click(sender As Object, e As EventArgs)
      Dim runner = DirectCast(DirectCast(sender, ToolStripMenuItem).Tag, WidgetRunner)
      Try
         If runner.IsOpen Then runner.Close() Else runner.Open()
      Catch ex As Exception
         ShowError(runner.Name & ": " & ex.Message)
      End Try
   End Sub

   ' Exit: closing the widgets saves their positions
   Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      If trayIcon IsNot Nothing Then trayIcon.Visible = False
      Try
         For Each runner In runners
            runner.Close()
         Next
      Catch ex As Exception
         ShowError("Positions not saved: " & ex.Message)
      End Try
   End Sub

   Private Shared Sub ShowError(message As String)
      MessageBox.Show(message, "DesktopWidget", MessageBoxButtons.OK, MessageBoxIcon.Warning)
   End Sub

   Private Sub frmDesktopWidgets_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lvWidgets.View = View.Details
      lvWidgets.CheckBoxes = True
      lvWidgets.Columns.Add("Widget", 100, HorizontalAlignment.Left)
      lvWidgets.Columns.Add("Description", 350, HorizontalAlignment.Left)
   End Sub
End Class
