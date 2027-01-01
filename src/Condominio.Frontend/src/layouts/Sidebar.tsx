import { useRef, useState } from 'react'
import { Building2, Menu, PanelLeftClose, PanelLeftOpen, Trophy, X } from 'lucide-react'
import { cn } from '@/lib/utils'

const links = [
  { href: '#gestao', label: 'Gestão', Icon: Building2 },
  { href: '#ranking', label: 'Ranking', Icon: Trophy },
]

function Skyline() {
  return (
    <svg aria-hidden="true" viewBox="0 0 240 224" fill="none" stroke="currentColor"
      strokeWidth="1.4" strokeLinejoin="round" className="mt-auto w-full text-sky-200">
      <path d="M1 218H239M26 218V110L58 94L86 106V218M58 94V218M78 102V54L108 42M108 106V24L153 4L188 24V218M153 4V218M188 134L205 126L227 136V218M205 126V218"/>
      {Array.from({ length: 13 }, (_, i) => (
        <g key={i} transform={`translate(0 ${i * 14})`}>
          <path d="M108 38L153 18L188 38"/>
          {i < 7 && <path d="M26 123L58 108L86 120"/>}
          {i < 5 && <path d="M188 148L205 140L227 150"/>}
        </g>
      ))}
      <path fill="var(--sidebar)" d="M86 218V113L113 100L139 112V218ZM17 197C-5 196 2 174 7 170C8 144 35 151 34 172C49 187 33 199 17 197Z"/>
      <path d="M113 100V218M17 218V179L23 172M17 188L10 180"/>
      {Array.from({ length: 7 }, (_, i) => <path key={i} transform={`translate(0 ${14*i})`} d="M86 126L113 114L139 126"/>)}
    </svg>
  )
}

function Brand({ compact = false }) {
  return (
    <div className="flex items-center gap-2 text-2xl font-bold tracking-tight">
      <svg viewBox="0 0 44 48" className="h-10 text-cyan-200" aria-hidden="true"
        stroke="currentColor" strokeWidth="3" strokeLinejoin="round" fill="none">
        <path d="M3 46V26L20 15V46M13 46V13L30 2V46M30 19L41 26V46"/>
      </svg>
      {!compact && 'CondoHub'}
    </div>
  )
}

export function Sidebar({ current }: { current: string }) {
  const [compact, setCompact] = useState(false)
  const drawer = useRef<HTMLDialogElement>(null)
  const Toggle = compact ? PanelLeftOpen : PanelLeftClose

  function navigation(collapsed: boolean) {
    return (
      <nav aria-label="Principal" className="my-8 grid gap-2">
        {links.map(({ href, label, Icon }) => (
          <a key={href} href={href} title={label} aria-label={label}
            aria-current={current === href ? 'page' : undefined}
            onClick={() => drawer.current?.close()}
            className={cn('flex items-center gap-4 rounded-lg p-4 font-semibold hover:bg-sidebar-accent aria-[current=page]:bg-primary',
              collapsed && 'justify-center px-0')}>
            <Icon size={22} />{!collapsed && label}
          </a>
        ))}
      </nav>
    )
  }

  return (
    <>
      <aside className={cn('sticky top-0 hidden h-dvh shrink-0 flex-col overflow-y-auto bg-sidebar px-3 py-6 text-white lg:flex',
        compact ? 'w-20' : 'w-56 xl:w-64')}>
        <div className={cn('flex items-center justify-between pl-2', compact && 'flex-col gap-4 pl-0')}>
          <Brand compact={compact} />
          <button aria-label={compact ? 'Expandir menu' : 'Recolher menu'} aria-expanded={!compact}
            onClick={() => setCompact(!compact)} className="rounded p-2 text-slate-300 hover:bg-sidebar-accent">
            <Toggle size={18} />
          </button>
        </div>
        {navigation(compact)}
        {!compact && <Skyline />}
      </aside>
      <header className="flex items-center justify-between bg-sidebar px-4 py-3 text-white lg:hidden">
        <Brand />
        <button aria-label="Abrir menu" className="p-2" onClick={() => drawer.current?.showModal()}><Menu /></button>
      </header>
      <dialog ref={drawer} aria-label="Navegação" className="m-0 h-dvh max-h-none w-64 bg-sidebar p-4 text-white backdrop:bg-black/40">
        <div className="flex items-center justify-between">
          <Brand />
          <button aria-label="Fechar menu" className="p-2" onClick={() => drawer.current?.close()}><X /></button>
        </div>
        {navigation(false)}
      </dialog>
    </>
  )
}
