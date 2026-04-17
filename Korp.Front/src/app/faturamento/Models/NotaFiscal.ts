import { ItemNota } from "./ItemNota";

export interface NotaFiscal {
  numero: number;
  status: string;
  dataEmissao: string;
  itens: ItemNota[];
}