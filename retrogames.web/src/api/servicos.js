import { api } from './api.js'
const ler = async (rota, config) => (await api.get(rota, config)).data.data
export const jogoApi = { listar: (params, signal) => ler('/Jogo', { params, signal }), buscarPorId: (id, signal) => ler(`/Jogo/${encodeURIComponent(id)}`, { signal }) }
export const plataformaApi = { listar: (signal) => ler('/Plataforma', { signal }) }
export const generoApi = { listar: (signal) => ler('/Genero', { signal }) }
export const condicaoJogoApi = { listar: (signal) => ler('/CondicaoJogo', { signal }) }
