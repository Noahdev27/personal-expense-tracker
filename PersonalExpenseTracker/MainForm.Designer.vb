<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Me.menuMain = New System.Windows.Forms.MenuStrip()
        Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNew = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuOpen = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSave = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSaveAs = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHelp = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.statusMain = New System.Windows.Forms.StatusStrip()
        Me.lblStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblFile = New System.Windows.Forms.ToolStripStatusLabel()
        Me.grpEntry = New System.Windows.Forms.GroupBox()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.cboCategory = New System.Windows.Forms.ComboBox()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.rbIncome = New System.Windows.Forms.RadioButton()
        Me.rbExpense = New System.Windows.Forms.RadioButton()
        Me.lblType = New System.Windows.Forms.Label()
        Me.grpFilter = New System.Windows.Forms.GroupBox()
        Me.btnResetFilter = New System.Windows.Forms.Button()
        Me.btnFilter = New System.Windows.Forms.Button()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.grpSummary = New System.Windows.Forms.GroupBox()
        Me.prgEntries = New System.Windows.Forms.ProgressBar()
        Me.lblCount = New System.Windows.Forms.Label()
        Me.lblBalance = New System.Windows.Forms.Label()
        Me.lblBalanceCaption = New System.Windows.Forms.Label()
        Me.lblSeparator = New System.Windows.Forms.Label()
        Me.lblExpense = New System.Windows.Forms.Label()
        Me.lblExpenseCaption = New System.Windows.Forms.Label()
        Me.lblIncome = New System.Windows.Forms.Label()
        Me.lblIncomeCaption = New System.Windows.Forms.Label()
        Me.lblPeriod = New System.Windows.Forms.Label()
        Me.lblGridTitle = New System.Windows.Forms.Label()
        Me.dgvEntries = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCategory = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblChartType = New System.Windows.Forms.Label()
        Me.cboChartType = New System.Windows.Forms.ComboBox()
        Me.chtSummary = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.dlgOpen = New System.Windows.Forms.OpenFileDialog()
        Me.dlgSave = New System.Windows.Forms.SaveFileDialog()
        Me.menuMain.SuspendLayout()
        Me.statusMain.SuspendLayout()
        Me.grpEntry.SuspendLayout()
        Me.grpFilter.SuspendLayout()
        Me.grpSummary.SuspendLayout()
        CType(Me.dgvEntries, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chtSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'menuMain
        '
        Me.menuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuHelp})
        Me.menuMain.Location = New System.Drawing.Point(0, 0)
        Me.menuMain.Name = "menuMain"
        Me.menuMain.Size = New System.Drawing.Size(1184, 24)
        Me.menuMain.TabIndex = 0
        '
        'mnuFile
        '
        Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuNew, Me.mnuOpen, Me.mnuSave, Me.mnuSaveAs, Me.mnuSep1, Me.mnuExit})
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Size = New System.Drawing.Size(37, 20)
        Me.mnuFile.Text = "&File"
        '
        'mnuNew
        '
        Me.mnuNew.Name = "mnuNew"
        Me.mnuNew.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.N), System.Windows.Forms.Keys)
        Me.mnuNew.Size = New System.Drawing.Size(215, 22)
        Me.mnuNew.Text = "&New expense file..."
        '
        'mnuOpen
        '
        Me.mnuOpen.Name = "mnuOpen"
        Me.mnuOpen.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O), System.Windows.Forms.Keys)
        Me.mnuOpen.Size = New System.Drawing.Size(215, 22)
        Me.mnuOpen.Text = "&Open JSON file..."
        '
        'mnuSave
        '
        Me.mnuSave.Name = "mnuSave"
        Me.mnuSave.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.mnuSave.Size = New System.Drawing.Size(215, 22)
        Me.mnuSave.Text = "&Save"
        '
        'mnuSaveAs
        '
        Me.mnuSaveAs.Name = "mnuSaveAs"
        Me.mnuSaveAs.Size = New System.Drawing.Size(215, 22)
        Me.mnuSaveAs.Text = "Save &As..."
        '
        'mnuSep1
        '
        Me.mnuSep1.Name = "mnuSep1"
        Me.mnuSep1.Size = New System.Drawing.Size(212, 6)
        '
        'mnuExit
        '
        Me.mnuExit.Name = "mnuExit"
        Me.mnuExit.Size = New System.Drawing.Size(215, 22)
        Me.mnuExit.Text = "E&xit"
        '
        'mnuHelp
        '
        Me.mnuHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAbout})
        Me.mnuHelp.Name = "mnuHelp"
        Me.mnuHelp.Size = New System.Drawing.Size(44, 20)
        Me.mnuHelp.Text = "&Help"
        '
        'mnuAbout
        '
        Me.mnuAbout.Name = "mnuAbout"
        Me.mnuAbout.Size = New System.Drawing.Size(107, 22)
        Me.mnuAbout.Text = "&About"
        '
        'statusMain
        '
        Me.statusMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatus, Me.lblFile})
        Me.statusMain.Location = New System.Drawing.Point(0, 699)
        Me.statusMain.Name = "statusMain"
        Me.statusMain.Size = New System.Drawing.Size(1184, 22)
        Me.statusMain.TabIndex = 7
        '
        'lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(1141, 17)
        Me.lblStatus.Spring = True
        Me.lblStatus.Text = "Ready"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblFile
        '
        Me.lblFile.Name = "lblFile"
        Me.lblFile.Size = New System.Drawing.Size(28, 17)
        Me.lblFile.Text = "File:"
        '
        'grpEntry
        '
        Me.grpEntry.Controls.Add(Me.btnEdit)
        Me.grpEntry.Controls.Add(Me.btnDelete)
        Me.grpEntry.Controls.Add(Me.btnClear)
        Me.grpEntry.Controls.Add(Me.btnAdd)
        Me.grpEntry.Controls.Add(Me.txtDescription)
        Me.grpEntry.Controls.Add(Me.lblDescription)
        Me.grpEntry.Controls.Add(Me.dtpDate)
        Me.grpEntry.Controls.Add(Me.lblDate)
        Me.grpEntry.Controls.Add(Me.cboCategory)
        Me.grpEntry.Controls.Add(Me.lblCategory)
        Me.grpEntry.Controls.Add(Me.txtAmount)
        Me.grpEntry.Controls.Add(Me.lblAmount)
        Me.grpEntry.Controls.Add(Me.rbIncome)
        Me.grpEntry.Controls.Add(Me.rbExpense)
        Me.grpEntry.Controls.Add(Me.lblType)
        Me.grpEntry.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpEntry.Location = New System.Drawing.Point(12, 34)
        Me.grpEntry.Name = "grpEntry"
        Me.grpEntry.Size = New System.Drawing.Size(330, 318)
        Me.grpEntry.TabIndex = 1
        Me.grpEntry.TabStop = False
        Me.grpEntry.Text = "New transaction"
        '
        'btnEdit
        '
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnEdit.Location = New System.Drawing.Point(100, 242)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(95, 28)
        Me.btnEdit.TabIndex = 14
        Me.btnEdit.Text = "Edit selected"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnDelete.ForeColor = System.Drawing.Color.Firebrick
        Me.btnDelete.Location = New System.Drawing.Point(100, 276)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(195, 28)
        Me.btnDelete.TabIndex = 13
        Me.btnDelete.Text = "Delete selected"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnClear.Location = New System.Drawing.Point(200, 242)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(95, 28)
        Me.btnClear.TabIndex = 12
        Me.btnClear.Text = "Clear form"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdd.FlatAppearance.BorderSize = 0
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.Location = New System.Drawing.Point(100, 202)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(195, 34)
        Me.btnAdd.TabIndex = 11
        Me.btnAdd.Text = "+ Add transaction"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'txtDescription
        '
        Me.txtDescription.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtDescription.Location = New System.Drawing.Point(100, 163)
        Me.txtDescription.MaxLength = 100
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(195, 23)
        Me.txtDescription.TabIndex = 10
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDescription.Location = New System.Drawing.Point(15, 166)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(67, 15)
        Me.lblDescription.TabIndex = 9
        Me.lblDescription.Text = "Description"
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(100, 129)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(195, 23)
        Me.dtpDate.TabIndex = 8
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDate.Location = New System.Drawing.Point(15, 132)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(31, 15)
        Me.lblDate.TabIndex = 7
        Me.lblDate.Text = "Date"
        '
        'cboCategory
        '
        Me.cboCategory.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cboCategory.FormattingEnabled = True
        Me.cboCategory.Location = New System.Drawing.Point(100, 95)
        Me.cboCategory.MaxLength = 30
        Me.cboCategory.Name = "cboCategory"
        Me.cboCategory.Size = New System.Drawing.Size(195, 23)
        Me.cboCategory.TabIndex = 6
        '
        'lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCategory.Location = New System.Drawing.Point(15, 98)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(55, 15)
        Me.lblCategory.TabIndex = 5
        Me.lblCategory.Text = "Category"
        '
        'txtAmount
        '
        Me.txtAmount.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAmount.Location = New System.Drawing.Point(100, 61)
        Me.txtAmount.MaxLength = 15
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(195, 23)
        Me.txtAmount.TabIndex = 4
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAmount.Location = New System.Drawing.Point(15, 64)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(51, 15)
        Me.lblAmount.TabIndex = 3
        Me.lblAmount.Text = "Amount"
        '
        'rbIncome
        '
        Me.rbIncome.AutoSize = True
        Me.rbIncome.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rbIncome.Location = New System.Drawing.Point(190, 28)
        Me.rbIncome.Name = "rbIncome"
        Me.rbIncome.Size = New System.Drawing.Size(65, 19)
        Me.rbIncome.TabIndex = 2
        Me.rbIncome.Text = "Income"
        Me.rbIncome.UseVisualStyleBackColor = True
        '
        'rbExpense
        '
        Me.rbExpense.AutoSize = True
        Me.rbExpense.Checked = True
        Me.rbExpense.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.rbExpense.Location = New System.Drawing.Point(100, 28)
        Me.rbExpense.Name = "rbExpense"
        Me.rbExpense.Size = New System.Drawing.Size(68, 19)
        Me.rbExpense.TabIndex = 1
        Me.rbExpense.TabStop = True
        Me.rbExpense.Text = "Expense"
        Me.rbExpense.UseVisualStyleBackColor = True
        '
        'lblType
        '
        Me.lblType.AutoSize = True
        Me.lblType.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblType.Location = New System.Drawing.Point(15, 30)
        Me.lblType.Name = "lblType"
        Me.lblType.Size = New System.Drawing.Size(31, 15)
        Me.lblType.TabIndex = 0
        Me.lblType.Text = "Type"
        '
        'grpFilter
        '
        Me.grpFilter.Controls.Add(Me.btnResetFilter)
        Me.grpFilter.Controls.Add(Me.btnFilter)
        Me.grpFilter.Controls.Add(Me.dtpTo)
        Me.grpFilter.Controls.Add(Me.lblTo)
        Me.grpFilter.Controls.Add(Me.dtpFrom)
        Me.grpFilter.Controls.Add(Me.lblFrom)
        Me.grpFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpFilter.Location = New System.Drawing.Point(12, 360)
        Me.grpFilter.Name = "grpFilter"
        Me.grpFilter.Size = New System.Drawing.Size(330, 124)
        Me.grpFilter.TabIndex = 2
        Me.grpFilter.TabStop = False
        Me.grpFilter.Text = "Filter by date range"
        '
        'btnResetFilter
        '
        Me.btnResetFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnResetFilter.Location = New System.Drawing.Point(200, 89)
        Me.btnResetFilter.Name = "btnResetFilter"
        Me.btnResetFilter.Size = New System.Drawing.Size(95, 27)
        Me.btnResetFilter.TabIndex = 5
        Me.btnResetFilter.Text = "Show all"
        Me.btnResetFilter.UseVisualStyleBackColor = True
        '
        'btnFilter
        '
        Me.btnFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnFilter.Location = New System.Drawing.Point(100, 89)
        Me.btnFilter.Name = "btnFilter"
        Me.btnFilter.Size = New System.Drawing.Size(95, 27)
        Me.btnFilter.TabIndex = 4
        Me.btnFilter.Text = "Apply"
        Me.btnFilter.UseVisualStyleBackColor = True
        '
        'dtpTo
        '
        Me.dtpTo.CustomFormat = "dd/MM/yyyy"
        Me.dtpTo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTo.Location = New System.Drawing.Point(100, 58)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(195, 23)
        Me.dtpTo.TabIndex = 3
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTo.Location = New System.Drawing.Point(15, 61)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(19, 15)
        Me.lblTo.TabIndex = 2
        Me.lblTo.Text = "To"
        '
        'dtpFrom
        '
        Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpFrom.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.Location = New System.Drawing.Point(100, 27)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(195, 23)
        Me.dtpFrom.TabIndex = 1
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFrom.Location = New System.Drawing.Point(15, 30)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(35, 15)
        Me.lblFrom.TabIndex = 0
        Me.lblFrom.Text = "From"
        '
        'grpSummary
        '
        Me.grpSummary.Controls.Add(Me.prgEntries)
        Me.grpSummary.Controls.Add(Me.lblCount)
        Me.grpSummary.Controls.Add(Me.lblBalance)
        Me.grpSummary.Controls.Add(Me.lblBalanceCaption)
        Me.grpSummary.Controls.Add(Me.lblSeparator)
        Me.grpSummary.Controls.Add(Me.lblExpense)
        Me.grpSummary.Controls.Add(Me.lblExpenseCaption)
        Me.grpSummary.Controls.Add(Me.lblIncome)
        Me.grpSummary.Controls.Add(Me.lblIncomeCaption)
        Me.grpSummary.Controls.Add(Me.lblPeriod)
        Me.grpSummary.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpSummary.Location = New System.Drawing.Point(12, 492)
        Me.grpSummary.Name = "grpSummary"
        Me.grpSummary.Size = New System.Drawing.Size(330, 200)
        Me.grpSummary.TabIndex = 3
        Me.grpSummary.TabStop = False
        Me.grpSummary.Text = "Summary"
        '
        'prgEntries
        '
        Me.prgEntries.Location = New System.Drawing.Point(15, 172)
        Me.prgEntries.Name = "prgEntries"
        Me.prgEntries.Size = New System.Drawing.Size(300, 14)
        Me.prgEntries.TabIndex = 9
        '
        'lblCount
        '
        Me.lblCount.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCount.Location = New System.Drawing.Point(15, 150)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(300, 18)
        Me.lblCount.TabIndex = 8
        Me.lblCount.Text = "0 / 100 entries used"
        '
        'lblBalance
        '
        Me.lblBalance.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblBalance.ForeColor = System.Drawing.Color.SeaGreen
        Me.lblBalance.Location = New System.Drawing.Point(110, 115)
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Size = New System.Drawing.Size(205, 26)
        Me.lblBalance.TabIndex = 7
        Me.lblBalance.Text = "0 FCFA"
        Me.lblBalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblBalanceCaption
        '
        Me.lblBalanceCaption.AutoSize = True
        Me.lblBalanceCaption.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblBalanceCaption.Location = New System.Drawing.Point(15, 120)
        Me.lblBalanceCaption.Name = "lblBalanceCaption"
        Me.lblBalanceCaption.Size = New System.Drawing.Size(81, 17)
        Me.lblBalanceCaption.TabIndex = 6
        Me.lblBalanceCaption.Text = "Net balance"
        '
        'lblSeparator
        '
        Me.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblSeparator.Location = New System.Drawing.Point(15, 106)
        Me.lblSeparator.Name = "lblSeparator"
        Me.lblSeparator.Size = New System.Drawing.Size(300, 2)
        Me.lblSeparator.TabIndex = 5
        '
        'lblExpense
        '
        Me.lblExpense.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblExpense.ForeColor = System.Drawing.Color.Firebrick
        Me.lblExpense.Location = New System.Drawing.Point(130, 78)
        Me.lblExpense.Name = "lblExpense"
        Me.lblExpense.Size = New System.Drawing.Size(185, 20)
        Me.lblExpense.TabIndex = 4
        Me.lblExpense.Text = "0 FCFA"
        Me.lblExpense.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblExpenseCaption
        '
        Me.lblExpenseCaption.AutoSize = True
        Me.lblExpenseCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblExpenseCaption.Location = New System.Drawing.Point(15, 80)
        Me.lblExpenseCaption.Name = "lblExpenseCaption"
        Me.lblExpenseCaption.Size = New System.Drawing.Size(83, 15)
        Me.lblExpenseCaption.TabIndex = 3
        Me.lblExpenseCaption.Text = "Total expenses"
        '
        'lblIncome
        '
        Me.lblIncome.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblIncome.ForeColor = System.Drawing.Color.SeaGreen
        Me.lblIncome.Location = New System.Drawing.Point(130, 50)
        Me.lblIncome.Name = "lblIncome"
        Me.lblIncome.Size = New System.Drawing.Size(185, 20)
        Me.lblIncome.TabIndex = 2
        Me.lblIncome.Text = "0 FCFA"
        Me.lblIncome.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblIncomeCaption
        '
        Me.lblIncomeCaption.AutoSize = True
        Me.lblIncomeCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblIncomeCaption.Location = New System.Drawing.Point(15, 52)
        Me.lblIncomeCaption.Name = "lblIncomeCaption"
        Me.lblIncomeCaption.Size = New System.Drawing.Size(75, 15)
        Me.lblIncomeCaption.TabIndex = 1
        Me.lblIncomeCaption.Text = "Total income"
        '
        'lblPeriod
        '
        Me.lblPeriod.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblPeriod.ForeColor = System.Drawing.Color.DimGray
        Me.lblPeriod.Location = New System.Drawing.Point(15, 24)
        Me.lblPeriod.Name = "lblPeriod"
        Me.lblPeriod.Size = New System.Drawing.Size(300, 18)
        Me.lblPeriod.TabIndex = 0
        Me.lblPeriod.Text = "Period: all transactions"
        '
        'lblGridTitle
        '
        Me.lblGridTitle.AutoSize = True
        Me.lblGridTitle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblGridTitle.Location = New System.Drawing.Point(355, 36)
        Me.lblGridTitle.Name = "lblGridTitle"
        Me.lblGridTitle.Size = New System.Drawing.Size(85, 17)
        Me.lblGridTitle.TabIndex = 4
        Me.lblGridTitle.Text = "Transactions"
        '
        'dgvEntries
        '
        Me.dgvEntries.AllowUserToAddRows = False
        Me.dgvEntries.AllowUserToDeleteRows = False
        Me.dgvEntries.AllowUserToResizeRows = False
        Me.dgvEntries.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvEntries.BackgroundColor = System.Drawing.Color.White
        Me.dgvEntries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEntries.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colDate, Me.colType, Me.colCategory, Me.colDescription, Me.colAmount})
        Me.dgvEntries.Location = New System.Drawing.Point(355, 58)
        Me.dgvEntries.Name = "dgvEntries"
        Me.dgvEntries.ReadOnly = True
        Me.dgvEntries.RowHeadersVisible = False
        Me.dgvEntries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEntries.Size = New System.Drawing.Size(817, 294)
        Me.dgvEntries.TabIndex = 5
        '
        'colId
        '
        Me.colId.HeaderText = "Id"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        Me.colId.Visible = False
        '
        'colDate
        '
        DataGridViewCellStyle3.Format = "dd/MM/yyyy"
        Me.colDate.DefaultCellStyle = DataGridViewCellStyle3
        Me.colDate.HeaderText = "Date"
        Me.colDate.Name = "colDate"
        Me.colDate.ReadOnly = True
        Me.colDate.Width = 95
        '
        'colType
        '
        Me.colType.HeaderText = "Type"
        Me.colType.Name = "colType"
        Me.colType.ReadOnly = True
        Me.colType.Width = 85
        '
        'colCategory
        '
        Me.colCategory.HeaderText = "Category"
        Me.colCategory.Name = "colCategory"
        Me.colCategory.ReadOnly = True
        Me.colCategory.Width = 130
        '
        'colDescription
        '
        Me.colDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colDescription.HeaderText = "Description"
        Me.colDescription.Name = "colDescription"
        Me.colDescription.ReadOnly = True
        '
        'colAmount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.colAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.colAmount.HeaderText = "Amount"
        Me.colAmount.Name = "colAmount"
        Me.colAmount.ReadOnly = True
        Me.colAmount.Width = 140
        '
        'lblChartType
        '
        Me.lblChartType.AutoSize = True
        Me.lblChartType.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblChartType.Location = New System.Drawing.Point(355, 368)
        Me.lblChartType.Name = "lblChartType"
        Me.lblChartType.Size = New System.Drawing.Size(45, 17)
        Me.lblChartType.TabIndex = 6
        Me.lblChartType.Text = "Chart:"
        '
        'cboChartType
        '
        Me.cboChartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboChartType.FormattingEnabled = True
        Me.cboChartType.Location = New System.Drawing.Point(440, 365)
        Me.cboChartType.Name = "cboChartType"
        Me.cboChartType.Size = New System.Drawing.Size(250, 23)
        Me.cboChartType.TabIndex = 7
        '
        'chtSummary
        '
        Me.chtSummary.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chtSummary.BorderlineColor = System.Drawing.Color.Gainsboro
        Me.chtSummary.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid
        ChartArea2.Name = "MainArea"
        Me.chtSummary.ChartAreas.Add(ChartArea2)
        Legend2.Name = "MainLegend"
        Me.chtSummary.Legends.Add(Legend2)
        Me.chtSummary.Location = New System.Drawing.Point(355, 396)
        Me.chtSummary.Name = "chtSummary"
        Me.chtSummary.Size = New System.Drawing.Size(817, 296)
        Me.chtSummary.TabIndex = 8
        '
        'errProvider
        '
        Me.errProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errProvider.ContainerControl = Me
        '
        'dlgOpen
        '
        Me.dlgOpen.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
        Me.dlgOpen.Title = "Open an expense file"
        '
        'dlgSave
        '
        Me.dlgSave.DefaultExt = "json"
        Me.dlgSave.Filter = "JSON files (*.json)|*.json"
        Me.dlgSave.Title = "Save expenses"
        '
        'MainForm
        '
        Me.AcceptButton = Me.btnAdd
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1184, 721)
        Me.Controls.Add(Me.chtSummary)
        Me.Controls.Add(Me.cboChartType)
        Me.Controls.Add(Me.lblChartType)
        Me.Controls.Add(Me.dgvEntries)
        Me.Controls.Add(Me.lblGridTitle)
        Me.Controls.Add(Me.grpSummary)
        Me.Controls.Add(Me.grpFilter)
        Me.Controls.Add(Me.grpEntry)
        Me.Controls.Add(Me.statusMain)
        Me.Controls.Add(Me.menuMain)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MainMenuStrip = Me.menuMain
        Me.MinimumSize = New System.Drawing.Size(1200, 726)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Personal Expense Tracker"
        Me.menuMain.ResumeLayout(False)
        Me.menuMain.PerformLayout()
        Me.statusMain.ResumeLayout(False)
        Me.statusMain.PerformLayout()
        Me.grpEntry.ResumeLayout(False)
        Me.grpEntry.PerformLayout()
        Me.grpFilter.ResumeLayout(False)
        Me.grpFilter.PerformLayout()
        Me.grpSummary.ResumeLayout(False)
        Me.grpSummary.PerformLayout()
        CType(Me.dgvEntries, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chtSummary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents menuMain As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuNew As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuOpen As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSave As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSaveAs As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuExit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuHelp As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAbout As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents statusMain As System.Windows.Forms.StatusStrip
    Friend WithEvents lblStatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblFile As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents grpEntry As System.Windows.Forms.GroupBox
    Friend WithEvents lblType As System.Windows.Forms.Label
    Friend WithEvents rbExpense As System.Windows.Forms.RadioButton
    Friend WithEvents rbIncome As System.Windows.Forms.RadioButton
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblCategory As System.Windows.Forms.Label
    Friend WithEvents cboCategory As System.Windows.Forms.ComboBox
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDescription As System.Windows.Forms.Label
    Friend WithEvents txtDescription As System.Windows.Forms.TextBox
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    Friend WithEvents grpFilter As System.Windows.Forms.GroupBox
    Friend WithEvents lblFrom As System.Windows.Forms.Label
    Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents dtpTo As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnFilter As System.Windows.Forms.Button
    Friend WithEvents btnResetFilter As System.Windows.Forms.Button
    Friend WithEvents grpSummary As System.Windows.Forms.GroupBox
    Friend WithEvents lblPeriod As System.Windows.Forms.Label
    Friend WithEvents lblIncomeCaption As System.Windows.Forms.Label
    Friend WithEvents lblIncome As System.Windows.Forms.Label
    Friend WithEvents lblExpenseCaption As System.Windows.Forms.Label
    Friend WithEvents lblExpense As System.Windows.Forms.Label
    Friend WithEvents lblSeparator As System.Windows.Forms.Label
    Friend WithEvents lblBalanceCaption As System.Windows.Forms.Label
    Friend WithEvents lblBalance As System.Windows.Forms.Label
    Friend WithEvents lblCount As System.Windows.Forms.Label
    Friend WithEvents prgEntries As System.Windows.Forms.ProgressBar
    Friend WithEvents lblGridTitle As System.Windows.Forms.Label
    Friend WithEvents dgvEntries As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCategory As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lblChartType As System.Windows.Forms.Label
    Friend WithEvents cboChartType As System.Windows.Forms.ComboBox
    Friend WithEvents chtSummary As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
    Friend WithEvents dlgOpen As System.Windows.Forms.OpenFileDialog
    Friend WithEvents dlgSave As System.Windows.Forms.SaveFileDialog

End Class
