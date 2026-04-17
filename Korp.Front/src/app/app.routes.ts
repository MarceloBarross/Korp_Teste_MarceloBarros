import { Routes } from '@angular/router';
import { Estoque } from './estoque/estoque';
import { Faturamento } from './faturamento/faturamento';

export const routes: Routes = [
    { 
    path: 'estoque', 
    component: Estoque,
    title: 'Controle de Estoque' // Título que aparece na aba do navegador
  },
  { 
    path: 'faturamento', 
    component: Faturamento,
    title: 'Gestão de Notas Fiscais'
  },
];
