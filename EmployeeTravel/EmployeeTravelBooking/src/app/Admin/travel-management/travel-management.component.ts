import { Component } from '@angular/core';
import { TravelRequest } from 'src/app/Model/TravelRequest';
import { EmployeeListService } from 'src/app/Services/Admin/employee-list.service';

@Component({
  selector: 'app-travel-management',
  templateUrl: './travel-management.component.html',
  styleUrls: ['./travel-management.component.css']
})
export class TravelManagementComponent {
  travelRequests: any[] = [];
  isLoading = true;

  constructor(private travelRequestService : EmployeeListService) {}

  ngOnInit(): void {
    this.fetchTravelRequests();
  }
   
  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'approved':
        return 'status-approved';
      case 'rejected':
        return 'status-rejected';
      case 'pending':
        return 'status-pending';
      default:
        return '';
    }
  }
  
  fetchTravelRequests(): void {
    this.travelRequestService.GetTravelRequests().subscribe({
      next: (data:TravelRequest[]) => {
        this.travelRequests = data;
        this.isLoading = false;
      },
      error: (err:any) => {
        console.error('Error fetching travel requests:', err);
        this.isLoading = false;
      }
    });
  }
}
