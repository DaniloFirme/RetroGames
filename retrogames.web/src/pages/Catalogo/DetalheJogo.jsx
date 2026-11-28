import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../lib/formato'
import { Carregando, MensagemErro } from '../../components/MensagensEstado'
export default function DetalheJogo() {
 const { id } = useParams()
 const [jogo, setJogo] = useState(null), [erro, setErro] = useState(''), [tentativa, setTentativa] = useState(0)
 useEffect(() => {
  const controller = new AbortController(); setJogo(null); setErro('')
  if (!/^\d+$/.test(id) || Number(id) < 1 || Number(id) > 2147483647) { setErro('Jogo não encontrado.'); return }
  jogoApi.buscarPorId(id, controller.signal).then(data => { if (!controller.signal.aborted) setJogo(data) }).catch(e => { if (!controller.signal.aborted) setErro(obterMensagemErro(e)) })
  return () => controller.abort()
 }, [id, tentativa])
 return <><Link to='/' className='d-inline-block mb-4'>← Voltar ao catálogo</Link>{erro ? <MensagemErro mensagem={erro} tentarNovamente={() => setTentativa(t => t+1)} /> : !jogo ? <Carregando /> : <article className='bg-white rounded-4 p-4 p-md-5'><p className='text-success fw-semibold'>{jogo.nomePlataforma}</p><h1 className='display-5 fw-bold'>{jogo.nome}</h1><p className='text-secondary'>{jogo.anoLancamento} · {jogo.descricaoCondicaoJogo}</p><div className='d-flex flex-wrap gap-2 mb-4'>{jogo.generos.map(g => <span className='badge text-bg-light' key={g.id}>{g.nome}</span>)}</div><div className='row g-4'><div className='col-md-8'><h2 className='h5'>Sobre o jogo</h2><p className='description'>{jogo.descricao?.trim() || 'Descrição não disponível.'}</p></div><div className='col-md-4 border-start'><p className='price'>{formatarPreco(jogo.preco)}</p><p className={jogo.estoque === 0 ? 'text-danger' : 'text-success'}>{jogo.estoque === 0 ? 'Esgotado' : `${jogo.estoque} unidades em estoque`}</p></div></div></article>}</>
}
