import { Mensagem } from '@/components/Mensagem'
import { EstadoConsulta, Skeleton } from '@/components/EstadoConsulta'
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

function normalizar(texto: string) {
  return texto.normalize('NFD').replace(/\p{M}/gu, '').toLowerCase()
}

function useDetalhes<P extends { codigo: number }, T>(
  listar: (codigo: number, signal: AbortSignal) => Promise<T[]>,
  pai: P | undefined,
) {
  // O título e as linhas pertencem sempre à mesma resposta.
  const consulta = useCallback(async (signal: AbortSignal) => {
    if (!pai) return
    return { pai, itens: await listar(pai.codigo, signal) }
  }, [listar, pai])
  return useConsulta(pai ? consulta : null)
}

export function Gestao() {
  const [busca, setBusca] = useState('')
  const [selecionado, setSelecionado] = useState<number>()
  const [codigo, setCodigo] = useState<number>()
  const [operacao, setOperacao] = useState<Operacao>()
  const [aviso, setAviso] = useState('')
  const lista = useConsulta(api.edificios.listar)
  const filtrados = (lista.dados ?? []).filter(({ nome, nomeCidade, estado }) =>
    normalizar([nome, nomeCidade, estado].join(' ')).includes(normalizar(busca.trim())))
  const edificio = filtrados.find(e => e.codigo === selecionado) ?? filtrados[0]
  const unidades = useDetalhes(api.apartamentos.listar, edificio)
  const detalhes = unidades.carregando ? unidades.dadosAnteriores : unidades.dados
  const edificioExibido = detalhes?.pai ?? edificio
  const apartamentos = detalhes?.itens ?? []
  const apartamento = apartamentos.find(a => a.codigo === codigo) ?? apartamentos[0]
  const historico = useDetalhes(api.pagamentos.listar, unidades.carregando ? undefined : apartamento)
  const aguardando = unidades.carregando || historico.carregando
  const extrato = aguardando ? historico.dadosAnteriores : historico.dados
  const apartamentoExibido = extrato?.pai ?? apartamento
  const pagamentos = extrato?.itens ?? []
  const selecionadoNaTabela = unidades.carregando ? extrato?.pai.codigo ?? apartamento?.codigo : apartamento?.codigo

  function abrir(proxima?: Operacao) {
    setAviso('')
    setOperacao(proxima)
  }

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
    setOperacao(undefined)
  }

  return (
    <>
    {operacao && <CadastroModal operacao={operacao} fechar={() => abrir(undefined)} concluir={concluir} />}
    {aviso && !operacao && <Mensagem tipo="sucesso" texto={aviso} fechar={() => setAviso('')} />}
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
        {lista.carregando ? <Skeleton formato="edificios" /> : !edificio && (
          <EstadoConsulta texto={lista.erro || 'Nenhum edifício encontrado.'}
            tentarNovamente={lista.erro ? lista.recarregar : undefined} />
        )}
      </section>
      <section className="detalhe" aria-busy={unidades.carregando} inert={unidades.carregando}>
        <header>
          <h2>Apartamentos</h2>
          {edificioExibido && <span>{edificioExibido.nome}</span>}
          <button disabled={!edificio} onClick={() => abrir({ tipo: 'apartamento', acao: 'Novo', edificio })}><Plus size={18} />Novo apartamento</button>
        </header>
        {apartamentos.length ? (
          <div key={edificioExibido.codigo} className="linhas">
            <table aria-label="Apartamentos">
              <thead><tr><th>Código</th><th>Andar</th><th>Metragem</th><th>Quartos</th><th>Ações</th></tr></thead>
              <tbody>{apartamentos.map(item => (
                <tr key={item.codigo} data-selected={item.codigo === selecionadoNaTabela}
                  onClick={() => setCodigo(item.codigo)}>
                  <td>
                    <button className="flex items-center gap-3 font-bold" aria-label={`Apartamento ${item.codigo}`}
                      aria-pressed={item.codigo === selecionadoNaTabela} onClick={() => setCodigo(item.codigo)}>
                      <span className="seletor">{item.codigo === selecionadoNaTabela && <Check size={14} strokeWidth={3} />}</span>
                      {item.codigo}
                    </button>
                  </td>
                  <td>{item.andar}º</td><td>{item.metragem.toLocaleString('pt-BR')} m²</td><td>{item.numeroQuartos}</td>
                  <td onClick={event => event.stopPropagation()}><Acoes cadastro={{ tipo: 'apartamento', edificio }} codigo={item.codigo} abrir={abrir} descricao={`apartamento ${item.codigo}`} /></td>
                </tr>
              ))}</tbody>
            </table>
          </div>
        ) : lista.carregando || (unidades.carregando && !detalhes) ? (
          <Skeleton formato="apartamentos" />
        ) : !edificio ? <p>Selecione um edifício.</p> : (
          <EstadoConsulta texto={unidades.erro || 'Nenhum apartamento cadastrado.'}
            tentarNovamente={unidades.erro ? unidades.recarregar : undefined} />
        )}
      </section>
      <section className="detalhe" aria-busy={aguardando} inert={aguardando}>
        <header>
          <h2>Pagamentos</h2>
          {apartamentoExibido && <span>Apartamento {apartamentoExibido.codigo}</span>}
          <button disabled={!apartamento} onClick={() => abrir({ tipo: 'pagamento', acao: 'Novo', apartamento })}><Plus size={18} />Novo pagamento</button>
        </header>
        {pagamentos.length ? (
          <div key={apartamentoExibido.codigo} className="linhas">
            <table aria-label="Pagamentos">
              <thead><tr><th>Data</th><th>Valor</th><th>Ações</th></tr></thead>
              <tbody>{pagamentos.map(({ codigo, dataPagamento, valorPagamento }) => {
                const data = dataPagamento.slice(0, 10).split('-').reverse().join('/')
                return (
                  <tr key={codigo}><td>{data}</td><td>{moeda.format(valorPagamento)}</td>
                    <td><Acoes cadastro={{ tipo: 'pagamento', apartamento: apartamentoExibido }} codigo={codigo}
                      abrir={abrir} descricao={`pagamento #${codigo} de ${data} (${moeda.format(valorPagamento)})`} /></td></tr>
                )
              })}</tbody>
              <tfoot><tr><th>Total</th><td colSpan={2}>{moeda.format(pagamentos.reduce((soma, p) => soma + Math.round(p.valorPagamento * 100), 0) / 100)}</td></tr></tfoot>
            </table>
          </div>
        ) : lista.carregando || (aguardando && !extrato) ? (
          <Skeleton formato="pagamentos" />
        ) : !apartamento ? <p>Selecione um apartamento.</p> : (
          <EstadoConsulta texto={historico.erro || 'Nenhum pagamento registrado.'}
            tentarNovamente={historico.erro ? historico.recarregar : undefined} />
        )}
      </section>
    </div>
    </>
  )
}
