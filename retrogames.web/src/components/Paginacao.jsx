export default function Paginacao({ pagina, totalPaginas, mudarPagina }) {
 if (totalPaginas <= 1) return null
 const inicio = Math.max(1, Math.min(pagina - 2, totalPaginas - 4))
 const numeros = Array.from({ length: Math.min(5, totalPaginas) }, (_, i) => inicio + i)
 return <nav aria-label='Paginação do catálogo' className='mt-4'><ul className='pagination justify-content-center flex-wrap'><li className='page-item'><button className='page-link' disabled={pagina <= 1} onClick={() => mudarPagina(pagina-1)}>Anterior</button></li>{numeros.map(n => <li className={`page-item ${n === pagina ? 'active' : ''}`} key={n}><button className='page-link' aria-current={n === pagina ? 'page' : undefined} onClick={() => mudarPagina(n)}>{n}</button></li>)}<li className='page-item'><button className='page-link' disabled={pagina >= totalPaginas} onClick={() => mudarPagina(pagina+1)}>Próxima</button></li></ul></nav>
}
