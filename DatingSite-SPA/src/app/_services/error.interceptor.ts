import { inject, Injectable } from '@angular/core';
import { HttpErrorResponse, HttpEvent, HttpHandler, HttpInterceptor, HttpRequest, HTTP_INTERCEPTORS, HttpContextToken } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, throwError } from 'rxjs';
import { catchError, finalize, map, shareReplay, switchMap, tap } from 'rxjs/operators';
import { AuthService } from './auth.service';

const AUTH_RETRY = new HttpContextToken<boolean>(() => false);

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {
    private refreshInFlight: Observable<string> | null = null;
    private authService = inject(AuthService);
    private router = inject(Router);

    intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
        return next.handle(req).pipe(
            catchError(error => {
                if (!(error instanceof HttpErrorResponse)) {
                    return throwError(() => error);
                }

                const isExpiredToken = error.status === 401 && error.headers.get('Token-Expired') === 'true';
                const isAuthRequest = /\/auth\/(login|refresh|logout)(?:[?#]|$)/i.test(req.url);
                if (isExpiredToken && !isAuthRequest && !req.context.get(AUTH_RETRY)) {
                    return this.refreshAccessToken().pipe(
                        catchError(refreshError => {
                            this.authService.clearSession();
                            this.router.navigate(['/home']);
                            return this.handleError(refreshError);
                        }),
                        switchMap(token => next.handle(req.clone({
                            setHeaders: { Authorization: `Bearer ${token}` },
                            context: req.context.set(AUTH_RETRY, true)
                        })))
                    );
                }

                return this.handleError(error);
            })
        );
    }

    private refreshAccessToken(): Observable<string> {
        if (!this.refreshInFlight) {
            this.refreshInFlight = this.authService.refreshToken().pipe(
                tap(response => this.authService.setAccessToken(response.token)),
                map(response => response.token),
                finalize(() => this.refreshInFlight = null),
                shareReplay({ bufferSize: 1, refCount: false })
            );
        }

        return this.refreshInFlight;
    }

    private handleError(error: HttpErrorResponse): Observable<never> {
        const applicationError = error.headers.get('Application-Error');
        if (applicationError) {
            console.error(applicationError);
            return throwError(() => applicationError);
        }

        const serverError = error.error?.errors;
        let errors = '';
        if (serverError && typeof serverError === 'object') {
            for (const key in serverError) {
                if (serverError[key]) {
                    errors += serverError[key] + '\n';
                }
            }
        }

        return throwError(() => errors || serverError || 'Server error');
    }
}

export const ErrorInterceptorProvider = {
    provide: HTTP_INTERCEPTORS,
    useClass: ErrorInterceptor,
    multi: true
};
