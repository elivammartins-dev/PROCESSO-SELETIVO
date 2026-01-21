Imports System.Data
Imports Remessa.Core ' Para conhecer a classe LayoutConfig

Public Class LayoutRepository

    ' Busca no banco a lista de colunas esperadas (CPF, NOME, etc)
    Public Function ObterLayoutEsperado() As List(Of LayoutConfig)
        Dim lista As New List(Of LayoutConfig)()
        Dim factory As New ConnectionFactory() ' Usa a fábrica que acabamos de criar

        ' Bloco Using garante que a conexão fecha sozinha depois de usar
        Using conn As IDbConnection = factory.GetConnection()

            Using cmd As IDbCommand = conn.CreateCommand()
                ' Query simples para pegar as colunas na ordem certa
                cmd.CommandText = "SELECT nome_coluna, ordem FROM layout_config ORDER BY ordem ASC"

                Using reader As IDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim item As New LayoutConfig()
                        ' O banco pode retornar nulo, então convertemos com segurança
                        item.NomeColuna = reader("nome_coluna").ToString()
                        item.Ordem = Convert.ToInt32(reader("ordem"))
                        lista.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

End Class