import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Pagination } from '../models/pagination';
import { Exercise } from '../models/exercise';
import { environment } from '@gofit/shared/environments/environment';

// Read-only exercise catalog, available to any signed-in user. Writes live in the admin app.
@Injectable({
  providedIn: 'root'
})
export class ExerciseService {
  baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getExercise(id: string) {
    return this.http.get<Exercise>(this.baseUrl + 'exercises/' + id);
  }

  getExercises(params?: { pageNumber?: number; pageSize?: number; name?: string }) {
    let httpParams = new HttpParams();

    if (params?.pageNumber !== undefined) {
      httpParams = httpParams.set('pageNumber', params.pageNumber);
    }
    if (params?.pageSize !== undefined) {
      httpParams = httpParams.set('pageSize', params.pageSize);
    }
    if (params?.name) {
      httpParams = httpParams.set('name', params.name);
    }

    return this.http.get<Pagination<Exercise>>(this.baseUrl + 'exercises', { params: httpParams });
  }
}
