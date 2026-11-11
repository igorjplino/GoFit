import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@gofit/shared/environments/environment';
import { CreateWorkoutPlanRequest, UpdateWorkoutPlanRequest, WorkoutPlan } from '@gofit/shared/models/workout-plan';

@Injectable({
  providedIn: 'root'
})
export class WorkoutPlanService {
  baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  create(payload: CreateWorkoutPlanRequest) {
    return this.http.post<string>(this.baseUrl + 'athlete/workout-plans', payload);
  }

  getById(id: string) {
    return this.http.get<WorkoutPlan>(this.baseUrl + 'athlete/workout-plans/' + id);
  }

  listMine() {
    return this.http.get<WorkoutPlan[]>(this.baseUrl + 'athlete/workout-plans');
  }

  update(id: string, payload: UpdateWorkoutPlanRequest) {
    return this.http.put<string>(this.baseUrl + 'athlete/workout-plans/' + id, payload);
  }

  delete(id: string) {
    return this.http.delete<string>(this.baseUrl + 'athlete/workout-plans/' + id);
  }
}
