# Personal Expense Tracker (Visual Basic, Windows Forms)

A desktop app to track income and expenses: add transactions, filter by date range, see the net balance, view a chart (built-in Chart control) and save everything offline as JSON.

## Open and run

1. Use **Visual Studio 2015** or later (Community edition is fine). The project targets **.NET Framework 4.5.2**, which ships with Visual Studio 2015.
2. Unzip the folder and double-click **`PersonalExpenseTracker.sln`**.
3. In Solution Explorer, right-click **PersonalExpenseTracker** > **Set as Startup Project**.
4. Press **F5**.
   If a newer Visual Studio offers to upgrade or retarget the project, accept: it still works.
5. For the presentation: **File > Open JSON file** and pick **`Data\sample-expenses.json`** (32 sample transactions, September to November 2026). The dialog opens in that folder.
   Changes made during the demo are saved into that file; **Build > Rebuild Solution** restores the original sample file.
   Every `.json` file placed in the solution's `Data` folder is copied to `bin\Debug\Data` after each build, whatever its name: you can rename the sample file or add your own. After renaming or adding a file, use **Rebuild Solution** so it is copied.

No NuGet package is needed: everything is built into the .NET Framework, so the app works without Internet.

## File menu

| Command | What it does |
|---|---|
| New expense file... | Creates a separate, empty JSON file (you choose its name; `new-expenses.json` is suggested) and switches to it. The file that was open is never emptied. |
| Open JSON file... | Opens an existing file, such as `Data\sample-expenses.json`. |
| Save | Saves now (the app also saves automatically after every change). |
| Save As... | Saves a copy under a new name and keeps working on that copy. |

## Requirements mapping

| Requirement | Where in the code |
|---|---|
| Add income/expense entries (Amount, Category, Date, Description) | `MainForm.vb` > `btnAdd_Click`, `ExpenseManager.Add` |
| Edit an existing entry (extra) | **Edit selected** button or double-click a row > `StartEdit`, `ExpenseManager.Update` |
| Filter by date range and calculate net balance | `ExpenseManager.Filter`, `ExpenseManager.ComputeSummary` |
| Summary chart (built-in Chart control) | `MainForm.vb` > `UpdateChart` (3 views) |
| Save/load data from JSON | `Services/JsonStorage.vb` (DataContractJsonSerializer); the last file used reopens at startup |
| Offline mode, validate dates and amounts | `Services/EntryValidator.vb` |
| DateTimePicker for inputs | `dtpDate`, `dtpFrom`, `dtpTo` (future dates blocked) |
| Limit to 100 entries | `ExpenseManager.MaxEntries = 100` |

## Project structure

```
PersonalExpenseTracker.sln
PersonalExpenseTracker/
  Program.vb                   entry point
  MainForm.vb                  window logic (event handlers)
  MainForm.Designer.vb         control layout (editable in the Designer)
  Models/Transaction.vb        one income or expense entry
  Services/ExpenseManager.vb   list, add/edit/delete, 100-entry limit, filter, totals
  Services/EntryValidator.vb   validation rules
  Services/JsonStorage.vb      JSON read / write
Data/sample-expenses.json      sample JSON file for the demo (File > Open JSON file)
Tests/                         40 logic tests (console program); SampleData.vb generates the sample file
```

Language level: Visual Basic 14 (Visual Studio 2015). Data is saved automatically to the open JSON file (by default `%AppData%\PersonalExpenseTracker\expenses.json`). The app remembers the last file used and reopens it.

## Tests

Right-click **LogicTests** > **Set as Startup Project**, then **Ctrl+F5**: the checks are printed in the console.
