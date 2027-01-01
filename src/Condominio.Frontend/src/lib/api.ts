import type { ProblemDetails } from '@/types/api'

export class ErroApi extends Error {
  readonly status: number
  readonly problema?: ProblemDetails

  constructor(status: number, problema?: ProblemDetails) {
    const erros = Object.values(problema?.errors ?? {}).flat().join(' ')
    super(erros || problema?.detail || problema?.title ||
      (status === 404 ? 'Registro não encontrado.' : `Falha na comunicação com a API (HTTP ${status}).`))
    this.status = status
    this.problema = problema
  }
}

export async function requisitar<T>(rota: string, opcoes: RequestInit = {}): Promise<T> {
  let resposta: Response
  try {
    resposta = await fetch('/api/' + rota, {
      ...opcoes,
      headers: opcoes.body ? { 'Content-Type': 'application/json' } : undefined,
    })
  } catch (erro) {
    if (opcoes.signal?.aborted) throw erro
    throw new Error('Não foi possível conectar à API. Verifique se o servidor está em execução.')
  }

  if (!resposta.ok) {
    const problema = await resposta.json().catch(() => undefined)
    if (resposta.status >= 500 && !problema?.detail) {
      throw new ErroApi(resposta.status, { detail: 'Servidor indisponível. Não foi possível carregar os dados.' })
    }
    throw new ErroApi(resposta.status, problema)
  }
  if (resposta.status === 204) return undefined as T
  if (!resposta.headers.get('content-type')?.includes('json')) {
    throw new Error('Resposta inesperada. Verifique a configuração da API.')
  }
  return resposta.json()
}

export function mensagem(erro: unknown) {
  return erro instanceof Error ? erro.message : 'Ocorreu um erro inesperado.'
}

export const moeda = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })
