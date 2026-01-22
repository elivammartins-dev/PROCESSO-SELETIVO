Imports Npgsql

Imports Remessa.Core



Public Class ClienteRepository

    Private _factory As New ConnectionFactory()



    Public Function ClienteExiste(cpf As String) As Boolean

        Using conn = _factory.GetConnection()

            Using cmd = conn.CreateCommand()

                cmd.CommandText = "SELECT COUNT(*) FROM clientes WHERE documento = @doc"

                cmd.Parameters.Add(New NpgsqlParameter("@doc", cpf))

                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0

            End Using

        End Using

    End Function



    Public Sub Adicionar(c As Cliente)

        Using conn = _factory.GetConnection()

            Using cmd = conn.CreateCommand()

                ' Note que usamos @log, @cid, @uf. Os parametros abaixo TEM que ter o mesmo nome.

                cmd.CommandText = "INSERT INTO clientes (documento, nome, logradouro, cidade, uf, bairro) VALUES (@doc, @nome, @log, @cid, @uf, @bai)"



                cmd.Parameters.Add(New NpgsqlParameter("@doc", c.CPF))

                cmd.Parameters.Add(New NpgsqlParameter("@nome", c.Nome))



                ' Tratamento para não dar erro se for Vazio/Nothing

                cmd.Parameters.Add(New NpgsqlParameter("@log", If(String.IsNullOrEmpty(c.Logradouro), DBNull.Value, c.Logradouro)))

                cmd.Parameters.Add(New NpgsqlParameter("@cid", If(String.IsNullOrEmpty(c.Cidade), DBNull.Value, c.Cidade)))

                cmd.Parameters.Add(New NpgsqlParameter("@uf", If(String.IsNullOrEmpty(c.UF), DBNull.Value, c.UF)))

                cmd.Parameters.Add(New NpgsqlParameter("@bai", If(String.IsNullOrEmpty(c.Bairro), DBNull.Value, c.Bairro)))



                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub



    Public Sub Atualizar(c As Cliente)

        Using conn = _factory.GetConnection()

            Using cmd = conn.CreateCommand()

                cmd.CommandText = "UPDATE clientes SET nome=@nome, logradouro=@log, cidade=@cid, uf=@uf, bairro=@bai WHERE documento=@doc"



                cmd.Parameters.Add(New NpgsqlParameter("@doc", c.CPF))

                cmd.Parameters.Add(New NpgsqlParameter("@nome", c.Nome))



                ' Mesmo tratamento para Update

                cmd.Parameters.Add(New NpgsqlParameter("@log", If(String.IsNullOrEmpty(c.Logradouro), DBNull.Value, c.Logradouro)))

                cmd.Parameters.Add(New NpgsqlParameter("@cid", If(String.IsNullOrEmpty(c.Cidade), DBNull.Value, c.Cidade)))

                cmd.Parameters.Add(New NpgsqlParameter("@uf", If(String.IsNullOrEmpty(c.UF), DBNull.Value, c.UF)))

                cmd.Parameters.Add(New NpgsqlParameter("@bai", If(String.IsNullOrEmpty(c.Bairro), DBNull.Value, c.Bairro)))



                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub

End Class