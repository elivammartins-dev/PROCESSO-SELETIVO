Imports System.Windows.Forms
Imports System.Data
Imports Remessa.Infra
Imports Remessa.Core
Imports Remessa.Service

Public Class Form1
    Inherits System.Windows.Forms.Form

    Private repoExcel As New ExcelRepository()
    Private repoCliente As New ClienteRepository()
    Private repoDivida As New DividaRepository()
    Private apiService As New RandomUserService()

    Public Sub New()
        InitializeComponent()

        ' --- DESIGN CLEAN (ESTADO INICIAL) ---
        ' Escondemos tudo que não é essencial agora
        btnProcessar.Enabled = False

        ' Elementos visuais escondidos
        pgbStatus.Visible = False
        lstLogs.Visible = False
        txtCaminhoArquivo.Visible = False
        Label1.Visible = False

        ' Dica: No Designer, deixe o botão "Selecionar" bem no meio da tela!
    End Sub

    ' ---------------------------------------------------------
    ' 1. SELEÇÃO (MOSTRA O CAMINHO)
    ' ---------------------------------------------------------
    Private Sub btnSelecionar_Click(sender As Object, e As EventArgs) Handles btnSelecionar.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Arquivos Excel|*.xlsx;*.xls"
            If ofd.ShowDialog() = DialogResult.OK Then
                txtCaminhoArquivo.Text = ofd.FileName

                ' AGORA MOSTRAMOS O CAMINHO E O BOTÃO PROCESSAR
                txtCaminhoArquivo.Visible = True
                btnProcessar.Enabled = True

                ' Reset visual caso ele selecione outro arquivo depois
                lstLogs.Visible = False
                lstLogs.Items.Clear()
                pgbStatus.Visible = False
            End If
        End Using
    End Sub

    ' ---------------------------------------------------------
    ' 2. PROCESSAMENTO (MOSTRA O LOG E A BARRA)
    ' ---------------------------------------------------------
    Private Sub btnProcessar_Click(sender As Object, e As EventArgs) Handles btnProcessar.Click
        Try
            BloquearTela(True)

            ' AGORA SIM, MOSTRAMOS A "BAGUNÇA" (LOGS E BARRA)
            lstLogs.Visible = True
            pgbStatus.Visible = True
            Label1.Visible = True

            lstLogs.Items.Clear()
            AdicionarLog("Iniciando motor de processamento...")

            Dim tabela As DataTable = repoExcel.LerArquivoExcel(txtCaminhoArquivo.Text)

            pgbStatus.Style = ProgressBarStyle.Blocks
            pgbStatus.Maximum = tabela.Rows.Count
            pgbStatus.Value = 0

            Dim qtdClientesNovos As Integer = 0
            Dim qtdClientesAtualizados As Integer = 0
            Dim qtdDividasNovas As Integer = 0
            Dim qtdDividasAtualizadas As Integer = 0
            Dim linhaAtual As Integer = 1

            ' LOOP ULTRA-RÁPIDO (SEM API)
            For Each linha As DataRow In tabela.Rows
                linhaAtual += 1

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

                    If tabela.Columns.Contains("LOGRADOURO") Then cliente.Logradouro = linha("LOGRADOURO").ToString()
                    If tabela.Columns.Contains("CIDADE") Then cliente.Cidade = linha("CIDADE").ToString()
                    If tabela.Columns.Contains("UF") Then cliente.UF = linha("UF").ToString()
                    If tabela.Columns.Contains("BAIRRO") Then cliente.Bairro = linha("BAIRRO").ToString()

                    If repoCliente.ClienteExiste(cliente.CPF) Then
                        repoCliente.Atualizar(cliente)
                        qtdClientesAtualizados += 1
                    Else
                        repoCliente.Adicionar(cliente)
                        qtdClientesNovos += 1
                    End If

                    ' 3. DÍVIDA
                    Dim contrato = linha("CONTRATO").ToString().Trim().ToUpper()
                    If String.IsNullOrWhiteSpace(contrato) Then Continue For

                    Dim parcela As Integer = 0
                    Dim strParcela = linha("PARCELA").ToString().Trim()

                    If String.IsNullOrWhiteSpace(strParcela) OrElse Not Integer.TryParse(strParcela, parcela) Then
                        Continue For
                    End If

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

                        ' VISUAL: Logamos a cada 10 linhas para dar sensação de velocidade sem poluir demais
                        If linhaAtual Mod 5 = 0 Then
                            AdicionarLog($"Processando linha {linhaAtual}...")
                        End If
                    End If

                Catch ex As Exception
                    AdicionarLog($"[ERRO] Linha {linhaAtual}: {ex.Message}")
                End Try

                pgbStatus.Value += 1
                Application.DoEvents()
            Next

            ' RELATÓRIO FINAL
            Dim msgFinal As String = "✅ IMPORTAÇÃO CONCLUÍDA!" & vbCrLf & vbCrLf &
                                     $"👥 Clientes Novos: {qtdClientesNovos}" & vbCrLf &
                                     $"🔄 Clientes Atualizados: {qtdClientesAtualizados}" & vbCrLf &
                                     "----------------------------------" & vbCrLf &
                                     $"💰 Dívidas Importadas: {qtdDividasNovas}" & vbCrLf &
                                     $"📝 Dívidas Atualizadas: {qtdDividasAtualizadas}"

            AdicionarLog("Processo finalizado com sucesso.")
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
        Application.DoEvents()
    End Sub

    Private Sub BloquearTela(b As Boolean)
        btnProcessar.Enabled = Not b
        btnSelecionar.Enabled = Not b
        Cursor = If(b, Cursors.WaitCursor, Cursors.Default)
        ' A barra de progresso só aparece se estivermos processando (True)
        pgbStatus.Visible = b
    End Sub
End Class