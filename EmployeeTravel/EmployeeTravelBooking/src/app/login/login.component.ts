import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {  AuthenticateService } from '../Services/Authentication/authenticate.service';
import { Router } from '@angular/router';
import { NotifyService } from '../Shared/NotifyService.service';


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent {
  Title : string = "Patient";
  formData! : FormGroup;
  errorMessage! : string;

  constructor(private authenticate: AuthenticateService, private router: Router,private notify :NotifyService){
    this.formData = new FormGroup(
      {
        Email : new FormControl('',[Validators.email,Validators.required]),
        Password : new FormControl('',[Validators.required])
      }
    );
   
  }

  ngOnInit(){

    //Checking Whether the User Session Expired Or Not
    this.authenticate.autoLogin();
 }

 //Submitting the Login Credentials 
  OnSubmit(){
    if(this.formData.invalid)
      return;
    
    console.log(this.formData);

    this.authenticate.login(this.formData.value)
    .subscribe({
      next:(response)=>{
      if (response.role === 'Admin') {
        this.router.navigate(['/admin']);
      } else if (response.role === 'Employee') {
        this.router.navigate(['/employee']);
      } else if (response.role === 'Manager') {
        this.router.navigate(['/manager']);
      }
      this.formData.reset();

    },
    error:(error)=>{
      console.log(error)
      if(error.error["message"]){
       this.notify.NotifyError(error.error["message"]);
      }
      else{
        this.notify.NotifyError("No Response from Server");
      }
    }
  }
  )

  
  }


}
