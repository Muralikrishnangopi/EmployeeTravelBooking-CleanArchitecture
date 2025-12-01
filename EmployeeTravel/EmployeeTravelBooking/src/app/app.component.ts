import { Component } from '@angular/core';
import { AuthenticateService } from './Services/Authentication/authenticate.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'EmployeeTravel_UI';
  isVisible: boolean = false;
  
 ngOnInit()
 {
  this.authenticateService.userSub.subscribe(data=>{
    this.isVisible = data? false: true;
  })
 }

  constructor(private authenticateService : AuthenticateService){
  
  }

}
