import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';
import { Produto } from '../Models/produto';
import { ProdutoRequestDTO } from '../DTOs/ProdutoRequestDTO';


@Injectable({ providedIn: 'root' })
export class ServiceEstoque {
  private readonly apiUrl = "http://localhost:5185/api/produtos";
  private readonly http = inject(HttpClient);


  findAll(): Observable<Produto[]> {
    return this.http.get<Produto[]>(this.apiUrl).pipe(
      catchError(this.handleError)
    );
  }

  findByCodigo(codigo: number): Observable<Produto> {
    return this.http.get<Produto>(`${this.apiUrl}/${codigo}`).pipe(
      catchError(this.handleError)
    );
  }

  criar(dto: ProdutoRequestDTO): Observable<Produto> {
    return this.http.post<Produto>(this.apiUrl, dto).pipe(
      catchError(this.handleError)
    );
  }

  atualizarSaldo(codigo: number, quantidade: number): Observable<void> {
    const params = new HttpParams().set('quantidade', quantidade.toString());
    return this.http.patch<void>(`${this.apiUrl}/${codigo}/saldo`, null, { params }).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    const mensagens: Record<number, string> = {
      0:   'Sem conexão com o servidor.',
      404: 'Produto não encontrado.',
      400: 'Dados inválidos.',
      500: 'Erro interno no servidor.',
    };

    const mensagem = mensagens[error.status] ?? 'Erro desconhecido.';
    return throwError(() => new Error(mensagem));
  }
}