import { useState, type InvalidEvent } from 'react'

export function useValidacao() {
  const [aviso, setAviso] = useState({ texto: '', tentativa: 0 })

  function onInvalid(event: InvalidEvent<HTMLFormElement>) {
    const campo = event.target
    if (!(campo instanceof HTMLInputElement || campo instanceof HTMLSelectElement)) return
    event.preventDefault()
    if (campo !== event.currentTarget.querySelector('input:invalid, select:invalid')) return

    campo.focus()
    const nome = campo.labels?.[0]?.firstChild?.textContent?.trim()
    const texto = nome ? `${nome}: ${campo.validationMessage}` : campo.validationMessage
    setAviso(anterior => ({ texto, tentativa: anterior.tentativa + 1 }))
  }

  function limpar() {
    if (aviso.texto) setAviso({ ...aviso, texto: '' })
  }

  return { aviso, limpar, onInvalid }
}
