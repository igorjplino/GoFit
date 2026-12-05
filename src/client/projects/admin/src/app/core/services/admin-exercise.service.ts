import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@gofit/shared/environments/environment';
import { ExercisePayload } from '@gofit/shared/models/exercise';

// Catalog writes. Reads are shared by both apps through ExerciseService.
@Injectable({
  providedIn: 'root'
})
export class AdminExerciseService {
  baseUrl = environment.apiUrl + 'admin/';

  constructor(private http: HttpClient) {}

  createExercise(exercise: ExercisePayload) {
    return this.http.post<string>(this.baseUrl + 'exercises', exercise);
  }

  updateExercise(id: string, exercise: ExercisePayload) {
    return this.http.put(this.baseUrl + 'exercises/' + id, exercise);
  }

  deleteExercise(id: string) {
    return this.http.delete(this.baseUrl + 'exercises/' + id);
  }
}
