Public Class frmCfg

   '-----------------------------------------------------------------------------------------------
   ' frmCfg: Load: shows the current settings
   Private Sub frmCfg_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      AcceptButton = btnOk       ' Enter
      CancelButton = btnCancel   ' Esc
      chkBoxAutorun.Checked = Autorun.Enabled
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' btnOk: Click: saves the settings and closes the form
   Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
      Try
         Autorun.Enabled = chkBoxAutorun.Checked
         DialogResult = DialogResult.OK
      Catch ex As Exception
         MessageBox.Show("Settings not saved: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End Try
   End Sub

End Class