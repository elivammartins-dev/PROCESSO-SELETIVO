\# Engine de Importação \& Validação de Remessas



> \*\*Alta performance na integração de dados financeiros legados.\*\*



Este sistema foi desenvolvido para resolver o desafio de migração de dados não-estruturados (planilhas Excel) para bases relacionais (PostgreSQL), garantindo integridade referencial e sanitização automática de dados.



!\[Status](https://img.shields.io/badge/Status-Stable-brightgreen) !\[Tech](https://img.shields.io/badge/Tech-VB.NET%20%7C%20Npgsql-blue)



\## 🎯 O Problema

Processar remessas financeiras manuais frequentemente resulta em:

\* Duplicidade de clientes (CPF com/sem formatação).

\* Inconsistência em parcelas (registros órfãos).

\* Erros de tipagem (texto em campos monetários).



\## 🚀 A Solução

Desenvolvi uma engine em \*\*VB.NET\*\* que atua como um \*firewall de dados\*:

1\.  \*\*Higienização Automática:\*\* Normalização de CPFs e validação de strings em tempo real.

2\.  \*\*Lógica Incremental:\*\* O sistema identifica se o cliente já existe e atualiza apenas os dados cadastrais, evitando redundância.

3\.  \*\*Integridade Contratual:\*\* Algoritmo que valida o par único `Contrato + Parcela`, permitindo reprocessamento do mesmo arquivo sem gerar duplicidade.

4\.  \*\*UX Progressiva:\*\* Interface desenhada no conceito de \*Progressive Disclosure\*, focando a atenção do usuário apenas nas ações necessárias.



\## 🛠️ Stack Tecnológica

\* \*\*Core:\*\* .NET Framework (Windows Forms)

\* \*\*Database:\*\* PostgreSQL 16

\* \*\*ORM/Driver:\*\* Npgsql \& ExcelDataReader

\* \*\*Design Pattern:\*\* Repository Pattern (Separação clara entre UI, Regra de Negócio e Acesso a Dados)



\## ⚙️ Como Executar

1\.  Clone o repositório.

2\.  Restaurar pacotes NuGet (`ExcelDataReader`, `Npgsql`).

3\.  Executar o script SQL contido na pasta `/Docs` para criar o banco.

4\.  Configurar a Connection String no `App.config`.

5\.  Build \& Run.



---

\*Desenvolvido por Elivam.\*

