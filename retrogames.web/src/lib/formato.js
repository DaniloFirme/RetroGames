const reais = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })
export const formatarPreco = valor => reais.format(valor)
