import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterLinkWithHref } from '@angular/router';
import { Estoque } from './estoque/estoque';
import { AvatarModule } from 'primeng/avatar';
import { ButtonModule } from 'primeng/button';
import { ToolbarModule } from 'primeng/toolbar';
import { Faturamento } from "./faturamento/faturamento";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, AvatarModule, ButtonModule, ToolbarModule, RouterLinkWithHref],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('Korp.Front');
}
