# Aula 5 — API (Parte 2)

## Checklist final

- [x] Etapa 1: FluentValidation, um validator por entrada de gravação e filtro global assíncrono.
- [x] Campo inválido, JSON malformado, corpo nulo e tipo incorreto: HTTP 400, código 3 e erros por campo em data.
- [x] Etapa 2: POST, PUT e DELETE de plataformas; criação com 201/Location, alteração com registro em data e exclusão com 200/envelope.
- [x] Etapa 3: POST e PUT de jogos com gêneros; DELETE desativa e mantém vínculos.
- [x] PUT permite reativar o jogo; POST sempre cria ativo. Decisão confirmada pelo estudante para resolver a contradição do material.
- [x] Id vem da rota na alteração, nunca do corpo; entrada de criação não expõe ativo ou data de cadastro.
- [x] Etapa 4: respostas 200/0, 201/0, 400/3, 404/100/103/104/105, 409/101/102 e 500/1 verificadas por HTTP.
- [x] 46 testes xUnit/Moq aprovados e solução compilada.
- [x] Operações HTTP testadas com MySQL 8.4.13 temporário, incluindo consulta direta às linhas e vínculos após reativação.
- [x] Controllers sem SQL, regras de negócio ou try/catch; formato nos validators, regras de dados nos Services.
- [x] Senhas não versionadas; `.env` continua ignorado.
- [x] Um commit por etapa.

As verificações HTTP foram automatizadas contra a API local; não foram cliques manuais no Swagger. Não houve alteração no banco do computador do estudante. O banco temporário foi encerrado ao final.

## Execução local

Com SDK .NET 10, MySQL ativo, banco populado e `.env` configurado, execute na raiz:

```powershell
git pull
dotnet build
dotnet test
dotnet run --project RetroGames.WebApi
```

Abra http://localhost:5080/swagger. Execute testes de gravação apenas em seu banco de desenvolvimento.

### Plataforma (POST e PUT)

```json
{"nome":"Plataforma de teste","fabricante":"Fabricante","anoLancamento":1990}
```

O id para PUT/DELETE é o retornado pelo POST. Nome e fabricante têm limite de 80 caracteres, conforme exemplo da aula 5; a estrutura anterior do banco não foi alterada.

### Jogo (POST)

```json
{"nome":"Jogo de teste","descricao":"Exemplo","anoLancamento":1990,"preco":25.50,"estoque":2,"idPlataforma":1,"idCondicaoJogo":1,"idsGeneros":[1,2]}
```

Use ids existentes. No PUT envie o recurso completo, incluindo `"ativo": true` ou `false`; esse campo é obrigatório na alteração. `IdsGeneros` recebe os ids e substitui os vínculos anteriores em transação. DELETE mantém a linha do jogo e seus gêneros.

Não são expostos endpoints PATCH. Login, autorização e status 401/403 entram na aula 6. As rotas de gravação permanecem abertas nesta etapa didática, conforme o roteiro.
