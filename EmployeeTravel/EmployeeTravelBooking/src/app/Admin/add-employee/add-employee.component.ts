import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { EmployeeListService } from 'src/app/Services/Admin/employee-list.service';
import { Employee } from 'src/app/Model/Employee';
import { Department } from 'src/app/Model/Department';
import { DepartmentService } from 'src/app/Services/Department/department.service';
import { EmailService } from 'src/app/Services/Email/email.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-add-employee',
  templateUrl: './add-employee.component.html',
  styleUrls: ['./add-employee.component.css']
})
export class AddEmployeeComponent  implements OnInit {
  managers: Employee[] = []; // Array to store manager data
  maxDate! : string;
  Departments:Department[]=[];

  EmployeeForm:FormGroup;
  
  //CONSTRUTOR FOR INJECTING THE SERVICE
  constructor(private empservice:EmployeeListService,private fb:FormBuilder,private toastr: ToastrService,private department:DepartmentService,private email:EmailService,private router:Router){
      const today = new Date();

      // Calculate the date for 18 years ago
      const eighteenYearsAgo = new Date();
      eighteenYearsAgo.setFullYear(today.getFullYear() - 18);
  
      // Format the date as YYYY-MM-DD
       this.maxDate = eighteenYearsAgo.toISOString().split('T')[0];
  
      //INITIALIZING THE FORM FIELDS
      this.EmployeeForm=this.fb.group({
        // employeeId: [''],
        fullName: ["",[Validators.required, Validators.minLength(3)]],
        dob: ["",[Validators.required,this.ageValidator.bind(this)]],
        email: ["",[Validators.required, Validators.email]],
        password: ["",[Validators.required, Validators.minLength(6)]],
        phoneNumber: ["",[Validators.required, Validators.pattern('^[6-9][0-9]{9}$')]],
        role: ["", Validators.required],
        managerId: ["",[Validators.required]],
        DepartmentId:["",[Validators.required]]      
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

    ngOnInit(){
      this.loadManagers();
      this.loadDepartments();
    }
    
    //LOADING THE DEPARTMENTS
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

    //GETTING THE EXISTING MANAGERS
    loadManagers(): void {
      this.empservice.GetManagers().subscribe({
        next: (response: Employee[]) => {
          console.log(response);
          this.managers =  response 
        },
        error: (error) => {
          console.error('Error loading managers', error);
          this.toastr.error('Failed to load managers');
        }
      });
    }  
    
    //SUBMITTING THE FORM TO BACKEND
    OnSubmit(){
  
      if (!(this.EmployeeForm.value["managerId"] as string)) {
        this.EmployeeForm.patchValue({ managerId: null });
      }

      console.log("Onsubmit Called");
      console.log(this.EmployeeForm.value);

      this.empservice.AddEmployee(this.EmployeeForm.value).subscribe({
        next: (response)=>{
          console.log('response',response);
          const body={
            fullName:this.EmployeeForm.get('fullName')?.value,
            email:this.EmployeeForm.get('email')?.value,
            password:this.EmployeeForm.get('password')?.value
         }
         this.email.sendNotification(body);
         this.router.navigate(['/admin/EmployeeDetails']);
          this.toastr.success('Employee Added Successfully!', 'Success', {
            timeOut: 3000, // 3 seconds timeout
            positionClass: 'toast-top-right', // Position of the toast
            closeButton: true, // Add a close button to the toast
          });
        },
       error: (error) => {
          console.error('Error adding employee', error);
          this.toastr.error(error.error? error.error : 'Failed');
        }
      }
        )
    }

  
  }