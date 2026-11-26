Imports System.Runtime.Serialization

''' <summary>Kind of transaction: income (money in) or expense (money out).</summary>
Public Enum EntryType
    Income = 0
    Expense = 1
End Enum

''' <summary>
''' A single financial entry (income or expense).
''' The DataContract/DataMember attributes tell the JSON serializer
''' which fields to write to the file and under which name.
''' </summary>
<DataContract(Name:="entry", [Namespace]:="")>
Public Class Transaction

    <DataMember(Name:="id", Order:=1)>
    Public Property Id As String = Guid.NewGuid().ToString("N").Substring(0, 8)

    ''' <summary>Entry type (not serialized directly: see TypeText).</summary>
    Public Property Kind As EntryType = EntryType.Expense

    ''' <summary>Text version of the type, written to JSON as "income" / "expense" so the file stays readable.</summary>
    <DataMember(Name:="type", Order:=2)>
    Private Property TypeText As String
        Get
            Return If(Kind = EntryType.Income, "income", "expense")
        End Get
        Set(value As String)
            Select Case If(value, String.Empty).Trim().ToLowerInvariant()
                Case "income"
                    Kind = EntryType.Income
                Case "expense"
                    Kind = EntryType.Expense
                Case Else
                    Kind = CType(-1, EntryType) ' invalid value: rejected later by the validator
            End Select
        End Set
    End Property

    <DataMember(Name:="amount", Order:=3)>
    Public Property Amount As Decimal

    <DataMember(Name:="category", Order:=4)>
    Public Property Category As String = String.Empty

    <DataMember(Name:="date", Order:=5)>
    Public Property [Date] As DateTime = DateTime.Today

    <DataMember(Name:="description", Order:=6)>
    Public Property Description As String = String.Empty

    ''' <summary>Signed amount: positive for income, negative for an expense.</summary>
    Public ReadOnly Property SignedAmount As Decimal
        Get
            Return If(Kind = EntryType.Income, Amount, -Amount)
        End Get
    End Property

    ''' <summary>Label shown on screen.</summary>
    Public ReadOnly Property KindLabel As String
        Get
            Return If(Kind = EntryType.Income, "Income", "Expense")
        End Get
    End Property

End Class
