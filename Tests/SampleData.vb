''' <summary>
''' Generates Data\sample-expenses.json: 3 months of sample transactions for the demo.
''' Dates are computed from the day it is run and are never in the future.
''' </summary>
Public NotInheritable Class SampleData

    Private Sub New()
    End Sub

    Public Shared Function Create() As List(Of Transaction)
        Dim list As New List(Of Transaction)()
        Dim thisMonth As New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)

        For monthsBack = 2 To 0 Step -1
            Dim m = thisMonth.AddMonths(-monthsBack)

            AddEntry(list, m, 1, EntryType.Income, 250000D, "Salary", "Monthly salary")
            AddEntry(list, m, 3, EntryType.Expense, 75000D, "Housing", "Rent")
            AddEntry(list, m, 6, EntryType.Expense, 32500D, "Food", "Market groceries")
            AddEntry(list, m, 10, EntryType.Expense, 12000D, "Transport", "Taxi and moto-taxi")
            AddEntry(list, m, 12, EntryType.Expense, 15500D, "Bills", "Electricity and water")
            AddEntry(list, m, 15, EntryType.Income, 60000D + monthsBack * 20000D, "Freelance", "Client design project")
            AddEntry(list, m, 19, EntryType.Expense, 18000D, "Food", "Supermarket")
            AddEntry(list, m, 22, EntryType.Expense, 10000D + monthsBack * 2500D, "Leisure", "Night out with friends")
            AddEntry(list, m, 25, EntryType.Expense, 8000D, "Bills", "Internet plan")
        Next

        Dim twoMonthsAgo = thisMonth.AddMonths(-2)
        Dim lastMonth = thisMonth.AddMonths(-1)
        AddEntry(list, twoMonthsAgo, 8, EntryType.Expense, 40000D, "Education", "School fees")
        AddEntry(list, twoMonthsAgo, 17, EntryType.Expense, 8500D, "Health", "Pharmacy")
        AddEntry(list, lastMonth, 14, EntryType.Income, 30000D, "Sales", "Sold an old phone")
        AddEntry(list, lastMonth, 27, EntryType.Expense, 22000D, "Shopping", "Clothes")
        AddEntry(list, thisMonth, 9, EntryType.Expense, 5000D, "Health", "Doctor visit")

        Return list
    End Function

    Private Shared Sub AddEntry(list As List(Of Transaction), month As DateTime, day As Integer,
                                kind As EntryType, amount As Decimal, category As String, description As String)
        Dim d = month.AddDays(day - 1)
        If d > DateTime.Today Then Return ' never a future date
        list.Add(New Transaction() With {
            .Kind = kind, .Amount = amount, .Category = category, .Date = d, .Description = description
        })
    End Sub

End Class
