import { Injectable } from '@angular/core';
import { User } from '../models/User';
import { PaginationResult } from '../models/Pagination';
import { Resolve, ActivatedRouteSnapshot, Router } from '@angular/router';
import { UserService } from '../_services/user.service';
import { AlertifyService } from '../_services/alertify.service';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable()
export class UserListResolver implements Resolve<PaginationResult<User[]>> {
  pageNumber = 1;
  pageSize = 18;

  constructor(
    private userService: UserService,
    private router: Router,
    private alertify: AlertifyService
  ) {}

  resolve(route: ActivatedRouteSnapshot): Observable<PaginationResult<User[]>> {
    return this.userService.getUsers(this.pageNumber, this.pageSize).pipe(
      catchError(error => {
        this.alertify.error('Cant load data');
        this.router.navigate(['']);
        return of(null);
      })
    );
  }
}
