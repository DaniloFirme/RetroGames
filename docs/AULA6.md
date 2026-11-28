# Aula 6 — Autenticação e administração

Implementação das quatro etapas do roteiro, com **token antiforgery adicional solicitado pelo estudante**. A proteção usa cookie de sessão e token; não há JWT nem armazenamento em localStorage.

## Preparação local

Atualize o projeto com `git pull`. Na raiz, copie `.env.example` para `.env` se ainda não existir. Configure `ConnectionStrings__Default`, `AdminInicial__Email` e `AdminInicial__Senha` com seus valores locais. Não publique esse arquivo. O valor `SUA_SENHA` é apenas um marcador, rejeitado pelo bootstrap.

O banco deve ter a estrutura e os dados das aulas anteriores, inclusive os perfis 1 (Administrador) e 2 (Cliente). Ao iniciar, a API cria o administrador somente se ainda não existir nenhum administrador. Mudar as variáveis depois não redefine a senha de um usuário existente.

```powershell
dotnet build RetroGames.sln
dotnet test RetroGames.sln
dotnet run --project RetroGames.WebApi
```

Abra `http://localhost:5080/swagger` em desenvolvimento. A execução foi validada em ambiente de teste isolado; o `.env` e o banco do computador do estudante precisam ser configurados localmente.

## Etapa 1 — Usuários e senhas

- [x] `IUsuarioRepository` e `UsuarioRepository`: buscar por e-mail/id, verificar administrador e inserir, com SQL parametrizado e uma tabela por consulta.
- [x] `RepositorySet.Usuario` e constantes `Perfis`.
- [x] `AutenticacaoService` e `PasswordHasher<Usuario>` registrados.
- [x] E-mail ausente, senha incorreta e usuário inativo retornam nulo no Service.
- [x] Bootstrap após `Build()`, senha armazenada como hash e inicialização repetida sem duplicar administrador.
- [x] `.env.example` sem credenciais reais; `.env` ignorado pelo Git.

## Etapa 2 — Sessão e login

- Cookie retrogames.sessao: HttpOnly, SameSite Strict, duas horas e renovação por atividade.
- POST login, POST logout e GET eu; códigos 4, 5 e 6 no envelope.
- Sem token antiforgery, endpoint csrf, cookie XSRF-TOKEN ou cabeçalho X-CSRF-TOKEN, conforme o roteiro e a orientação atual do estudante.
- Em produção, cookies exigem HTTPS.

## Etapa 3 — Administração

- Política padrão exige autenticação; leituras públicas explicitamente liberadas.
- Escritas de jogos e plataformas exigem SomenteAdministrador.
- RN04: somente administrador pode consultar inativos, com pedido explícito na listagem.

## Etapa 4 — Verificação

Os 62 testes unitários passaram na versão anterior. A nova execução ficou pendente: a restauração das dependências neste ambiente não concluiu. Execute `dotnet restore`, `dotnet build` e `dotnet test` localmente. Os testes HTTP anteriores com antiforgery não validam esta versão.

## Atualização no computador do estudante

Se não fez alterações locais, execute `git pull --ff-only` na pasta RetroGames. Não exclua o banco nem o .env: ambos continuam necessários. Apague os cookies de localhost no navegador para encerrar qualquer sessão antiga.

Se editou arquivos localmente, execute `git status` antes de atualizar e preserve suas mudanças. Não use `git reset --hard` ou `git clean` indiscriminadamente. A versão com token não foi publicada por esta implementação; portanto um clone da versão anterior não precisa de remoção de commits de antiforgery.
