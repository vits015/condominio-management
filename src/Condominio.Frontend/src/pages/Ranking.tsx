import { useCallback, useState } from 'react'
import { useConsulta } from '@/hooks/useConsulta'
import { consultarRanking } from '@/services/condominio'
import { moeda } from '@/lib/api'

export function Ranking() {
  const [inicio, setInicio] = useState('')
  const [fim, setFim] = useState('')
  const [periodo, setPeriodo] = useState<{ inicio: string, fim: string }>()
  const consultar = useCallback((signal: AbortSignal) =>
    consultarRanking(periodo!.inicio, periodo!.fim, signal), [periodo])
  const { dados, erro, carregando } = useConsulta(periodo ? consultar : null)

  return (
    <section className="rounded-xl border border-input p-5">
      <p>Os três apartamentos com maior total pago no período.</p>
      <form className="formulario my-6 flex flex-wrap items-end gap-4"
        onSubmit={event => { event.preventDefault(); setPeriodo({ inicio, fim }) }}>
        <label>Data inicial<input type="date" required min="1900-01-01" max="2079-06-06" value={inicio}
          onChange={e => { setInicio(e.target.value); setPeriodo(undefined) }} /></label>
        <label>Data final<input type="date" required min={inicio || '1900-01-01'} max="2079-06-06" value={fim}
          onChange={e => { setFim(e.target.value); setPeriodo(undefined) }} /></label>
        <button disabled={carregando} className="rounded-lg bg-primary px-5 py-3 font-semibold text-white">
          {carregando ? 'Consultando…' : 'Consultar'}
        </button>
      </form>
      {erro && <p role="alert" className="text-destructive">{erro}</p>}
      {dados?.length === 0 && <p role="status">Nenhum pagamento encontrado no período.</p>}
      <ol>{dados?.map(item => (
        <li key={item.codigoApartamento} className="flex flex-wrap items-center gap-4 border-t py-5">
          <span className="rounded-lg bg-accent p-3 text-xl font-bold text-accent-foreground">{item.posicao}º</span>
          <div>
            <h2 className="font-bold">{item.nomeEdificio} · Apartamento {item.codigoApartamento}</h2>
            <p className="text-sm text-muted-foreground">{item.nomeCidade}, {item.estado} · {item.andar}º andar · {item.metragem.toLocaleString('pt-BR')} m² · Quartos: {item.numeroQuartos}</p>
          </div>
          <strong className="ml-auto text-xl text-primary">{moeda.format(item.totalPago)}</strong>
        </li>
      ))}</ol>
    </section>
  )
}
