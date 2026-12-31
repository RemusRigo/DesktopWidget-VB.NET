Public Class frmCfg

#Region "Events"
   '-----------------------------------------------------------------------------------------------
   ' frmCfg: Load: shows the current settings
   Private Sub frmCfg_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      rbtnSolid.Checked = (displayMode = Mode.Solid)
      rbtnOpacity.Checked = (displayMode = Mode.Opacity)
      rbtnTranslucent.Checked = (displayMode = Mode.Translucent)
      tbOpacity.Value = opacityPercent
      UpdateOpacity()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' rbtnSolid: CheckedChanged
   Private Sub rbtnSolid_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnSolid.CheckedChanged
      UpdateOpacity()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tbOpacity: ValueChanged
   Private Sub tbOpacity_ValueChanged(sender As Object, e As EventArgs) Handles tbOpacity.ValueChanged
      UpdateOpacity()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' btnOk: Click: saves the settings and closes the form
   Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
      Dim newMode = Mode.Solid
      If rbtnOpacity.Checked Then newMode = Mode.Opacity
      If rbtnTranslucent.Checked Then newMode = Mode.Translucent

      Try
         SaveSettings(newMode, tbOpacity.Value)
         DialogResult = System.Windows.Forms.DialogResult.OK
      Catch ex As Exception
         System.Windows.Forms.MessageBox.Show("Settings not saved: " & ex.Message, Text)
      End Try
   End Sub

#End Region

   ' Shows the opacity value; a solid card has no opacity to choose
   Private Sub UpdateOpacity()
      lblOpacity.Text = "Opacity: " & tbOpacity.Value & "%"
      lblOpacity.Enabled = Not rbtnSolid.Checked
      tbOpacity.Enabled = Not rbtnSolid.Checked
   End Sub

End Class