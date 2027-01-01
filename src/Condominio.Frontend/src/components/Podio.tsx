import type { PointerEvent } from 'react'
import type { RankingCondominio } from '@/types/api'
import { moeda } from '@/lib/api'
import './podio.css'

function Medalha({ posicao }: { posicao: number }) {
  return (
    <div className="medalha">
      <svg aria-hidden="true" viewBox="0 0 148 82" fill="currentColor">
        {[false, true].map(inverter => (
          <g key={String(inverter)} transform={inverter ? 'translate(148 0) scale(-1 1)' : undefined}>
            <path d="M44 78Q0 59 24 12" fill="none" stroke="currentColor" strokeWidth="1.5" />
            {Array.from({ length: 8 }, (_, i) => (
              <g key={i} transform={`rotate(${(i - 3) * -13} 60 38) translate(15 38)`}>
                <path d="M0 0Q-9-2-9-13Q-1-10 0 0M1 0Q9-2 9-13Q2-10 1 0" />
              </g>
            ))}
          </g>
        ))}
      </svg>
      <span>{posicao}º</span>
    </div>
  )
}

function Fachada({ posicao }: { posicao: number }) {
  const ouro = posicao === 1
  const prata = posicao === 2
  return (
    <svg className="fachada" aria-hidden="true" viewBox="0 0 280 140" preserveAspectRatio="none" fill="none"
      stroke="currentColor" strokeWidth="1.4" strokeLinejoin="round" strokeLinecap="round">
      <path fill="currentColor" stroke="none" opacity=".12"
        d="M0 87Q44 58 103 85T210 85T280 82V140H0Z" />
      <path fill="currentColor" stroke="none" opacity=".08"
        d="M0 110Q75 72 136 102T280 92V140H0Z" />
      <path d="M26 131H254" />
      {[false, true].map(inverter => (
        <g key={String(inverter)} transform={inverter ? 'translate(280 0) scale(-1 1)' : undefined}>
          {ouro ? (
            <path d="M60 131Q68 107 58 87Q64 108 64 131M58 87Q39 72 30 96Q39 84 58 87Q44 87 44 104Q51 91 58 87Q71 90 77 102Q78 84 58 87Q70 77 84 86Q71 69 58 87Q55 70 42 70Q51 75 58 87Z" />
          ) : (
            <path d="M60 131V104M60 119L52 111M60 114L68 105M60 123C35 120 39 98 49 98C53 76 76 88 73 103C88 116 69 125 60 123Z" />
          )}
          <path d="M30 131q0-9 8-7q3-12 13-2M76 131q0-12 8-8q5-13 14-4" />
        </g>
      ))}
      {ouro ? (
        <g>
          <path fill="var(--papel)" d="M86 131V44C126 33 154-5 190 26V131Z" />
          {Array.from({ length: 8 }, (_, i) => (
            <g key={i} transform={`translate(0 ${i * 10})`}>
              <path d="M86 48C126 37 154-1 190 30M82 54C125 43 154 5 194 36V40C154 9 125 47 82 58Z" />
            </g>
          ))}
          <path d="M79 131V120L140 101L197 111V131M104 131V117L124 111V131M144 131V107L176 112V131M160 110V131" fill="var(--papel)" />
        </g>
      ) : (
        <g>
          <path fill="var(--papel)" d="M97 131V41L152 15L187 35V131Z" />
          <path d="M152 15V131M97 48L152 23L187 42" />
          {Array.from({ length: 7 }, (_, i) => (
            <path key={i} transform={`translate(0 ${i * 11})`}
              d={prata ? 'M97 53L152 29L188 47V52L152 34L97 58ZM159 33V37M178 42V47' :
                'M104 51L146 32V37L104 56ZM158 33L181 46V51L158 38Z'} />
          ))}
          <path d="M91 131V120L151 103L191 115V131M110 131V120L136 113V131M151 104V131M167 131V115L182 119V131" fill="var(--papel)" />
        </g>
      )}
    </svg>
  )
}

// Mede a área fixa do item e transforma apenas o card interno.
function inclinar(event: PointerEvent<HTMLLIElement>) {
  if (event.pointerType !== 'mouse' || matchMedia('(prefers-reduced-motion: reduce)').matches) return
  const item = event.currentTarget
  const area = item.getBoundingClientRect()
  const x = (event.clientX - area.left) / area.width
  const y = (event.clientY - area.top) / area.height
  item.style.setProperty('--rx', `${(0.5 - y) * 9}deg`)
  item.style.setProperty('--ry', `${(x - 0.5) * 12}deg`)
  item.style.setProperty('--luz', `${x * 100}% ${y * 100}%`)
}

function codigo(valor: number) {
  return String(valor).padStart(3, '0')
}

export function Podio({ dados }: { dados: RankingCondominio[] }) {
  return (
    <>
      <ol className="podio" aria-label="Classificação por total pago">
        {dados.map(item => (
          <li key={item.codigoApartamento} data-posicao={item.posicao} onPointerMove={inclinar}>
            <div className="premio">
              <Medalha posicao={item.posicao} />
              <h2>{item.nomeEdificio}</h2>
              <p>Apto. {codigo(item.codigoApartamento)}</p>
              <strong>{moeda.format(item.totalPago)}</strong>
              <Fachada posicao={item.posicao} />
            </div>
          </li>
        ))}
      </ol>
      <section aria-labelledby="detalhamento" className="rounded-xl border border-input p-4">
        <h2 id="detalhamento" className="mb-2 text-xl font-bold">Detalhamento</h2>
        <div className="overflow-x-auto">
          <table className="detalhes-ranking" aria-labelledby="detalhamento">
            <thead><tr>
              <th>Posição</th><th>Edifício</th><th>Apto.</th><th>Cidade</th>
              <th>Andar</th><th>Área</th><th>Quartos</th><th>Total pago</th>
            </tr></thead>
            <tbody>{dados.map(item => (
              <tr key={item.codigoApartamento}>
                <th scope="row">{item.posicao}º</th>
                <td>{item.nomeEdificio}</td><td>{codigo(item.codigoApartamento)}</td>
                <td>{item.nomeCidade}, {item.estado}</td><td>{item.andar}º</td>
                <td>{item.metragem.toLocaleString('pt-BR')} m²</td><td>{item.numeroQuartos}</td>
                <td>{moeda.format(item.totalPago)}</td>
              </tr>
            ))}</tbody>
          </table>
        </div>
      </section>
    </>
  )
}
