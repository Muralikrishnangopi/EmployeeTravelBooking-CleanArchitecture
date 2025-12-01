import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { UpdateTravelDetails } from 'src/app/Model/UpdateTravelDetails';
import { ManagerServicesService, } from 'src/app/Services/Manager/manager-services.service';
import { ManagerNavigationComponent } from '../manager-navigation/manager-navigation.component';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';
import Swal from 'sweetalert2';
import { TravelRequest } from 'src/app/Model/TravelRequest';


@Component({
  selector: 'app-review-request',
  templateUrl: './review-request.component.html',
  styleUrls: ['./review-request.component.css']
})
export class ReviewRequestComponent implements OnInit {
  TravelPendings!: TravelRequest[];
  TravelDetail!: TravelRequest;
  errorMessage!: string;
  isLoading: boolean = false;



  constructor(private managedService: ManagerServicesService, private authentication: AuthenticateService, private router: Router) {
  }

  ngOnInit() {
    this.isLoading = true;

    //Getting the Non Pending Travel Request 
    this.managedService.ManagerProfile.subscribe(response => {
      if (response) {
        this.managedService.GetEmployeeRequest(response.id).subscribe(response => {
          this.TravelPendings = response;
          console.log(this.TravelPendings);
        }
        )

        this.managedService.GetEmployeeRequest(+response.id).subscribe({
          next: (requests) => {
            this.managedService.updateTravelRequestsCount(requests.length);
            this.isLoading = false;
          },
          error: (error) => {
            this.isLoading = false;
            console.log(error);
          },
        });
      }
    })


  }



  ShowDetails(travelDetails: TravelRequest) {
    this.TravelDetail = { ...travelDetails };
  }

  //Accept The Request
  acceptRequest() {
    this.showAlert("Approved")

  }
  rejectRequest() {
    this.showAlert("Rejected");
  }


  UpdateStatus(travelStatus: string) {
    let currentDate = new Date();
    let UpdateStatus: UpdateTravelDetails = {
      travelId: this.TravelDetail.id,
      comments: this.TravelDetail.comment,
      status: travelStatus
    }

    console.log(UpdateStatus);
    this.managedService.UpdateTravel(UpdateStatus).subscribe({
      next: (response) => {
        console.log(response);
        this.router.navigate(['/manager']);


      },
      error: (error) => {
        console.log(error);
        this.errorMessage = "Something went wrong";
      }

    })
  }


  //Setting and Updating the Travel Request
  showAlert(status: string) {
    Swal.fire({
      title: `Add comments for ${status} request`,
      input: 'textarea',
      inputPlaceholder: 'Enter your comments here...',
      inputAttributes: {
        'aria-label': 'Enter your comments'
      },
      showCancelButton: true,
      confirmButtonText: 'Submit',
      cancelButtonText: 'Cancel',
      preConfirm: (comments) => {
        if (!comments) {
          Swal.showValidationMessage('Comments are required!');
        }
        this.TravelDetail.comment = comments;
        return comments;
      }
    }).then((result) => {
      if (result.isConfirmed) {
        let currentDate = new Date();
        let UpdateStatus: UpdateTravelDetails = {
          travelId: this.TravelDetail.id,
          comments: this.TravelDetail.comment,
          status: status
        }

        console.log(UpdateStatus);
        this.managedService.UpdateTravel(UpdateStatus).subscribe({
          next: (response) => {
            console.log(response);
            this.router.navigate(['/manager']);


          },
          error: (error) => {
            console.log(error);
            this.errorMessage = "Something went wrong";
          }

        })
      }
    });
  }

}
