import { useEffect, useState } from 'react'
import { Sidebar } from '@/layouts/Sidebar'
import { Gestao } from '@/pages/Gestao'

export default function App() {
  const [hash, setHash] = useState(window.location.hash)
  const ranking = hash === '#ranking'

  useEffect(() => {
    function navigate() {
      setHash(window.location.hash)
      window.scrollTo(0, 0)
    }
    window.addEventListener('hashchange', navigate)
    return () => window.removeEventListener('hashchange', navigate)
  }, [])

  return (
    <div className="min-h-dvh lg:flex">
      <Sidebar current={ranking ? '#ranking' : '#gestao'} />
      <main className="mx-auto min-w-0 max-w-[1600px] flex-1 px-3 py-6 sm:px-5 xl:p-8">
        <h1 className="mb-6 text-2xl font-bold tracking-tight sm:text-3xl xl:mb-8 xl:text-4xl">
          {ranking ? 'Ranking de pagamentos' : 'Gestão de condomínios'}
        </h1>
        <div hidden={ranking}>
          <Gestao />
          <p className="mt-4 text-sm text-muted-foreground">
            Dados fictícios. Cadastro, edição e exclusão indisponíveis nesta prévia.
          </p>
        </div>
        {ranking && <p>A consulta dos três apartamentos com maior total pago por período estará disponível em breve.</p>}
      </main>
    </div>
  )
}
