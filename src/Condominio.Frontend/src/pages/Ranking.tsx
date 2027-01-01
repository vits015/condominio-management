import { Mensagem } from '@/components/Mensagem'
import { useValidacao } from '@/hooks/useValidacao'
import { EstadoConsulta, Skeleton } from '@/components/EstadoConsulta'
import { useCallback, useState } from 'react'
import { Shuffle } from 'lucide-react'
import { useConsulta } from '@/hooks/useConsulta'
import { consultarRanking } from '@/services/condominio'
import { Podio } from '@/components/Podio'

const dia = 86_400_000
const minimo = '1900-01-01'
const maximo = '2079-06-06'

interface CampoDataProps {
  titulo: string
  valor: string
  min: string
  max: string
  alterar: (data: string) => void
}

function CampoData({ titulo, valor, min, max, alterar }: CampoDataProps) {
  // Representa o dia local em UTC para somar dias sem deslocamentos de fuso.
  const [hoje] = useState(() => {
    const agora = new Date()
    return Date.UTC(agora.getFullYear(), agora.getMonth(), agora.getDate())
  })

  function atalho(passada: boolean) {
    const inicio = Math.max(Date.parse(min), passada ? hoje - 365 * dia : hoje + dia)
    const fim = Math.min(Date.parse(max), passada ? hoje - dia : hoje + 365 * dia)
    const texto = passada ? 'Data passada aleatória' : 'Data futura aleatória'
    const disponivel = inicio <= fim

    function sortear() {
      const quantidade = (fim - inicio) / dia + 1
      const data = new Date(inicio + Math.floor(Math.random() * quantidade) * dia)
      alterar(data.toISOString().slice(0, 10))
    }

    return (
      <button type="button" disabled={!disponivel} onClick={sortear}
        title={disponivel ? 'Sortear em até 365 dias a partir de hoje' : 'A outra data do período impede este sorteio'}
        className="flex items-center gap-2 rounded-lg border border-input px-3 py-2 text-xs font-medium text-primary enabled:hover:bg-accent disabled:cursor-not-allowed disabled:opacity-50">
        <Shuffle size={14} aria-hidden="true" />{texto}
      </button>
    )
  }

  return (
    <div className="min-w-0">
      <label>{titulo}
        <input type="date" required min={min} max={max} value={valor} onChange={e => alterar(e.target.value)} />
      </label>
      <div role="group" aria-label={`Atalhos para ${titulo.toLowerCase()}`} className="mt-2 flex flex-wrap gap-2">
        {atalho(true)}
        {atalho(false)}
      </div>
    </div>
  )
}

export function Ranking() {
  const { aviso, limpar, onInvalid } = useValidacao()
  const [inicio, setInicio] = useState('')
  const [fim, setFim] = useState('')
  const [periodo, setPeriodo] = useState<{ inicio: string, fim: string }>()
  const consultar = useCallback((signal: AbortSignal) =>
    consultarRanking(periodo!.inicio, periodo!.fim, signal), [periodo])
  const { dados, erro, carregando, recarregar } = useConsulta(periodo ? consultar : null)

  return (
    <div className="ranking">
      <p className="sr-only">Os três apartamentos com maior total pago no período.</p>
      <form onInvalid={onInvalid} onChange={limpar} className="formulario filtros-ranking rounded-xl border border-input bg-card p-4"
        onSubmit={event => { event.preventDefault(); limpar(); setPeriodo({ inicio, fim }) }}>
        <CampoData titulo="Data inicial" valor={inicio} min={minimo} max={fim || maximo}
          alterar={data => { limpar(); setInicio(data); setPeriodo(undefined) }} />
        <CampoData titulo="Data final" valor={fim} min={inicio || minimo} max={maximo}
          alterar={data => { limpar(); setFim(data); setPeriodo(undefined) }} />
        <button disabled={carregando} className="rounded-lg bg-primary px-5 py-3 font-semibold text-white">
          {carregando ? 'Consultando…' : 'Consultar'}
        </button>
      </form>
      {carregando && <Skeleton formato="ranking" />}
      {aviso.texto && <Mensagem key={aviso.tentativa} tipo="aviso" texto={aviso.texto} />}
      {erro && <EstadoConsulta texto={erro} tentarNovamente={recarregar} />}
      {dados?.length === 0 && <EstadoConsulta texto="Nenhum pagamento encontrado no período." />}
      {dados && dados.length > 0 && <Podio dados={dados} />}
    </div>
  )
}
