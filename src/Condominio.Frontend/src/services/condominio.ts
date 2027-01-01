import { requisitar } from '@/lib/api'
import type {
  Apartamento, Cidade, Edificio, Pagamento, RankingCondominio,
  DadosApartamento, DadosEdificio, DadosPagamento,
} from '@/types/api'

function operacoes<T, Dados>(rota: string) {
  return {
    obter: (codigo: number, signal?: AbortSignal) =>
      requisitar<T>(`${rota}/${codigo}`, { signal }),
    criar: (dados: Dados) =>
      requisitar<{ codigo: number }>(rota, { method: 'POST', body: JSON.stringify(dados) }),
    atualizar: (codigo: number, dados: Dados) =>
      requisitar<void>(`${rota}/${codigo}`, { method: 'PUT', body: JSON.stringify(dados) }),
    excluir: (codigo: number) =>
      requisitar<void>(`${rota}/${codigo}`, { method: 'DELETE' }),
  }
}

export const cidades = {
  listar: (signal?: AbortSignal) => requisitar<Cidade[]>('cidades', { signal }),
}

export const edificios = {
  ...operacoes<Edificio, DadosEdificio>('edificios'),
  listar: (signal?: AbortSignal) => requisitar<Edificio[]>('edificios', { signal }),
}

export const apartamentos = {
  ...operacoes<Apartamento, DadosApartamento>('apartamentos'),
  listar: (codigoEdificio: number, signal?: AbortSignal) =>
    requisitar<Apartamento[]>(`edificios/${codigoEdificio}/apartamentos`, { signal }),
}

export const pagamentos = {
  ...operacoes<Pagamento, DadosPagamento>('pagamentos'),
  listar: (codigoApartamento: number, signal?: AbortSignal) =>
    requisitar<Pagamento[]>(`apartamentos/${codigoApartamento}/pagamentos`, { signal }),
}

export function consultarRanking(dataInicio: string, dataTermino: string, signal?: AbortSignal) {
  const periodo = new URLSearchParams({ dataInicio, dataTermino })
  return requisitar<RankingCondominio[]>('ranking?' + periodo, { signal })
}
