import { Mensagem } from '@/components/Mensagem'
import { useValidacao } from '@/hooks/useValidacao'
import { EstadoConsulta, Skeleton } from '@/components/EstadoConsulta'
import { useCallback, useEffect, useRef, useState, type FormEvent } from 'react'
import { useConsulta } from '@/hooks/useConsulta'
import { mensagem } from '@/lib/api'
import { apartamentos, cidades, edificios, pagamentos } from '@/services/condominio'
import type { Edificio, Apartamento, Pagamento } from '@/types/api'

export type Cadastro =
  | { tipo: 'edifício' }
  | { tipo: 'apartamento', edificio: Edificio }
  | { tipo: 'pagamento', apartamento: Apartamento }

export type Operacao = Cadastro & (
  | { acao: 'Novo' }
  | { acao: 'Editar' | 'Excluir', codigo: number, descricao: string }
)

const servicos = { edifício: edificios, apartamento: apartamentos, pagamento: pagamentos }

interface Props {
  operacao: Operacao
  fechar: () => void
  concluir: (codigo?: number) => void
}

export function CadastroModal({ operacao, fechar, concluir }: Props) {
  const dialog = useRef<HTMLDialogElement>(null)
  const [hoje] = useState(() => new Date().toLocaleDateString('sv-SE'))
  const [salvando, setSalvando] = useState(false)
  const { aviso, limpar, onInvalid } = useValidacao()
  const [erro, setErro] = useState('')
  const { tipo, acao } = operacao
  const codigo = acao === 'Novo' ? undefined : operacao.codigo
  const consultar = useCallback((signal: AbortSignal) =>
    servicos[tipo].obter(codigo!, signal), [tipo, codigo])
  const registro = useConsulta<Edificio | Apartamento | Pagamento>(acao === 'Editar' ? consultar : null)
  const lista = useConsulta(tipo === 'edifício' && acao !== 'Excluir' ? cidades.listar : null)
  const carregando = registro.carregando || lista.carregando
  const falha = registro.erro || lista.erro
  const semCidades = lista.dados?.length === 0
  const dados = registro.dados
  const edificio = dados && 'andares' in dados ? dados : undefined
  const apartamento = dados && 'metragem' in dados ? dados : undefined
  const pagamento = dados && 'dataPagamento' in dados ? dados : undefined

  useEffect(() => {
    const modal = dialog.current!
    modal.showModal()
    return () => modal.close()
  }, [])

  async function encerrar(aoFechar: () => void) {
    const modal = dialog.current
    if (!modal?.open || modal.dataset.fechando) return

    // Mantém o diálogo na camada modal até a saída terminar, inclusive ao usar Esc.
    modal.dataset.fechando = 'true'
    const saida = modal.getAnimations().filter(a =>
      a instanceof CSSTransition && a.transitionProperty === 'opacity')
    await Promise.allSettled(saida.map(a => a.finished))
    if (!modal.open) return
    modal.close()
    aoFechar()
  }

  async function salvar(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (salvando || carregando || semCidades || falha || dialog.current?.dataset.fechando) return
    const form = new FormData(event.currentTarget)
    const numero = (campo: string) => Number(form.get(campo))
    limpar()
    setSalvando(true)
    setErro('')
    try {
      if (acao === 'Excluir') {
        await servicos[tipo].excluir(operacao.codigo)
        await encerrar(() => concluir())
        return
      }
      let criado
      if (operacao.tipo === 'edifício') {
        const dto = {
          nome: String(form.get('nome')).trim(),
          andares: numero('andares'),
          codigoCidade: numero('cidade'),
        }
        if (codigo) await edificios.atualizar(codigo, dto)
        else criado = await edificios.criar(dto)
      } else if (operacao.tipo === 'apartamento') {
        const dto = {
          codigoEdificio: operacao.edificio.codigo,
          metragem: numero('metragem'),
          andar: numero('andar'),
          numeroQuartos: numero('quartos'),
        }
        if (codigo) await apartamentos.atualizar(codigo, dto)
        else criado = await apartamentos.criar(dto)
      } else {
        const data = String(form.get('data'))
        const dto = {
          codigoApartamento: operacao.apartamento.codigo,
          dataPagamento: pagamento?.dataPagamento.startsWith(data) ? pagamento.dataPagamento : data,
          valorPagamento: numero('valor'),
        }
        if (codigo) await pagamentos.atualizar(codigo, dto)
        else criado = await pagamentos.criar(dto)
      }
      const id = criado?.codigo ?? codigo
      await encerrar(() => concluir(id))
    } catch (e) {
      setErro(mensagem(e))
      setSalvando(false)
    }
  }

  return (
    <dialog ref={dialog} aria-labelledby="titulo-cadastro" className="cadastro-modal m-auto w-md rounded-xl p-6 shadow-xl backdrop:bg-slate-950/40"
      onCancel={event => { event.preventDefault(); if (!salvando) void encerrar(fechar) }}>
      <h2 id="titulo-cadastro" className="mb-4 text-xl font-bold">{acao} {tipo}</h2>
      <form onSubmit={salvar} className="formulario" onInput={limpar}
        onInvalid={event => { setErro(''); onInvalid(event) }}>
        {carregando ? <Skeleton formato="formulario" /> :
          falha ? <EstadoConsulta texto={falha} tentarNovamente={registro.erro ? registro.recarregar : lista.recarregar} /> :
          semCidades ? <EstadoConsulta texto="Nenhuma cidade disponível para o cadastro." tentarNovamente={lista.recarregar} /> :
          acao === 'Excluir' ? <p>Confirma a exclusão de {operacao.descricao}? Esta ação é permanente.</p> :
          <fieldset disabled={salvando} className="grid gap-4">
            {operacao.tipo === 'edifício' && <>
              <label>Nome<input required name="nome" maxLength={50} pattern=".*\S.*" defaultValue={edificio?.nome} /></label>
              <label>Andares<input required name="andares" type="number" min="1" defaultValue={edificio?.andares} /></label>
              <label>Cidade<select required name="cidade" defaultValue={edificio?.codigoCidade ?? ''}>
                <option value="">Selecione uma cidade</option>
                {lista.dados?.map(c => <option key={c.codigo} value={c.codigo}>{c.nome}, {c.estado}</option>)}
              </select></label>
            </>}
            {operacao.tipo === 'apartamento' && <>
              <p>{operacao.edificio.nome}</p>
              <label>Andar<input required name="andar" type="number" min="0" max={operacao.edificio.andares} defaultValue={apartamento?.andar} /></label>
              <label>Metragem (m²)<input required name="metragem" type="number" min="0.01" step="0.01" defaultValue={apartamento?.metragem} /></label>
              <label>Quartos<input required name="quartos" type="number" min="0" defaultValue={apartamento?.numeroQuartos} /></label>
            </>}
            {operacao.tipo === 'pagamento' && <>
              <p>{operacao.apartamento.nomeEdificio} · Apartamento {operacao.apartamento.codigo}</p>
              <label>Data do pagamento<input required name="data" type="date" min="1900-01-01"
                max={hoje} defaultValue={pagamento?.dataPagamento.slice(0, 10)} /></label>
              <label>Valor (R$)<input required name="valor" type="number" min="0.01" step="0.01" defaultValue={pagamento?.valorPagamento} /></label>
            </>}
          </fieldset>}
        {aviso.texto && <Mensagem key={aviso.tentativa} tipo="aviso" texto={aviso.texto} />}
        {erro && <Mensagem tipo="erro" texto={erro} />}
        <div className="mt-6 flex justify-end gap-3">
          <button type="button" className="rounded-lg border px-4 py-2" disabled={salvando} onClick={() => encerrar(fechar)}>Cancelar</button>
          <button disabled={salvando || carregando || semCidades || !!falha}
            className={`rounded-lg px-4 py-2 text-white disabled:opacity-50 ${acao === 'Excluir' ? 'bg-destructive' : 'bg-primary'}`}>
            {salvando ? 'Aguarde…' : acao === 'Excluir' ? 'Excluir' : 'Salvar'}
          </button>
        </div>
      </form>
    </dialog>
  )
}
