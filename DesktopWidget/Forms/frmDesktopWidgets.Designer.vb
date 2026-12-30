<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDesktopWidgets
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()>
   Protected Overrides Sub Dispose(disposing As Boolean)
      Try
         If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
         End If
      Finally
         MyBase.Dispose(disposing)
      End Try
   End Sub

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()>
   Private Sub InitializeComponent()
      lvWidgets = New ListView()
      SuspendLayout()
      ' 
      ' lvWidgets
      ' 
      lvWidgets.Location = New Point(12, 12)
      lvWidgets.Name = "lvWidgets"
      lvWidgets.Size = New Size(776, 426)
      lvWidgets.TabIndex = 0
      lvWidgets.UseCompatibleStateImageBehavior = False
      ' 
      ' frmDesktopWidgets
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(800, 450)
      Controls.Add(lvWidgets)
      Name = "frmDesktopWidgets"
      Text = "DesktopWidgets"
      ResumeLayout(False)
   End Sub

   Friend WithEvents lvWidgets As ListView

End Class
