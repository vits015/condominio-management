import { CircleAlert, CircleCheck, TriangleAlert, X } from 'lucide-react'
import './mensagem.css'

const icones = { erro: CircleAlert, aviso: TriangleAlert, sucesso: CircleCheck }

interface Props {
  tipo: keyof typeof icones
  texto: string
  fechar?: () => void
}

export function Mensagem({ tipo, texto, fechar }: Props) {
  const Icone = icones[tipo]
  return (
    <div className="mensagem" data-tipo={tipo} role={tipo === 'sucesso' ? 'status' : 'alert'} aria-atomic="true">
      <div className="overflow-hidden">
        <div className="mensagem-conteudo flex items-center gap-3 rounded-xl border p-3 text-sm font-medium">
          <Icone size={20} aria-hidden="true" className="shrink-0" />
          <span className="min-w-0 flex-1 wrap-anywhere">{texto}</span>
          {fechar && <button type="button" aria-label="Fechar aviso" className="rounded-md p-1 hover:bg-secondary"
            onClick={fechar}><X size={17} /></button>}
        </div>
      </div>
    </div>
  )
}
