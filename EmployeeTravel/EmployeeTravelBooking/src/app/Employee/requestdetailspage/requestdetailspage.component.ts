import { Component, OnInit } from '@angular/core';
import { TravelRequest } from 'src/app/Model/TravelRequest';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';
import { TravelService } from 'src/app/Services/Travel/travel.service';

@Component({
  selector: 'app-requestdetailspage',
  templateUrl: './requestdetailspage.component.html',
  styleUrls: ['./requestdetailspage.component.css']
})
export class RequestdetailspageComponent implements OnInit{
status='pending'
travelrequest:TravelRequest[]=[];
constructor(private service:TravelService){
}
  ngOnInit(): void {

    this.fetchtravelrequest()
  }

  //Fetching the Travel Request of the Specific Employee
  fetchtravelrequest(){
    let employeeId = localStorage.getItem("employeeId");
    if(employeeId){
      this.service.getRequest(+employeeId).subscribe({
        next:(response)=>{
          this.travelrequest=response
          console.log('Data fetched successfully:', response);
      },
      error:(error) => {
        console.error('Error fetching data:', error);
      }
    })
    }
  }


}
