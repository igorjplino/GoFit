import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@gofit/shared/environments/environment';
import { CreateWorkoutRequest, UpdateWorkoutRequest, Workout } from '@gofit/shared/models/workout-plan';

@Injectable({
  providedIn: 'root'
})
export class WorkoutService {
  baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getById(id: string) {
    return this.http.get<Workout>(this.baseUrl + 'athlete/workouts/' + id);
  }

  update(id: string, payload: UpdateWorkoutRequest) {
    return this.http.put<void>(this.baseUrl + 'athlete/workouts/' + id, payload);
  }

  create(payload: CreateWorkoutRequest) {
    return this.http.post<string>(this.baseUrl + 'athlete/workouts', payload);
  }

  delete(id: string) {
    return this.http.delete<void>(this.baseUrl + 'athlete/workouts/' + id);
  }
}
