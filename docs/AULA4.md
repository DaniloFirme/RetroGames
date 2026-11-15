# Aula 4 — API (Parte 1)

## Entrega

- [x] Inicialização com `.env`, porta 5080 e Swagger em Development.
- [x] RepositoryConfig singleton; repositórios, RepositorySet e Services scoped.
- [x] Envelope e consulta de plataformas por lista/id.
- [x] GlobalExceptionHandler: erros de negócio do catálogo e erro 500 genérico com log interno.
- [x] Listas de gêneros e condições, com ApiModels e mappers próprios.
- [x] Catálogo paginado com filtros e detalhe de jogos.
- [x] Cinco commits, um por etapa.

## Executar no Windows

Requer SDK .NET 10 e MySQL 8 em execução. Na raiz do projeto:

```powershell
git pull
dotnet build
dotnet test
```

Se ainda não existir `.env`, copie `.env.example` para `.env` e edite apenas a cópia, informando sua conexão local. Não envie esse arquivo ao GitHub. No Workbench, execute `database/001_criar_tabelas.sql` e `database/002_inserir_dados_exemplo.sql` apenas em um banco novo; se já executou esses scripts, use o banco existente.

```powershell
dotnet run --project RetroGames.WebApi
```

Abra http://localhost:5080/swagger e utilize **Try it out → Execute**. A aplicação procura `.env` no diretório atual e nos diretórios acima. Sem `ConnectionStrings__Default` configurada, ela encerra com uma mensagem explicando como configurar. O Swagger e o documento `/openapi/v1.json` são habilitados apenas em Development.

## Rotas

| Método | Rota | Resultado |
| --- | --- | --- |
| GET | /api/Plataforma | Lista de plataformas |
| GET | /api/Plataforma/{id} | Plataforma pelo id |
| GET | /api/Genero | Lista de gêneros |
| GET | /api/CondicaoJogo | Lista de condições |
| GET | /api/Jogo | Catálogo paginado |
| GET | /api/Jogo/{id} | Detalhe com descrição, ids e gêneros |

Exemplo: `/api/Jogo?busca=mario&idPlataforma=2&idGenero=1&pagina=1&tamanhoPagina=5`. Os filtros são opcionais; os padrões são página 1 e tamanho 12. A listagem sempre envia `incluirInativos: false` ao Service; esse parâmetro não integra o contrato público desta aula.

Os controllers recebem somente Services. Os mappers convertem os resultados para ApiModels. O Service preserva as regras e o Repository preserva o SQL. Na listagem, gêneros são nomes; no detalhe, são objetos com id e nome.

## Verificações executadas

- Compilação da solução sem erros/avisos e 37 testes xUnit/Moq aprovados.
- API executada em 5080 com banco MySQL 8.4.13 temporário, usando os scripts 001 e 002 do repositório.
- Carregamento do `.env` e falha clara na inicialização sem configuração.
- Swagger HTML e documento OpenAPI acessíveis por HTTP; seis rotas, todas GET.
- Listas, detalhes, filtros separados e combinados, página 2 distinta da página 1, total da paginação e exclusão de inativos da listagem.
- Plataforma 99: HTTP 404, código 100. Jogo 9999: HTTP 404, código 103.
- Paginação inválida ou query malformada: HTTP 400 dentro do envelope.
- MySQL temporário desligado: HTTP 500, código 1, mensagem genérica; exceção completa no log da API.

As verificações HTTP foram automatizadas, sem cliques manuais no Swagger. O banco usado foi temporário: o MySQL do computador do estudante não foi alterado. Para repetir os exemplos no Swagger, use as rotas de `RetroGames.WebApi/RetroGames.http`.

A dependência transitiva Microsoft.OpenApi foi fixada em 2.7.5 para incorporar a correção GHSA-v5pm-xwqc-g5wc apontada pelo restore. Não há credenciais nos arquivos versionados.

POST, PUT, DELETE, validators de gravação e autenticação ficam para as próximas aulas. Os códigos de negócio 100–105 seguem a decisão já aprovada na aula 3.
