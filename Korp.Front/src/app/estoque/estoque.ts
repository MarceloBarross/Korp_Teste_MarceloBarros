import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { ServiceEstoque } from './services/service-estoque';
import { Produto } from './Models/produto';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { FormsModule } from '@angular/forms';
import { ProdutoRequestDTO } from './DTOs/ProdutoRequestDTO';

@Component({
  selector: 'app-estoque',
  imports: [CommonModule, TableModule, ButtonModule, TagModule, DialogModule, InputTextModule, InputNumberModule, FormsModule],
  templateUrl: './estoque.html',
  styleUrl: './estoque.css',
})
export class Estoque implements OnInit {
  produtos: Produto[] = [];
  carregando = false;
  erro = '';
  
  salvando = false;
  submitted = false;
  form: ProdutoRequestDTO = { descricao: '', saldo: 0 };
  dialogVisivel = false;



  private produtoService = inject(ServiceEstoque);
  private destroyRef     = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef)
  
  constructor(){}

  abrirDialog() { this.submitted = false; this.form = { descricao: '', saldo: 0 }; this.dialogVisivel = true; }
  fecharDialog(): void {this.dialogVisivel = false;}

  salvar() {
    this.submitted = true;
    if (!this.form.descricao || this.form.saldo == null) return;
    this.salvando = true;
    this.produtoService.criar(this.form)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => { this.salvando = false; this.dialogVisivel = false; this.carregarProdutos(); },
        error: (err: Error) => { this.salvando = false; console.error(err.message); }
      });
    }


  ngOnInit(): void {
    this.carregarProdutos();
  }

  carregarProdutos(): void {
    this.carregando = true;

    this.produtoService.findAll()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (dados) => {
          this.cdr.markForCheck();
          this.produtos = dados;
          this.carregando = false;
        },
        error: () => {
          this.cdr.markForCheck();
          this.erro = 'Erro ao buscar produtos.';
          this.carregando = false;
        }
      });
  }

dialogReporVisivel = false;
repondoSaldo = false;
submittedRepor = false;
produtoSelecionado: Produto | null = null;
quantidadeRepor: number = 0;

abrirDialogRepor(produto: Produto): void {
  this.produtoSelecionado = produto;
  this.quantidadeRepor = 0;
  this.submittedRepor = false;
  this.dialogReporVisivel = true;
}

reporSaldo(): void {
  this.submittedRepor = true;
  if (!this.quantidadeRepor || this.quantidadeRepor <= 0) return;

  this.repondoSaldo = true;

  this.produtoService.atualizarSaldo(this.produtoSelecionado!.codigo, this.quantidadeRepor)
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
      next: () => {
        this.repondoSaldo = false;
        this.dialogReporVisivel = false;
        this.carregarProdutos();
      },
      error: (err: Error) => {
        this.repondoSaldo = false;
        console.error(err.message);
      }
    });
}
}