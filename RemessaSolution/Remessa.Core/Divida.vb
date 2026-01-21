Public Class Divida
    Public Property Id As Integer
    Public Property CPFCliente As String
    Public Property NumeroContrato As String

    ' --- ESTA LINHA É A CHAVE DO PROBLEMA ---
    Public Property Parcela As Integer
    ' ----------------------------------------

    Public Property Valor As Decimal
    Public Property DataVencimento As Date
End Class