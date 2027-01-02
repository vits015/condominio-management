# CondoHub

Aplicação web para gerenciar edifícios, apartamentos e pagamentos de condomínio. Na tela **Gestão**, selecionar um edifício atualiza os apartamentos disponíveis. Selecionar um apartamento exibe seus pagamentos e o total recebido. A tela **Ranking** compara os três apartamentos com maior soma de pagamentos no período escolhido.

[Execução local](#execução-local) · [Demonstração](#demonstração) · [Testes](#testes) · [Arquitetura](#arquitetura) · [API](#api) · [SQL do ranking](src/Condominio.Infrastructure/Persistence/StoredProcedures/sp_ranking_condominio.sql)

| Gestão · tema claro | Ranking · tema escuro |
| --- | --- |
| [![Gestão com edifícios, apartamentos e pagamentos](docs/imagens/gestao.png)](docs/imagens/gestao.png) | [![Ranking de pagamentos com pódio e tabela](docs/imagens/ranking.png)](docs/imagens/ranking.png) |

Capturas da interface com dados de demonstração. Clique em uma imagem para ampliá-la.

## Execução local

Os comandos abaixo usam **PowerShell** no Windows. Comece na pasta que contém `Condominio.slnx`. A API e a interface rodam em terminais separados.

### Pré-requisitos

- SDK do .NET 10 e runtime do ASP.NET Core 10. Também é possível usar um SDK mais recente com os runtimes do .NET 10 instalados.
- SQL Server em execução, com permissão para criar o banco e seus objetos. O ambiente de desenvolvimento usa SQL Server 2025.
- Node.js e npm. O frontend foi validado com Node.js 26.15.1 e npm 11.21.3.
- Git, caso esteja clonando o repositório.

### 1. Obter o código e restaurar os pacotes

Se já recebeu o código, pule os dois primeiros comandos.

```powershell
git clone https://github.com/vits015/condominio-management.git
cd condominio-management
dotnet restore Condominio.slnx
```

### 2. Configurar a conexão

O exemplo usa a instância padrão local do SQL Server e autenticação do Windows. Ajuste `Server` para sua instância, por exemplo `localhost\SQLEXPRESS`. Use um banco exclusivo para esta aplicação.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=CondominioDB;Trusted_Connection=True;TrustServerCertificate=True" --project src/Condominio.Web
```

O projeto Web já possui um `UserSecretsId`. A configuração acima fica fora do repositório e é carregada no ambiente `Development`. O exemplo de confiança no certificado é para desenvolvimento local.

### 3. Criar o banco e carregar os dados de demonstração

Verifique se a ferramenta do Entity Framework Core está disponível.

```powershell
dotnet ef --version
```

Se o comando não for encontrado, instale a ferramenta compatível com os pacotes do projeto.

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Aplique as migrations existentes antes de iniciar a API.

```powershell
dotnet ef database update --project src/Condominio.Infrastructure --startup-project src/Condominio.Web -- --environment Development
```

<details>
<summary>Alternativa pelo Visual Studio</summary>

Abra `Condominio.slnx` e execute no **Console do Gerenciador de Pacotes**.

```powershell
Update-Database -Project Condominio.Infrastructure -StartupProject Condominio.Web -Args '--environment Development'
```

</details>

A primeira migration cria as tabelas. A segunda instala a procedure `dbo.sp_ranking_condominio` a partir do [script SQL incorporado](src/Condominio.Infrastructure/Persistence/StoredProcedures/sp_ranking_condominio.sql). Não é necessário executar o script separadamente.

Com `Database:SeedEnabled` habilitado por padrão, o [seed](src/Condominio.Infrastructure/Persistence/Seeds/CondominioSeeder.cs) insere **5 cidades, 5 edifícios, 15 apartamentos e 60 pagamentos** em uma base nova. Se já existir qualquer cidade, o seed inteiro é ignorado. Os pagamentos de exemplo vão até 31/05/2026 às 18h30 e estão sujeitos à regra que impede datas futuras.

### 4. Iniciar a API no primeiro terminal

```powershell
dotnet dev-certs https --trust
dotnet run --project src/Condominio.Web --launch-profile https
```

Confirme o funcionamento em [GET /api/cidades](https://localhost:7132/api/cidades). A base de demonstração retorna cinco cidades. A documentação interativa está em [Scalar](https://localhost:7132/scalar/v1) e o contrato em [OpenAPI](https://localhost:7132/openapi/v1.json).

### 5. Iniciar a interface no segundo terminal

A partir da raiz do repositório, execute os comandos abaixo. O uso de `npm.cmd` evita problemas com o bloqueio de scripts `.ps1` no PowerShell.

```powershell
cd src/Condominio.Frontend
npm.cmd ci
npm.cmd run dev
```

Abra **[http://localhost:5173](http://localhost:5173)** ou a URL exibida pelo Vite. Mantenha os dois terminais em execução.

O [proxy do Vite](src/Condominio.Frontend/vite.config.ts) envia chamadas `/api` para `https://localhost:7132`. Se usar apenas o perfil `http` do backend, defina `$env:API_TARGET = "http://localhost:5265"` no segundo terminal antes de iniciar o Vite.

## Demonstração

1. Em **Gestão**, pesquise por **Atlântico**. Selecione o apartamento de 180,75 m² no 15º andar. Na base inicial, os cinco pagamentos de R$ 1.200,00 somam **R$ 6.000,00**.
2. Em **Ranking**, informe **01/01/2026** e **31/05/2026** e clique em **Consultar**. Faça essa consulta antes de alterar os pagamentos de demonstração.
3. Para verificar a inclusão do último dia, use **31/05/2026** nos dois campos. O primeiro colocado terá R$ 2.500,00, incluindo o pagamento das 18h30.

| Posição | Edifício | Cidade | Andar | Área | Total de janeiro a maio |
| ---: | --- | --- | ---: | ---: | ---: |
| 1º | Copacabana | Rio de Janeiro, RJ | 18º | 300 m² | R$ 12.500,00 |
| 2º | Paulista | São Paulo, SP | 20º | 250 m² | R$ 9.000,00 |
| 3º | Atlântico | Salvador, BA | 15º | 180,75 m² | R$ 6.000,00 |

### Como o ranking é calculado

O [RankingService](src/Condominio.Application/Services/RankingService.cs) descarta os horários dos filtros e valida o intervalo de 01/01/1900 a 06/06/2079, correspondente aos parâmetros `SMALLDATETIME`. O [RankingRepository](src/Condominio.Infrastructure/Repositories/RankingRepository.cs) executa a procedure com parâmetros via EF Core.

A consulta inclui o dia inicial e todos os pagamentos anteriores à meia-noite do dia seguinte ao término. Agrupa por código de apartamento, soma os valores e retorna até três resultados em ordem decrescente. Em caso de empate, o menor código de apartamento vem primeiro.

Para conferir diretamente no SQL Server, selecione o banco configurado e execute:

```sql
EXEC dbo.sp_ranking_condominio
    @dt_inicio = '20260101',
    @dt_termino = '20260531';
```

## Testes

Na raiz da solução, execute a suíte de testes unitários.

```powershell
dotnet test Condominio.slnx
```

Os [testes de domínio](tests/Condominio.Tests/Domain) cobrem validações e atualização das entidades. Os [testes de aplicação](tests/Condominio.Tests/Application) usam Moq para simular repositórios e a unidade de trabalho. São 52 casos de domínio e 27 de aplicação, executáveis sem SQL Server. A execução da procedure e a interface podem ser verificadas pelo roteiro de demonstração.

Para verificar o frontend após instalar as dependências, execute na raiz do repositório:

```powershell
npm.cmd --prefix src/Condominio.Frontend run lint
npm.cmd --prefix src/Condominio.Frontend run build
```

## Arquitetura

O backend é um monólito em camadas. A interface React consome a API REST com Fetch e cancela consultas que perderam relevância quando a seleção muda.

```mermaid
flowchart LR
    UI[React e TypeScript] -->|HTTP /api| Web[ASP.NET Core]
    Web --> App[Serviços de aplicação]
    App --> Dom[Entidades de domínio]
    App --> Repo[Interfaces de repositório]
    Infra[Infraestrutura EF Core] -. implementa .-> Repo
    Infra --> DB[(SQL Server)]
```

| Projeto | Responsabilidade |
| --- | --- |
| [Condominio.Frontend](src/Condominio.Frontend/src) | React, TypeScript, Vite e Tailwind CSS. Telas de gestão e ranking, formulários e temas claro e escuro. |
| [Condominio.Web](src/Condominio.Web) | Controllers, configuração da API, OpenAPI e tratamento de erros com Problem Details. |
| [Condominio.Application](src/Condominio.Application) | Serviços, DTOs, validações entre entidades e contratos de persistência. |
| [Condominio.Domain](src/Condominio.Domain) | Entidades e regras que cada objeto precisa respeitar. |
| [Condominio.Infrastructure](src/Condominio.Infrastructure) | Mapeamentos, repositórios, unidade de trabalho, migrations, seed e SQL. |

### Relacionamentos e regras de negócio

**Cidade → Edifício → Apartamento → Pagamento**. Cada nível pode ter vários registros no nível seguinte. As cidades são referências para o cadastro dos edifícios.

- Um edifício precisa ter pelo menos um andar. A quantidade de andares não pode ficar abaixo do maior andar ocupado.
- Apartamentos podem estar no térreo (andar zero) e ter zero quartos. A metragem deve ser positiva e ter até duas casas decimais.
- Pagamentos aceitam valores positivos com até duas casas decimais. O cadastro e a edição aceitam datas a partir de 01/01/1900, o mesmo limite inferior do ranking.
- O sistema considera que um pagamento representa um valor já recebido. Por isso, a API rejeita datas e horários posteriores ao momento atual do servidor. O ranking permite consultar períodos futuros e retorna apenas os pagamentos registrados no intervalo.
- A exclusão é bloqueada se o edifício tiver apartamentos ou se o apartamento tiver pagamentos vinculados.

## API

As 17 operações estão nos [controllers REST](src/Condominio.Web/Controllers/Api). O parâmetro `{codigo}` nas rotas de detalhe identifica o registro selecionado.

| Recurso | Método | Rota |
| --- | --- | --- |
| Cidades | GET | `/api/cidades` |
| Edifícios | GET, POST | `/api/edificios` |
| Edifício | GET, PUT, DELETE | `/api/edificios/{codigo}` |
| Apartamentos de um edifício | GET | `/api/edificios/{codigoEdificio}/apartamentos` |
| Novo apartamento | POST | `/api/apartamentos` |
| Apartamento | GET, PUT, DELETE | `/api/apartamentos/{codigo}` |
| Pagamentos de um apartamento | GET | `/api/apartamentos/{codigoApartamento}/pagamentos` |
| Novo pagamento | POST | `/api/pagamentos` |
| Pagamento | GET, PUT, DELETE | `/api/pagamentos/{codigo}` |
| Ranking | GET | [Exemplo de consulta](https://localhost:7132/api/ranking?dataInicio=2026-01-01&dataTermino=2026-05-31) |

Os cadastros retornam `201 Created` com o código gerado. Edições e exclusões bem-sucedidas retornam `204 No Content`. As respostas de erro incluem `400` para dados inválidos, `404` para registros inexistentes e `422` para violações das regras de negócio.

Para investigar uma exceção tratada pelo `GlobalExceptionHandler`, procure o `traceId` da resposta nos logs da API. O handler registra a mensagem original da exceção e a pilha de chamadas somente em builds `Debug` executadas no ambiente `Development`. A resposta HTTP mantém a mensagem definida para cada tipo de erro e nunca inclui a pilha de chamadas.

## Solução de problemas

| Sintoma | O que verificar |
| --- | --- |
| A API informa que falta `DefaultConnection` | Configure o segredo no projeto Web com o mesmo usuário que executará a API e as migrations. Use o ambiente `Development`. |
| O frontend informa que o servidor está indisponível | Abra a rota de cidades diretamente e confira se a porta da API corresponde ao destino do proxy. Reinicie o Vite após mudar `API_TARGET`. |
| A procedure não foi encontrada | Confira se o banco da conexão recebeu a migration `CreateRankingCondominioProcedure`. |
| O ranking está vazio | Confira o período e a presença dos pagamentos de demonstração. Uma base parcialmente preenchida pode ter impedido o seed. |

A aplicação foi preparada para execução local, sem autenticação de usuários. O proxy do Vite é uma configuração de desenvolvimento.

---

Desenvolvido por **Vitor Bittencourt** · [Portfólio](https://portfolio-vitor-leite.vercel.app)
