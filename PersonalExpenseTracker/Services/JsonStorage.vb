Imports System.Globalization
Imports System.IO
Imports System.Runtime.Serialization
Imports System.Runtime.Serialization.Json
Imports System.Text

''' <summary>Structure of the JSON file saved on disk.</summary>
<DataContract(Name:="expenseFile", [Namespace]:="")>
Public Class ExpenseFile
    <DataMember(Name:="app", Order:=1)>
    Public Property App As String = "PersonalExpenseTracker"

    <DataMember(Name:="version", Order:=2)>
    Public Property Version As Integer = 1

    <DataMember(Name:="savedAt", Order:=3)>
    Public Property SavedAt As String

    <DataMember(Name:="entries", Order:=4)>
    Public Property Entries As List(Of Transaction)
End Class

''' <summary>
''' Saves / loads the data as JSON.
''' Uses DataContractJsonSerializer, built into the .NET Framework:
''' no package to download, so the app works completely offline.
''' </summary>
Public NotInheritable Class JsonStorage

    Private Sub New()
    End Sub

    ''' <summary>App folder: %AppData%\PersonalExpenseTracker</summary>
    Private Shared ReadOnly Property AppFolder As String
        Get
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PersonalExpenseTracker")
        End Get
    End Property

    ''' <summary>Default file: %AppData%\PersonalExpenseTracker\expenses.json</summary>
    Public Shared ReadOnly Property DefaultFilePath As String
        Get
            Return Path.Combine(AppFolder, "expenses.json")
        End Get
    End Property

    Private Shared ReadOnly Property LastFileSetting As String
        Get
            Return Path.Combine(AppFolder, "last-file.txt")
        End Get
    End Property

    ''' <summary>The JSON file used last time, so the app reopens it on startup (default file otherwise).</summary>
    Public Shared Function GetLastUsedFile() As String
        Try
            If File.Exists(LastFileSetting) Then
                Dim lastPath = File.ReadAllText(LastFileSetting).Trim()
                If lastPath.Length > 0 AndAlso File.Exists(lastPath) Then Return lastPath
            End If
        Catch ex As Exception
            ' unreadable setting: fall back to the default file
        End Try
        Return DefaultFilePath
    End Function

    ''' <summary>Remembers which JSON file is in use.</summary>
    Public Shared Sub RememberLastFile(filePath As String)
        Try
            Directory.CreateDirectory(AppFolder)
            File.WriteAllText(LastFileSetting, filePath)
        Catch ex As Exception
            ' not critical: the app will simply start on the default file next time
        End Try
    End Sub

    Private Shared Function CreateSerializer() As DataContractJsonSerializer
        Dim settings As New DataContractJsonSerializerSettings() With {
            .DateTimeFormat = New DateTimeFormat("yyyy-MM-dd", CultureInfo.InvariantCulture)
        }
        Return New DataContractJsonSerializer(GetType(ExpenseFile), settings)
    End Function

    ''' <summary>Writes the transactions to an indented (readable) JSON file.</summary>
    Public Shared Sub Save(entries As IEnumerable(Of Transaction), filePath As String)
        Dim folder = Path.GetDirectoryName(filePath)
        If Not String.IsNullOrEmpty(folder) Then Directory.CreateDirectory(folder)

        Dim data As New ExpenseFile() With {
            .SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            .Entries = entries.OrderBy(Function(e) e.Date).ToList()
        }

        ' Write to a temporary file first, then replace: avoids a half-written
        ' file if the app is closed abruptly.
        Dim tempPath = filePath & ".tmp"
        Using stream As New FileStream(tempPath, FileMode.Create, FileAccess.Write)
            Using writer = JsonReaderWriterFactory.CreateJsonWriter(stream, New UTF8Encoding(False), False, True, "  ")
                CreateSerializer().WriteObject(writer, data)
                writer.Flush()
            End Using
        End Using
        File.Copy(tempPath, filePath, True)
        File.Delete(tempPath)
    End Sub

    ''' <summary>Reads a JSON file. Throws an exception if the file cannot be read.</summary>
    Public Shared Function Load(filePath As String) As List(Of Transaction)
        Using stream = File.OpenRead(filePath)
            Dim data = TryCast(CreateSerializer().ReadObject(stream), ExpenseFile)
            If data Is Nothing OrElse data.Entries Is Nothing Then Return New List(Of Transaction)()
            Return data.Entries
        End Using
    End Function

End Class
