import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { UserSummary } from '@gofit/shared/models/user-summary';
import { Pagination } from '@gofit/shared/models/pagination';
import { environment } from '@gofit/shared/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UserManagementService {
  baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) { }

  getUsers(params: { pageNumber: number; pageSize: number }) {
    const httpParams = new HttpParams()
      .set('pageNumber', params.pageNumber)
      .set('pageSize', params.pageSize);

    return this.http.get<Pagination<UserSummary>>(this.baseUrl + 'admin/users', { params: httpParams });
  }
}
