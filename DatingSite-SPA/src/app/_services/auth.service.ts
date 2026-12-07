import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { JwtHelperService } from '@auth0/angular-jwt';
import { environment } from '../../environments/environment';
import { User } from '../models/User';
import { BehaviorSubject, Observable } from 'rxjs';

interface AuthResponse {
  token: string;
  user: User;
}

interface RefreshResponse {
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  baseUrl = environment.apiUrl + 'auth/';
  helper = new JwtHelperService();
  decodedToken: any;
  userGender: string | null = null;
  userPhotoUrl = new BehaviorSubject<string | null>(null);
  userPhoto = this.userPhotoUrl.asObservable();
  private loggedInState = new BehaviorSubject<boolean>(this.loggedIn());
  isLoggedIn = this.loggedInState.asObservable();

  changeUserMainPhoto(url: string | null | undefined) {
    this.userPhotoUrl.next(url || null);
  }

  login(model: User) {
    return this.http.post<AuthResponse>(this.baseUrl + 'login', model, { withCredentials: true }).pipe(
      tap(response => {
        localStorage.setItem('token', response.token);
        localStorage.setItem('user', JSON.stringify(response.user));
        this.decodedToken = this.helper.decodeToken(response.token);
        this.userGender = response.user?.gender || null;
        this.changeUserMainPhoto(response.user?.photoUrl);
        this.loggedInState.next(true);
      })
    );
  }

  refreshToken(): Observable<RefreshResponse> {
    return this.http.post<RefreshResponse>(this.baseUrl + 'refresh', {}, { withCredentials: true });
  }

  setAccessToken(token: string) {
    localStorage.setItem('token', token);
    this.decodedToken = this.helper.decodeToken(token);
    this.loggedInState.next(true);
  }

  clearSession() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.decodedToken = null;
    this.userGender = null;
    this.changeUserMainPhoto(null);
    this.loggedInState.next(false);
  }

  logout(): Observable<void> {
    this.clearSession();
    return this.http.post<void>(this.baseUrl + 'logout', {}, { withCredentials: true });
  }

  register(model: any) {
    return this.http.post(this.baseUrl + 'register', model);
  }

  loggedIn() {
    const token = localStorage.getItem('token');
    return !this.helper.isTokenExpired(token);
  }
}
