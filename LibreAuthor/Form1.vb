Imports System.Drawing.Font
Imports System.Drawing.FontFamily
Imports System.Drawing.FontConverter
Public Class Form1
    Dim CurrentFont As FontFamily
    Dim CurrentSize As Single
    Dim CurrentForeColor As Color
    Dim Docname As String
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        RichTextBoxPrintCtrl1.Focus()
        VerButton.Text = System.String.Format(VerButton.Text, My.Application.Info.Version.Major, My.Application.Info.Version.Minor, My.Application.Info.Version.Build, My.Application.Info.Version.Revision)
        ComboBox1.Text = "Arial"
        CurrentFont = New FontFamily(ComboBox1.Text)
        CurrentSize = "10.00"
        LabelTextSize.Text = CurrentSize.ToString()
        RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize)

        BindCombo()
        UpdateProperties()
    End Sub
    Private Sub BindCombo()
        ComboBox1.DrawMode = DrawMode.OwnerDrawFixed
        ComboBox1.Font = New Font("Verdana, 10pt", 10)
        ComboBox1.ItemHeight = 19
        Dim objFontFamily As FontFamily
        Dim objFontCollection As System.Drawing.Text.FontCollection
        objFontCollection = New System.Drawing.Text.InstalledFontCollection()
        For Each objFontFamily In objFontCollection.Families
            ComboBox1.Items.Add(objFontFamily.Name)
        Next
    End Sub

    Private Sub ComboBox1_DrawItem(ByVal sender As Object, ByVal e As System.Windows.Forms.DrawItemEventArgs) Handles ComboBox1.DrawItem
        e.DrawBackground()
        If (e.State And DrawItemState.Focus) <> 0 Then
            e.DrawFocusRectangle()
        End If
        Dim objBrush As Brush = Nothing
        Try
            objBrush = New SolidBrush(e.ForeColor)
            Dim _FontName As String = ComboBox1.Items(e.Index)
            Dim _font As Font
            Dim _fontfamily = New FontFamily(_FontName)
            If _fontfamily.IsStyleAvailable(FontStyle.Regular) Then
                _font = New Font(_fontfamily, 14, FontStyle.Regular)
            ElseIf _fontfamily.IsStyleAvailable(FontStyle.Bold) Then
                _font = New Font(_fontfamily, 14, FontStyle.Bold)
            ElseIf _fontfamily.IsStyleAvailable(FontStyle.Italic) Then
                _font = New Font(_fontfamily, 14, FontStyle.Italic)
            End If
            e.Graphics.DrawString(_FontName, _font, objBrush, e.Bounds)
        Catch ex As Exception
        Finally
            If objBrush IsNot Nothing Then
                objBrush.Dispose()
            End If
            objBrush = Nothing
        End Try
    End Sub

    Public Sub UpdateProperties()
        Try
            CurrentFont = RichTextBoxPrintCtrl1.SelectionFont.FontFamily
            CurrentForeColor = RichTextBoxPrintCtrl1.SelectionColor
            CurrentSize = RichTextBoxPrintCtrl1.SelectionFont.Size
            ComboBox1.Text = CurrentFont.Name.ToString
            LabelTextSize.Text = CurrentSize.ToString()
            ColorDialog1.Color = CurrentForeColor
            If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Bold Then
                btnBold.BackColor = Color.Gainsboro
            Else
                btnBold.BackColor = Color.WhiteSmoke
            End If
            If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Italic Then
                btnItalic.BackColor = Color.Gainsboro
            Else
                btnItalic.BackColor = Color.WhiteSmoke
            End If
            If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Underline Then
                btnUnderline.BackColor = Color.Gainsboro
            Else
                btnUnderline.BackColor = Color.WhiteSmoke
            End If
            If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Strikeout Then
                btnStrike.BackColor = Color.Gainsboro
            Else
                btnStrike.BackColor = Color.WhiteSmoke
            End If
            If RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Left Then
                btnLeft.BackColor = Color.Gainsboro
            Else
                btnLeft.BackColor = Color.WhiteSmoke
            End If
            If RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Center Then
                btnCenter.BackColor = Color.Gainsboro
            Else
                btnCenter.BackColor = Color.WhiteSmoke
            End If
            If RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Right Then
                btnRight.BackColor = Color.Gainsboro
            Else
                btnRight.BackColor = Color.WhiteSmoke
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnBold_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBold.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Bold Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Bold)
        End If
        UpdateProperties()
    End Sub

    Private Sub btnItalic_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnItalic.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Italic Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Italic)
        End If
        UpdateProperties()
    End Sub

    Private Sub btnUnderline_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUnderline.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Underline Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Underline)
        End If
        UpdateProperties()
    End Sub

    Private Sub btnStrike_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnStrike.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Strikeout Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Strikeout)
        End If
        UpdateProperties()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLeft.Click
        RichTextBoxPrintCtrl1.Focus()
        RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Left
        UpdateProperties()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCenter.Click
        RichTextBoxPrintCtrl1.Focus()
        RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Center
        UpdateProperties()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRight.Click
        RichTextBoxPrintCtrl1.Focus()
        RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Right
        UpdateProperties()
    End Sub
    Private Sub ComboBox1_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedValueChanged
        'Changes the Font
        If ComboBox1.Text = "" Then
            ComboBox1.Text = "Arial"
            CurrentFont = New FontFamily(ComboBox1.Text)
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize)
        Else
            CurrentFont = New FontFamily(ComboBox1.Text)
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize)
        End If
    End Sub

    Private Sub RichTextBoxPrintCtrl1_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RichTextBoxPrintCtrl1.SelectionChanged
        LabelStatus.Text = "Page Status : " & "Selection Changed"
        UpdateProperties()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Spelling1.Text = RichTextBoxPrintCtrl1.Text
        LabelTextSize.Text = "Font Size : " & CurrentSize.ToString
        WordCount.Text = "Word Count : " & Spelling1.WordCount.ToString
        FontColor.ForeColor = CurrentForeColor
        If RichTextBoxPrintCtrl1.CanUndo = True Then
            UndoToolStripMenuItem.Enabled = True
        Else
            UndoToolStripMenuItem.Enabled = False
        End If

        If RichTextBoxPrintCtrl1.CanRedo = True Then
            RedoToolStripMenuItem.Enabled = True
        Else
            RedoToolStripMenuItem.Enabled = False
        End If
    End Sub

    Private Sub FontColor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FontColor.Click
        If ColorDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            CurrentForeColor = ColorDialog1.Color
            RichTextBoxPrintCtrl1.SelectionColor = CurrentForeColor
            UpdateProperties()
        End If
        UpdateProperties()
        RichTextBoxPrintCtrl1.Focus()
    End Sub

    Private Sub btnSuper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSuper.Click
        RichTextBoxPrintCtrl1.SelectionCharOffset = 10
        RichTextBoxPrintCtrl1.SelectedText = RichTextBoxPrintCtrl1.SelectedText
        RichTextBoxPrintCtrl1.SelectionCharOffset = 0
        RichTextBoxPrintCtrl1.SelectionCharOffset = -10
        RichTextBoxPrintCtrl1.SelectionCharOffset = 0
        UpdateProperties()
        RichTextBoxPrintCtrl1.Focus()
    End Sub

    Private Sub btnSub_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSub.Click
        RichTextBoxPrintCtrl1.SelectionCharOffset = -10
        RichTextBoxPrintCtrl1.SelectedText = RichTextBoxPrintCtrl1.SelectedText
        RichTextBoxPrintCtrl1.SelectionCharOffset = 0
        RichTextBoxPrintCtrl1.SelectionCharOffset = 10
        RichTextBoxPrintCtrl1.SelectionCharOffset = 0
        UpdateProperties()
        RichTextBoxPrintCtrl1.Focus()
    End Sub

    Private Sub SpellChecker_DeletedWord(ByVal sender As Object, ByVal e As NetSpell.SpellChecker.SpellingEventArgs) Handles Spelling1.DeletedWord
        Dim start As Integer = Me.RichTextBoxPrintCtrl1.SelectionStart
        Dim length As Integer = Me.RichTextBoxPrintCtrl1.SelectionLength
        Me.RichTextBoxPrintCtrl1.Select(e.TextIndex, e.Word.Length)
        Me.RichTextBoxPrintCtrl1.SelectedText = ""
        If ((start + length) > Me.RichTextBoxPrintCtrl1.Text.Length) Then
            length = 0
        End If
        Me.RichTextBoxPrintCtrl1.Select(start, length)
    End Sub

    Private Sub SpellChecker_ReplacedWord(ByVal sender As Object, ByVal e As NetSpell.SpellChecker.ReplaceWordEventArgs) Handles Spelling1.ReplacedWord
        Dim start As Integer = Me.RichTextBoxPrintCtrl1.SelectionStart
        Dim length As Integer = Me.RichTextBoxPrintCtrl1.SelectionLength
        Me.RichTextBoxPrintCtrl1.Select(e.TextIndex, e.Word.Length)
        Me.RichTextBoxPrintCtrl1.SelectedText = e.ReplacementWord
        If ((start + length) > Me.RichTextBoxPrintCtrl1.Text.Length) Then
            length = 0
        End If
        Me.RichTextBoxPrintCtrl1.Select(start, length)
    End Sub

    Private Sub btnSpell_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSpell.Click
        Spelling1.SpellCheck()
    End Sub
    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Dim result As Integer = MsgBox("Want to save changes to this unsaved document?", MsgBoxStyle.YesNo, Title:="Closing Document")
        If result = MsgBoxResult.Yes Then
            If Docname = "" Then
                SaveAsDocument()
            Else
                SaveDocument()
            End If
            End
        ElseIf result = MsgBoxResult.No Then
            RichTextBoxPrintCtrl1.Clear()
        End If
    End Sub

    Public Sub SaveDocument()
        Try
            RichTextBoxPrintCtrl1.SaveFile(Docname)
            LabelStatus.Text = "Document Status : " & "Document Saved"
        Catch ex As Exception
            LabelStatus.Text = "Document Status : " & "Document did not save successfully"
        End Try
    End Sub
    Public Sub SaveAsDocument()
        Dim SaveFileDialog1 As New SaveFileDialog
        SaveFileDialog1.Filter = "LibreAuthor Text Document |*.latd|Rich Text Files|*.rtf|Text Files|*.txt"
        If SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            RichTextBoxPrintCtrl1.SaveFile(SaveFileDialog1.FileName)
            Me.Text = "Libre® Author™ - Text Editor - " & SaveFileDialog1.FileName.ToString
            Docname = SaveFileDialog1.FileName.ToString
            LabelStatus.Text = "Document Status : " & "Document Saved"
        End If
    End Sub

    Public Sub OpenDocument()
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Filter = "LibreAuthor Text Document |*.latd|Rich Text Files|*.rtf"
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Me.Text = "Libre® Author™ - Text Editor - " & OpenFileDialog1.FileName.ToString
            RichTextBoxPrintCtrl1.LoadFile(OpenFileDialog1.FileName)
            Spelling1.Text = RichTextBoxPrintCtrl1.Text
            Docname = OpenFileDialog1.FileName.ToString
            LabelStatus.Text = "Document Status : " & "Document Loaded"
        End If
    End Sub

    Private Sub SaveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveToolStripMenuItem.Click
        If Docname = "" Then
            SaveAsDocument()
        Else
            SaveDocument()
        End If
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveAsToolStripMenuItem.Click
        SaveAsDocument()
    End Sub

    Private Sub OpenToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpenToolStripMenuItem.Click
        Dim result As Integer = MsgBox("Want to save changes to this unsaved document?", MsgBoxStyle.YesNoCancel, Title:="Open Document")
        If result = MsgBoxResult.Yes Then
            'Calculates if the document should be updated or saved as a new document
            If Docname = "" Then
                SaveAsDocument()
            Else
                SaveDocument()
            End If
            'Opens a document (duh :P)
            OpenDocument()
        ElseIf result = MsgBoxResult.No Then
            RichTextBoxPrintCtrl1.Clear()
            'Opens a document (duh :P)
            OpenDocument()
        ElseIf result = MsgBoxResult.Cancel Then
        End If
    End Sub

    Private Sub CloseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub SpellCheckToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SpellCheckToolStripMenuItem.Click
        Spelling1.SpellCheck()
    End Sub

    Private Sub SearchThroughDocumentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchThroughDocumentToolStripMenuItem.Click
        ToolStripTextBox1.Focus()
    End Sub

    Private Sub BoldToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BoldToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Bold Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Bold)
        End If
        UpdateProperties()
    End Sub

    Private Sub FindToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FindToolStripMenuItem.Click
        FindObject.Show()
        FindObject.Focus()
    End Sub

    Private Sub ItalicToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItalicToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Italic Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Italic)
        End If
        UpdateProperties()
    End Sub

    Private Sub UnderlineToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnderlineToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Underline Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Underline)
        End If
        UpdateProperties()
    End Sub

    Private Sub StrikethroughToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StrikethroughToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Focus()
        If RichTextBoxPrintCtrl1.SelectionFont.Style = FontStyle.Strikeout Then
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Regular)
        Else
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize, FontStyle.Strikeout)
        End If
        UpdateProperties()
    End Sub

    Private Sub SpellingToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SpellingToolStripMenuItem.Click
        Spelling1.SpellCheck()
    End Sub

    Private Sub AlignLeftToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlignLeftToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Focus()
        RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Left
        UpdateProperties()
    End Sub

    Private Sub AlignCenterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlignCenterToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Focus()
        RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Center
        UpdateProperties()
    End Sub

    Private Sub AlignRightToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlignRightToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Focus()
        RichTextBoxPrintCtrl1.SelectionAlignment = HorizontalAlignment.Right
        UpdateProperties()
    End Sub

#Region "PrintFunction"
    Private checkPrint As Integer

    Private Sub PrintDocument1_BeginPrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.BeginPrint
        checkPrint = 0
    End Sub
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        checkPrint = RichTextBoxPrintCtrl1.Print(checkPrint, RichTextBoxPrintCtrl1.TextLength, e)
        If checkPrint < RichTextBoxPrintCtrl1.TextLength Then
            e.HasMorePages = True
        Else
            e.HasMorePages = False
        End If
    End Sub
#End Region

    Private Sub PrintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintToolStripMenuItem.Click
        PrintDocument1.DocumentName = Docname
        PrintDocument1.Print()
    End Sub

    Private Sub PrintToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintToolStripMenuItem1.Click
        PrintDialog1.ShowDialog()
    End Sub

    Private Sub PrintPreviewToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintPreviewToolStripMenuItem.Click
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Public Sub InsertPicture()
        Try
            Dim GetPicture As New OpenFileDialog
            GetPicture.Filter = "PNGs (*.png), Bitmaps (*.bmp), GIFs (*.gif), JPEGs (*.jpg)|*.bmp;*.gif;*.jpg;*.png|PNGs (*.png)|*.png|Bitmaps (*.bmp)|*.bmp|GIFs (*.gif)|*.gif|JPEGs (*.jpg)|*.jpg"
            GetPicture.FilterIndex = 1
            GetPicture.InitialDirectory = "C:\"
            If GetPicture.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim SelectedPicture As String = GetPicture.FileName
                Dim Picture As Bitmap = New Bitmap(SelectedPicture)
                Dim cboard As Object = Clipboard.GetData(System.Windows.Forms.DataFormats.Text)
                Clipboard.SetImage(Picture)
                Dim PictureFormat As DataFormats.Format = DataFormats.GetFormat(DataFormats.Bitmap)
                If RichTextBoxPrintCtrl1.CanPaste(PictureFormat) Then
                    RichTextBoxPrintCtrl1.Paste(PictureFormat)
                End If
                Clipboard.Clear()
                Clipboard.SetText(cboard)
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub ImageToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImageToolStripMenuItem1.Click
        InsertPicture()
        UpdateProperties()
    End Sub

    Private Sub FullscreenWindowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FullscreenWindowToolStripMenuItem.Click
        If Me.WindowState = FormWindowState.Maximized Then
            Me.WindowState = FormWindowState.Normal
        Else
            Me.WindowState = FormWindowState.Maximized
        End If
    End Sub

    Private Sub SpeakDocumentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SpeakDocumentToolStripMenuItem.Click
        If RichTextBoxPrintCtrl1.SelectedText = "" Then
            'Speaks the entire document (if no text is selected)
            Dim SAPI2
            LabelStatus.Text = "Status : " & "Speaking entire document... Please wait!"
            SAPI2 = CreateObject("SAPI.spvoice")
            SAPI2.Speak(RichTextBoxPrintCtrl1.Text)
            LabelStatus.Text = "Speaking Status : " & "Finished speaking document"
        Else
            Dim SAPI
            LabelStatus.Text = "Status : " & "Speaking selected document... Please wait!"
            SAPI = CreateObject("SAPI.spvoice")
            SAPI.Speak(RichTextBoxPrintCtrl1.SelectedText)
            LabelStatus.Text = "Speaking Status : " & "Finished speaking document"
        End If
    End Sub

    Private Sub UndoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Undo()
        UpdateProperties()
    End Sub

    Private Sub RedoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Redo()
        UpdateProperties()
    End Sub

    Private Sub RichTextBoxPrintCtrl1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RichTextBoxPrintCtrl1.TextChanged
        LabelStatus.Text = "Page Status : " & "Typing"
    End Sub

    Private Sub CutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Cut()
        UpdateProperties()
    End Sub

    Private Sub CopyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Copy()
        UpdateProperties()
    End Sub

    Private Sub PasteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteToolStripMenuItem.Click
        RichTextBoxPrintCtrl1.Paste()
        UpdateProperties()
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        LabelStatus.Text = "Ready"
    End Sub

    Private Sub ToolStripTextBox1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ToolStripTextBox1.GotFocus
        ToolStripTextBox1.Text = ""
    End Sub

    Private Sub ToolStripTextBox1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ToolStripTextBox1.LostFocus
        ToolStripTextBox1.Text = " Find through document..."
        LabelStatus.Text = "Ready"
    End Sub

    Private Sub ToolStripTextBox1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ToolStripTextBox1.TextChanged
        RichTextBoxPrintCtrl1.Find(ToolStripTextBox1.Text)
        LabelStatus.Text = "Searching word or sentence '" + ToolStripTextBox1.Text + "'"
    End Sub

    Private Sub NewToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewToolStripMenuItem.Click
        Dim result As Integer = MsgBox("Want to save changes to this unsaved document?", MsgBoxStyle.YesNo, Title:="New Document")
        If result = MsgBoxResult.Yes Then
            'Calculates if the document should be updated or saved as a new document
            If Docname = "" Then
                SaveAsDocument()
            Else
                SaveDocument()
            End If
        ElseIf result = MsgBoxResult.No Then
            RichTextBoxPrintCtrl1.Clear()
            LabelStatus.Text = "New document is ready"
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        FontDialog1.Font = RichTextBoxPrintCtrl1.SelectionFont
        If FontDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            CurrentFont = FontDialog1.Font.FontFamily
            CurrentSize = FontDialog1.Font.Size
            ComboBox1.Text = CurrentFont.Name.ToString
            RichTextBoxPrintCtrl1.SelectionFont = New Font(CurrentFont, CurrentSize)
        End If
        UpdateProperties()
    End Sub

    Private Sub HelpToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpToolStripMenuItem1.Click
        FindObject.Show()
        FindObject.Focus()
    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        About.Show()
        About.Focus()
    End Sub

    Private Sub TimeAndDateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimeAndDateToolStripMenuItem.Click
        If RichTextBoxPrintCtrl1.Text = "" Then
            RichTextBoxPrintCtrl1.Text = TimeOfDay & " " & DateString
        ElseIf Not RichTextBoxPrintCtrl1.Text = "" Then
            RichTextBoxPrintCtrl1.SelectedText = " " & TimeOfDay & " " & DateString & " "
        End If
        UpdateProperties()
    End Sub

    Private Sub OptionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionToolStripMenuItem.Click
        SettindForm.Show()
        SettindForm.Focus()
    End Sub
End Class
