// src/app/components/search-bar/search-bar.component.ts
import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormControl } from '@angular/forms';
import { debounceTime, distinctUntilChanged, switchMap, catchError } from 'rxjs/operators';
import { of } from 'rxjs';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-search-bar',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './search-bar.component.html',
  styleUrls: ['./search-bar.component.scss']
})
export class SearchBarComponent {
  control = new FormControl<string>('');   // Control del input
  suggestions: any[] = [];                 // Lista de sugerencias
  @Output() search = new EventEmitter<string>(); // Evento de búsqueda

  constructor(private api: ApiService) {
    this.control.valueChanges.pipe(
      debounceTime(250),
      distinctUntilChanged(),
      switchMap((value: string | null) => {
        if (!value || value.length < 2) return of([]);
        return this.api.getSuggestions(value).pipe(catchError(() => of([])));
      })
    ).subscribe((res: any) => {
      this.suggestions = res || [];
    });
  }

  // Cuando el usuario selecciona una sugerencia
  onSelect(name: string) {
    this.search.emit(name);                          // Emitimos al padre
    this.suggestions = [];                           // Limpiamos la lista
    this.control.setValue(name, { emitEvent: false });// Rellenamos el input
  }

  // Si el usuario presiona Enter sin seleccionar
  onEnter() {
    const value = this.control.value?.trim();
    if (value) {
      this.search.emit(value);
      this.suggestions = [];
    }
  }
}
