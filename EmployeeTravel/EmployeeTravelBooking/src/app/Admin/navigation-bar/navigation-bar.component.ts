import { Component, HostListener } from '@angular/core';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';

@Component({
  selector: 'app-navigation-bar',
  templateUrl: './navigation-bar.component.html',
  styleUrls: ['./navigation-bar.component.css']
})
export class NavigationBarComponent {
  isSidebarOpen:boolean = false;


  // Method to toggle the sidebar
  toggleSidebar() {
    this.isSidebarOpen = !this.isSidebarOpen;
  }
  constructor(private Authentication : AuthenticateService){}

  //Logging Out Method
  Logout(){
   this.Authentication.logout();
  }
}
