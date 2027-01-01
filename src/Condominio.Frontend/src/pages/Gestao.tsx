import { useState } from 'react'
import { Building2, Check, Ellipsis, Pencil, Plus, Search, Trash2 } from 'lucide-react'
import { edificios, moeda } from './demo'
import './gestao.css'

const aviso = 'Indisponível na demonstração'

function Acoes({ item }: { item: string }) {
  return (
    <div className="flex justify-center gap-1" title={aviso}>
      <button disabled aria-label={`Editar ${item}`}><Pencil size={18} /></button>
      <button disabled aria-label={`Excluir ${item}`}><Trash2 size={18} /></button>
    </div>
  )
}

function normalizar(texto: string) {
  return texto.normalize('NFD').replace(/\p{M}/gu, '').toLowerCase()
}

export function Gestao() {
  const [busca, setBusca] = useState('')
  const [selecionado, setSelecionado] = useState(edificios[0])
  const [codigo, setCodigo] = useState('')
  const filtrados = edificios.filter(({ nome, cidade }) =>
    normalizar(nome + ' ' + cidade).includes(normalizar(busca.trim())))
  const edificio = filtrados.includes(selecionado) ? selecionado : filtrados[0]
  const apartamentos = edificio?.apartamentos ?? []
  const apartamento = apartamentos.find(a => a.codigo === codigo) ?? apartamentos[0]
  const pagamentos = apartamento?.pagamentos ?? []

  return (
    <div className="gestao">
      <section className="edificios">
        <header>
          <h2>Edifícios</h2>
          <button disabled title={aviso} aria-label="Novo edifício"><Plus size={22} /></button>
        </header>
        <label className="mb-4 flex items-center gap-3 rounded-lg border border-input p-3 focus-within:ring-2 focus-within:ring-primary">
          <Search size={20} />
          <input type="search" aria-label="Buscar edifício" placeholder="Buscar edifício"
            className="min-w-0 flex-1 outline-none" value={busca} onChange={e => setBusca(e.target.value)} />
        </label>
        {filtrados.map(item => (
          <div key={item.nome} className="edificio" data-selected={item === edificio}>
            <button aria-pressed={item === edificio} onClick={() => {
              if (item !== edificio) setCodigo('')
              setSelecionado(item)
            }}>
              <Building2 className="shrink-0" size={31} strokeWidth={1.6} />
              <span><strong>{item.nome}</strong><span className="mt-1 block text-sm text-muted-foreground">{item.cidade}</span></span>
            </button>
            <button disabled aria-label={`Opções de ${item.nome}`} title={aviso}><Ellipsis size={20} /></button>
          </div>
        ))}
        {!edificio && <p role="status">Nenhum edifício encontrado.</p>}
      </section>
      <section>
        <header>
          <h2>Apartamentos</h2>
          {edificio && <span>{edificio.nome}</span>}
          <button disabled title={aviso}><Plus size={18} />Novo apartamento</button>
        </header>
        {apartamentos.length ? (
          <div className="overflow-x-auto">
            <table aria-label="Apartamentos">
              <thead><tr><th>Código</th><th>Andar</th><th>Metragem</th><th>Quartos</th><th>Ações</th></tr></thead>
              <tbody>{apartamentos.map(item => (
                <tr key={item.codigo} data-selected={item === apartamento}
                  onClick={() => setCodigo(item.codigo)}>
                  <td>
                    <button className="flex items-center gap-3 font-bold" aria-label={`Apartamento ${item.codigo}`}
                      aria-pressed={item === apartamento} onClick={() => setCodigo(item.codigo)}>
                      <span className="seletor">{item === apartamento && <Check size={14} strokeWidth={3} />}</span>
                      {item.codigo}
                    </button>
                  </td>
                  <td>{item.andar}º</td><td>{item.metragem} m²</td><td>{item.quartos}</td>
                  <td onClick={event => event.stopPropagation()}><Acoes item={`apartamento ${item.codigo}`} /></td>
                </tr>
              ))}</tbody>
            </table>
          </div>
        ) : <p>{edificio ? 'Nenhum apartamento cadastrado.' : 'Selecione um edifício.'}</p>}
      </section>
      <section>
        <header>
          <h2>Pagamentos</h2>
          {apartamento && <span>Apartamento {apartamento.codigo}</span>}
          <button disabled title={aviso}><Plus size={18} />Novo pagamento</button>
        </header>
        {pagamentos.length ? (
          <div className="overflow-x-auto">
            <table aria-label="Pagamentos">
              <thead><tr><th>Data</th><th>Valor</th><th>Ações</th></tr></thead>
              <tbody>{pagamentos.map(({ data, valor }) => (
                <tr key={data}><td>{data}</td><td>{moeda.format(valor)}</td>
                  <td><Acoes item={`pagamento de ${data}`} /></td></tr>
              ))}</tbody>
              <tfoot><tr><th>Total</th><td colSpan={2}>{moeda.format(pagamentos.reduce((soma, p) => soma + p.valor, 0))}</td></tr></tfoot>
            </table>
          </div>
        ) : <p>{apartamento ? 'Nenhum pagamento registrado.' : 'Selecione um apartamento.'}</p>}
      </section>
    </div>
  )
}
