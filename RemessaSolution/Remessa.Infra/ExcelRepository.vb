Imports System.Data
Imports System.IO
Imports ExcelDataReader

Public Class ExcelRepository
    Public Function LerArquivoExcel(caminho As String) As DataTable
        Dim dt As New DataTable()
        Try
            Using stream = File.Open(caminho, FileMode.Open, FileAccess.Read)
                Using reader = ExcelReaderFactory.CreateReader(stream)
                    Dim result = reader.AsDataSet(New ExcelDataSetConfiguration() With {
                        .ConfigureDataTable = Function(__) New ExcelDataTableConfiguration() With {.UseHeaderRow = True}
                    })
                    If result.Tables.Count > 0 Then dt = result.Tables(0)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Falha ao ler Excel: " & ex.Message)
        End Try
        Return dt
    End Function
End Class