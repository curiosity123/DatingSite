import { Injectable } from '@angular/core';
import { PaginationResult } from '../models/Pagination';
import { Resolve, ActivatedRouteSnapshot, Router } from '@angular/router';
import { UserService } from '../_services/user.service';
import { AlertifyService } from '../_services/alertify.service';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthService } from '../_services/auth.service';
import { Message } from '../models/Message';

@Injectable()
export class MessagesResolver implements Resolve<PaginationResult<Message[]>> {
  pageNumber = 1;
  pageSize = 18;
  messageContainer = 'Inbox';

  constructor(
    private userService: UserService,
    private router: Router,
    private alertify: AlertifyService,
    private authService: AuthService
  ) {}

  resolve(route: ActivatedRouteSnapshot): Observable<PaginationResult<Message[]>> {
    return this.userService.getMessages(this.authService.decodedToken.nameid, this.pageNumber, this.pageSize, this.messageContainer).pipe(
      catchError(error => {
        this.alertify.error('Cant load messages');
        this.router.navigate(['/home']);
        return of(null);
      })
    );
  }
}
