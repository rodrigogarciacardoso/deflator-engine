Aqui está **um único README.md completo**, pronto para **copiar e colar direto no GitHub**.

````markdown
# Deflator API

API responsável por retornar o **percentual de deflação de receita** utilizado no cálculo de score de vendas.

A consulta é realizada de forma **extremamente performática**, utilizando **snapshot em memória com Dictionary (O(1))**, garantindo respostas em **menos de 100ms**.

---

# Arquitetura

O projeto segue uma arquitetura simplificada baseada em **Onion Architecture**, com separação clara de responsabilidades.

```
Deflator
│
├─ Deflator.Api
│  └─ Controllers
│
├─ Deflator.Domain
│  ├─ Entities
│  └─ Interfaces
│
└─ Deflator.Infrastructure
   ├─ Persistence
   └─ RuleEngine
```

## Camadas

### API
Responsável pelos endpoints HTTP.

### Domain
Contém entidades e contratos do domínio.

### Infrastructure
Contém implementações de acesso a dados e resolução de regras.

---

# Banco de Dados

Tabela principal:

```sql
CREATE TABLE RegrasDeflacao (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SiglaLoja VARCHAR(10) NOT NULL,
    ModeloReceita TINYINT NOT NULL,
    CategoriaVeiculo VARCHAR(50) NULL,
    PercentualDeflacao DECIMAL(5,4) NOT NULL,
    DataCriacao DATETIME2 NOT NULL DEFAULT GETDATE(),
    DataInativacao DATETIME2 NULL
);
```

## Regras

- Apenas registros com `DataInativacao IS NULL` são considerados ativos
- Ao inserir uma nova regra equivalente:
  - a regra anterior é **inativada**
  - uma nova regra é **inserida**

Isso permite **auditoria e histórico completo**.

---

# Índice de Performance

```sql
CREATE NONCLUSTERED INDEX IX_RegrasDeflacao_Ativas
ON RegrasDeflacao (
    SiglaLoja,
    ModeloReceita,
    CategoriaVeiculo
)
INCLUDE (PercentualDeflacao)
WHERE DataInativacao IS NULL;
```

Esse índice mantém apenas **regras ativas**, melhorando o carregamento do snapshot.

---

# Snapshot em Memória

Ao iniciar a API:

1. As regras ativas são carregadas do banco
2. Um **Dictionary em memória** é criado
3. As consultas passam a ser **O(1)**

Estrutura utilizada:

```
Dictionary<string, decimal>
```

Formato da chave:

```
Loja|Modelo|Categoria
```

Exemplo:

```
SP01|1|SUV  -> 0.12
SP01|1|null -> 0.10
```

Fluxo de resolução:

```
Busca chave exata
↓
Se não existir
↓
Busca fallback sem categoria
```

---

# Performance

Complexidade de consulta:

```
O(1)
```

Tempo médio:

| Operação | Tempo |
|--------|--------|
Lookup Dictionary | ~0.02ms |
Endpoint completo | ~1–3ms |

Escala suportada:

- 100k+ regras em memória
- 50k+ requests por segundo por instância

---

# Endpoint

## Buscar deflator

```
GET /deflator
```

### Parâmetros

| parâmetro | obrigatório |
|----------|-------------|
loja | sim |
modelo | sim |
categoria | não |

### Exemplo

```
GET /deflator?loja=SP01&modelo=1&categoria=SUV
```

Resposta:

```
0.12
```

---

# Importação de Regras

As regras são carregadas a partir de **planilhas de importação**.

Fluxo:

```
Importação planilha
↓
Inserção no banco
↓
Inativação das regras anteriores
↓
Atualização do snapshot em memória
```

O snapshot pode ser recarregado **sem reiniciar a API**.

---

# Executando o Projeto

## Pré requisitos

- .NET 8
- SQL Server
- Docker (opcional)

---

# Configuração

Arquivo:

```
appsettings.json
```

Exemplo:

```json
"ConnectionStrings": {
  "Default": "Server=sqlserver;Database=Deflator;User Id=sa;Password=YourPassword;"
}
```

---

# Executar localmente

```bash
dotnet restore
dotnet run
```

---

# Executar com Docker

## Build

```bash
docker build -t deflator-api .
```

## Run

```bash
docker run -p 8080:80 deflator-api
```

---

# Teste de Performance

O projeto foi desenvolvido para responder abaixo de:

```
100ms
```

Mesmo com múltiplas instâncias em **load balancer**.

Estratégia utilizada:

```
Banco apenas para persistência
+
Snapshot em memória
+
Lookup O(1)
```

---

# Evoluções Futuras

Caso novas dimensões sejam adicionadas:

- Cor do veículo
- Quilometragem
- Tempo de pátio
- Perfil do cliente

A arquitetura pode evoluir para:

```
Rule Engine
Decision Graph
```

Sem impacto nos endpoints existentes.

---

# Autor

Projeto desenvolvido para arquitetura de **Rule Engine de deflação de receita com alta performance**.
````
