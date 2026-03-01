import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';
import { UserDto, LoginDto, RegisterDto } from '../../models/user.dto';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/account`;
  
  currentUser = signal<UserDto | null>(null);

  register(creds: RegisterDto) {
    return this.http.post<UserDto>(`${this.apiUrl}/register`, creds).pipe(
      tap(user => {
        if (user) {
          this.setCurrentUser(user);
        }
      })
    );
  }

  emailExists(email: string) {
    return this.http.get<boolean>(`${this.apiUrl}/email-exists`, {
      params: { email }
    });
  }

  login(creds: LoginDto) {
    return this.http.post<UserDto>(`${this.apiUrl}/login`, creds).pipe(
      tap(user => {
        if (user) {
          this.setCurrentUser(user);
        }
      })
    );
  }

  logout() {
    return this.http.post(`${this.apiUrl}/logout`, {}).pipe(
      tap(() => {
        localStorage.removeItem('user');
        this.currentUser.set(null);
      })
    );
  }

  setCurrentUser(user: UserDto) {
    user.roles = this.getRolesFromToken(user);
    localStorage.setItem('user', JSON.stringify(user));
    this.currentUser.set(user);
  }

  loadCurrentUser() {
    const userString = localStorage.getItem('user');
    if (!userString) {
      this.currentUser.set(null);
      return;
    }

    const user: UserDto = JSON.parse(userString);
    user.roles = this.getRolesFromToken(user);
    localStorage.setItem('user', JSON.stringify(user));
    this.currentUser.set(user);
  }

  private getRolesFromToken(user: UserDto): string[] {
    const token = user?.token;
    if (!token) return [];

    const payload = token.split('.')[1];
    if (!payload) return [];

    const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
    const padded = base64.padEnd(base64.length + (4 - (base64.length % 4)) % 4, '=');

    const decoded = atob(padded);
    const jsonPayload = JSON.parse(decoded);

    const roleClaim = jsonPayload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];

    if (!roleClaim) return [];

    return Array.isArray(roleClaim) ? roleClaim : [roleClaim];
  }
}