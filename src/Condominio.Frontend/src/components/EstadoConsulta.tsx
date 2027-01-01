import { RefreshCw } from 'lucide-react'
import './estadoConsulta.css'

type Formato = 'edificios' | 'apartamentos' | 'pagamentos' | 'ranking' | 'formulario'

export function Skeleton({ formato }: { formato: Formato }) {
  const lista = formato === 'edificios' || formato === 'ranking'
  const formulario = formato === 'formulario'
  const quantidade = formato === 'edificios' ? 5 : formato === 'apartamentos' ? 4 : 3

  return (
    <div role="status" className="skeleton min-h-0 overflow-hidden">
      <span className="sr-only">Carregando dados…</span>
      {Array.from({ length: quantidade }, (_, i) => (
        <div key={i} aria-hidden="true" className="flex items-center gap-4 py-3">
          {lista && <span className="size-10 shrink-0" />}
          <div className="grid flex-1 gap-2">
            <span className={formulario ? 'h-3 w-24' : i % 2 ? 'h-4 w-2/3' : 'h-4 w-4/5'} />
            {lista && <span className="h-3 w-1/2" />}
            {formulario && <span className="h-10" />}
          </div>
          {formato === 'apartamentos' && <span className="h-4 w-1/6" />}
          {!lista && !formulario && <span className="h-4 w-1/4" />}
          {!formulario && <span className={formato === 'edificios' ? 'size-5' : 'h-5 w-1/5'} />}
        </div>
      ))}
    </div>
  )
}

function Predinho({ erro }: { erro: boolean }) {
  return (
    <svg aria-hidden="true" viewBox="0 0 104 92" className="w-24 shrink-0 text-primary"
      fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
      <ellipse cx="50" cy="84" rx="38" ry="4" fill="currentColor" opacity=".12" stroke="none" />
      <path d="M41 19v-7h16v7M21 64q-9 5-8 12M77 64q9 5 8 12" />
      <rect x="21" y="20" width="56" height="62" rx="8" fill="var(--accent)" />
      <rect x="17" y="17" width="64" height="7" rx="3.5" fill="var(--card)" />
      {[30, 45, 60].map(x => <rect key={x} x={x} y="31" width="8" height="9" rx="2" fill="var(--card)" />)}
      <path d="M43 82V71q0-2 2-2h8q2 0 2 2v11" fill="var(--card)" />
      <g stroke="var(--foreground)">
        <path d="M36 51v3m26-3v3" strokeWidth="4" />
        <path d={erro ? 'M44 62q5-6 10 0' : 'M45 59q4 5 8 0'} />
      </g>
      <path d="M29 59h5m30 0h5" stroke="#fb8ea1" strokeWidth="3" />
      <g transform="translate(86 15) rotate(12)">
        <circle r="13" fill="var(--card)" />
        <path d={erro ? 'M0-6v7' : 'M-4-4a4 4 0 1 1 6 4Q0 1 0 2'} />
        <circle cy="6" r="1.4" fill="currentColor" stroke="none" />
      </g>
    </svg>
  )
}

export function EstadoConsulta({ texto, tentarNovamente }: {
  texto: string
  tentarNovamente?: () => void
}) {
  return (
    <div role={tentarNovamente ? 'alert' : 'status'}
      className="estado-consulta flex min-h-0 flex-col items-center gap-2 overflow-auto px-2 py-4 text-center text-sm text-muted-foreground">
      <Predinho erro={!!tentarNovamente} />
      <p className="max-w-sm wrap-anywhere">{texto}</p>
      {tentarNovamente && (
        <button type="button" onClick={tentarNovamente}
          className="flex shrink-0 items-center gap-2 rounded-lg px-3 py-2 font-semibold text-primary hover:bg-accent">
          <RefreshCw size={16} />Tentar novamente
        </button>
      )}
    </div>
  )
}
