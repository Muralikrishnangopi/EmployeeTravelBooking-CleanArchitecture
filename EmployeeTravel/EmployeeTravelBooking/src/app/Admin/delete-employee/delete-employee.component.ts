import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { EmployeeListService } from 'src/app/Services/Admin/employee-list.service';
@Component({
  selector: 'app-delete-employee',
  templateUrl: './delete-employee.component.html',
  styleUrls: ['./delete-employee.component.css']
})
export class DeleteEmployeeComponent implements OnInit {
  @Input() isManager: boolean = false;
  @Input() employee: any; // Pass the employee object to be deleted
  @Input() managerList: any[] = []; // List of managers to be shown when deleting a manager
  @Output() deleteConfirmed = new EventEmitter<object>(); // Emit event to confirm deletion
  selectedManagerId: number = -1; // To store selected manager if deleting a manager

  ngOnInit(): void {
    console.log(this.managerList);
  }
  // Confirm delete action
  onConfirmDelete(): void {
    console.log("Selected Employee "+this.selectedManagerId);
    this.deleteConfirmed.emit({confirm:true,newManagerId:this.selectedManagerId}); // Emit true to confirm deletion
  }

  // Close the dialog
  onCancelDelete(): void {
    this.deleteConfirmed.emit({confirm:false}); // Emit false to cancel deletion
  }

}




