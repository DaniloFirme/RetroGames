# Aula 7 — Front-end público

Implementadas as cinco etapas do roteiro, sem login, carrinho ou token antiforgery.

## O que você precisa fazer agora

- [ ] Abrir a pasta RetroGames no VS Code (Arquivo → Abrir Pasta).
- [ ] Conferir que o serviço MySQL está iniciado, o banco retrogames tem os dados e o .env da raiz está configurado conforme a aula 6. Abrir apenas o Workbench não inicia necessariamente o serviço.
- [ ] Atualizar o código e iniciar a API no primeiro terminal.
- [ ] Iniciar o front-end no segundo terminal.
- [ ] Abrir o site no navegador e executar a conferência manual abaixo.

### Terminal 1 — na raiz, onde está RetroGames.sln

```powershell
git pull --ff-only
dotnet run --project RetroGames.WebApi
```

Espere aparecer `Now listening on: http://localhost:5080`. Deixe esse terminal aberto. Se aparecer erro, resolva-o antes de continuar; não compartilhe o conteúdo do .env.

### Terminal 2 — novo terminal na raiz do projeto

No VS Code, use Terminal → Novo Terminal. Execute:

```powershell
cd retrogames.web
npm ci
npm run dev
```

Espere aparecer `http://localhost:5173` e mantenha este terminal aberto também. Nas próximas vezes, sem mudanças nas dependências, basta executar `npm run dev` nessa pasta.

### Abrir o site

Digite **http://localhost:5173** na barra de endereços do navegador. Esse é o site RetroGames. **http://localhost:5080/swagger** é a página de testes da API, não a loja.

O site roda no seu próprio computador: o endereço localhost não é um link público para o professor. A tela pública não exige login. Nesta aula há catálogo e detalhes, sem carrinho ou administração no front-end.

O proxy `/api` aponta para http://localhost:5080; não foi adicionado CORS. Se mudar a porta da API, altere o destino no vite.config.js.

Se aparecer "Não foi possível conectar ao servidor", confira o terminal da API, o MySQL e o .env. Se o navegador disser que não consegue acessar o site, confira se `npm run dev` está rodando. Para encerrar os servidores, pressione Ctrl+C em cada terminal.

## Checklist de implementação

- [x] Etapa 1: Vite/React, Axios, Bootstrap, React Router, proxy e remoção do exemplo inicial.
- [x] Etapa 2: api.js centraliza Axios com cookies; serviços de leitura retornam data do envelope; erro de rede/envelope e preço em reais.
- [x] Etapa 3: Layout com navbar responsiva, Outlet e rodapé; catálogo, detalhe e página inexistente; estados acessíveis de carregamento/erro/vazio.
- [x] Etapa 4: busca, plataforma e gênero na URL; 12 itens por página; alteração de filtro reinicia página; cards com esgotado e paginação. As requisições anteriores são canceladas ao trocar filtros ou sair da página.
- [x] Etapa 5: detalhe com descrição opcional, gêneros, preço, estoque e erro do envelope para 404.
- [x] `npm run build` passou.
- [x] `npm test`: três testes passaram (contratos dos serviços com adapter simulado, mensagens de erro e moeda).
- [x] Nenhum componente importa Axios; nenhuma dependência ou saída de build é versionada.
- [ ] Conferir visualmente desktop/celular, menu, links e histórico no navegador. O navegador automatizado não pôde ser iniciado neste ambiente.
- [ ] Conferir com a API real e MySQL: proxy /api/Plataforma, busca, filtros, segunda página, ativos, erro 404 e indisponibilidade com Tentar novamente. Os testes com adapter não substituem essa integração.

## Conferência manual

1. Acesse /api/Plataforma pela porta 5173 e confira o envelope JSON.
2. No catálogo, selecione plataforma e gênero, busque por nome e confira a URL.
3. Avance a página e use Voltar do navegador; o filtro anterior deve reaparecer.
4. Busque um nome inexistente e confira o estado vazio.
5. Abra um cartão e /jogos/9999; confira dados e mensagem de erro.
6. Pare a API, recarregue e confira o erro; reinicie e clique em Tentar novamente.
7. Teste a largura de celular e o botão do menu.

O front-end não envia incluirInativos. A API continua responsável pela visibilidade e autorização.
