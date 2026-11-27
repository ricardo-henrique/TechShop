# TechShop API

API REST de uma loja virtual, desenvolvida em ASP.NET Core. O projeto oferece cadastro e autenticação de usuários, catálogo de produtos e categorias, gerenciamento de endereços, sistema de cupons de desconto e fluxo de pedidos com permissões baseadas em papéis.

## Índice

- [Funcionalidades](#funcionalidades)
- [Tecnologias](#tecnologias)
- [Execução do projeto](#execução-do-projeto)
- [Autenticação e papéis](#autenticação-e-papéis)
- [Rotas](#rotas)
- [Limitação de requisições](#limitação-de-requisições)

## Funcionalidades

- Cadastro público de clientes e login com JWT.
- Renovação de tokens e logout, com invalidação do refresh token.
- Consulta e edição do próprio perfil; administração de usuários por administradores.
- Cadastro e gerenciamento de endereços do usuário autenticado.
- Consulta pública de produtos e categorias.
- Cadastro, edição e remoção de produtos e categorias por vendedores e administradores.
- Sistema de cupons de desconto com validação, controle de uso por usuário e cálculo de desconto em pedidos.
- Criação e consulta de pedidos pelo cliente; gerenciamento de pedidos por vendedores e administradores.
- Tratamento global de erros com respostas no formato `ProblemDetails`.

## Tecnologias

- C# e ASP.NET Core / .NET 10.
- Entity Framework Core e Pomelo para acesso ao MySQL.
- JWT Bearer para autenticação e autorização.
- OpenAPI e Scalar para documentação interativa da API em ambiente de desenvolvimento.
- Injeção de dependência e arquitetura organizada em controllers, serviços, repositórios, DTOs e entidades.

## Execução do projeto

### Pré-requisitos

- .NET 10 SDK.
- Uma instância MySQL acessível.

### Configuração

Configure a conexão e a chave JWT por variáveis de ambiente do PowerShell. Use credenciais próprias e não publique segredos no repositório:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=techshop_dev;User=SEU_USUARIO;Password=SUA_SENHA;"
$env:Jwt__Key = "SUBSTITUA_POR_UM_SEGREDO_FORTE"
```

O programa procura a chave JWT em `Jwt:Key` nos arquivos `appsettings*.json`. Se preferir usar variável de ambiente, configure `Jwt__Key`. A API não inicia sem essa chave.

### Restaurar e iniciar

Na raiz do repositório:

```powershell
dotnet restore .\TechShopApi\TechShopApi.csproj
dotnet run --project .\TechShopApi\TechShopApi.csproj
```

Com o perfil HTTP do `launchSettings.json`, a API fica disponível em `http://localhost:5247`. Em ambiente `Development`, a documentação interativa Scalar fica em `http://localhost:5247/scalar/v1`. O perfil HTTPS usa `https://localhost:7079`.

## Autenticação e papéis

As rotas protegidas usam JWT Bearer. Após o login, envie o token de acesso no cabeçalho:

```text
Authorization: Bearer <token>
```

Papéis existentes:

- `Customer`: consulta e mantém os próprios dados, valida e usa cupons, cria pedidos e consulta/cancela os próprios pedidos.
- `Seller`: gerencia produtos, categorias e cupons; consulta/atualiza pedidos.
- `Admin`: gerencia usuários, produtos, categorias, cupons e pedidos.

O cadastro público cria sempre um usuário `Customer`. Não há criação automática de um usuário `Admin` na inicialização; a promoção de papel é uma operação administrativa protegida.

## Rotas

`{id}` representa um identificador GUID. Nas tabelas, “Público” significa que não é necessário enviar token. Rotas protegidas também exigem o papel indicado quando aplicável.

### Autenticação — `/api/auth`

| Método | Rota | O que faz | Autenticação |
|---|---|---|---|
| `POST` | `/api/auth/register` | Cadastra um usuário como `Customer`. | Pública |
| `POST` | `/api/auth/login` | Valida e-mail e senha e retorna tokens e dados do usuário. | Pública |
| `POST` | `/api/auth/refresh` | Emite novos tokens usando o token de acesso expirado e o refresh token enviados no corpo. | Pública; tokens devem ser enviados no corpo |
| `POST` | `/api/auth/logout` | Invalida o refresh token do usuário autenticado. | Obrigatória |

### Usuários — `/api/users`

| Método | Rota | O que faz | Autenticação |
|---|---|---|---|
| `GET` | `/api/users/me` | Consulta o próprio perfil. | Obrigatória |
| `PUT` | `/api/users/me` | Atualiza nome e idade do próprio perfil. | Obrigatória |
| `GET` | `/api/users` | Lista todos os usuários. | `Admin` |
| `GET` | `/api/users/{id}` | Consulta um usuário pelo identificador. | `Admin` |
| `PATCH` | `/api/users/{id}/role` | Altera o papel do usuário (`Customer`, `Seller` ou `Admin`). | `Admin` |
| `DELETE` | `/api/users/{id}` | Remove um usuário. | `Admin` |

### Endereços — `/api/addresses`

Todas as operações abaixo atuam nos endereços do usuário autenticado.

| Método | Rota | O que faz | Autenticação |
|---|---|---|---|
| `GET` | `/api/addresses` | Lista os próprios endereços. | Obrigatória |
| `GET` | `/api/addresses/{id}` | Consulta um endereço próprio pelo identificador. | Obrigatória |
| `POST` | `/api/addresses` | Cadastra um endereço para o usuário autenticado. | Obrigatória |
| `PUT` | `/api/addresses/{id}` | Atualiza um endereço próprio. | Obrigatória |
| `DELETE` | `/api/addresses/{id}` | Remove um endereço próprio. | Obrigatória |

### Categorias — `/api/categories`

| Método | Rota | O que faz | Autenticação |
|---|---|---|---|
| `GET` | `/api/categories` | Lista as categorias. | Pública |
| `GET` | `/api/categories/{id}` | Consulta uma categoria. | Pública |
| `POST` | `/api/categories` | Cria uma categoria. | `Seller` ou `Admin` |
| `PUT` | `/api/categories/{id}` | Atualiza uma categoria. | `Seller` ou `Admin` |
| `DELETE` | `/api/categories/{id}` | Remove uma categoria. | `Seller` ou `Admin` |

### Produtos — `/api/products`

| Método | Rota | O que faz | Autenticação |
|---|---|---|---|
| `GET` | `/api/products` | Lista produtos com busca, filtros, ordenação e paginação. | Pública |
| `GET` | `/api/products/{id}` | Consulta os detalhes de um produto. | Pública |
| `POST` | `/api/products` | Cadastra um produto. | `Seller` ou `Admin` |
| `PUT` | `/api/products/{id}` | Atualiza um produto. | `Seller` ou `Admin` |
| `DELETE` | `/api/products/{id}` | Remove um produto. | `Seller` ou `Admin` |

Parâmetros opcionais de consulta para `GET /api/products`:

| Parâmetro | Descrição |
|---|---|
| `Search` | Busca por texto. |
| `CategoryId` | Filtra pelo GUID da categoria. |
| `MinPrice`, `MaxPrice` | Limites mínimo e máximo de preço. |
| `InStockOnly` | Quando `true`, retorna apenas produtos em estoque. |
| `SortBy` | Ordenação: `ReleaseDate`, `HighPrice` ou `LowPrice`. |
| `Page` | Página solicitada; padrão `1`. |
| `PageSize` | Itens por página; padrão `10`, máximo `100`. |

Exemplo: `GET /api/products?CategoryId=<guid>&InStockOnly=true&SortBy=LowPrice&Page=1&PageSize=10`.

### Pedidos — `/api/orders`

| Método | Rota | O que faz | Autenticação |
|---|---|---|---|
| `GET` | `/api/orders` | Lista todos os pedidos. | `Seller` ou `Admin` |
| `GET` | `/api/orders/{id}` | Consulta um pedido pelo identificador. | `Seller` ou `Admin` |
| `GET` | `/api/orders/my` | Lista os pedidos do cliente autenticado. | `Customer` |
| `POST` | `/api/orders` | Cria um pedido para o cliente autenticado, com endereço, itens e cupom opcional. | `Customer` |
| `PATCH` | `/api/orders/{id}/status` | Atualiza o status do pedido (`Pending`, `Paid`, `Shipped`, `Delivered` ou `Cancelled`). | `Seller` ou `Admin` |
| `PATCH` | `/api/orders/{id}/cancel` | Cancela um pedido próprio pendente. | `Customer` |

Ao criar um pedido via `POST /api/orders`, envie opcionalmente o campo `couponCode` no corpo da requisição. O cupom será validado, o desconto calculado e registrado no pedido. O mesmo cupom não pode ser usado duas vezes pelo mesmo cliente.

### Cupons — `/api/coupons`

| Método | Rota | O que faz | Autenticação |
|---|---|---|---|
| `GET` | `/api/coupons/validate/{code}` | Valida um cupom e calcula o desconto. Aceita `subtotal` opcional na query para simular o desconto. | `Customer` |
| `GET` | `/api/coupons` | Lista todos os cupons. | `Seller` ou `Admin` |
| `POST` | `/api/coupons` | Cria um novo cupom com código, percentual de desconto, valor mínimo pedido e data de expiração. | `Seller` ou `Admin` |
| `DELETE` | `/api/coupons/{id}` | Remove um cupom. | `Seller` ou `Admin` |

**Validações de cupom:**
- Código deve ser único e será armazenado em maiúsculas.
- Cupom deve estar ativo e não expirado.
- Cliente não pode usar o mesmo cupom duas vezes.
- Se definido um valor mínimo, o subtotal do pedido deve atingí-lo.
- Desconto é calculado como percentual do subtotal do pedido.

**Exemplo:** O cliente valida um cupom antes de criar o pedido:
```
GET /api/coupons/validate/DESCONTO10?subtotal=100
```
Retorna: desconto de 10%, valor final após desconto, taxa de expiração, etc.

## Limitação de requisições

A API limita as rotas dos controllers a 100 requisições por minuto por endereço IP. Ao exceder o limite, retorna HTTP `429 Too Many Requests`.
