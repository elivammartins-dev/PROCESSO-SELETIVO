Imports System.Data
Imports System.Threading.Tasks ' Necessário para o Async/Await
Imports System.Windows.Forms
Imports Remessa.Core
Imports Remessa.Infra
Imports Remessa.Infra.Remessa.Infra
Imports Remessa.Infra.Remessa.Service
Imports Remessa.Service

Public Class Form1
    Inherits System.Windows.Forms.Form

    Private repoExcel As New ExcelRepository()
    Private repoCliente As New ClienteRepository()
    Private repoDivida As New DividaRepository()
    Private apiService As New RandomUserService()

    Public Sub New()
        InitializeComponent()

        ' --- 1. CORREÇÃO DE SEGURANÇA (TLS 1.2) ---
        ' Essencial para a API funcionar em Windows modernos
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12

        ' --- DESIGN CLEAN (ESTADO INICIAL) ---
        btnProcessar.Enabled = False
        pgbStatus.Visible = False
        lstLogs.Visible = False
        txtCaminhoArquivo.Visible = False
        Label1.Visible = False
    End Sub

    ' ---------------------------------------------------------
    ' SELEÇÃO DO ARQUIVO
    ' ---------------------------------------------------------
    Private Sub btnSelecionar_Click(sender As Object, e As EventArgs) Handles btnSelecionar.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Arquivos Excel|*.xlsx;*.xls"
            If ofd.ShowDialog() = DialogResult.OK Then
                txtCaminhoArquivo.Text = ofd.FileName
                txtCaminhoArquivo.Visible = True
                btnProcessar.Enabled = True

                ' Reset visual
                lstLogs.Visible = False
                Label1.Visible = False
                lstLogs.Items.Clear()
                pgbStatus.Visible = False
            End If
        End Using
    End Sub

    ' ---------------------------------------------------------
    ' PROCESSAMENTO ASSÍNCRONO (MODERNO)
    ' ---------------------------------------------------------
    Private Async Sub btnProcessar_Click(sender As Object, e As EventArgs) Handles btnProcessar.Click
        Try
            BloquearTela(True)
            lstLogs.Items.Clear()

            ' A. LEITURA INICIAL
            Dim tabela As DataTable = repoExcel.LerArquivoExcel(txtCaminhoArquivo.Text)

            ' ========================================================
            ' B. AUDITORIA PRÉVIA (Check-up do Arquivo)
            ' ========================================================
            Dim linhasComErro As Integer = 0

            For Each linha As DataRow In tabela.Rows
                ' Verifica CPF
                Dim cpfRaw = linha("CPF").ToString().Trim().Replace(".", "").Replace("-", "").Replace(" ", "")
                If String.IsNullOrWhiteSpace(cpfRaw) Then
                    linhasComErro += 1
                    Continue For
                End If
                ' Verifica Contrato
                If String.IsNullOrWhiteSpace(linha("CONTRATO").ToString().Trim()) Then
                    linhasComErro += 1
                    Continue For
                End If
                ' Verifica Parcela (Numérica)
                Dim p As Integer
                If Not Integer.TryParse(linha("PARCELA").ToString().Trim(), p) Then
                    linhasComErro += 1
                    Continue For
                End If
            Next

            ' SE HOUVER ERROS, PERGUNTA AO USUÁRIO
            If linhasComErro > 0 Then
                Dim msgAviso = $"ATENÇÃO: Foram encontradas {linhasComErro} linhas inconsistentes." & vbCrLf &
                               "Deseja IGNORAR essas linhas e processar apenas as corretas?" & vbCrLf &
                               "(Clique em NÃO para cancelar)"

                If MessageBox.Show(msgAviso, "Validação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
                    BloquearTela(False)
                    Exit Sub ' Cancela tudo
                End If
            End If
            ' ========================================================

            ' C. PREPARAÇÃO VISUAL
            lstLogs.Visible = True
            pgbStatus.Visible = True
            Label1.Visible = True

            AdicionarLog("Iniciando motor de processamento...")
            If linhasComErro > 0 Then AdicionarLog($"[AVISO] {linhasComErro} linhas serão ignoradas.")

            pgbStatus.Style = ProgressBarStyle.Blocks
            pgbStatus.Maximum = tabela.Rows.Count
            pgbStatus.Value = 0

            Dim qtdClientesNovos As Integer = 0
            Dim qtdClientesAtualizados As Integer = 0
            Dim qtdDividasNovas As Integer = 0
            Dim qtdDividasAtualizadas As Integer = 0
            Dim linhaAtual As Integer = 1

            ' D. LOOP DE IMPORTAÇÃO
            For Each linha As DataRow In tabela.Rows
                linhaAtual += 1

                ' ASYNC: Mantém a tela respondendo sem travar
                If linhaAtual Mod 5 = 0 Then Await Task.Delay(1)

                Try
                    ' 1. CPF
                    Dim cpfRaw = linha("CPF").ToString().Trim()
                    Dim cpfLimpo = cpfRaw.Replace(".", "").Replace("-", "").Replace(" ", "")
                    If String.IsNullOrWhiteSpace(cpfLimpo) Then Continue For

                    ' 2. CLIENTE
                    Dim cliente As New Cliente() With {
                        .CPF = cpfLimpo,
                        .Nome = linha("NOME_CLIENTE").ToString()
                    }

                    ' Tenta pegar endereço do Excel se as colunas existirem
                    If tabela.Columns.Contains("LOGRADOURO") Then cliente.Logradouro = linha("LOGRADOURO").ToString()
                    If tabela.Columns.Contains("CIDADE") Then cliente.Cidade = linha("CIDADE").ToString()
                    If tabela.Columns.Contains("UF") Then cliente.UF = linha("UF").ToString()
                    If tabela.Columns.Contains("BAIRRO") Then cliente.Bairro = linha("BAIRRO").ToString()

                    ' -----------------------------------------------------------
                    ' 3. INTEGRAÇÃO API (Se não tiver endereço, busca na web)
                    ' -----------------------------------------------------------
                    If String.IsNullOrWhiteSpace(cliente.Logradouro) Then
                        Try
                            ' Busca na API (Await libera a tela enquanto busca)
                            Dim dadosApi = Await apiService.ObterEnderecoAleatorio()

                            ' Pausa técnica de 200ms para evitar bloqueio da API por excesso de velocidade
                            Await Task.Delay(50)

                            ' Só preenche se vier dados válidos
                            If Not String.IsNullOrEmpty(dadosApi.Logradouro) Then
                                cliente.Logradouro = dadosApi.Logradouro
                                cliente.Bairro = dadosApi.Bairro ' <--- IMPORTANTE: Preenchendo o Bairro fake
                                cliente.Cidade = dadosApi.Cidade
                                cliente.UF = dadosApi.UF

                                AdicionarLog($"[API] Endereço completo obtido para: {cliente.Nome}")
                            End If
                        Catch exApi As Exception
                            ' Falha silenciosa na API para não parar a importação
                        End Try
                    End If
                    ' -----------------------------------------------------------

                    ' Grava no Banco (Insert ou Update)
                    If repoCliente.ClienteExiste(cliente.CPF) Then
                        repoCliente.Atualizar(cliente)
                        qtdClientesAtualizados += 1
                    Else
                        repoCliente.Adicionar(cliente)
                        qtdClientesNovos += 1
                    End If

                    ' 4. DÍVIDA
                    Dim contrato = linha("CONTRATO").ToString().Trim().ToUpper()
                    If String.IsNullOrWhiteSpace(contrato) Then Continue For

                    Dim parcela As Integer = 0
                    If Not Integer.TryParse(linha("PARCELA").ToString().Trim(), parcela) Then Continue For

                    Dim divida As New Divida() With {
                        .CPFCliente = cliente.CPF,
                        .NumeroContrato = contrato,
                        .Parcela = parcela
                    }

                    Dim valorStr = linha("VALOR").ToString().Replace("R$", "").Trim()
                    Decimal.TryParse(valorStr, divida.Valor)
                    DateTime.TryParse(linha("VENCIMENTO").ToString(), divida.DataVencimento)

                    If repoDivida.DividaExiste(divida.NumeroContrato, divida.Parcela) Then
                        repoDivida.Atualizar(divida)
                        qtdDividasAtualizadas += 1
                    Else
                        repoDivida.Adicionar(divida)
                        qtdDividasNovas += 1

                        ' Log visual a cada 5 linhas para não poluir
                        If linhaAtual Mod 5 = 0 Then AdicionarLog($"Linha {linhaAtual} processada...")
                    End If

                Catch ex As Exception
                    AdicionarLog($"[ERRO] Linha {linhaAtual}: {ex.Message}")
                End Try

                pgbStatus.Value += 1
            Next

            ' E. RELATÓRIO FINAL
            Dim msgFinal As String = "✅ IMPORTAÇÃO CONCLUÍDA!" & vbCrLf & vbCrLf &
                                     $"👥 Clientes Novos: {qtdClientesNovos}" & vbCrLf &
                                     $"🔄 Clientes Atualizados: {qtdClientesAtualizados}" & vbCrLf &
                                     "----------------------------------" & vbCrLf &
                                     $"💰 Dívidas Importadas: {qtdDividasNovas}" & vbCrLf &
                                     $"📝 Dívidas Atualizadas: {qtdDividasAtualizadas}"

            AdicionarLog("Processo finalizado.")
            MessageBox.Show(msgFinal, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Erro Crítico: " & ex.Message)
        Finally
            BloquearTela(False)
            pgbStatus.Value = 0
        End Try
    End Sub

    Private Sub AdicionarLog(msg As String)
        lstLogs.Items.Add($"{DateTime.Now:HH:mm:ss} > {msg}")
        lstLogs.TopIndex = lstLogs.Items.Count - 1
    End Sub

    Private Sub BloquearTela(b As Boolean)
        btnProcessar.Enabled = Not b
        btnSelecionar.Enabled = Not b
        Cursor = If(b, Cursors.WaitCursor, Cursors.Default)
    End Sub
End Class