# Aula 7 — Front-end público

Implementadas as cinco etapas do roteiro, sem login, carrinho ou token antiforgery.

## Execução

Na raiz, configure o `.env` e o MySQL conforme a aula 6 e execute:

```powershell
dotnet run --project RetroGames.WebApi
```

Em outro terminal:

```powershell
cd retrogames.web
npm ci
npm run dev
```

Abra http://localhost:5173. O proxy `/api` aponta para http://localhost:5080; não foi adicionado CORS. Se mudar a porta da API, altere o destino no vite.config.js.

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
