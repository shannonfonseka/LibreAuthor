Public Class SettindForm
    Private Sub CheckBox1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBox1.Click
        If CheckBox1.Checked = True Then
            Form1.RichTextBoxPrintCtrl1.Visible = True
            Form1.RichTextBoxPrintCtrl1.WordWrap = True
        ElseIf CheckBox1.Checked = False Then
            Form1.RichTextBoxPrintCtrl1.Visible = True
            Form1.RichTextBoxPrintCtrl1.WordWrap = False
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Hide()
    End Sub
End Class