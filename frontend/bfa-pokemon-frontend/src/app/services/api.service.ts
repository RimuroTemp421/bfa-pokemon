// src/app/services/api.service.ts
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

export interface PokemonListItem { name: string; url: string; }
export interface PokemonListResponse { count: number; page: number; pageSize: number; results: PokemonListItem[]; }
export interface PokemonDetail { id: number; name: string; height: number; weight: number; types: string[]; abilities: string[]; sprite?: string; }
export interface SuggestionResult { name: string; score: number; }



@Injectable({
  providedIn: 'root' // hace que Angular lo inyecte globalmente
})
export class ApiService {
  private base = environment.apiBaseUrl.replace(/\/$/, '') + '/api'; // p.ej. http://localhost:5000/api

  constructor(private http: HttpClient) {}

  getPokemonList(page = 1, pageSize = 20, search?: string, type?: string, ability?: string): Observable<PokemonListResponse> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());
    if (search) params = params.set('search', search);
    if (type) params = params.set('type', type);
    if (ability) params = params.set('ability', ability);
    return this.http.get<PokemonListResponse>(`${this.base}/pokemon`, { params });
  }

  getPokemonDetail(nameOrId: string): Observable<PokemonDetail> {
    return this.http.get<PokemonDetail>(`${this.base}/pokemon/${encodeURIComponent(nameOrId)}`);
  }

  getSuggestions(q: string, type?: string, ability?: string, limit = 10): Observable<SuggestionResult[]> {
    let params = new HttpParams()
      .set('q', q)
      .set('limit', limit.toString());
    if (type) params = params.set('type', type);
    if (ability) params = params.set('ability', ability);
    return this.http.get<SuggestionResult[]>(`${this.base}/suggestions`, { params });
  }
}
