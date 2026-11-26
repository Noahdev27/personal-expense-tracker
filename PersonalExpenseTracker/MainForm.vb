Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms.DataVisualization.Charting

''' <summary>
''' Main window: data entry, transaction list, date-range filter,
''' summary (net balance) and chart. Business logic lives in
''' ExpenseManager, validation in EntryValidator and storage in JsonStorage.
''' </summary>
Public Class MainForm

    ' ---------- Display settings ----------
    Private Const Currency As String = "FCFA"
    Private Shared ReadOnly Display As CultureInfo = CultureInfo.GetCultureInfo("en-US")

    Private Shared ReadOnly ExpenseCategories As String() =
        {"Food", "Transport", "Housing", "Bills", "Health", "Education", "Leisure", "Shopping", "Other"}
    Private Shared ReadOnly IncomeCategories As String() =
        {"Salary", "Freelance", "Sales", "Gift", "Investment", "Other"}

    Private Shared ReadOnly IncomeColor As Color = Color.FromArgb(22, 163, 74)
    Private Shared ReadOnly ExpenseColor As Color = Color.FromArgb(220, 38, 38)
    Private Shared ReadOnly Palette As Color() = {
        Color.FromArgb(37, 99, 235), Color.FromArgb(234, 88, 12), Color.FromArgb(22, 163, 74),
        Color.FromArgb(147, 51, 234), Color.FromArgb(219, 39, 119), Color.FromArgb(13, 148, 136),
        Color.FromArgb(202, 138, 4), Color.FromArgb(100, 116, 139), Color.FromArgb(220, 38, 38)}

    ' ---------- State ----------
    Private ReadOnly _manager As New ExpenseManager()
    Private _currentFile As String = JsonStorage.GetLastUsedFile()
    Private _filterActive As Boolean
    Private _filterFrom As DateTime
    Private _filterTo As DateTime
    Private _editingId As String ' id of the transaction being edited (Nothing = adding a new one)

    ' =====================================================================
    '  Startup
    ' =====================================================================
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' The DateTimePickers allow neither future dates nor dates before 2000.
        Dim endOfToday = DateTime.Today.AddDays(1).AddSeconds(-1)
        For Each picker In {dtpDate, dtpFrom, dtpTo}
            picker.MinDate = EntryValidator.MinDate
            picker.MaxDate = endOfToday
        Next
        dtpDate.Value = DateTime.Today
        dtpFrom.Value = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
        dtpTo.Value = DateTime.Today

        cboChartType.Items.AddRange(New Object() {"Expenses by category", "Income vs Expenses", "Monthly trend"})
        cboChartType.SelectedIndex = 0

        FillCategories()
        LoadDefaultFile()
        RefreshView()
    End Sub

    ' =====================================================================
    '  Adding a transaction
    ' =====================================================================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        errProvider.Clear()

        ' 1. Validate the typed amount (text -> number)
        Dim amount As Decimal
        Dim amountError As String = Nothing
        If Not EntryValidator.TryParseAmount(txtAmount.Text, amount, amountError) Then
            errProvider.SetError(txtAmount, amountError)
            ShowStatus(amountError, True)
            txtAmount.Focus()
            txtAmount.SelectAll()
            Return
        End If

        ' 2. Build the transaction
        Dim entry As New Transaction() With {
            .Kind = If(rbIncome.Checked, EntryType.Income, EntryType.Expense),
            .Amount = amount,
            .Category = cboCategory.Text,
            .Date = dtpDate.Value.Date,
            .Description = txtDescription.Text
        }

        ' 3. Add it, or update the transaction being edited (full validation in both cases)
        Dim isEdit = _editingId IsNot Nothing
        Dim targetId = If(isEdit, _editingId, entry.Id)
        Dim result = If(isEdit, _manager.Update(_editingId, entry), _manager.Add(entry))
        If Not result.IsValid Then
            ShowErrors(result)
            Return
        End If

        ' 4. Auto-save and refresh
        If SaveData() Then
            ShowStatus(String.Format(If(isEdit, "Transaction updated: {0} of {1}.", "{0} of {1} added and saved."),
                                     entry.KindLabel, FormatMoney(entry.Amount)))
        End If
        ExitEditMode()
        ClearInputs()
        RefreshView()
        SelectRow(targetId)
    End Sub

    ' =====================================================================
    '  Editing an existing transaction
    ' =====================================================================
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvEntries.SelectedRows.Count <> 1 Then
            MessageBox.Show("Select exactly one transaction in the list to edit it.", "Edit",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        StartEdit(Convert.ToString(dgvEntries.SelectedRows(0).Cells(colId.Index).Value))
    End Sub

    Private Sub dgvEntries_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEntries.CellDoubleClick
        If e.RowIndex < 0 Then Return ' double-click on the header
        StartEdit(Convert.ToString(dgvEntries.Rows(e.RowIndex).Cells(colId.Index).Value))
    End Sub

    ''' <summary>Copies the selected transaction into the form and switches to edit mode.</summary>
    Private Sub StartEdit(id As String)
        Dim t = _manager.GetById(id)
        If t Is Nothing Then Return

        errProvider.Clear()
        _editingId = id
        If t.Kind = EntryType.Income Then rbIncome.Checked = True Else rbExpense.Checked = True
        FillCategories() ' the category list depends on the type
        txtAmount.Text = t.Amount.ToString("0.##", CultureInfo.InvariantCulture)
        cboCategory.Text = t.Category
        dtpDate.Value = t.Date
        txtDescription.Text = t.Description

        grpEntry.Text = "Edit transaction"
        btnAdd.Text = "✓ Save changes"
        btnAdd.BackColor = Color.FromArgb(217, 72, 15)
        btnClear.Text = "Cancel edit"
        btnAdd.Enabled = True ' editing stays possible even at the 100-entry limit
        ShowStatus("Editing the transaction of " & t.Date.ToString("dd/MM/yyyy") & ". Change the values, then click Save changes.")
        txtAmount.Focus()
        txtAmount.SelectAll()
    End Sub

    ''' <summary>Goes back to normal "add" mode.</summary>
    Private Sub ExitEditMode()
        _editingId = Nothing
        grpEntry.Text = "New transaction"
        btnAdd.Text = "+ Add transaction"
        btnAdd.BackColor = Color.FromArgb(37, 99, 235)
        btnClear.Text = "Clear form"
        btnAdd.Enabled = Not _manager.IsFull
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Dim wasEditing = _editingId IsNot Nothing
        ExitEditMode()
        ClearInputs()
        ShowStatus(If(wasEditing, "Edit cancelled.", "Form cleared."))
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvEntries.SelectedRows.Count = 0 Then
            MessageBox.Show("Select one or more transactions in the list first.", "Delete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim ids = dgvEntries.SelectedRows.Cast(Of DataGridViewRow)() _
                            .Select(Function(r) Convert.ToString(r.Cells(colId.Index).Value)).ToList()
        Dim question = String.Format("Permanently delete {0} transaction(s)?", ids.Count)
        If MessageBox.Show(question, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        For Each id In ids
            _manager.Remove(id)
        Next
        If _editingId IsNot Nothing AndAlso ids.Contains(_editingId) Then
            ExitEditMode()
            ClearInputs()
        End If
        If SaveData() Then ShowStatus(String.Format("{0} transaction(s) deleted.", ids.Count))
        RefreshView()
    End Sub

    Private Sub dgvEntries_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvEntries.KeyDown
        If e.KeyCode = Keys.Delete Then
            btnDelete.PerformClick()
            e.Handled = True
        End If
    End Sub

    Private Sub TypeChanged(sender As Object, e As EventArgs) Handles rbIncome.CheckedChanged
        Dim typed = cboCategory.Text
        FillCategories()
        ' keep a custom category the user already typed
        If typed.Length > 0 AndAlso Not cboCategory.Items.Contains(typed) AndAlso
           Not ExpenseCategories.Contains(typed) AndAlso Not IncomeCategories.Contains(typed) Then cboCategory.Text = typed
    End Sub

    ''' <summary>Only accepts digits, separators and spaces in the amount box.</summary>
    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmount.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then Return
        If e.KeyChar = ","c OrElse e.KeyChar = "."c OrElse e.KeyChar = " "c Then Return
        e.Handled = True
        System.Media.SystemSounds.Beep.Play()
    End Sub

    ' =====================================================================
    '  Date-range filter
    ' =====================================================================
    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        errProvider.SetError(dtpTo, String.Empty)
        Dim result = EntryValidator.ValidateRange(dtpFrom.Value, dtpTo.Value)
        If Not result.IsValid Then
            ShowErrors(result)
            Return
        End If

        _filterActive = True
        _filterFrom = dtpFrom.Value.Date
        _filterTo = dtpTo.Value.Date
        RefreshView()
        ShowStatus(String.Format("Filter applied: {0:dd/MM/yyyy} to {1:dd/MM/yyyy}.", _filterFrom, _filterTo))
    End Sub

    Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
        errProvider.SetError(dtpTo, String.Empty)
        _filterActive = False
        RefreshView()
        ShowStatus("Showing all transactions.")
    End Sub

    Private Sub cboChartType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboChartType.SelectedIndexChanged
        RefreshView()
    End Sub

    ' =====================================================================
    '  File menu (JSON)
    ' =====================================================================
    ''' <summary>
    ''' Creates a NEW, empty expense file and switches to it.
    ''' The file that was open is never emptied: it stays on disk exactly as it was
    ''' and can be reopened with File > Open JSON file.
    ''' </summary>
    Private Sub mnuNew_Click(sender As Object, e As EventArgs) Handles mnuNew.Click
        SaveData() ' the current file is already auto-saved; this makes sure of it

        Dim folder = Path.GetDirectoryName(_currentFile)
        If String.IsNullOrEmpty(folder) OrElse Not Directory.Exists(folder) Then folder = Path.GetDirectoryName(JsonStorage.DefaultFilePath)
        dlgSave.Title = "Create a new expense file"
        dlgSave.InitialDirectory = folder
        dlgSave.FileName = UniqueFileName(folder, "new-expenses")
        If dlgSave.ShowDialog(Me) <> DialogResult.OK Then Return

        Dim newPath = dlgSave.FileName
        If String.Equals(Path.GetFullPath(newPath), Path.GetFullPath(_currentFile), StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("This is the file that is open right now. Choose another name to create a new file.",
                            "New file", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Create the empty file first: if that fails, nothing changes in the app.
        Try
            JsonStorage.Save(New List(Of Transaction)(), newPath)
        Catch ex As Exception
            MessageBox.Show("The new file could not be created:" & Environment.NewLine & ex.Message, "New file",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        Dim previousName = Path.GetFileName(_currentFile)
        ExitEditMode()
        _manager.Clear()
        _filterActive = False
        _currentFile = newPath
        JsonStorage.RememberLastFile(_currentFile)
        ClearInputs()
        RefreshView()
        ShowStatus(String.Format("New file {0} created. {1} was kept unchanged.", Path.GetFileName(newPath), previousName))
    End Sub

    ''' <summary>Returns "new-expenses.json", or "new-expenses-2.json", "-3"... if the name is taken.</summary>
    Private Shared Function UniqueFileName(folder As String, baseName As String) As String
        Dim candidate = baseName & ".json"
        Dim n = 2
        While File.Exists(Path.Combine(folder, candidate))
            candidate = baseName & "-" & n.ToString() & ".json"
            n += 1
        End While
        Return candidate
    End Function

    Private Sub mnuOpen_Click(sender As Object, e As EventArgs) Handles mnuOpen.Click
        Dim sampleFolder = Path.Combine(Application.StartupPath, "Data")
        If Directory.Exists(sampleFolder) Then dlgOpen.InitialDirectory = sampleFolder
        If dlgOpen.ShowDialog(Me) <> DialogResult.OK Then Return
        If LoadFile(dlgOpen.FileName, showWarnings:=True) Then
            _filterActive = False
            RefreshView()
        End If
    End Sub

    Private Sub mnuSave_Click(sender As Object, e As EventArgs) Handles mnuSave.Click
        If SaveData() Then ShowStatus("Data saved to " & Path.GetFileName(_currentFile) & ".")
    End Sub

    Private Sub mnuSaveAs_Click(sender As Object, e As EventArgs) Handles mnuSaveAs.Click
        dlgSave.Title = "Save expenses as"
        Dim currentFolder = Path.GetDirectoryName(_currentFile)
        If Not String.IsNullOrEmpty(currentFolder) AndAlso Directory.Exists(currentFolder) Then dlgSave.InitialDirectory = currentFolder
        dlgSave.FileName = "my-expenses.json"
        If dlgSave.ShowDialog(Me) <> DialogResult.OK Then Return
        _currentFile = dlgSave.FileName
        JsonStorage.RememberLastFile(_currentFile)
        If SaveData() Then ShowStatus("Data saved to " & _currentFile)
        RefreshView()
    End Sub

    Private Sub mnuExit_Click(sender As Object, e As EventArgs) Handles mnuExit.Click
        Close()
    End Sub

    Private Sub mnuAbout_Click(sender As Object, e As EventArgs) Handles mnuAbout.Click
        MessageBox.Show("Personal Expense Tracker 1.0" & Environment.NewLine & Environment.NewLine &
                        "Track income and expenses with date-range filtering," & Environment.NewLine &
                        "net balance, charts and local JSON storage." & Environment.NewLine & Environment.NewLine &
                        "Limit: " & ExpenseManager.MaxEntries.ToString() & " entries." & Environment.NewLine &
                        "File: " & _currentFile,
                        "About", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' =====================================================================
    '  Persistence
    ' =====================================================================
    Private Sub LoadDefaultFile()
        If File.Exists(_currentFile) Then
            LoadFile(_currentFile, showWarnings:=True)
        Else
            ShowStatus("No data yet. Add a transaction or open a JSON file (File > Open JSON file).")
        End If
    End Sub

    Private Function LoadFile(filePath As String, showWarnings As Boolean) As Boolean
        Try
            Dim items = JsonStorage.Load(filePath)
            Dim report = _manager.LoadFrom(items)
            ExitEditMode()
            _currentFile = filePath
            JsonStorage.RememberLastFile(filePath)
            ShowStatus(String.Format("{0} transaction(s) loaded from {1}.", report.Loaded, Path.GetFileName(filePath)))

            If showWarnings AndAlso (report.SkippedInvalid > 0 OrElse report.SkippedOverLimit > 0) Then
                Dim details As New List(Of String)()
                If report.SkippedInvalid > 0 Then details.Add(String.Format("• {0} invalid row(s) skipped (wrong amount or date).", report.SkippedInvalid))
                If report.SkippedOverLimit > 0 Then details.Add(String.Format("• {0} row(s) skipped: {1}-entry limit.", report.SkippedOverLimit, ExpenseManager.MaxEntries))
                MessageBox.Show("The file was loaded with warnings:" & Environment.NewLine & Environment.NewLine & String.Join(Environment.NewLine, details),
                                "Load", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            Return True
        Catch ex As Exception
            MessageBox.Show("This JSON file could not be read." & Environment.NewLine & Environment.NewLine & ex.Message,
                            "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ShowStatus("Failed to load the file.", True)
            Return False
        End Try
    End Function

    Private Function SaveData() As Boolean
        Try
            JsonStorage.Save(_manager.GetAll(), _currentFile)
            Return True
        Catch ex As Exception
            MessageBox.Show("Save failed:" & Environment.NewLine & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            ShowStatus("Save failed.", True)
            Return False
        End Try
    End Function

    ' =====================================================================
    '  Display
    ' =====================================================================
    Private Sub RefreshView()
        Dim items = If(_filterActive, _manager.Filter(_filterFrom, _filterTo), _manager.GetAll())
        FillGrid(items)
        UpdateSummary(items)
        UpdateChart(items)
        UpdateCounter()
        lblFile.Text = "File: " & Path.GetFileName(_currentFile)
        lblFile.ToolTipText = _currentFile
    End Sub

    Private Sub FillGrid(items As List(Of Transaction))
        dgvEntries.Rows.Clear()
        For Each t In items
            Dim sign = If(t.Kind = EntryType.Income, "+ ", "− ")
            Dim index = dgvEntries.Rows.Add(t.Id, t.Date, t.KindLabel, t.Category, t.Description, sign & FormatMoney(t.Amount))
            Dim rowColor = If(t.Kind = EntryType.Income, IncomeColor, ExpenseColor)
            dgvEntries.Rows(index).Cells(colAmount.Index).Style.ForeColor = rowColor
            dgvEntries.Rows(index).Cells(colType.Index).Style.ForeColor = rowColor
        Next
        dgvEntries.ClearSelection()
        lblGridTitle.Text = String.Format("Transactions shown ({0})", items.Count)
    End Sub

    Private Sub UpdateSummary(items As List(Of Transaction))
        Dim s = ExpenseManager.ComputeSummary(items)
        lblIncome.Text = FormatMoney(s.TotalIncome)
        lblExpense.Text = FormatMoney(s.TotalExpense)
        lblBalance.Text = If(s.NetBalance < 0, "− ", "") & FormatMoney(Math.Abs(s.NetBalance))
        lblBalance.ForeColor = If(s.NetBalance < 0, ExpenseColor, IncomeColor)
        lblPeriod.Text = If(_filterActive,
                            String.Format("Period: {0:dd/MM/yyyy} to {1:dd/MM/yyyy}", _filterFrom, _filterTo),
                            "Period: all transactions")
    End Sub

    Private Sub UpdateCounter()
        Dim count = _manager.Count
        prgEntries.Maximum = ExpenseManager.MaxEntries
        prgEntries.Value = Math.Min(count, ExpenseManager.MaxEntries)
        lblCount.Text = String.Format("{0} / {1} entries used", count, ExpenseManager.MaxEntries)
        If _manager.IsFull Then
            lblCount.Text &= " — limit reached"
            lblCount.ForeColor = ExpenseColor
        ElseIf count >= ExpenseManager.MaxEntries - 10 Then
            lblCount.ForeColor = Color.DarkOrange
        Else
            lblCount.ForeColor = SystemColors.ControlText
        End If
        btnAdd.Enabled = Not _manager.IsFull OrElse _editingId IsNot Nothing
    End Sub

    ''' <summary>Draws the selected chart with the built-in .NET Framework Chart control.</summary>
    Private Sub UpdateChart(items As List(Of Transaction))
        chtSummary.Series.Clear()
        chtSummary.Titles.Clear()

        Dim area = chtSummary.ChartAreas(0)
        area.AxisX.MajorGrid.Enabled = False
        area.AxisY.MajorGrid.LineColor = Color.Gainsboro
        area.AxisY.LabelStyle.Format = "N0"
        area.AxisX.Interval = 1
        Dim chartLegend = chtSummary.Legends(0)

        Dim title = chtSummary.Titles.Add(String.Empty)
        title.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)

        Select Case cboChartType.SelectedIndex
            Case 1 ' Income vs Expenses
                title.Text = "Income vs Expenses"
                chartLegend.Enabled = False
                Dim sum = ExpenseManager.ComputeSummary(items)
                Dim s = chtSummary.Series.Add("Amount")
                s.ChartType = SeriesChartType.Column
                s.IsValueShownAsLabel = True
                s.LabelFormat = "N0"
                s.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
                s("PointWidth") = "0.5"
                Dim i = s.Points.AddXY("Income", sum.TotalIncome)
                s.Points(i).Color = IncomeColor
                i = s.Points.AddXY("Expenses", sum.TotalExpense)
                s.Points(i).Color = ExpenseColor
                i = s.Points.AddXY("Net balance", sum.NetBalance)
                s.Points(i).Color = Color.FromArgb(37, 99, 235)

            Case 2 ' Monthly trend
                title.Text = "Monthly income and expenses"
                chartLegend.Enabled = True
                chartLegend.Docking = Docking.Top
                chartLegend.Alignment = StringAlignment.Center
                Dim si = chtSummary.Series.Add("Income")
                Dim se = chtSummary.Series.Add("Expenses")
                For Each s In {si, se}
                    s.ChartType = SeriesChartType.Column
                    s.IsValueShownAsLabel = True
                    s.LabelFormat = "N0"
                Next
                si.Color = IncomeColor
                se.Color = ExpenseColor
                For Each m In ExpenseManager.MonthlyTotals(items)
                    Dim label = m.Month.ToString("MMM yyyy", Display)
                    si.Points.AddXY(label, m.Income)
                    se.Points.AddXY(label, m.Expense)
                Next

            Case Else ' Expenses by category
                title.Text = "Expenses by category"
                chartLegend.Enabled = True
                chartLegend.Docking = Docking.Right
                chartLegend.Alignment = StringAlignment.Center
                Dim s = chtSummary.Series.Add("Expenses")
                s.ChartType = SeriesChartType.Doughnut
                s.Label = "#PERCENT{P0}"
                s.LegendText = "#VALX: #VAL{N0}"
                s.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
                s.LabelForeColor = Color.White
                Dim colorIndex = 0
                For Each kv In ExpenseManager.ExpensesByCategory(items)
                    Dim i = s.Points.AddXY(kv.Key, kv.Value)
                    s.Points(i).Color = Palette(colorIndex Mod Palette.Length)
                    colorIndex += 1
                Next
        End Select

        If items.Count = 0 Then title.Text &= " — no transactions in this period"
    End Sub

    ' =====================================================================
    '  Helpers
    ' =====================================================================
    Private Sub FillCategories()
        cboCategory.Items.Clear()
        cboCategory.Items.AddRange(If(rbIncome.Checked, IncomeCategories, ExpenseCategories).Cast(Of Object)().ToArray())
        cboCategory.SelectedIndex = -1
        cboCategory.Text = String.Empty
    End Sub

    Private Sub ClearInputs()
        txtAmount.Clear()
        txtDescription.Clear()
        cboCategory.SelectedIndex = -1
        cboCategory.Text = String.Empty
        dtpDate.Value = DateTime.Today
        errProvider.Clear()
        txtAmount.Focus()
    End Sub

    ''' <summary>Shows each validation error next to the related control.</summary>
    Private Sub ShowErrors(result As ValidationResult)
        For Each pair In result.Errors
            Dim target As Control
            Select Case pair.Key
                Case EntryValidator.FieldAmount : target = txtAmount
                Case EntryValidator.FieldCategory : target = cboCategory
                Case EntryValidator.FieldDate : target = dtpDate
                Case EntryValidator.FieldDescription : target = txtDescription
                Case EntryValidator.FieldRange : target = dtpTo
                Case EntryValidator.FieldLimit : target = btnAdd
                Case Else : target = rbIncome
            End Select
            errProvider.SetError(target, pair.Value)
        Next

        Dim first = result.Errors.Values.First()
        ShowStatus(first, True)
        If result.Errors.ContainsKey(EntryValidator.FieldLimit) Then
            MessageBox.Show(first, "Limit reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub SelectRow(id As String)
        For Each row As DataGridViewRow In dgvEntries.Rows
            If Convert.ToString(row.Cells(colId.Index).Value) = id Then
                row.Selected = True
                dgvEntries.FirstDisplayedScrollingRowIndex = row.Index
                Exit For
            End If
        Next
    End Sub

    Private Sub ShowStatus(message As String, Optional isError As Boolean = False)
        lblStatus.Text = message
        lblStatus.ForeColor = If(isError, ExpenseColor, SystemColors.ControlText)
    End Sub

    Private Shared Function FormatMoney(value As Decimal) As String
        Dim pattern = If(value = Decimal.Truncate(value), "N0", "N2")
        Return value.ToString(pattern, Display) & " " & Currency
    End Function

    Private Sub chtSummary_Click(sender As Object, e As EventArgs) Handles chtSummary.Click

    End Sub

    Private Sub lblBalance_Click(sender As Object, e As EventArgs) Handles lblBalance.Click

    End Sub
End Class
