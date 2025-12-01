import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { JwtHelperService } from '@auth0/angular-jwt';
import { BehaviorSubject, Observable, catchError, tap } from 'rxjs';
import { UserData } from 'src/app/Model/UserData.model';
import { UpdatePassword } from '../Manager/manager-services.service';




@Injectable({
  providedIn: 'root'
})
export class AuthenticateService {
  clearTimeOut : any; 

  userSub = new BehaviorSubject<UserData|null>(null);


  constructor(private http: HttpClient, private router: Router) { }

  //Checking Whether the Session is Expired or Not
  login(data:any)
  {
    console.log(data);
   return this.http.post<UserData>('https://localhost:44364/api/Auth/Login',data).pipe(
     tap((response) => {
       console.log("Inside the Login method");
       console.log(response);
      if(response && response.token){
        localStorage.setItem('token', response.token);
        if(response.managerId)
        {
          localStorage.setItem('managerId',response.managerId)
        }        

        var jwtHelper = new JwtHelperService();
        let decodeToken   = jwtHelper.decodeToken(response.token) as  {
          role: string,
          exp:number,
          unique_name: string,
          nameid: string
        }
        
        response.expiresIn = new Date(decodeToken.exp*1000);
        response.role = decodeToken.role;
        response.fullName = decodeToken.unique_name;
        response.id = decodeToken.nameid;
        console.log("Employee Id " + response.id);
        localStorage.setItem('employeeId',response.id);


        this.userSub.next(response);
        localStorage.setItem('userData',JSON.stringify(response));

        this.autoLogout( +decodeToken.exp);
      }
    })
   ,
   catchError(error=>{
    throw error;
   }))
  }

  //Changing The Password
  changePassword(UpdatePassword:UpdatePassword){
    return this.http.put("https://localhost:44364/api/Auth/ChangePassword",UpdatePassword);
  }

  autoLogin(){
    let userData: {role : string,fullName:string, id: string ,token : string ,expiresIn: string,email: string} = JSON.parse(""+localStorage.getItem('userData'));
    // let userData  = JSON.parse(""+localStorage.getItem('userData'));

    if(!userData){
         return;
    }

    let user : UserData= {
      id: userData.id,
      fullName: userData.fullName,
      email : userData.email,
      role : userData.role,
      token : userData.token,
      expiresIn : new Date(userData.expiresIn)}

   
    if(userData.token){
       this.userSub.next(user);
       console.log("Token Available");
    }

   let date = new Date().getTime();
   let expirationDate = new Date(userData.expiresIn).getTime();

   this.autoLogout(expirationDate - date);

   console.log("expiration date "+ new Date(userData.expiresIn).getTime());
   if (userData.role === 'Admin') {
    this.router.navigate(['/admin']);
  } else if (userData.role === 'Employee') {
    this.router.navigate(['/employee']);
  } else if (userData.role === 'Manager') {
    this.router.navigate(['/manager']);
  }
 }

  // autoLogout(expirationDate:number){
  //   console.log(expirationDate)
  //    this.clearTimeOut=setTimeout(()=>{
  //       this.logout();
  //    },expirationDate)
  // }


  autoLogout(expirationDate:number){
   if(expirationDate<0){
      this.logout();
   }
  }
  logout(){
      
    console.log("Logout");
    this.userSub.next(null);
    localStorage.removeItem('employeeId');
    localStorage.removeItem('userData');
    localStorage.removeItem('token');
    localStorage.removeItem('managerId');
    this.router.navigate(['/login']);
    if(this.clearTimeOut){
       clearTimeout(this.clearTimeOut);
    }
  }
    
  //Verifying the Email
  VerifyEmail(Email:string){
    return this.http.get("https://localhost:44364/api/Auth/VerifyEmail/"+Email);
  }
 
  ForgotPassword(ForgotPassword: any)
  {
    console.log(ForgotPassword);
    return this.http.put("https://localhost:44371/api/Auth/ForgotPassword",ForgotPassword);
  }
}
