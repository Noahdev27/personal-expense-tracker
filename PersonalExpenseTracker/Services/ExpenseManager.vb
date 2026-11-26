''' <summary>Totals computed over a set of transactions.</summary>
Public Class Summary
    Public Property TotalIncome As Decimal
    Public Property TotalExpense As Decimal
    Public Property Count As Integer

    ''' <summary>Net balance = income - expenses.</summary>
    Public ReadOnly Property NetBalance As Decimal
        Get
            Return TotalIncome - TotalExpense
        End Get
    End Property
End Class

''' <summary>Totals for one month (used by the monthly trend chart).</summary>
Public Class MonthTotal
    Public Property Month As DateTime
    Public Property Income As Decimal
    Public Property Expense As Decimal
End Class

''' <summary>Report returned after loading a file.</summary>
Public Class LoadReport
    Public Property Loaded As Integer
    Public Property SkippedInvalid As Integer
    Public Property SkippedOverLimit As Integer
End Class

''' <summary>
''' Business core of the app: keeps transactions in memory,
''' enforces the 100-entry limit, filters by date range and computes totals.
''' No dependency on the user interface, so the logic can be tested on its own.
''' </summary>
Public Class ExpenseManager

    Public Const MaxEntries As Integer = 100

    Private ReadOnly _entries As New List(Of Transaction)()

    ''' <summary>All transactions, newest first.</summary>
    Public Function GetAll() As List(Of Transaction)
        Return _entries.OrderByDescending(Function(e) e.Date).ThenBy(Function(e) e.Category).ToList()
    End Function

    Public ReadOnly Property Count As Integer
        Get
            Return _entries.Count
        End Get
    End Property

    Public ReadOnly Property IsFull As Boolean
        Get
            Return _entries.Count >= MaxEntries
        End Get
    End Property

    ''' <summary>Adds a transaction after validation. Returns any errors.</summary>
    Public Function Add(entry As Transaction) As ValidationResult
        If IsFull Then
            Return ValidationResult.Fail(EntryValidator.FieldLimit,
                String.Format("Limit reached: the app is limited to {0} entries. Delete some before adding new ones.", MaxEntries))
        End If

        Normalize(entry)
        Dim result = EntryValidator.Validate(entry)
        If result.IsValid Then _entries.Add(entry)
        Return result
    End Function

    ''' <summary>Finds a transaction by its id (Nothing if not found).</summary>
    Public Function GetById(id As String) As Transaction
        Return _entries.FirstOrDefault(Function(e) e.Id = id)
    End Function

    ''' <summary>
    ''' Edits an existing transaction. The new values are validated first:
    ''' if they are invalid, the stored transaction is left unchanged.
    ''' Editing is allowed even when the 100-entry limit is reached.
    ''' </summary>
    Public Function Update(id As String, newValues As Transaction) As ValidationResult
        Dim existing = GetById(id)
        If existing Is Nothing Then
            Return ValidationResult.Fail(EntryValidator.FieldType, "This transaction no longer exists.")
        End If

        Normalize(newValues)
        Dim result = EntryValidator.Validate(newValues)
        If Not result.IsValid Then Return result

        existing.Kind = newValues.Kind
        existing.Amount = newValues.Amount
        existing.Category = newValues.Category
        existing.Date = newValues.Date
        existing.Description = newValues.Description
        Return result
    End Function

    ''' <summary>Removes a transaction by its id.</summary>
    Public Function Remove(id As String) As Boolean
        Return _entries.RemoveAll(Function(e) e.Id = id) > 0
    End Function

    Public Sub Clear()
        _entries.Clear()
    End Sub

    ''' <summary>Transactions between two dates (both included), newest first.</summary>
    Public Function Filter(fromDate As DateTime, toDate As DateTime) As List(Of Transaction)
        Dim startDay = fromDate.Date
        Dim endDay = toDate.Date
        Return _entries.Where(Function(e) e.Date.Date >= startDay AndAlso e.Date.Date <= endDay) _
                       .OrderByDescending(Function(e) e.Date).ThenBy(Function(e) e.Category).ToList()
    End Function

    ''' <summary>Replaces the data with the content of a file, skipping invalid rows.</summary>
    Public Function LoadFrom(items As IEnumerable(Of Transaction)) As LoadReport
        Dim report As New LoadReport()
        _entries.Clear()
        Dim usedIds As New HashSet(Of String)()

        For Each item In If(items, Enumerable.Empty(Of Transaction)())
            If item Is Nothing Then
                report.SkippedInvalid += 1
                Continue For
            End If
            Normalize(item)
            If Not EntryValidator.Validate(item).IsValid Then
                report.SkippedInvalid += 1
                Continue For
            End If
            If _entries.Count >= MaxEntries Then
                report.SkippedOverLimit += 1
                Continue For
            End If
            If String.IsNullOrWhiteSpace(item.Id) OrElse usedIds.Contains(item.Id) Then
                item.Id = Guid.NewGuid().ToString("N").Substring(0, 8)
            End If
            usedIds.Add(item.Id)
            _entries.Add(item)
            report.Loaded += 1
        Next

        Return report
    End Function

    ' ---------- Calculations (shared: work on any filtered list) ----------

    Public Shared Function ComputeSummary(items As IEnumerable(Of Transaction)) As Summary
        Dim list = items.ToList()
        Return New Summary With {
            .TotalIncome = list.Where(Function(e) e.Kind = EntryType.Income).Sum(Function(e) e.Amount),
            .TotalExpense = list.Where(Function(e) e.Kind = EntryType.Expense).Sum(Function(e) e.Amount),
            .Count = list.Count
        }
    End Function

    ''' <summary>Total expenses per category, largest first.</summary>
    Public Shared Function ExpensesByCategory(items As IEnumerable(Of Transaction)) As List(Of KeyValuePair(Of String, Decimal))
        Return items.Where(Function(e) e.Kind = EntryType.Expense) _
                    .GroupBy(Function(e) e.Category, StringComparer.OrdinalIgnoreCase) _
                    .Select(Function(g) New KeyValuePair(Of String, Decimal)(g.Key, g.Sum(Function(e) e.Amount))) _
                    .OrderByDescending(Function(kv) kv.Value) _
                    .ToList()
    End Function

    ''' <summary>Income and expenses month by month, in chronological order.</summary>
    Public Shared Function MonthlyTotals(items As IEnumerable(Of Transaction)) As List(Of MonthTotal)
        Return items.GroupBy(Function(e) New DateTime(e.Date.Year, e.Date.Month, 1)) _
                    .OrderBy(Function(g) g.Key) _
                    .Select(Function(g) New MonthTotal With {
                        .Month = g.Key,
                        .Income = g.Where(Function(e) e.Kind = EntryType.Income).Sum(Function(e) e.Amount),
                        .Expense = g.Where(Function(e) e.Kind = EntryType.Expense).Sum(Function(e) e.Amount)
                    }).ToList()
    End Function

    Private Shared Sub Normalize(entry As Transaction)
        If entry Is Nothing Then Return
        entry.Category = If(entry.Category, String.Empty).Trim()
        entry.Description = If(entry.Description, String.Empty).Trim()
        entry.Date = entry.Date.Date
    End Sub

End Class
