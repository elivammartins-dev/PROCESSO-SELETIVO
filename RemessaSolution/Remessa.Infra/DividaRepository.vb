Imports Npgsql
Imports Remessa.Core

Public Class DividaRepository
    Private _factory As New ConnectionFactory()

    Public Function DividaExiste(contrato As String, parcela As Integer) As Boolean
        Using conn = _factory.GetConnection()
            Using cmd = conn.CreateCommand()
                cmd.CommandText = "SELECT COUNT(*) FROM dividas WHERE UPPER(numero_contrato) = @c AND parcela = @p"
                cmd.Parameters.Add(New NpgsqlParameter("@c", contrato.Trim().ToUpper()))
                cmd.Parameters.Add(New NpgsqlParameter("@p", parcela))
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Public Sub Adicionar(d As Divida)
        Using conn = _factory.GetConnection()
            Using cmd = conn.CreateCommand()
                cmd.CommandText = "INSERT INTO dividas (documento_cliente, numero_contrato, parcela, valor, data_vencimento) VALUES (@doc, @c, @p, @v, @dv)"
                cmd.Parameters.Add(New NpgsqlParameter("@doc", d.CPFCliente))
                cmd.Parameters.Add(New NpgsqlParameter("@c", d.NumeroContrato))
                cmd.Parameters.Add(New NpgsqlParameter("@p", d.Parcela))
                cmd.Parameters.Add(New NpgsqlParameter("@v", d.Valor))
                cmd.Parameters.Add(New NpgsqlParameter("@dv", d.DataVencimento))
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub Atualizar(d As Divida)
        Using conn = _factory.GetConnection()
            Using cmd = conn.CreateCommand()
                cmd.CommandText = "UPDATE dividas SET valor = @v, data_vencimento = @dv WHERE numero_contrato = @c AND parcela = @p"
                cmd.Parameters.Add(New NpgsqlParameter("@v", d.Valor))
                cmd.Parameters.Add(New NpgsqlParameter("@dv", d.DataVencimento))
                cmd.Parameters.Add(New NpgsqlParameter("@c", d.NumeroContrato))
                cmd.Parameters.Add(New NpgsqlParameter("@p", d.Parcela))
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class