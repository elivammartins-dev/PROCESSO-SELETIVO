Imports System.Net.Http
Imports Newtonsoft.Json.Linq
Imports System.Threading.Tasks
Imports System.Collections.Generic

Namespace Remessa.Service
    Public Class RandomUserService

        Private Shared ReadOnly client As New HttpClient()
        Private ReadOnly random As New Random()

        ' Lista de bairros para simular dados brasileiros (já que a API não fornece)
        Private ReadOnly bairrosFicticios As String() = {
            "Centro", "Jardim das Flores", "Vila Nova", "Bairro Alto",
            "Bela Vista", "Santo Antônio", "Parque Industrial", "Jardim Europa",
            "Vila Mariana", "Copacabana", "Boa Viagem", "Savassi"
        }

        ' Note que agora retornamos 4 coisas: Rua, Bairro, Cidade, UF
        Public Async Function ObterEnderecoAleatorio() As Task(Of (Logradouro As String, Bairro As String, Cidade As String, UF As String))
            Try
                If client.DefaultRequestHeaders.UserAgent.Count = 0 Then
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)")
                End If

                Dim response = Await client.GetStringAsync("https://randomuser.me/api/?nat=br")
                Dim json = JObject.Parse(response)
                Dim location = json("results")(0)("location")
                Dim street = location("street")

                ' 1. Monta Rua
                Dim nomeRua = $"{street("name")}, {street("number")}"

                ' 2. Sorteia um Bairro (Simulação)
                Dim bairroAleatorio = bairrosFicticios(random.Next(bairrosFicticios.Length))

                ' 3. Cidade e Estado
                Dim cidade = location("city").ToString()
                Dim estadoNome = location("state").ToString()
                Dim uf = ObterSiglaEstado(estadoNome)

                Return (nomeRua, bairroAleatorio, cidade, uf)

            Catch ex As Exception
                ' Fallback
                Return ("Endereço não localizado", "Centro", "Indefinido", "XX")
            End Try
        End Function

        Private Function ObterSiglaEstado(nomeEstado As String) As String
            Dim estados As New Dictionary(Of String, String) From {
                {"acre", "AC"}, {"alagoas", "AL"}, {"amapá", "AP"}, {"amazonas", "AM"},
                {"bahia", "BA"}, {"ceará", "CE"}, {"distrito federal", "DF"}, {"espírito santo", "ES"},
                {"goiás", "GO"}, {"maranhão", "MA"}, {"mato grosso", "MT"}, {"mato grosso do sul", "MS"},
                {"minas gerais", "MG"}, {"pará", "PA"}, {"paraíba", "PB"}, {"paraná", "PR"},
                {"pernambuco", "PE"}, {"piauí", "PI"}, {"rio de janeiro", "RJ"}, {"rio grande do norte", "RN"},
                {"rio grande do sul", "RS"}, {"rondônia", "RO"}, {"roraima", "RR"}, {"santa catarina", "SC"},
                {"são paulo", "SP"}, {"sergipe", "SE"}, {"tocantins", "TO"}
            }
            Dim chave = nomeEstado.ToLower()
            If estados.ContainsKey(chave) Then Return estados(chave)
            If nomeEstado.Length >= 2 Then Return nomeEstado.Substring(0, 2).ToUpper()
            Return "XX"
        End Function

    End Class
End Namespace