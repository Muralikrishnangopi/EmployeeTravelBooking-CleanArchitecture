import { Component } from '@angular/core';
import { Route, Router } from '@angular/router';
import { Employee } from 'src/app/Model/Employee';
import { Profile } from 'src/app/Model/profile.model';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';
import { EmployeeServiceService } from 'src/app/Services/Employee/employee-service.service';
import { ManagerServicesService } from 'src/app/Services/Manager/manager-services.service';
import { TravelService } from 'src/app/Services/Travel/travel.service';

@Component({
  selector: 'app-homepage',
  templateUrl: './homepage.component.html',
  styleUrls: ['./homepage.component.css']
})
export class HomepageComponent {
  employee!:Profile;

  travelRequests:any=[];



  constructor(private route:Router,private travelService:TravelService,
    private Authenticate: AuthenticateService,private EmployeeService : EmployeeServiceService
  ) {


  }

  ngOnInit(){

    let employeeId = localStorage.getItem("employeeId");

       if(employeeId) {
        this.travelService.getRequest(+employeeId).subscribe(
          (response)=>{
            if(response){
              this.travelRequests = response;
            }
          }
          );
          this.EmployeeService.getEmployeeProfile(+employeeId).subscribe(
            (response)=> {
              if(response){
              this.employee=response;
              }
            }
          )
       }
      
      }

    
  //Applying the Css Class Based On the Input Value
  getStatusClass(status: string): string {
    switch (status) {
      case 'Approved':
        return 'badge bg-success';
      case 'Pending':
        return 'badge bg-warning';
      case 'Rejected':
        return 'badge bg-danger';
      default:
        return 'badge bg-secondary';
    }
  }
   
  //Navigate To the New Request
  createNewRequest(){
    this.route.navigateByUrl('/employee/travelrequest')
  }
}
