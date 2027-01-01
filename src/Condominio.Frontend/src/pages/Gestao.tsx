import { useCallback, useState } from 'react'
import { Building2, Check, Pencil, Plus, Search, Trash2 } from 'lucide-react'
import { CadastroModal, type Cadastro, type Operacao } from '@/components/Cadastro'
import { useConsulta } from '@/hooks/useConsulta'
import { moeda } from '@/lib/api'
import * as api from '@/services/condominio'
import './gestao.css'

interface AcoesProps {
  cadastro: Cadastro
  codigo: number
  descricao: string
  abrir: (op: Operacao) => void
}

function Acoes({ cadastro, codigo, descricao, abrir }: AcoesProps) {
  return (
    <div className="acoes flex justify-center gap-1">
      <button onClick={() => abrir({ ...cadastro, codigo, descricao, acao: 'Editar' })}
        aria-label={`Editar ${descricao}`}><Pencil size={17} /></button>
      <button onClick={() => abrir({ ...cadastro, codigo, descricao, acao: 'Excluir' })}
        aria-label={`Excluir ${descricao}`}><Trash2 size={17} /></button>
    </div>
  )
}

function Estado({ consulta, vazio }: {
  consulta: { erro?: string, carregando: boolean, recarregar: () => void }
  vazio: string
}) {
  if (consulta.erro) return (
    <p role="alert">{consulta.erro} <button className="text-primary underline" onClick={consulta.recarregar}>Tentar novamente</button></p>
  )
  return <p role="status">{consulta.carregando ? 'Carregando…' : vazio}</p>
}

function normalizar(texto: string) {
  return texto.normalize('NFD').replace(/\p{M}/gu, '').toLowerCase()
}

function useDetalhes<T>(listar: (codigo: number, signal: AbortSignal) => Promise<T[]>, codigo?: number) {
  const consulta = useCallback((signal: AbortSignal) => listar(codigo!, signal), [listar, codigo])
  return useConsulta(codigo ? consulta : null)
}

export function Gestao() {
  const [busca, setBusca] = useState('')
  const [selecionado, setSelecionado] = useState<number>()
  const [codigo, setCodigo] = useState<number>()
  const [operacao, abrir] = useState<Operacao>()
  const [aviso, setAviso] = useState('')
  const lista = useConsulta(api.edificios.listar)
  const filtrados = (lista.dados ?? []).filter(({ nome, nomeCidade, estado }) =>
    normalizar([nome, nomeCidade, estado].join(' ')).includes(normalizar(busca.trim())))
  const edificio = filtrados.find(e => e.codigo === selecionado) ?? filtrados[0]
  const unidades = useDetalhes(api.apartamentos.listar, edificio?.codigo)
  const apartamentos = unidades.dados ?? []
  const apartamento = apartamentos.find(a => a.codigo === codigo) ?? apartamentos[0]
  const historico = useDetalhes(api.pagamentos.listar, apartamento?.codigo)
  const pagamentos = historico.dados ?? []

  function concluir(id?: number) {
    if (operacao?.tipo === 'edifício') {
      setBusca('')
      if (id || (operacao.acao === 'Excluir' && selecionado === operacao.codigo)) setSelecionado(id)
      lista.recarregar()
    } else if (operacao?.tipo === 'apartamento') {
      if (id || (operacao.acao === 'Excluir' && codigo === operacao.codigo)) setCodigo(id)
      unidades.recarregar()
    } else {
      historico.recarregar()
    }
    setAviso(id ? 'Registro salvo.' : 'Registro excluído.')
    abrir(undefined)
  }

  return (
    <>
    {operacao && <CadastroModal operacao={operacao} fechar={() => abrir(undefined)} concluir={concluir} />}
    {aviso && <div role="status" className="mb-3 flex justify-between rounded-lg bg-accent px-4 py-2">
      {aviso}<button aria-label="Fechar aviso" onClick={() => setAviso('')}>×</button>
    </div>}
    <div className="gestao">
      <section className="edificios">
        <header>
          <h2>Edifícios</h2>
          <button onClick={() => abrir({ tipo: 'edifício', acao: 'Novo' })} aria-label="Novo edifício"><Plus size={22} /></button>
        </header>
        <label className="mb-4 flex items-center gap-3 rounded-lg border border-input p-3 focus-within:ring-2 focus-within:ring-primary">
          <Search size={20} />
          <input type="search" aria-label="Buscar edifício" placeholder="Buscar edifício"
            className="min-w-0 flex-1 outline-none" value={busca} onChange={e => setBusca(e.target.value)} />
        </label>
        {filtrados.map(item => (
          <div key={item.codigo} className="edificio" data-selected={item === edificio}>
            <button aria-pressed={item === edificio} onClick={() => {
              if (item !== edificio) setCodigo(undefined)
              setSelecionado(item.codigo)
            }}>
              <Building2 className="shrink-0" size={31} strokeWidth={1.6} />
              <span><strong>{item.nome}</strong><span className="mt-1 block text-sm text-muted-foreground">{item.nomeCidade}, {item.estado}</span></span>
            </button>
            <Acoes cadastro={{ tipo: 'edifício' }} codigo={item.codigo} descricao={item.nome} abrir={abrir} />
          </div>
        ))}
        {!edificio && <Estado consulta={lista} vazio="Nenhum edifício encontrado." />}
      </section>
      <section>
        <header>
          <h2>Apartamentos</h2>
          {edificio && <span>{edificio.nome}</span>}
          <button disabled={!edificio} onClick={() => abrir({ tipo: 'apartamento', acao: 'Novo', edificio })}><Plus size={18} />Novo apartamento</button>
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
                  <td>{item.andar}º</td><td>{item.metragem.toLocaleString('pt-BR')} m²</td><td>{item.numeroQuartos}</td>
                  <td onClick={event => event.stopPropagation()}><Acoes cadastro={{ tipo: 'apartamento', edificio }} codigo={item.codigo} abrir={abrir} descricao={`apartamento ${item.codigo}`} /></td>
                </tr>
              ))}</tbody>
            </table>
          </div>
        ) : <Estado consulta={unidades} vazio={edificio ? 'Nenhum apartamento cadastrado.' : 'Selecione um edifício.'} />}
      </section>
      <section>
        <header>
          <h2>Pagamentos</h2>
          {apartamento && <span>Apartamento {apartamento.codigo}</span>}
          <button disabled={!apartamento} onClick={() => abrir({ tipo: 'pagamento', acao: 'Novo', apartamento })}><Plus size={18} />Novo pagamento</button>
        </header>
        {pagamentos.length ? (
          <div className="overflow-x-auto">
            <table aria-label="Pagamentos">
              <thead><tr><th>Data</th><th>Valor</th><th>Ações</th></tr></thead>
              <tbody>{pagamentos.map(({ codigo, dataPagamento, valorPagamento }) => {
                const data = dataPagamento.slice(0, 10).split('-').reverse().join('/')
                return (
                  <tr key={codigo}><td>{data}</td><td>{moeda.format(valorPagamento)}</td>
                    <td><Acoes cadastro={{ tipo: 'pagamento', apartamento }} codigo={codigo}
                      abrir={abrir} descricao={`pagamento #${codigo} de ${data} (${moeda.format(valorPagamento)})`} /></td></tr>
                )
              })}</tbody>
              <tfoot><tr><th>Total</th><td colSpan={2}>{moeda.format(pagamentos.reduce((soma, p) => soma + Math.round(p.valorPagamento * 100), 0) / 100)}</td></tr></tfoot>
            </table>
          </div>
        ) : <Estado consulta={historico} vazio={apartamento ? 'Nenhum pagamento registrado.' : 'Selecione um apartamento.'} />}
      </section>
    </div>
    </>
  )
}
