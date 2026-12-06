import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { JwtHelperService } from '@auth0/angular-jwt';
import { environment } from '../../environments/environment';
import { User } from '../models/User';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  baseUrl = environment.apiUrl + 'auth/';
  helper = new JwtHelperService();
  decodedToken: any;
  userGender: string | null = null;
  userPhotoUrl = new BehaviorSubject<string | null>(null);
  userPhoto = this.userPhotoUrl.asObservable();
  private loggedInState = new BehaviorSubject<boolean>(this.loggedIn());
  isLoggedIn = this.loggedInState.asObservable();

  constructor(private http: HttpClient) {}

  changeUserMainPhoto(url: string | null | undefined) {
    this.userPhotoUrl.next(url || null);
  }

  login(model: User) {
    return this.http.post(this.baseUrl + 'login', model).pipe(
      tap((response: any) => {
        const user = response;
        if (user) {
          localStorage.setItem('token', user.token);
          localStorage.setItem('user', JSON.stringify(user.user));
          this.decodedToken = this.helper.decodeToken(user.token);
          this.userGender = user.user?.gender || null;
          this.changeUserMainPhoto(user.user?.photoUrl);
          this.loggedInState.next(true);
        }
      })
    );
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.decodedToken = null;
    this.userGender = null;
    this.changeUserMainPhoto(null);
    this.loggedInState.next(false);
  }

  register(model: any) {
    return this.http.post(this.baseUrl + 'register', model);
  }

  loggedIn() {
    const token = localStorage.getItem('token');
    return !this.helper.isTokenExpired(token);
  }
}
