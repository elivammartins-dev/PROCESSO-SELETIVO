Imports System.Data
Imports Remessa.Core
Imports Remessa.Infra ' Precisamos disso para acessar o LayoutRepository

Public Class ValidadorService

    Private _layoutRepo As New LayoutRepository()

    ' Verifica se o arquivo Excel tem as colunas certas conforme o Banco de Dados
    Public Function ValidarArquivo(tabelaExcel As DataTable) As String
        Dim colunasEsperadas As List(Of LayoutConfig)

        Try
            ' Busca o gabarito no banco (CPF, CONTRATO, etc)
            colunasEsperadas = _layoutRepo.ObterLayoutEsperado()
        Catch ex As Exception
            Return "Erro ao buscar layout no banco: " & ex.Message
        End Try

        ' Se o banco estiver vazio, avisa
        If colunasEsperadas.Count = 0 Then
            Return "Erro: Nenhum layout cadastrado na tabela 'layout_config'."
        End If

        ' Validação 1: Quantidade de Colunas
        If tabelaExcel.Columns.Count < colunasEsperadas.Count Then
            Return $"O arquivo tem apenas {tabelaExcel.Columns.Count} colunas, mas o layout exige {colunasEsperadas.Count}."
        End If

        ' Validação 2: Nome e Ordem das Colunas
        For Each config In colunasEsperadas
            ' O índice do Excel começa em 0, mas nossa ordem no banco começa em 1
            Dim indice As Integer = config.Ordem - 1

            Dim nomeNoExcel As String = tabelaExcel.Columns(indice).ColumnName.Trim().ToUpper()
            Dim nomeNoBanco As String = config.NomeColuna.Trim().ToUpper()

            If nomeNoExcel <> nomeNoBanco Then
                Return $"Erro de Coluna: A coluna {config.Ordem} deveria ser '{nomeNoBanco}', mas veio '{nomeNoExcel}'."
            End If
        Next

        Return "" ' Retorna vazio se estiver tudo OK
    End Function

End Class