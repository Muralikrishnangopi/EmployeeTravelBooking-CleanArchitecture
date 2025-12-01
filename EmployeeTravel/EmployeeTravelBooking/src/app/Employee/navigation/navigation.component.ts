import { Component } from '@angular/core';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';

@Component({
  selector: 'app-navigation',
  templateUrl: './navigation.component.html',
  styleUrls: ['./navigation.component.css']
})
export class NavigationComponent {

  icon='fa-solid fa-bars';
  isSidebarOpen = false;


  constructor(private Authenticate : AuthenticateService) {
    
  }

  //Toggle the sidebar 
  toggleSidebar() {
    this.isSidebarOpen = !this.isSidebarOpen;
    if(this.isSidebarOpen)
      this.icon='bi bi-arrow-right'
    else
    this.icon='fa-solid fa-bars'
  }

  //Logging out 
  OnLogout(){
   this.Authenticate.logout();
  }
}
