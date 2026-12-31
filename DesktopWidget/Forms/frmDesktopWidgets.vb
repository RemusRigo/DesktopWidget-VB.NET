Imports System.IO
Imports System.Reflection
Imports System.Text
Imports WidgetAPI

' The main form starts hidden: it owns the tray icon, runs the widgets and shows the widget list
Public Class frmDesktopWidgets

   Private ReadOnly positions As New WidgetPositions()
   Private ReadOnly runners As New List(Of WidgetRunner)
   Private WithEvents mnuTray As ContextMenuStrip
   Private trayIcon As NotifyIcon
   Private started As Boolean
   Private canShow As Boolean
   Private exiting As Boolean
   Private options As frmCfg

#Region "Overridden Subs"

   '-----------------------------------------------------------------------------------------------
   ' SetVisibleCore: Starts the widgets once; the form stays hidden until ShowWidgetList allows it
   Protected Overrides Sub SetVisibleCore(value As Boolean)
      If Not started Then
         started = True
         CreateHandle()
         BeginInvoke(New Action(AddressOf BuildContextMenu))
      End If
      MyBase.SetVisibleCore(value AndAlso canShow)
   End Sub

#End Region

#Region "Events"

   '-----------------------------------------------------------------------------------------------
   ' frmDesktopWidgets: Load
   Private Sub frmDesktopWidgets_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lvWidgets.View = View.Details
      lvWidgets.CheckBoxes = True
      lvWidgets.Columns.Add("Widget", 150, HorizontalAlignment.Left)
      lvWidgets.Columns.Add("Title", 100, HorizontalAlignment.Left)
      lvWidgets.Columns.Add("Description", 350, HorizontalAlignment.Left)
      FillWidgetList()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmDesktopWidgets: FormClosing: hides the form
   Private Sub frmDesktopWidgets_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
      If e.CloseReason = CloseReason.UserClosing AndAlso Not exiting Then
         e.Cancel = True
         Hide()
      End If
   End Sub


   '-----------------------------------------------------------------------------------------------
   ' frmDesktopWidgets: FormClosed: Close the widgets (+saves their positions)
   Private Sub frmDesktopWidgets_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      If trayIcon IsNot Nothing Then trayIcon.Visible = False
      Try
         For Each runner In runners
            runner.Close()
         Next
      Catch ex As Exception
         ShowError("Positions not saved: " & ex.Message)
      End Try
   End Sub

#End Region

   '-----------------------------------------------------------------------------------------------
   ' BuildContextMenu: Build the SystemTray ContextMenu and load *.widgets
   Private Sub BuildContextMenu()
      If components Is Nothing Then components = New System.ComponentModel.Container()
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
      mnuTray.Items.Add("&Widgets", Nothing, Sub() ShowWidgetList())
      Dim mnuEdit As New ToolStripMenuItem("Edit Mode") With {.CheckOnClick = True, .Checked = (widgetsEditMode = EditMode.IsOn)}
      AddHandler mnuEdit.CheckedChanged, Sub() widgetsEditMode = If(mnuEdit.Checked, EditMode.IsOn, EditMode.IsOff)
      mnuTray.Items.Add(mnuEdit)
      mnuTray.Items.Add("&Options", Nothing, Sub() ShowOptions())
      mnuTray.Items.Add(New ToolStripSeparator())
      mnuTray.Items.Add("E&xit", Nothing, Sub() ExitApp())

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

   ' Finds the classes that implement IWidget and opens the ones that run at the start
   Private Sub RunWidget(fileName As String)
      Dim found = False
      For Each t In Assembly.LoadFrom(fileName).GetTypes()
         If t.IsClass AndAlso Not t.IsAbstract AndAlso GetType(IWidget).IsAssignableFrom(t) Then
            Dim runner As New WidgetRunner(Path.GetFileName(fileName), DirectCast(Activator.CreateInstance(t), IWidget), positions)
            runners.Add(runner)
            found = True
            If runner.RunAtStart Then runner.Open()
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

   Public Sub ShowAlreadyRunning()
      trayIcon?.ShowBalloonTip(3000, "DesktopWidget", "DesktopWidget is already running.", ToolTipIcon.Info)
   End Sub

   Private Shared Sub ShowError(message As String)
      MessageBox.Show(message, "DesktopWidget", MessageBoxButtons.OK, MessageBoxIcon.Warning)
   End Sub

   ' One row per widget: file name, title and description; checked = runs when the app starts
   Private Sub FillWidgetList()
      For Each runner In runners
         Dim item As New ListViewItem(runner.FileName) With {.Tag = runner}
         item.SubItems.Add(runner.Title)
         item.SubItems.Add(runner.Description)
         item.Checked = runner.RunAtStart
         lvWidgets.Items.Add(item)
      Next
      ' Connected only now, so that filling the list does not save anything
      AddHandler lvWidgets.ItemChecked, AddressOf lvWidgets_ItemChecked
   End Sub

   ' Saves the choice for the next start; does not open or close the widget now
   Private Sub lvWidgets_ItemChecked(sender As Object, e As ItemCheckedEventArgs)
      Try
         DirectCast(e.Item.Tag, WidgetRunner).RunAtStart = e.Item.Checked
      Catch ex As Exception
         ShowError("Setting not saved: " & ex.Message)
      End Try
   End Sub

   Private Sub ShowWidgetList()
      canShow = True
      Show()
      Activate()
   End Sub

   ' Opens the options, or brings them to the front if they are already open
   Private Sub ShowOptions()
      If options IsNot Nothing Then
         options.Activate()
         Return
      End If

      options = New frmCfg()
      Try
         options.ShowDialog()
      Finally
         options.Dispose()
         options = Nothing
      End Try
   End Sub

   Private Sub ExitApp()
      exiting = True
      Close()
   End Sub

End Class
