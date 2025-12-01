import { Component, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { Department } from 'src/app/Model/Department';
import { DepartmentService } from 'src/app/Services/Department/department.service';

@Component({
  selector: 'app-department-details',
  templateUrl: './department-details.component.html',
  styleUrls: ['./department-details.component.css']
})
export class DepartmentDetailsComponent implements OnInit {
  Departments:Department[]=[];
  isCreate:boolean=false;
  isEdit:boolean=false;
  deptidToDelete!: number;
  deptData!: Department;

  showDeleteDialog:boolean=false;
  selectedDepartment!:Department;
  DepartmentList:Department[]=[];

  constructor(private department:DepartmentService,private toastr:ToastrService){}
     
   ngOnInit(): void {
     this.loadDepartments();
   }

   //Loading The Existing Departments 
   loadDepartments()
   {
       this.department.GetAllDepartments().subscribe({
         next:(response:Department[])=>{
           this.Departments=response;
         },
         error:(err:any)=>{
           this.toastr.error('Failed to load Departments');
         }
       })
   }

   //Showing the Dialog For Create Department
   addDepartment() {
    this.isCreate = true;
    this.loadDepartments();
  }

   //Getting the Data From Child Component
   childFn(value:boolean)
   {
    this.isCreate=value
    this.loadDepartments();
   }

   //Open the Edit Dialog
   editDepartment(editDept:any)
   {
      this.isEdit=true;
      this.deptData=editDept;
   }

   //Getting the Data From Child
   fetchData(value: boolean) {
    this.isEdit = value;
    this.loadDepartments();
  }
  
  //Dialog For Delete Action
  openDeleteDialog(value:any)
  {
     this.showDeleteDialog=true;
     this.selectedDepartment=value;
     console.log(this.selectedDepartment);
     this.DepartmentList=this.Departments.filter(d=>d.id!=this.selectedDepartment.id);
  }

  //Getting the Data From Child Component
  handleConfirmation(object:any)
  {
     this.showDeleteDialog=false;
     console.log("Department details ",object.newDeptId);
     if(object.confirm)
     {
       this.department.updateDepartmentForEmployees(this.selectedDepartment.id,object.newDeptId).subscribe((res)=>{
          this.deleteDepartment();
       },(err)=>{
          this.deleteDepartment();
       })
     }
  }

  //Method For Deleting the Department 
  deleteDepartment()
  {
    this.department.deleteDepartment(this.selectedDepartment.id).subscribe((res)=>{
      this.toastr.success('Department Deleted Successfully');
      this.loadDepartments();
    })
  }
}
