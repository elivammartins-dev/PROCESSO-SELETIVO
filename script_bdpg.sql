-- ==============================================================
-- SCRIPT DE BANCO DE DADOS - PROJETO REMESSA
-- Autor: Elivam Martins
-- Descrição: Estrutura otimizada com tabelas, índices e views analíticas
-- ==============================================================

-- 1. ESTRUTURAÇÃO DAS TABELAS (DDL)
-- --------------------------------------------------------------

-- Tabela de Clientes
-- Armazena dados cadastrais e enriquecidos via API
CREATE TABLE IF NOT EXISTS clientes (
    documento VARCHAR(20) PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    logradouro VARCHAR(200),
    cidade VARCHAR(100),
    uf VARCHAR(5),
    estado VARCHAR(5),
    bairro VARCHAR(100),
    data_atualizacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela de Dívidas
-- Relacionamento 1:N com Clientes
CREATE TABLE IF NOT EXISTS dividas (
    id SERIAL PRIMARY KEY,
    documento_cliente VARCHAR(20) NOT NULL,
    numero_contrato VARCHAR(50) NOT NULL,
    parcela INT NOT NULL,
    valor DECIMAL(18, 2) NOT NULL,
    data_vencimento DATE,
    data_importacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_cliente FOREIGN KEY (documento_cliente) 
        REFERENCES clientes(documento) ON DELETE CASCADE
);

-- 2. PERFORMANCE (ÍNDICES)
-- --------------------------------------------------------------

-- Acelera buscas por contratos específicos
CREATE INDEX IF NOT EXISTS idx_divida_contrato ON dividas(numero_contrato);

-- Acelera relatórios agrupados por estado/cidade
CREATE INDEX IF NOT EXISTS idx_cliente_localizacao ON clientes(uf, cidade);

-- 3. VIEWS DE INTELIGÊNCIA DE NEGÓCIO 
-- --------------------------------------------------------------

-- VIEW 1: SEGMENTAÇÃO DE CARTEIRA (RFM Simplificado)
-- Classifica o cliente baseando-se no valor total da dívida.
-- Isso permite ao negócio priorizar quem deve cobrar primeiro.
CREATE OR REPLACE VIEW vw_segmentacao_cobranca AS
SELECT 
    c.documento,
    c.nome,
    c.uf,
    COUNT(d.id) as qtd_parcelas,
    SUM(d.valor) as divida_total,
    CASE 
        WHEN SUM(d.valor) > 10000 THEN 'CLIENTE GOLD (Alta Prioridade)'
        WHEN SUM(d.valor) BETWEEN 5000 AND 10000 THEN 'CLIENTE SILVER (Média Prioridade)'
        ELSE 'CLIENTE BRONZE (Baixa Prioridade)'
    END as perfil_cobranca
FROM clientes c
INNER JOIN dividas d ON c.documento = d.documento_cliente
GROUP BY c.documento, c.nome, c.uf;

-- VIEW 2: AUDITORIA DE QUALIDADE DE DADOS
-- Monitora a eficiência da API de enriquecimento de endereços.
-- Mostra quantos clientes ainda estão sem localização.
CREATE OR REPLACE VIEW vw_auditoria_enderecos AS
SELECT 
    COUNT(*) as total_clientes,
    SUM(CASE WHEN logradouro IS NOT NULL THEN 1 ELSE 0 END) as com_endereco,
    SUM(CASE WHEN logradouro IS NULL THEN 1 ELSE 0 END) as sem_endereco,
    ROUND((SUM(CASE WHEN logradouro IS NOT NULL THEN 1 ELSE 0 END)::numeric / COUNT(*)) * 100, 2) as taxa_enriquecimento_pct
FROM clientes;

-- ==============================================================
-- FIM DO SCRIPT
-- ==============================================================