import { ItemNotaFiscalDTO } from "./ItemNotaFiscalDTO";

export interface NotaFiscalResponseDTO {
  numero: number;
  dataEmissao: string;
  status: string;
  itens: ItemNotaFiscalDTO[];
}