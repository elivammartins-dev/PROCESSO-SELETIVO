Imports Npgsql
Imports System.Data

Public Class ConnectionFactory

    ' -------------------------------------------------------------------------
    ' CONFIGURAÇÃO DO BANCO DE DADOS
    ' -------------------------------------------------------------------------
    ' Server: Geralmente 'localhost' (seu computador)
    ' Port: Geralmente '5432' (padrão do Postgres)
    ' User Id: Geralmente 'postgres'
    ' Database: O nome do banco que você criou (Ex: remessa_db)
    ' Password: A senha que você definiu na instalação do Postgres
    ' -------------------------------------------------------------------------
    Private Const ConnectionString As String = "Server=localhost;Port=5432;User Id=postgres;Password=1;Database=remessa_db;"

    ' Método que entrega uma conexão aberta pronta para uso
    Public Function GetConnection() As IDbConnection
        Try
            Dim conexao As New NpgsqlConnection(ConnectionString)
            conexao.Open()
            Return conexao
        Catch ex As Exception
            ' Se der erro aqui, geralmente é senha errada ou banco inexistente
            Throw New Exception("Falha ao conectar no PostgreSQL: " & ex.Message)
        End Try
    End Function

End Class