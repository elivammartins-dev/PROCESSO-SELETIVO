Public Class Cliente
    Public Property CPF As String
    Public Property Nome As String
    Public Property Email As String
    Public Property DataNascimento As Date ' O arquivo tem essa coluna

    ' Dados de Endereço (Que virão da API ou do Excel)
    Public Property Logradouro As String
    Public Property Bairro As String
    Public Property Cidade As String
    Public Property UF As String
End Class