import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';
import { NotaFiscalRequestDTO } from '../DTOs/NotaFiscalRequestDTO';
import { NotaFiscalResponseDTO } from '../DTOs/NotaFiscalResponseDTO';



@Injectable({ providedIn: 'root' })
export class ServiceFaturamento {
  private readonly apiUrl = 'http://localhost:5115/api/notafiscal';
  private readonly http = inject(HttpClient);

  listarTodas(): Observable<NotaFiscalResponseDTO[]> {
    return this.http.get<NotaFiscalResponseDTO[]>(this.apiUrl).pipe(
      catchError(this.handleError)
    );
  }

  buscarPorNumero(numero: number): Observable<NotaFiscalResponseDTO> {
    return this.http.get<NotaFiscalResponseDTO>(`${this.apiUrl}/${numero}`).pipe(
      catchError(this.handleError)
    );
  }

  criar(dto: NotaFiscalRequestDTO): Observable<NotaFiscalResponseDTO> {
    return this.http.post<NotaFiscalResponseDTO>(this.apiUrl, dto).pipe(
      catchError(this.handleError)
    );
  }

  imprimir(numero: number): Observable<NotaFiscalResponseDTO> {
    return this.http.patch<NotaFiscalResponseDTO>(
      `${this.apiUrl}/${numero}/imprimir`,
      null
    ).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let mensagemExibicao = 'Ocorreu um erro inesperado.';

    if (error.error) {
        if (error.error.mensagem) {
            mensagemExibicao = error.error.mensagem;
        } 
        else if (typeof error.error === 'string') {
            mensagemExibicao = error.error;
        }
    } 
    
    else if (error.status === 0) {
        mensagemExibicao = 'Não foi possível conectar ao servidor. Verifique sua conexão ou se a API está rodando.';
    }

    else {
        const mensagensStatus: Record<number, string> = {
            404: 'Recurso não encontrado no servidor.',
            500: 'Erro interno no processamento da API.',
        };
        mensagemExibicao = mensagensStatus[error.status] ?? error.message;
    }

    return throwError(() => new Error(mensagemExibicao));
  }
}
