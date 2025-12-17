# Calculadora (Blazor Server)

Aplicação de calculadora em **ASP.NET Core Blazor Server** que consome uma **API externa** para armazenar, listar e excluir cálculos.

## Tecnologias e arquitetura

- **Framework:** .NET 10 (TargetFramework `net10.0`).
- **UI:** Blazor Server com Bootstrap para layout responsivo.
- **Serviços:** `CalculationService` encapsula as chamadas **GET/POST/DELETE** para a API.
- **Configuração:**
	- `ApiKey` configurada em `appsettings.json` / `appsettings.Development.json` (valor padrão `GUTV5945`).
	- URL base da API (raiz): `http://intranet.pekus.com.br/calcapi`.
	- Recursos consumidos pelo app:
		- `POST   /api/Calculadora?apikey={ApiKey}`
		- `GET    /api/Calculadora?apikey={ApiKey}`
		- `DELETE /api/Calculadora?apikey={ApiKey}&id={id}`

## Como rodar o projeto

Pré‑requisitos:

- SDK do .NET compatível com `net10.0` instalado.

Passos (linha de comando):

```powershell
cd d:\Documents\Projetos\FreeLancer\Calculadora
dotnet restore
dotnet run --project .\TmpBlazor10\TmpBlazor10.csproj
```

Ou abra a solução `Calculadora.sln` no Visual Studio / VS Code e execute o projeto **TmpBlazor10**.

## Funcionalidades

- `/calculator` – tela de cálculo e armazenamento:
	- Entrada de **Valor A**, **Valor B** e seleção da **operação** (+, -, *, /).
	- Validação de campos obrigatórios e numéricos.
	- Execução do cálculo localmente.
	- Envio do resultado para a API (POST) e exibição da mensagem:
		- `"Dados armazenados com sucesso, ID de Armazenamento XXXX"`, em que `XXXX` é o `id` retornado pela API.
	- Limpeza dos campos após sucesso.

- `/history` – histórico de cálculos:
	- Consulta à API (GET) com exibição em tabela.
	- Valores numéricos formatados com **2 casas decimais**.
	- Data/hora no formato `dd/MM/yyyy HH:mm:ss`.
	- Botão para **excluir** um registro (DELETE) com confirmação e atualização automática da lista.

## Observações

- A API é consumida assumindo o contrato dos modelos `CalculationRequestModel` e `CalculationResponseModel`, que mapeiam os campos JSON `id`, `valorA`, `valorB`, `resultado`, `operacao` e `dataCalculo`.
- A ApiKey é enviada como parâmetro de **query string** (`apikey`) nas requisições, conforme o Swagger da API.
- Em ambiente **DEBUG**, o `CalculationService` ignora problemas de certificado/SSL do servidor para facilitar o desenvolvimento local; em produção, recomenda‑se usar certificados válidos.
