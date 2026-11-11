import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@gofit/shared/environments/environment';

// Catalog writes. Reads are shared by both apps through ExerciseService.
@Injectable({
  providedIn: 'root'
})
export class AdminExerciseService {
  baseUrl = environment.apiUrl + 'admin/';

  constructor(private http: HttpClient) {}

  createExercise(exercise: { name: string; description: string | null }) {
    return this.http.post<string>(this.baseUrl + 'exercises', exercise);
  }

  deleteExercise(id: string) {
    return this.http.delete(this.baseUrl + 'exercises/' + id);
  }
}
