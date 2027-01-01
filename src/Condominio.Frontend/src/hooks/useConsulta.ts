import { useEffect, useState } from 'react'
import { mensagem } from '@/lib/api'

type Consulta<T> = (signal: AbortSignal) => Promise<T>

// A função deve ser estável (serviço ou useCallback). null suspende a consulta.
export function useConsulta<T>(consulta: Consulta<T> | null) {
  const [versao, setVersao] = useState(0)
  const [resultado, setResultado] = useState<{
    consulta: Consulta<T>
    versao: number
    dados?: T
    erro?: string
  }>()

  useEffect(() => {
    if (!consulta) return
    const controle = new AbortController()
    const { signal } = controle
    consulta(signal).then(dados => {
      if (!signal.aborted) setResultado({ consulta, versao, dados })
    }).catch(erro => {
      if (!signal.aborted) setResultado({ consulta, versao, erro: mensagem(erro) })
    })
    return () => controle.abort()
  }, [consulta, versao])

  const atual = resultado?.consulta === consulta && resultado.versao === versao ? resultado : undefined
  return {
    dados: atual?.dados,
    dadosAnteriores: resultado?.dados,
    erro: atual?.erro,
    carregando: !!consulta && !atual,
    recarregar: () => setVersao(v => v + 1),
  }
}
