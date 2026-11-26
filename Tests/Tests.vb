Imports System.IO

Module Tests
    Private _failures As Integer
    Private _passed As Integer

    Private Sub Check(condition As Boolean, name As String)
        If condition Then
            _passed += 1
            Console.WriteLine("  OK   " & name)
        Else
            _failures += 1
            Console.WriteLine("  FAIL " & name)
        End If
    End Sub

    Function Main(args As String()) As Integer
        Dim today = DateTime.Today

        Console.WriteLine("Amounts:")
        Dim a As Decimal, err As String = Nothing
        Check(EntryValidator.TryParseAmount("15000", a, err) AndAlso a = 15000D, "15000")
        Check(EntryValidator.TryParseAmount("15 000", a, err) AndAlso a = 15000D, "15 000 (space)")
        Check(EntryValidator.TryParseAmount("15,000", a, err) AndAlso a = 15000D, "15,000 (thousands comma)")
        Check(EntryValidator.TryParseAmount("1,500.50", a, err) AndAlso a = 1500.5D, "1,500.50")
        Check(EntryValidator.TryParseAmount("1500,50", a, err) AndAlso a = 1500.5D, "1500,50 (decimal comma)")
        Check(EntryValidator.TryParseAmount("1500.5", a, err) AndAlso a = 1500.5D, "1500.5 (decimal point)")
        Check(Not EntryValidator.TryParseAmount("", a, err), "empty rejected")
        Check(Not EntryValidator.TryParseAmount("abc", a, err), "text rejected")
        Check(Not EntryValidator.TryParseAmount("-50", a, err), "negative rejected")
        Check(Not EntryValidator.TryParseAmount("0", a, err), "zero rejected")
        Check(Not EntryValidator.TryParseAmount("1.2.3", a, err), "two decimal points rejected")
        Check(Not EntryValidator.TryParseAmount("10.123", a, err), "3 decimals rejected")
        Check(Not EntryValidator.TryParseAmount("999999999", a, err), "amount too large rejected")

        Console.WriteLine("Dates:")
        Check(EntryValidator.CheckDate(today) Is Nothing, "today accepted")
        Check(EntryValidator.CheckDate(today.AddDays(1)) IsNot Nothing, "tomorrow rejected")
        Check(EntryValidator.CheckDate(New DateTime(1999, 12, 31)) IsNot Nothing, "1999 rejected")
        Check(Not EntryValidator.ValidateRange(today, today.AddDays(-1)).IsValid, "reversed range rejected")
        Check(EntryValidator.ValidateRange(today, today).IsValid, "one-day range accepted")

        Console.WriteLine("Manager:")
        Dim m As New ExpenseManager()
        Check(m.Add(New Transaction With {.Kind = EntryType.Income, .Amount = 1000D, .Category = "Salary", .Date = today.AddDays(-10)}).IsValid, "add income")
        Check(m.Add(New Transaction With {.Kind = EntryType.Expense, .Amount = 300D, .Category = "Transport", .Date = today.AddDays(-5)}).IsValid, "add expense")
        Check(m.Add(New Transaction With {.Kind = EntryType.Expense, .Amount = 200D, .Category = "Loisirs", .Date = today}).IsValid, "add expense 2")
        Check(Not m.Add(New Transaction With {.Kind = EntryType.Expense, .Amount = 200D, .Category = "", .Date = today}).IsValid, "empty category rejected")
        Check(Not m.Add(New Transaction With {.Kind = EntryType.Expense, .Amount = 200D, .Category = "X", .Date = today.AddDays(3)}).IsValid, "future date rejected")
        Dim s = ExpenseManager.ComputeSummary(m.GetAll())
        Check(s.TotalIncome = 1000D AndAlso s.TotalExpense = 500D AndAlso s.NetBalance = 500D, "net balance = 500")
        Dim f = m.Filter(today.AddDays(-6), today.AddDays(-1))
        Check(f.Count = 1 AndAlso f(0).Category = "Transport", "date-range filter (bounds)")
        Check(ExpenseManager.ComputeSummary(f).NetBalance = -300D, "filtered net balance = -300")
        Check(m.Filter(today.AddDays(-10), today).Count = 3, "bounds included")

        Dim full As New ExpenseManager()
        For i = 1 To 100
            full.Add(New Transaction With {.Kind = EntryType.Expense, .Amount = i, .Category = "Test", .Date = today})
        Next
        Check(full.Count = 100 AndAlso full.IsFull, "100 entries")
        Dim over = full.Add(New Transaction With {.Kind = EntryType.Expense, .Amount = 1D, .Category = "Test", .Date = today})
        Check(Not over.IsValid AndAlso over.Errors.ContainsKey(EntryValidator.FieldLimit), "101st entry rejected")

        Console.WriteLine("Edit:")
        Dim target = m.GetAll().First(Function(t) t.Category = "Transport")
        Dim upd = m.Update(target.Id, New Transaction With {.Kind = EntryType.Expense, .Amount = 450D, .Category = "Transport", .Date = target.Date, .Description = "Bus pass"})
        Check(upd.IsValid AndAlso m.GetById(target.Id).Amount = 450D AndAlso m.Count = 3, "edit amount (no new entry created)")
        Check(ExpenseManager.ComputeSummary(m.GetAll()).NetBalance = 350D, "net balance after edit = 350")
        Dim bad = m.Update(target.Id, New Transaction With {.Kind = EntryType.Expense, .Amount = -1D, .Category = "Transport", .Date = target.Date})
        Check(Not bad.IsValid AndAlso m.GetById(target.Id).Amount = 450D, "invalid edit rejected, value unchanged")
        Check(Not m.Update("nope", New Transaction With {.Amount = 1D, .Category = "X", .Date = today}).IsValid, "edit of unknown id rejected")
        Dim firstFull = full.GetAll()(0)
        Check(full.Update(firstFull.Id, New Transaction With {.Kind = EntryType.Income, .Amount = 5D, .Category = "Test", .Date = today}).IsValid, "edit allowed at the 100 limit")
        ' restore for the JSON checks below
        m.Update(target.Id, New Transaction With {.Kind = EntryType.Expense, .Amount = 300D, .Category = "Transport", .Date = target.Date})

        Console.WriteLine("JSON:")
        Dim tmp = Path.Combine(Path.GetTempPath(), "pet-test.json")
        JsonStorage.Save(m.GetAll(), tmp)
        Dim json = File.ReadAllText(tmp)
        Console.WriteLine(json)
        Dim back As New ExpenseManager()
        Dim rep = back.LoadFrom(JsonStorage.Load(tmp))
        Check(rep.Loaded = 3 AndAlso ExpenseManager.ComputeSummary(back.GetAll()).NetBalance = 500D, "JSON round trip")
        Check(json.Contains("""type"": ""income""") OrElse json.Contains("""type"":""income"""), "readable type in JSON")
        Check(json.Contains(today.ToString("yyyy-MM-dd")), "readable yyyy-MM-dd date")

        File.WriteAllText(tmp, "{""entries"":[{""id"":""a"",""type"":""expense"",""amount"":50,""category"":""Ok"",""date"":""2024-01-01"",""description"":""""}," &
                               "{""id"":""b"",""type"":""expense"",""amount"":-5,""category"":""Bad"",""date"":""2024-01-01""}," &
                               "{""id"":""c"",""type"":""bizarre"",""amount"":5,""category"":""Bad"",""date"":""2024-01-01""}," &
                               "{""id"":""d"",""type"":""income"",""amount"":5,""category"":""Future"",""date"":""2099-01-01""}]}")
        rep = back.LoadFrom(JsonStorage.Load(tmp))
        Check(rep.Loaded = 1 AndAlso rep.SkippedInvalid = 3, "invalid rows skipped on load")

        File.WriteAllText(tmp, "{ not json")
        Dim threw = False
        Try
            JsonStorage.Load(tmp)
        Catch ex As Exception
            threw = True
        End Try
        Check(threw, "corrupted JSON detected")

        Dim demo = SampleData.Create()
        Check(demo.Count > 15 AndAlso demo.All(Function(t) EntryValidator.Validate(t).IsValid), "sample data valid")
        If args.Length > 0 Then
            JsonStorage.Save(demo, args(0))
            Console.WriteLine("Sample file written: " & args(0))
        End If

        Console.WriteLine()
        Console.WriteLine(String.Format("{0} passed, {1} failed", _passed, _failures))
        Return If(_failures = 0, 0, 1)
    End Function
End Module
