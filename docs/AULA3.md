# Aula 3 — Service

Implementação das quatro etapas do roteiro `03-Roteiro-Aula3-1.pdf`.

## Decisão sobre os materiais

O roteiro mais recente prevalece, conforme confirmação do estudante: os seis erros de negócio usam códigos 100 a 105. Referências inexistentes usam 404 e conflitos de plataforma usam 409. As mensagens foram reaproveitadas da especificação anterior. Nenhum código de resposta da futura API foi implementado nesta aula.

## Etapas

- [x] Catálogo `BusinessErrors` e exceção `BusinessRuleException`, com propriedade `Erro`.
- [x] `IPlataformaService` e `PlataformaService`: consulta, inclusão, alteração e exclusão; nome normalizado, duplicidade e proteção de plataformas com jogos.
- [x] Interfaces e Services de gêneros e condições, somente para leitura.
- [x] `IJogoService`, `JogoService` e `JogoDetalheServiceModel`: composição LINQ, filtro por gênero, paginação delegada ao Repository e desativação lógica.
- [x] Inclusão e alteração de jogo/vínculos em `TransactionScope`, com isolamento ReadCommitted e propagação assíncrona.

## Como funciona

Cada Service recebe somente `IRepositorySet`. O catálogo guarda `HttpStatusCode` como metadado; os Services não acessam controllers, `HttpContext`, SQL ou MySqlConnector.

A montagem dos detalhes faz quatro chamadas de leitura em lote: plataformas, condições, gêneros e vínculos dos jogos da página. O número de chamadas não cresce com a quantidade de jogos. O filtro por gênero transforma os vínculos em IDs distintos; uma lista vazia significa nenhum resultado, enquanto `null` significa ausência de filtro.

Ao inserir, o jogo recebe nome sem espaços externos, estado ativo e data UTC. Ao alterar, conserva estado e data de cadastro; os vínculos antigos são substituídos dentro da mesma transação. IDs repetidos de gênero são eliminados. Desativar mantém os vínculos.

## Verificação

Na raiz do repositório:

```sh
dotnet build RetroGames.sln
dotnet test RetroGames.sln
```

Os testes xUnit/Moq verificam erros, duplicidade concorrente, normalização, referências, filtro por gênero, consultas em lote e confirmação/aborto da transação ambiente em sucesso/falha.

Esses testes não acessam o MySQL: verificam o comportamento do Service e o ciclo da transação. A persistência e o rollback com banco real devem ser conferidos na integração com a API. Controllers, validators, autenticação e restrição de jogos inativos por perfil pertencem às aulas seguintes.
