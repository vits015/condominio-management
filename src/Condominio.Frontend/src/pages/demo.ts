function apartamento(codigo: number, andar: number, metragem: number, quartos: number, valores: number[]) {
  return {
    codigo: String(codigo).padStart(3, '0'), andar, metragem, quartos,
    pagamentos: valores.map((valor, i) => ({ data: `10/0${5 - i}/2026`, valor })),
  }
}

export const edificios = [
  { nome: 'Residencial Atlântico', cidade: 'Salvador, BA', apartamentos: [
    apartamento(1, 5, 85, 2, [450, 450, 450]),
    apartamento(2, 6, 90, 3, [550, 520]),
    apartamento(3, 7, 120, 3, []),
  ] },
  { nome: 'Edifício Copacabana', cidade: 'Rio de Janeiro, RJ', apartamentos: [
    apartamento(4, 8, 110, 3, [650, 650, 650]),
    apartamento(5, 3, 74, 2, [385]),
  ] },
  { nome: 'Vista Verde', cidade: 'Curitiba, PR', apartamentos: [
    apartamento(6, 4, 68, 2, [400, 400]),
  ] },
  { nome: 'Solar das Flores', cidade: 'São Paulo, SP', apartamentos: [
    apartamento(7, 9, 145, 4, [820, 820]),
  ] },
  { nome: 'Parque Central', cidade: 'Belo Horizonte, MG', apartamentos: [] },
]

export const moeda = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })
