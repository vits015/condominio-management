export interface Cidade {
  codigo: number
  nome: string
  estado: string
}

// Os contratos de criação e atualização têm os mesmos campos.
export interface DadosEdificio {
  nome: string
  andares: number
  codigoCidade: number
}

export interface Edificio extends DadosEdificio {
  codigo: number
  nomeCidade: string
  estado: string
}

export interface DadosApartamento {
  codigoEdificio: number
  metragem: number
  andar: number
  numeroQuartos: number
}

export interface Apartamento extends DadosApartamento {
  codigo: number
  nomeEdificio: string
}

export interface DadosPagamento {
  codigoApartamento: number
  dataPagamento: string
  valorPagamento: number
}

export interface Pagamento extends DadosPagamento {
  codigo: number
}

export interface RankingCondominio extends DadosApartamento {
  posicao: number
  codigoApartamento: number
  nomeEdificio: string
  nomeCidade: string
  estado: string
  totalPago: number
}

export interface ProblemDetails {
  status?: number
  title?: string
  detail?: string
  errors?: Record<string, string[]>
  traceId?: string
  instance?: string
  type?: string
}
