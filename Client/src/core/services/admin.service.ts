import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface UserWithRoles {
  id: string;
  displayName: string;
  email: string;
  roles: string[];
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/admin`;

  getUsersWithRoles(): Observable<UserWithRoles[]> {
    return this.http.get<UserWithRoles[]>(`${this.apiUrl}/users-with-roles`);
  }

  editRoles(userId: string, roles: string[]): Observable<string[]> {
    const rolesParam = roles.join(',');
    return this.http.post<string[]>(`${this.apiUrl}/edit-roles/${userId}?roles=${rolesParam}`, {});
  }
}