import { Component, OnInit } from '@angular/core';
import { AuthService } from './_services/auth.service';
import { JwtHelperService } from '@auth0/angular-jwt';

@Component({
  standalone: false,
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  helper = new JwtHelperService();

  constructor(public authServices: AuthService) {}

  ngOnInit(): void {
    const token = localStorage.getItem('token');
    if (token) {
      this.authServices.decodedToken = this.helper.decodeToken(token);
    }

    const storedUser = localStorage.getItem('user');
    if (storedUser) {
      try {
        const user = JSON.parse(storedUser);
        this.authServices.userGender = user?.gender || null;
        this.authServices.changeUserMainPhoto(user?.photoUrl);
      } catch {
        localStorage.removeItem('user');
        this.authServices.userGender = null;
        this.authServices.changeUserMainPhoto(null);
      }
    }
  }
}
