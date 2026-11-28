import { test } from 'node:test'
import assert from 'node:assert/strict'
import { api } from '../src/api/api.js'
import { jogoApi, plataformaApi, generoApi, condicaoJogoApi } from '../src/api/servicos.js'
import { obterMensagemErro } from '../src/api/erros.js'
import { formatarPreco } from '../src/lib/formato.js'
test('serviços retornam data do envelope e preservam filtros', async () => {
 const chamadas = []
 api.defaults.adapter = async config => { chamadas.push(config); return { data: { responseCode: 0, data: { teste: true } }, status: 200, headers: {}, config } }
 assert.equal(api.defaults.baseURL, '/api'); assert.equal(api.defaults.withCredentials, true)
 const filtro = { busca: 'Mario', pagina: 2, tamanhoPagina: 12, idPlataforma: 1 }
 assert.deepEqual(await jogoApi.listar(filtro), { teste: true }); assert.deepEqual(chamadas[0].params, filtro)
 await jogoApi.buscarPorId(3); await plataformaApi.listar(); await generoApi.listar(); await condicaoJogoApi.listar()
 assert.deepEqual(chamadas.map(c => c.url), ['/Jogo','/Jogo/3','/Plataforma','/Genero','/CondicaoJogo'])
})
test('erros de rede, envelope 404 e falha sem envelope têm mensagens', () => {
 assert.equal(obterMensagemErro({}), 'Não foi possível conectar ao servidor.')
 assert.equal(obterMensagemErro({ response: { data: { errorMessage: 'Jogo não encontrado.' } } }), 'Jogo não encontrado.')
 assert.equal(typeof obterMensagemErro({ response: { data: '' } }), 'string')
})
test('preço usa reais e duas casas decimais', () => {
 assert.equal(formatarPreco(199.9).replace(/\s/g, ' '), 'R$ 199,90')
})
