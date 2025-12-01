import { Component, OnInit, Renderer2 } from '@angular/core';
import { Profile } from 'src/app/Model/profile.model';
import { TravelRequest } from 'src/app/Model/TravelRequest';
import { ManagerServicesService } from 'src/app/Services/Manager/manager-services.service';

@Component({
  selector: 'app-travel-request-history',
  templateUrl: './travel-request-history.component.html',
  styleUrls: ['./travel-request-history.component.css'],
})
export class TravelRequestHistoryComponent implements OnInit {
  travelHistory!: TravelRequest[];
  filteredTravelHistory!: TravelRequest[];
  travelInFilter: string = 'All';

  showModal = false;
  selectedTravel: any;

  constructor(
    private managerService: ManagerServicesService,
    private renderer: Renderer2
  ) {}

  ngOnInit() {
    const fontLink = this.renderer.createElement('link');
    fontLink.rel = 'stylesheet';
    fontLink.href =
      'https://fonts.googleapis.com/css2?family=Roboto:wght@400;500;700&display=swap';
    this.renderer.appendChild(document.head, fontLink);

    const storedUser: any = localStorage.getItem('userData');
    const profile: Profile = JSON.parse(storedUser) as Profile;

    if (profile) {
      this.managerService.getTravelHistory(profile.id).subscribe((response) => {
        this.travelHistory = response;
        console.log("Response " + response);
        console.log(this.travelHistory);
        this.applyFilter(); // Initialize filtered data
      });
    }
  }

  //Filtering the Data Based on the Travel Request
  applyFilter() {
    if (this.travelInFilter === 'All') {
      this.filteredTravelHistory = [...this.travelHistory];
    } else {
      this.filteredTravelHistory = this.travelHistory.filter(
        (travel) => travel.travelIn === this.travelInFilter
      );
    }
  }

  //Open the Dialog For Travel Request Viewing
  openModal(travel: any): void {
    this.selectedTravel = travel;
    this.showModal = true;
  }

  //Closing the Dialog
  closeModal(): void {
    this.showModal = false;
    this.selectedTravel = null;
  }
}
