import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { EmployeeListService } from 'src/app/Services/Admin/employee-list.service';
import { Employee } from 'src/app/Model/Employee';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Department } from 'src/app/Model/Department';
import { DepartmentService } from 'src/app/Services/Department/department.service';

@Component({
  selector: 'app-edit-employee',
  templateUrl: './edit-employee.component.html',
  styleUrls: ['./edit-employee.component.css']
})
export class EditEmployeeComponent implements OnInit {

  employees:any={};
  employeeId!:number;
  maxDate !: string;
  managers: Employee[] = [];
  Departments: Department[] = []
  filterManagers: Employee[]=[]
  EmployeeForm:FormGroup;
    constructor(private empservice:EmployeeListService,private fb:FormBuilder,private router:Router,
      private route : ActivatedRoute,
      private toastr: ToastrService,
      private department:DepartmentService){
      const today = new Date();

      // Calculate the date for 18 years ago
      const eighteenYearsAgo = new Date();
      eighteenYearsAgo.setFullYear(today.getFullYear() - 18);
  
      // Format the date as YYYY-MM-DD
       this.maxDate = eighteenYearsAgo.toISOString().split('T')[0];
  
      //Initialize the Form Fields
      this.EmployeeForm=this.fb.group({
        id: [''],
        password:[''],
        fullName: ["",[Validators.required, Validators.minLength(3)]],
        dob: ["",[Validators.required, this.ageValidator.bind(this)]],
        email: ["",[Validators.required, Validators.email]],
        phoneNumber: ["",[Validators.required, Validators.pattern('^[6-9][0-9]{9}$')]],
        role: ["", Validators.required],
        managerId: [null,[Validators.required]],
        DepartmentId:[null,[Validators.required]]     
      })
    }

  // Custom validator to ensure age is at least 18 years
  ageValidator(control: AbstractControl): { [key: string]: any } | null {
    const selectedDate = new Date(control.value);
    const today = new Date();
    const eighteenYearsAgo = new Date();
    eighteenYearsAgo.setFullYear(today.getFullYear() - 18);

    return selectedDate > eighteenYearsAgo ? { invalidAge: true } : null;
  }
   

    ngOnInit(): void {
      this.employeeId = +this.route.snapshot.paramMap.get('employeeId')!; 
      if(this.employeeId){
      console.log(this.employeeId);
      this.loadManagers();
      this.loadDepartments();

       this.loadEmployee(this.employeeId);
      }
    }
    
    //Getting the Separate Employee 
    loadEmployee(id:number):void{
      this.empservice.GetEmployeeById(id).subscribe(
        (data: any) => {
         if(data){
          this.employees = data;
          console.log("Employeees details"+data);
           this.employees!.dob =this.formatDate(this.employees!.dob); 
         }
        },
      );
      console.log("Employeees "+this.employees);
    }
    
    //Loading the Existing Departments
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

    //Getting the Existing Managers
    loadManagers(): void {
      this.empservice.GetManagers().subscribe({
        next: (response: Employee[]) => {
          console.log(response);
          this.managers = response
          this.filterManagers = this.managers.filter(x => x.id != this.employeeId);
        },
        error: (error) => {
          console.error('Error loading managers', error);
          this.toastr.error('Failed to load managers');
        }
      });
    } 
    
  //updating the Employee Details  
  OnSubmit(){
    console.log(this.employees.managerId);


    if (!(this.EmployeeForm.get('managerId')?.value)) {
      this.EmployeeForm.patchValue({ managerId: null });
    }

    this.EmployeeForm.value.id=this.employeeId;
    this.EmployeeForm.value.password = this.employees!.password;
    const body: Employee = {
      id: this.employeeId,
      fullName: this.EmployeeForm.get('fullName')?.value,
      password: this.employees.password,
      dob: this.EmployeeForm.get('dob')?.value,
      email: this.EmployeeForm.get('email')?.value,
      phoneNumber: this.EmployeeForm.get('phoneNumber')?.value,
      role: this.EmployeeForm.get('role')?.value,
      managerId: this.EmployeeForm.get('managerId')?.value,
      departmentId: this.EmployeeForm.get('DepartmentId')?.value
    }
    this.empservice.UpdateEmployee(this.employeeId, body).subscribe({
      next: (response)=>{
        console.log('response',response);
        this.toastr.success('Updated Successfully!', 'Success', {
          timeOut: 3000, // 3 seconds timeout
          positionClass: 'toast-top-right', // Position of the toast
          closeButton: true, // Add a close button to the toast
      });
      this.router.navigateByUrl('/admin/EmployeeDetails');


    },
      error: (error) => {
        console.error('Error adding employee', error);
        this.toastr.error('Failed');
      }}

      )
  }


  formatDate(date: string): string {
    const dateObject = new Date(date);
    return dateObject.toISOString().split('T')[0]; // Extract YYYY-MM-DD
  }

}
