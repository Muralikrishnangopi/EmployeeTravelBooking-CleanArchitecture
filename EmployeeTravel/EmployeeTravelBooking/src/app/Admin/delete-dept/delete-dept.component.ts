import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-delete-dept',
  templateUrl: './delete-dept.component.html',
  styleUrls: ['./delete-dept.component.css']
})
export class DeleteDeptComponent {
  @Input() dept: any; // Pass the employee object to be deleted
  @Input() departmentList: any[] = []; // List of managers to be shown when deleting a manager
  @Output() deleteConfirmed = new EventEmitter<object>(); // Emit event to confirm deletion
  selectedDepartmentId: number = -1; // To store selected manager if deleting a manager

    // Confirm delete action
    onConfirmDelete(): void {
      console.log("Selected Department "+this.selectedDepartmentId);
      this.deleteConfirmed.emit({confirm:true,newDeptId:this.selectedDepartmentId}); // Emit true to confirm deletion
    }
  
    // Close the dialog
    onCancelDelete(): void {
      this.deleteConfirmed.emit({confirm:false}); // Emit false to cancel deletion
    }
}
