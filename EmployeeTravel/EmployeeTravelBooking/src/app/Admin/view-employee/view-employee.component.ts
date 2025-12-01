import { Component, OnInit } from '@angular/core';
import { EmployeeListService } from 'src/app/Services/Admin/employee-list.service';
import { Employee } from 'src/app/Model/Employee';


@Component({
  selector: 'app-view-employee',
  templateUrl: './view-employee.component.html',
  styleUrls: ['./view-employee.component.css']
})
export class ViewEmployeeComponent implements OnInit {
  managerList: Employee[] = []; // List of managers (only for manager deletion)
  showDeleteDialog: boolean = false;
  selectedEmployee!: Employee; // Employee selected for deletion
  isManager: boolean = false; // Flag to determine if the employee is a manager
  searchText: string = '';
  
  employees:Employee[]=[];
  filteredEmployees:Employee[]=[];
  searchName:string=''
  constructor(private empservice:EmployeeListService){}

  ngOnInit(): void {
      this.loadEmployees();
  }

  //Getting the Existing Employees Details
  loadEmployees()
  {
    this.empservice.GetEmployee().subscribe((response:Employee[])=>{
      this.employees = response; 
      this.filteredEmployees=this.employees.slice(1);
      console.log(response);
    });
  }


  openDeleteDialog(employee: any): void {
    console.log(employee);
    this.selectedEmployee = employee;
    this.isManager = employee.role === 'Manager'; // Check if the employee is a manager

    // If it's a manager, fetch the list of other managers
    if (this.isManager) {
      this.empservice.GetManagers().subscribe((managers) => {
        this.managerList = managers.filter((manager:any) => manager.id !== employee.id);
        this.showDeleteDialog = true;
      });
    } else {
      // For employee, show the dialog directly
      this.showDeleteDialog = true;
    }
  }

  // Handle the confirmation from the dialog
  handleDeleteConfirmation(confirmed: any): void {
    console.log(confirmed);
    if (confirmed.confirm) {
      if (this.isManager) {
        console.log("New Manager Id "+confirmed.newManagerId);
        // If it's a manager, update the subordinates' managerId first
        this.empservice.updateManagerForSubordinates(confirmed.newManagerId,this.selectedEmployee.id).subscribe(() => {
          this.deleteEmployee();
        },(err)=>{
          this.deleteEmployee();
        }
      );
      } else {
        // For employee, just delete them
        this.deleteEmployee();
      }
    }

    // Close the dialog
    this.showDeleteDialog = false;
  }

  // Delete employee or manager
  deleteEmployee(): void {
    this.empservice.DeleteEmployee(this.selectedEmployee.id).subscribe(() => {
      // Handle successful deletion, e.g., remove from the list
      this.loadEmployees();
      // this.employees = this.employees.filter((e) => e.employeeId !== this.selectedEmployee.employeeId);
      // this.selectedEmployee = null; // Reset selected employee
    });
  }

  //Getting the Name By their ID
  getManagerName(id:number):any
  {
     const employee= this.employees.filter(x=>x.id===id);
     return employee[0].fullName;
  }
}
