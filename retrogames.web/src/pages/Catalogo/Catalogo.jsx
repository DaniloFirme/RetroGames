import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { jogoApi, plataformaApi, generoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { Carregando, MensagemErro, EstadoVazio } from '../../components/MensagensEstado'
import CardJogo from '../../components/CardJogo'
import Paginacao from '../../components/Paginacao'
const inteiro = valor => /^\d+$/.test(valor || '') && Number.isSafeInteger(Number(valor)) && Number(valor) > 0 ? Number(valor) : undefined
export default function Catalogo() {
 const [params, setParams] = useSearchParams()
 const busca = params.get('busca') || '', idPlataforma = inteiro(params.get('idPlataforma')), idGenero = inteiro(params.get('idGenero')), pagina = inteiro(params.get('pagina')) || 1
 const [texto, setTexto] = useState(busca), [listas, setListas] = useState(null), [dados, setDados] = useState(null), [erro, setErro] = useState(''), [erroListas, setErroListas] = useState(''), [tentativa, setTentativa] = useState(0)
 useEffect(() => setTexto(busca), [busca])
 useEffect(() => {
  const controller = new AbortController(); setErroListas('')
  Promise.all([plataformaApi.listar(controller.signal), generoApi.listar(controller.signal)]).then(([plataformas, generos]) => { if (!controller.signal.aborted) setListas({ plataformas, generos }) }).catch(e => { if (!controller.signal.aborted) setErroListas(obterMensagemErro(e)) })
  return () => controller.abort()
 }, [tentativa])
 useEffect(() => {
  const controller = new AbortController(); setDados(null); setErro('')
  jogoApi.listar({ busca, idPlataforma, idGenero, pagina, tamanhoPagina: 12 }, controller.signal).then(data => { if (!controller.signal.aborted) setDados(data) }).catch(e => { if (!controller.signal.aborted) setErro(obterMensagemErro(e)) })
  return () => controller.abort()
 }, [busca, idPlataforma, idGenero, pagina, tentativa])
 const mudar = (chave, valor) => { const novos = new URLSearchParams(params); valor ? novos.set(chave, valor) : novos.delete(chave); if (chave !== 'pagina') novos.set('pagina', '1'); setParams(novos) }
 const repetir = () => setTentativa(t => t + 1)
 return <><header className='hero'><small>O MELHOR DE OUTRAS GERAÇÕES</small><h1 className='display-5 fw-bold mt-2'>Seu próximo clássico está aqui.</h1><p className='mb-0'>Explore jogos, plataformas e histórias que continuam vivos.</p></header><section aria-label='Filtros' className='bg-white rounded p-4 mb-4'><form className='row g-3 align-items-end' onSubmit={e => { e.preventDefault(); mudar('busca', texto.trim()) }}><div className='col-md-5'><label htmlFor='busca' className='form-label'>Buscar jogo</label><div className='input-group'><input id='busca' className='form-control' value={texto} onChange={e => setTexto(e.target.value)} placeholder='Ex.: Mario' /><button className='btn btn-primary'>Buscar</button></div></div>{[['idPlataforma','Plataforma','plataformas',idPlataforma],['idGenero','Gênero','generos',idGenero]].map(([chave,label,lista,valor]) => <div className='col-md-3' key={chave}><label htmlFor={chave} className='form-label'>{label}</label><select id={chave} className='form-select' value={valor || ''} disabled={!listas} onChange={e => mudar(chave,e.target.value)}><option value=''>Todos</option>{listas?.[lista].map(item => <option key={item.id} value={item.id}>{item.nome}</option>)}</select></div>)}<div className='col-md-1'><button type='button' className='btn btn-link' onClick={() => { setTexto(''); setParams({}) }}>Limpar</button></div></form></section>{erroListas && <MensagemErro mensagem={erroListas} tentarNovamente={repetir} />}{erro ? <MensagemErro mensagem={erro} tentarNovamente={repetir} /> : !dados ? <Carregando /> : <><p className='text-secondary' aria-live='polite'>{dados.totalItens} jogos encontrados</p>{dados.itens.length === 0 ? <EstadoVazio /> : <div className='row g-4'>{dados.itens.map(jogo => <div className='col-sm-6 col-lg-4 col-xl-3' key={jogo.id}><CardJogo jogo={jogo} /></div>)}</div>}<Paginacao pagina={pagina} totalPaginas={dados.totalPaginas} mudarPagina={n => mudar('pagina',n)} /></>}</>
}
