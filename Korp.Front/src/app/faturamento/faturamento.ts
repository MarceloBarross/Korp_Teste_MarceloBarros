import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { ButtonModule } from 'primeng/button';
import { ServiceFaturamento } from './service/service-faturamento';
import { NotaFiscal } from './Models/NotaFiscal';
import { NotaFiscalRequestDTO } from './DTOs/NotaFiscalRequestDTO';
import { ItemNotaFiscalDTO } from './DTOs/ItemNotaFiscalDTO';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { FormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({
  selector: 'app-faturamento',
  providers: [MessageService],
  imports: [CommonModule, TableModule, TagModule, ButtonModule, DialogModule, InputNumberModule, FormsModule, ToastModule],
  templateUrl: './faturamento.html',
  styleUrl: './faturamento.css',
})
export class Faturamento implements OnInit {
  notas: NotaFiscal[] = [];
  carregando = false;
  erro = '';
  imprimindo: number | null = null;

  private notaService  = inject(ServiceFaturamento);
  private destroyRef   = inject(DestroyRef);
  private messageService = inject(MessageService);

  dialogCriarVisivel = false;
  criandoNota = false;
  submittedNota = false;
  formNota: NotaFiscalRequestDTO = { itens: [] };
  novoItem: ItemNotaFiscalDTO = { codigoProduto: 0, quantidade: 0 };

  constructor(private cdr: ChangeDetectorRef){}

  readonly severityMap: Record<string, 'info' | 'success'> = {
    'Aberta':    'info',
    'Fechada':   'success'
  } as const;


  ngOnInit(): void {
    this.carregarNotas()
  }

  carregarNotas(){
    this.carregando = true;

    this.notaService.listarTodas()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (dados) => {
          this.carregando = false;
          this.notas = dados;
          this.cdr.markForCheck();
        },
        error: (err) => {
          this.carregando = false;
          this.cdr.markForCheck();
          this.messageService.add({ 
            severity: 'error', 
            summary: 'Erro de Negócio', 
            detail: 'Erro ao carregar notas',
            life: 5000
          });
        }
      });
  }

  imprimir(numero: number): void {
  this.imprimindo = numero;

  this.notaService.imprimir(numero)
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
      next: (notaAtualizada) => {
        const index = this.notas.findIndex(n => n.numero === numero);
        if (index !== -1) this.notas[index] = notaAtualizada; 
        this.imprimindo = null;
        this.cdr.markForCheck();
      },
      error: (err: Error) => {
        this.imprimindo = null;
        this.cdr.markForCheck();
          this.messageService.add({ 
            severity: 'error', 
            summary: 'Erro de Negócio', 
            detail: err.message,
            life: 5000
          });
      }
    });
  }

  criarNota(): void {
  this.submittedNota = true;
  if (this.formNota.itens.length === 0) return;

  this.criandoNota = true;

  this.notaService.criar(this.formNota)
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
      next: () => {
        this.criandoNota = false;
        this.dialogCriarVisivel = false;
        this.carregarNotas();
      },
      error: (err: Error) => {
        this.criandoNota = false;
        this.messageService.add({ 
            severity: 'error', 
            summary: 'Erro de Negócio', 
            detail: err.message,
            life: 5000
          });
      }
    });
  }

  abrirDialogCriar(): void {
  this.formNota = { itens: [] };
  this.novoItem = { codigoProduto: 0, quantidade: 0 };
  this.submittedNota = false;
  this.dialogCriarVisivel = true;
}

adicionarItem(): void {
  if (!this.novoItem.codigoProduto || this.novoItem.quantidade <= 0) return;
  this.formNota.itens.push({ ...this.novoItem });
  this.novoItem = { codigoProduto: 0, quantidade: 0 };
}

removerItem(index: number): void {
  this.formNota.itens.splice(index, 1);
}
}