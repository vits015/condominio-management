import { useEffect, useState } from 'react'
import { ArrowUpRight } from 'lucide-react'
import { flushSync } from 'react-dom'
import { Sidebar } from '@/layouts/Sidebar'
import { Gestao } from '@/pages/Gestao'
import { Ranking } from '@/pages/Ranking'

export default function App() {
  const [hash, setHash] = useState(window.location.hash)
  const ranking = hash === '#ranking'

  useEffect(() => {
    function navigate() {
      function trocarTela() {
        flushSync(() => setHash(window.location.hash))
        window.scrollTo(0, 0)
      }

      if (document.startViewTransition && !window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
        document.startViewTransition(trocarTela)
      } else {
        trocarTela()
      }
    }
    window.addEventListener('hashchange', navigate)
    return () => window.removeEventListener('hashchange', navigate)
  }, [])

  return (
    <div className="flex min-h-dvh flex-col lg:flex-row">
      <Sidebar current={ranking ? '#ranking' : '#gestao'} />
      <main className="mx-auto flex w-full min-w-0 max-w-[1600px] flex-1 flex-col px-3 py-6 sm:px-5 xl:p-8">
        <div className="tela">
          <h1 className="mb-6 text-2xl font-bold tracking-tight sm:text-3xl xl:mb-8 xl:text-4xl">
            {ranking ? 'Ranking de pagamentos' : 'Gestão de condomínios'}
          </h1>
          <div hidden={ranking}>
            <Gestao />
          </div>
          {ranking && <Ranking />}
        </div>
        <footer className="mt-auto pt-10 text-sm text-muted-foreground">
          <div className="flex flex-wrap items-center justify-center gap-x-4 gap-y-2 border-t pt-5">
            <span>Desenvolvido por Vitor Bittencourt</span>
            <a href="https://portfolio-vitor-leite.vercel.app" target="_blank" rel="noopener noreferrer"
              className="group inline-flex items-center gap-1 rounded font-medium text-primary hover:underline">
              Portfólio <ArrowUpRight size={16} aria-hidden="true" className="motion-safe:transition-transform motion-safe:group-hover:translate-x-0.5 motion-safe:group-hover:-translate-y-0.5" />
            </a>
          </div>
        </footer>
      </main>
    </div>
  )
}
