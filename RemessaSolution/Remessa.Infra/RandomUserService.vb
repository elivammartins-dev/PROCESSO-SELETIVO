Imports System.Net.Http
Imports Newtonsoft.Json.Linq
Imports System.Threading.Tasks
Imports Remessa.Core

Public Class RandomUserService

    ' URL ajustada para trazer dados brasileiros (br) e apenas a localização (location)
    Private Const UrlApi As String = "https://randomuser.me/api/?nat=br&inc=location"

    Public Async Function ObterEnderecoAleatorio() As Task(Of Cliente)
        Try
            Using client As New HttpClient()
                Dim resposta = Await client.GetStringAsync(UrlApi)
                Dim json = JObject.Parse(resposta)

                Dim location = json("results")(0)("location")

                ' Cria um objeto temporário só com os dados do endereço
                Dim dadosEndereco As New Cliente()
                dadosEndereco.Logradouro = location("street")("name").ToString()
                dadosEndereco.Cidade = location("city").ToString()
                dadosEndereco.UF = location("state").ToString()
                ' A API as vezes não manda bairro claro, mas podemos adaptar se precisar

                Return dadosEndereco
            End Using
        Catch ex As Exception
            ' Se falhar, retorna vazio para não travar
            Return New Cliente()
        End Try
    End Function

End Class