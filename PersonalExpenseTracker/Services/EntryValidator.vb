Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>Result of a validation: a list of errors, each attached to a field.</summary>
Public Class ValidationResult
    Public ReadOnly Property Errors As New Dictionary(Of String, String)

    Public ReadOnly Property IsValid As Boolean
        Get
            Return Errors.Count = 0
        End Get
    End Property

    Public Sub AddError(field As String, message As String)
        If Not Errors.ContainsKey(field) Then Errors.Add(field, message)
    End Sub

    Public Shared Function Fail(field As String, message As String) As ValidationResult
        Dim r As New ValidationResult()
        r.AddError(field, message)
        Return r
    End Function
End Class

''' <summary>
''' Validation rules (non-functional requirement: "validate dates and amounts").
''' </summary>
Public NotInheritable Class EntryValidator

    Public Const FieldAmount As String = "Amount"
    Public Const FieldCategory As String = "Category"
    Public Const FieldDate As String = "Date"
    Public Const FieldDescription As String = "Description"
    Public Const FieldType As String = "Type"
    Public Const FieldLimit As String = "Limit"
    Public Const FieldRange As String = "Range"

    Public Shared ReadOnly MinDate As New DateTime(2000, 1, 1)
    Public Const MaxAmount As Decimal = 100000000D
    Public Const MaxCategoryLength As Integer = 30
    Public Const MaxDescriptionLength As Integer = 100

    Private Shared ReadOnly ThousandsPattern As New Regex("^\d{1,3}(,\d{3})+$")

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Converts the typed text into an amount.
    ''' Accepts "15000", "15,000", "15 000", "1500.50" and "1500,50".
    ''' </summary>
    Public Shared Function TryParseAmount(text As String, ByRef amount As Decimal, ByRef errorMessage As String) As Boolean
        amount = 0D
        errorMessage = Nothing

        Dim cleaned = If(text, String.Empty).Trim().Replace(" ", "").Replace(Char.ConvertFromUtf32(&HA0), "").Replace(Char.ConvertFromUtf32(&H202F), "")
        If cleaned.Length = 0 Then
            errorMessage = "Please enter an amount."
            Return False
        End If

        ' Commas: thousands separators ("15,000" or "1,500.50"), otherwise a decimal comma ("1500,50").
        If cleaned.Contains(".") OrElse ThousandsPattern.IsMatch(cleaned) Then
            cleaned = cleaned.Replace(",", "")
        Else
            cleaned = cleaned.Replace(",", ".")
        End If

        If cleaned.Count(Function(c) c = "."c) > 1 Then
            errorMessage = "Invalid amount: only one decimal separator is allowed."
            Return False
        End If

        Dim value As Decimal
        If Not Decimal.TryParse(cleaned, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, value) Then
            errorMessage = "Invalid amount: use digits only (e.g. 15000 or 1500.50)."
            Return False
        End If

        Dim amountError = CheckAmount(value)
        If amountError IsNot Nothing Then
            errorMessage = amountError
            Return False
        End If

        amount = value
        Return True
    End Function

    ''' <summary>Checks an already converted amount. Returns Nothing when valid.</summary>
    Public Shared Function CheckAmount(value As Decimal) As String
        If value <= 0D Then Return "The amount must be greater than 0."
        If value > MaxAmount Then Return String.Format(CultureInfo.InvariantCulture, "The amount cannot exceed {0:N0}.", MaxAmount)
        If Decimal.Round(value, 2) <> value Then Return "The amount can have at most 2 decimal places."
        Return Nothing
    End Function

    ''' <summary>Checks a transaction date. Returns Nothing when valid.</summary>
    Public Shared Function CheckDate(value As DateTime) As String
        If value.Date > DateTime.Today Then Return "The date cannot be in the future."
        If value.Date < MinDate Then Return String.Format(CultureInfo.InvariantCulture, "The date must be on or after {0:dd/MM/yyyy}.", MinDate)
        Return Nothing
    End Function

    ''' <summary>Full validation of a transaction before it is added.</summary>
    Public Shared Function Validate(entry As Transaction) As ValidationResult
        Dim result As New ValidationResult()
        If entry Is Nothing Then
            result.AddError(FieldType, "Empty transaction.")
            Return result
        End If

        If Not [Enum].IsDefined(GetType(EntryType), entry.Kind) Then
            result.AddError(FieldType, "The type must be Income or Expense.")
        End If

        Dim amountError = CheckAmount(entry.Amount)
        If amountError IsNot Nothing Then result.AddError(FieldAmount, amountError)

        Dim category = If(entry.Category, String.Empty).Trim()
        If category.Length = 0 Then
            result.AddError(FieldCategory, "Please choose or type a category.")
        ElseIf category.Length > MaxCategoryLength Then
            result.AddError(FieldCategory, String.Format("The category cannot exceed {0} characters.", MaxCategoryLength))
        End If

        Dim dateError = CheckDate(entry.Date)
        If dateError IsNot Nothing Then result.AddError(FieldDate, dateError)

        If If(entry.Description, String.Empty).Length > MaxDescriptionLength Then
            result.AddError(FieldDescription, String.Format("The description cannot exceed {0} characters.", MaxDescriptionLength))
        End If

        Return result
    End Function

    ''' <summary>Checks that a filter date range makes sense.</summary>
    Public Shared Function ValidateRange(fromDate As DateTime, toDate As DateTime) As ValidationResult
        Dim result As New ValidationResult()
        If fromDate.Date > toDate.Date Then
            result.AddError(FieldRange, "The start date must be on or before the end date.")
        End If
        Return result
    End Function

End Class
