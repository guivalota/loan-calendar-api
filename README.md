# LoanCalendar API

API REST para simulação de empréstimos no mercado brasileiro. Calcula parcelas nos modelos **SAC** e **PRICE**, aplica o **IOF** conforme a legislação vigente (Decreto 6.306/2007) e ajusta as datas de vencimento para **dias úteis**, respeitando feriados nacionais.

---

## Tecnologias

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 10.0 | Plataforma principal |
| ASP.NET Core | 10.0 | Framework da API REST |
| Swashbuckle (Swagger) | 10.x | Documentação interativa da API |
| xUnit | 2.9 | Testes unitários |
| C# | 13 | Linguagem |

---

## Estrutura do Projeto

```
loan-calendar-api/
├── Controllers/
│   ├── CalendarController.cs       # Endpoint de calendário de parcelas
│   └── SimulacaoController.cs      # Endpoint de simulação de empréstimo
├── Services/
│   ├── CalendarService.cs          # Geração e ajuste de datas por dias úteis
│   └── LoanSimulationService.cs    # Lógica financeira (SAC, PRICE, IOF)
├── Models/
│   ├── Modalidade.cs               # Enums: Modalidade (SAC/PRICE), TipoPessoa (PF/PJ)
│   ├── LoanSimulationRequest.cs    # Input da simulação
│   ├── LoanSimulationResponse.cs   # Output da simulação
│   ├── InstallmentDetail.cs        # Detalhe de cada parcela
│   ├── InstallmentDateRequest.cs   # Input do calendário
│   └── InstallmentDateResponse.cs  # Output do calendário
├── Utils/
│   └── FeriadosBrasil.cs           # Feriados nacionais fixos e móveis
└── LoanCalendar.Api.Tests/
    ├── CalendarServiceTests.cs
    ├── FeriadosBrasilTests.cs
    └── LoanSimulationServiceTests.cs
```

---

## Endpoints

### `POST /api/simulacao/emprestimo`

Simula um empréstimo completo com tabela de amortização, IOF e datas de vencimento.

**Request:**
```json
{
  "valorDesejado": 10000.00,
  "taxaJurosMensal": 0.025,
  "quantidadeParcelas": 12,
  "modalidade": "PRICE",
  "tipoPessoa": "PF",
  "dataPrimeiraParcela": "2025-02-10"
}
```

| Campo | Tipo | Obrigatório | Descrição |
|---|---|---|---|
| `valorDesejado` | decimal | Sim | Valor líquido que o cliente deseja receber |
| `taxaJurosMensal` | decimal | Sim | Taxa mensal (ex: `0.025` = 2,5%) |
| `quantidadeParcelas` | int | Sim | Número de parcelas (1–360) |
| `modalidade` | string | Sim | `"SAC"` ou `"PRICE"` |
| `tipoPessoa` | string | Não | `"PF"` (padrão) ou `"PJ"` |
| `dataPrimeiraParcela` | DateOnly | Não | Se informado, calcula datas ajustadas por dias úteis |

**Response:**
```json
{
  "valorSolicitado": 10336.19,
  "valorLiquidoRecebido": 10000.00,
  "valorIOF": 336.19,
  "iofDiario": 297.86,
  "iofAdicional": 38.33,
  "valorTotalPago": 13061.52,
  "totalJuros": 2725.33,
  "parcelas": [
    {
      "numero": 1,
      "dataVencimento": "2025-02-10",
      "saldoDevedor": 10336.19,
      "amortizacao": 838.96,
      "juros": 258.40,
      "valorParcela": 1097.36
    }
  ]
}
```

---

### `POST /api/calendario/parcelas`

Gera as datas de vencimento de parcelas ajustadas para dias úteis, sem calcular valores financeiros.

**Request:**
```json
{
  "quantidadeParcelas": 6,
  "diaDoMes": 10,
  "dataInicial": "2025-01-20"
}
```

**Response:**
```json
{
  "datas": [
    "2025-02-10",
    "2025-03-10",
    "2025-04-10",
    "2025-05-12",
    "2025-06-10",
    "2025-07-10"
  ]
}
```

> **Nota:** `2025-05-12` resulta de `2025-05-10` (sábado) + ajuste para segunda-feira.

---

## Lógica Financeira

### Modelos de Amortização

#### SAC — Sistema de Amortização Constante

A amortização do principal é **igual em todas as parcelas**. Os juros diminuem a cada período porque incidem sobre o saldo devedor, que decresce linearmente. Resultado: parcelas **decrescentes**.

```
Amortização  = Principal ÷ n
Saldo(i)     = Principal − (i−1) × Amortização
Juros(i)     = Saldo(i) × taxa_mensal
Parcela(i)   = Amortização + Juros(i)
```

**Exemplo** (R$10.000, 2,5%/mês, 3 parcelas):

| Parcela | Saldo Devedor | Amortização | Juros   | Total    |
|---------|---------------|-------------|---------|----------|
| 1       | R$10.000,00   | R$3.333,33  | R$250,00 | R$3.583,33 |
| 2       | R$6.666,67    | R$3.333,33  | R$166,67 | R$3.500,00 |
| 3       | R$3.333,34    | R$3.333,34  | R$83,33  | R$3.416,67 |

---

#### PRICE — Sistema Francês de Amortização

A parcela é **constante** (PMT). Os juros têm participação maior no início e menor no final; a amortização faz o caminho inverso. Resultado: parcelas **iguais**.

```
PMT = Principal × [ taxa × (1 + taxa)^n ] ÷ [ (1 + taxa)^n − 1 ]

Juros(i)       = Saldo(i−1) × taxa_mensal
Amortização(i) = PMT − Juros(i)
Saldo(i)       = Saldo(i−1) − Amortização(i)
```

**Exemplo** (R$10.000, 2,5%/mês, 3 parcelas — PMT ≈ R$3.595,02):

| Parcela | Saldo Devedor | Amortização  | Juros    | Total      |
|---------|---------------|--------------|----------|------------|
| 1       | R$10.000,00   | R$3.345,02   | R$250,00 | R$3.595,02 |
| 2       | R$6.654,98    | R$3.428,64   | R$166,37 | R$3.595,02 |
| 3       | R$3.226,34    | R$3.226,34   | R$80,66  | R$3.307,00* |

> *Última parcela ajustada para liquidar o saldo exato e eliminar desvios de arredondamento.

---

### IOF — Imposto sobre Operações Financeiras

Calculado conforme o **Decreto 6.306/2007**, com duas componentes:

#### IOF Adicional (fixo)
```
IOF_adicional = Principal × 0,38%
```

#### IOF Diário (variável)
```
Taxa diária PF = 0,0082% ao dia
Taxa diária PJ = 0,0041% ao dia
Dias considerados = min(n_parcelas × 30, 365)

IOF_diário = Principal × taxa_diária × dias
```

#### Total
```
IOF = IOF_adicional + IOF_diário
```

---

### Cálculo do Valor Bruto (Problema Inverso)

Quando o cliente informa o valor que deseja **receber** (valor líquido), o sistema calcula o valor que precisa ser **financiado** (valor bruto) para que, após o desconto do IOF, sobre exatamente o valor desejado.

Como o IOF é linear sobre o principal, a solução é direta:

```
k          = 0,0038 + taxa_diária × min(dias, 365)
ValorBruto = ValorLíquido ÷ (1 − k)
```

**Exemplo:** Cliente deseja receber R$10.000 (PF, 12 parcelas):
- `k = 0,0038 + 0,000082 × 360 = 0,03252`
- `ValorBruto = 10.000 ÷ (1 − 0,03252) ≈ R$10.336,19`
- `IOF = R$336,19`
- `ValorLíquido = R$10.336,19 − R$336,19 = R$10.000,00` ✓

---

### Calendário de Dias Úteis

As datas de vencimento são ajustadas para o próximo dia útil quando caem em:
- Fim de semana (sábado ou domingo)
- Feriado nacional

**Feriados fixos:** Ano Novo, Tiradentes, Dia do Trabalho, Independência, Nossa Senhora Aparecida, Finados, Proclamação da República, Natal.

**Feriados móveis** (calculados pelo Algoritmo de Gauss para a Páscoa):
- Segunda de Carnaval (Páscoa − 48 dias)
- Terça de Carnaval (Páscoa − 47 dias)
- Sexta-Feira Santa (Páscoa − 2 dias)
- Corpus Christi (Páscoa + 60 dias)

**Regra para data inicial:** se o dia-alvo no mês da `dataInicial` for anterior à própria `dataInicial`, a primeira parcela é deslocada para o mês seguinte.

---

## Executando o Projeto

```bash
# Restaurar dependências e compilar
dotnet build

# Rodar a API (Swagger abre em http://localhost:{porta})
dotnet run --project LoanCalendar.Api.csproj

# Executar todos os testes
dotnet test
```

A documentação interativa (Swagger UI) estará disponível na raiz da aplicação ao iniciar.

---

## Testes

O projeto possui **34 testes unitários** organizados em três classes:

| Classe | Testes | O que cobre |
|---|---|---|
| `CalendarServiceTests` | 6 | Geração de datas, ajuste de fim de semana, feriado em fim de semana, fevereiro bissexto, data inicial |
| `FeriadosBrasilTests` | 14 | Todos os feriados fixos de 2024, Carnaval, Sexta Santa, Corpus Christi, dias normais |
| `LoanSimulationServiceTests` | 14 | PRICE constante, SAC decrescente, soma de amortizações, IOF PF vs PJ, cap de 365 dias, problema inverso, integração com calendário |
