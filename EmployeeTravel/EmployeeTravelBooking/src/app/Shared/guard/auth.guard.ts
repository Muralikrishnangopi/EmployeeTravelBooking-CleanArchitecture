import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot, UrlTree } from "@angular/router";
import { Observable, map, take } from "rxjs";
import { Injectable } from "@angular/core";
import { AuthenticateService } from "src/app/Services/Authentication/authenticate.service";

@Injectable({providedIn:'root'})
export class AuthGuard implements CanActivate{

    constructor(private authenticate : AuthenticateService,private router : Router) {}

    canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean | UrlTree | Observable<boolean | UrlTree> | Promise<boolean | UrlTree> {

        return this.authenticate.userSub.pipe(take(1),map(user=>{
            if(!user){
              
               return this.router.createUrlTree(['/login']);
            } 

            return true;
        }))
    }
    
}