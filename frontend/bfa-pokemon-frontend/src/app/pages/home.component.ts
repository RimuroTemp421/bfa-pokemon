import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SearchBarComponent } from '../components/search-bar/search-bar.component';
import { PokemonListComponent } from '../components/pokemon-list/pokemon-list.component';
import { ApiService, PokemonListItem } from '../services/api.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, SearchBarComponent, PokemonListComponent],
  templateUrl: './home.component.html'
})
export class HomeComponent {
  pokemons: PokemonListItem[] = [];

  constructor(private api: ApiService) {}

  onSearch(term: string) {
    this.api.getPokemonList(1, 10, term).subscribe((res) => {
      this.pokemons = res?.results ?? [];
    });
  }
}
