<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCfg
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()> _
   Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
   <System.Diagnostics.DebuggerStepThrough()> _
   Private Sub InitializeComponent()
      tbOpacity = New System.Windows.Forms.TrackBar()
      lblOpacity = New System.Windows.Forms.Label()
      btnOk = New System.Windows.Forms.Button()
      btnCancel = New System.Windows.Forms.Button()
      grpBoxDisplayMode = New System.Windows.Forms.GroupBox()
      rbtnTranslucent = New System.Windows.Forms.RadioButton()
      rbtnOpacity = New System.Windows.Forms.RadioButton()
      rbtnSolid = New System.Windows.Forms.RadioButton()
      CType(tbOpacity, ComponentModel.ISupportInitialize).BeginInit()
      grpBoxDisplayMode.SuspendLayout()
      SuspendLayout()
      ' 
      ' tbOpacity
      ' 
      tbOpacity.Location = New System.Drawing.Point(236, 12)
      tbOpacity.Maximum = 100
      tbOpacity.Minimum = 20
      tbOpacity.Name = "tbOpacity"
      tbOpacity.Size = New System.Drawing.Size(270, 45)
      tbOpacity.TabIndex = 0
      tbOpacity.TickFrequency = 10
      tbOpacity.Value = 20
      ' 
      ' lblOpacity
      ' 
      lblOpacity.AutoSize = True
      lblOpacity.Location = New System.Drawing.Point(146, 12)
      lblOpacity.Name = "lblOpacity"
      lblOpacity.Size = New System.Drawing.Size(48, 15)
      lblOpacity.TabIndex = 1
      lblOpacity.Text = "Opacity"
      ' 
      ' btnOk
      ' 
      btnOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right
      btnOk.Location = New System.Drawing.Point(380, 186)
      btnOk.Name = "btnOk"
      btnOk.Size = New System.Drawing.Size(60, 23)
      btnOk.TabIndex = 4
      btnOk.Text = "O&k"
      btnOk.UseVisualStyleBackColor = True
      ' 
      ' btnCancel
      ' 
      btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right
      btnCancel.Location = New System.Drawing.Point(446, 186)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New System.Drawing.Size(60, 23)
      btnCancel.TabIndex = 5
      btnCancel.Text = "&Cancel"
      btnCancel.UseVisualStyleBackColor = True
      ' 
      ' grpBoxDisplayMode
      ' 
      grpBoxDisplayMode.Controls.Add(rbtnTranslucent)
      grpBoxDisplayMode.Controls.Add(rbtnOpacity)
      grpBoxDisplayMode.Controls.Add(rbtnSolid)
      grpBoxDisplayMode.Location = New System.Drawing.Point(12, 11)
      grpBoxDisplayMode.Name = "grpBoxDisplayMode"
      grpBoxDisplayMode.Size = New System.Drawing.Size(112, 100)
      grpBoxDisplayMode.TabIndex = 9
      grpBoxDisplayMode.TabStop = False
      grpBoxDisplayMode.Text = "Display Mode"
      ' 
      ' rbtnTranslucent
      ' 
      rbtnTranslucent.AutoSize = True
      rbtnTranslucent.Location = New System.Drawing.Point(6, 72)
      rbtnTranslucent.Name = "rbtnTranslucent"
      rbtnTranslucent.Size = New System.Drawing.Size(86, 19)
      rbtnTranslucent.TabIndex = 11
      rbtnTranslucent.TabStop = True
      rbtnTranslucent.Text = "Translucent"
      rbtnTranslucent.UseVisualStyleBackColor = True
      ' 
      ' rbtnOpacity
      ' 
      rbtnOpacity.AutoSize = True
      rbtnOpacity.Location = New System.Drawing.Point(6, 47)
      rbtnOpacity.Name = "rbtnOpacity"
      rbtnOpacity.Size = New System.Drawing.Size(66, 19)
      rbtnOpacity.TabIndex = 10
      rbtnOpacity.TabStop = True
      rbtnOpacity.Text = "Opacity"
      rbtnOpacity.UseVisualStyleBackColor = True
      ' 
      ' rbtnSolid
      ' 
      rbtnSolid.AutoSize = True
      rbtnSolid.Location = New System.Drawing.Point(6, 22)
      rbtnSolid.Name = "rbtnSolid"
      rbtnSolid.Size = New System.Drawing.Size(51, 19)
      rbtnSolid.TabIndex = 9
      rbtnSolid.TabStop = True
      rbtnSolid.Text = "Solid"
      rbtnSolid.UseVisualStyleBackColor = True
      ' 
      ' frmCfg
      ' 
      AcceptButton = btnOk
      AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
      AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
      CancelButton = btnCancel
      ClientSize = New System.Drawing.Size(509, 211)
      Controls.Add(grpBoxDisplayMode)
      Controls.Add(btnCancel)
      Controls.Add(btnOk)
      Controls.Add(lblOpacity)
      Controls.Add(tbOpacity)
      FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmCfg"
      Text = "Settings"
      CType(tbOpacity, ComponentModel.ISupportInitialize).EndInit()
      grpBoxDisplayMode.ResumeLayout(False)
      grpBoxDisplayMode.PerformLayout()
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents tbOpacity As System.Windows.Forms.TrackBar
   Friend WithEvents lblOpacity As System.Windows.Forms.Label
   Friend WithEvents btnOk As System.Windows.Forms.Button
   Friend WithEvents btnCancel As System.Windows.Forms.Button
   Friend WithEvents grpBoxDisplayMode As System.Windows.Forms.GroupBox
   Friend WithEvents rbtnTranslucent As System.Windows.Forms.RadioButton
   Friend WithEvents rbtnOpacity As System.Windows.Forms.RadioButton
   Friend WithEvents rbtnSolid As System.Windows.Forms.RadioButton
End Class
