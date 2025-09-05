import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PokemonListItem } from '../../services/api.service';

@Component({
  selector: 'app-pokemon-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pokemon-list.component.html',
  styleUrls: ['./pokemon-list.component.scss']
})
export class PokemonListComponent {   // 👈 el nombre de la clase DEBE ser este
  @Input() pokemons: PokemonListItem[] = [];

  getImageUrl(url: string): string {
    const id = url.split('/').filter(x => x).pop();
    return `https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/${id}.png`;
  }
}
