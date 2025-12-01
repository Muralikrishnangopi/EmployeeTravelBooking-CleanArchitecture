import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Profile } from 'src/app/Model/profile.model';
import { TravelRequest } from 'src/app/Model/TravelRequest';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';
import { DepartmentService } from 'src/app/Services/Department/department.service';
import { ManagerServicesService } from 'src/app/Services/Manager/manager-services.service';
import { TravelService } from 'src/app/Services/Travel/travel.service';
import { NotifyService } from 'src/app/Shared/NotifyService.service';

@Component({
  selector: 'app-manager-profile',
  templateUrl: './manager-profile.component.html',
  styleUrls: ['./manager-profile.component.css']
})
export class ManagerProfileComponent implements OnInit {
  profile: Profile = {} as Profile; // Initialize with empty object
  isEditing = false;
  successMessage!: string; 
  errorMessage!:string;
  InitialProfile!:Profile;

  travelRequests:TravelRequest[]=[];


  internationalTravelData:TravelRequest[] = [];


  domesticTravelData:TravelRequest[] = [];



  constructor(private managerService: ManagerServicesService,private EmployeeData : AuthenticateService,
    private router : Router,private notify : NotifyService,private travelService:TravelService,private department:DepartmentService) {}

  ngOnInit() {
    this.LoadEmployeeData();
    this.LoadTravelDetails();

    
  
  }
  
  Navigate(){
    this.router.navigate(['manager/ChangePassword']);
  }

  toggleEdit() {
    this.isEditing = !this.isEditing;
  }

  //Updating the Existing Employee Details
  saveProfile() {
    // Here, you can implement logic to save the profile (send to server)

    
    console.log(this.profile);
    if(this.InitialProfile.email === this.profile.email 
      && this.InitialProfile.fullName === this.profile.fullName && 
      this.profile.phoneNumber === this.InitialProfile.phoneNumber){
      //   this.errorMessage = "No changes are made";
      //   setTimeout(()=>{
      //     this.errorMessage = '';
      // },3000);
      this.notify.NotifyError("No changes are made");
      
      }
    
    else{
    this.managerService.UpdateProfile(this.profile).subscribe({
      next:(response)=>{
      this.notify.NotifySuceess("Profile Updated Successfully!"); 
     
      this.toggleEdit();   

    },
    error :error=>{

      console.log(error);
        this.notify.NotifyError(error.error.meesage ? error.error.meesage:error.error);
        setTimeout(()=>{
          this.errorMessage = '';
      },3000);
    }})
  }
  }

  cancelEdit() {
    this.isEditing = false;
    this.LoadEmployeeData();
  }

  //Loading the Employee Data
  LoadEmployeeData(){
    this.EmployeeData.userSub.subscribe((employee)=>{
      if(employee){

        this.managerService.getManagerProfile(+employee.id).subscribe((response: Profile) => {
      this.profile = response;
      console.log(response);
      this.department.GetDepartmentById(this.profile.departmentId).subscribe((res)=>{
        this.profile.departmentName=res.name;
      })
      this.InitialProfile = {...response};
    });
  }
  })
  }

  //Loading the Travel Requests For the Manager
  LoadTravelDetails(){
    let employeeId = localStorage.getItem("employeeId");

    if(employeeId) {
     this.travelService.getRequest(+employeeId).subscribe(
       (response)=>{
         if(response){
           this.travelRequests = response;
           console.log(response);

           //Filtering the Requests 
           this.internationalTravelData = this.travelRequests.filter(travel=>travel.travelIn ==="International");
           this.domesticTravelData = this.travelRequests.filter(travel=>travel.travelIn ==="Domestic");

         }
       }
       );
  }
}
}

