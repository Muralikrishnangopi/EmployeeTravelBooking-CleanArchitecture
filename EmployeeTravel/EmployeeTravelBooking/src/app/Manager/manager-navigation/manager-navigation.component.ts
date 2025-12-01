import { HttpClient } from '@angular/common/http';
import { Component, HostListener, OnInit } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';
import { ManagerServicesService } from 'src/app/Services/Manager/manager-services.service';

@Component({
  selector: 'app-manager-navigation',
  templateUrl: './manager-navigation.component.html',
  styleUrls: ['./manager-navigation.component.css']
})
export class ManagerNavigationComponent implements OnInit {
  NoTravelRequests! : number;
  isSidebarOpen : boolean = false;
  isProfileMenuOpen = true;
  isTravelRequestDisplay=localStorage.getItem("managerId");
  
  //Condition for Sidebar
  toggleSideBarMenu() {
    this.isProfileMenuOpen = !this.isProfileMenuOpen;
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const targetElement = event.target as HTMLElement;

    // Close the profile menu if the click is outside the profile menu and button
    if (
      this.isProfileMenuOpen &&
      !targetElement.closest('.profile-dropdown') // Checks if the click was inside the profile dropdown
    ) {
      this.isProfileMenuOpen = false;
    }
  }

  constructor(private managedService : ManagerServicesService,private authenticate : AuthenticateService){

  }

  ngOnInit(){

    //Getting the Manager Details From Behaviour Subject
    this.authenticate.userSub.subscribe((response)=>{
      if (response) {
        this.managedService.getManagerProfile(+response!.id).subscribe(response => {
      console.log(response);
      this.managedService.ManagerProfile.next(response);
    }

    )
    this.managedService.GetEmployeeRequest(+response.id).subscribe({
      next :response=>{
        this.managedService.updateTravelRequestsCount(response.length);
      
},
error : error=>{
  console.log(error);
}
}
)
  }});

  //Getting the Count Of Non Pending Travel Requests For Notification
  this.managedService.travelRequestsCount$.subscribe(
    (count)=> (this.NoTravelRequests = count)
);
  }



  //After the View Initialization Getting the Travel Requests 
  ngAfterViewInit(){
    this.authenticate.userSub.subscribe((response)=>{
      if(response){
    this.managedService.getManagerProfile(+response!.id).subscribe( response =>{
      console.log(response);
      this.managedService.ManagerProfile.next(response);
    }

    )
    this.managedService.GetEmployeeRequest(+response.id).subscribe({
      next :response=>{
      this.NoTravelRequests = response.length;
},
error : error=>{
  console.log(error);
}
}
)
  }})
  
  }
  OnLogout(event:Event){
    event.preventDefault();
    
      this.authenticate.logout();
  }


  
}
