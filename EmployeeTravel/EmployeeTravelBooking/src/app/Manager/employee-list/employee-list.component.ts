import { Component, OnInit } from '@angular/core';
import { EmployeeList } from 'src/app/Model/EmployeeList.model';
import { ManagerServicesService } from 'src/app/Services/Manager/manager-services.service';

@Component({
  selector: 'app-employee-list',
  templateUrl: './employee-list.component.html',
  styleUrls: ['./employee-list.component.css']
})
export class EmployeeListComponent implements OnInit {
  employeesList: EmployeeList[] = [];
  searchText!:string;


  emp =[
    {
      employeeId: 1,
      fullName: "Kuralarasan",
      dob: "2000-01-21",
      email: "kuralp55555@gmail.com",
      password: "$2a$11$I7Dub.D.5cMeTRcb8dfEJ.9vIwjqoaCmqqMI3iAKPl0441sF2YkCS",
      phoneNumber: "8989898989",
      role: "Manager",
      managerId: null
    },
    {
      employeeId: 2,
      fullName: "Jaha",
      dob: "2000-01-20",
      email: "jaha@gmail.com",
      password: "$2a$11$K.q71JUoI38DHgxSX.MuZ.LFDPHbArDqppiJv6fRL7SSqXN1UQiMa",
      phoneNumber: "8989898989",
      role: "Admin",
      managerId: null
    },
    {
      employeeId: 3,
      fullName: "PKural",
      dob: "2007-01-07",
      email: "kuralkalai55555@gmail.com",
      password: "$2a$11$oBsUSOHHviX.3b4GxL5pVeZ5bhrbBd386Bc/qStn0./1N5ZyB9xnu",
      phoneNumber: "8989898989",
      role: "Employee",
      managerId: 1
    },
     {
    employeeId: 4,
    fullName: "John",
    dob: "2001-09-21",
    email: "john@gmail.com",
    password: "$2a$11$GNw2fFe.mi4ybO1Eihg0c.DxTG4YtvVk/Fwsi5R3Y9f5ubNcNz8H6",
    phoneNumber: "909090909",
    role: "Employee",
    managerId: 1
  },
  {
    employeeId: 5,
    fullName: "Johnwick",
    dob: "2001-09-21",
    email: "johnwick@gmail.com",
    password: "$2a$11$JIaMl6sd9jRX0eGuWo92TuG3pMcqvl6Ocq1baHIT1xCIh.dgdDBE6",
    phoneNumber: "909090909",
    role: "Employee",
    managerId: 1
  },
  {
    employeeId: 6,
    fullName: "Jackie",
    dob: "2001-09-21",
    email: "jackie@gmail.com",
    password: "$2a$11$qIYocOldnsSlDPNVbw2zbOyusOg3AEnPeVThzBVG3MmhF8EpnHZbW",
    phoneNumber: "909090909",
    role: "Employee",
    managerId: 1
  },
  {
    employeeId: 1,
    fullName: "Kuralarasan",
    dob: "2000-01-21",
    email: "kuralp55555@gmail.com",
    password: "$2a$11$I7Dub.D.5cMeTRcb8dfEJ.9vIwjqoaCmqqMI3iAKPl0441sF2YkCS",
    phoneNumber: "8989898989",
    role: "Manager",
    managerId: null
  },
  {
    employeeId: 2,
    fullName: "Jaha",
    dob: "2000-01-20",
    email: "jaha@gmail.com",
    password: "$2a$11$K.q71JUoI38DHgxSX.MuZ.LFDPHbArDqppiJv6fRL7SSqXN1UQiMa",
    phoneNumber: "8989898989",
    role: "Admin",
    managerId: null
  },
  {
    employeeId: 3,
    fullName: "PKural",
    dob: "2007-01-07",
    email: "kuralkalai55555@gmail.com",
    password: "$2a$11$oBsUSOHHviX.3b4GxL5pVeZ5bhrbBd386Bc/qStn0./1N5ZyB9xnu",
    phoneNumber: "8989898989",
    role: "Employee",
    managerId: 1
  },
   {
  employeeId: 4,
  fullName: "John",
  dob: "2001-09-21",
  email: "john@gmail.com",
  password: "$2a$11$GNw2fFe.mi4ybO1Eihg0c.DxTG4YtvVk/Fwsi5R3Y9f5ubNcNz8H6",
  phoneNumber: "909090909",
  role: "Employee",
  managerId: 1
},
{
  employeeId: 5,
  fullName: "Johnwick",
  dob: "2001-09-21",
  email: "johnwick@gmail.com",
  password: "$2a$11$JIaMl6sd9jRX0eGuWo92TuG3pMcqvl6Ocq1baHIT1xCIh.dgdDBE6",
  phoneNumber: "909090909",
  role: "Employee",
  managerId: 1
},
{
  employeeId: 6,
  fullName: "Jackie",
  dob: "2001-09-21",
  email: "jackie@gmail.com",
  password: "$2a$11$qIYocOldnsSlDPNVbw2zbOyusOg3AEnPeVThzBVG3MmhF8EpnHZbW",
  phoneNumber: "909090909",
  role: "Employee",
  managerId: 1
}
  ]
  paginatedEmployees: EmployeeList[] = [];
  isloading: boolean = true;
  isloadingMore: boolean = false;
  Error!: string;
  selectedRole: string = 'employee'; // Default role to 'employee'

  // Scroll and loading control
  currentIndex: number = 0;
  itemsPerLoad: number = 5;

  constructor(private managerService: ManagerServicesService) {}

  ngOnInit() {

    //Getting the Employee Details From the BehaviourSubject
    this.managerService.ManagerProfile.subscribe((profile) => {
      if (profile) {
        this.managerService.getEmployees(profile.id).subscribe(
          (employees) => {
            this.employeesList = employees;
            //this.filterDataByRole();
            this.isloading = false;
          },
          (error) => {
            this.isloading = false;
            this.Error = error.error.message ? 'No travel records found' : 'Something went wrong';
          }
        );
      }
    });
  }

  // Function to set role and filter data
  // setRole(role: string) {
  //   this.selectedRole = role;
  //   this.currentIndex = 0;
  //   this.paginatedEmployees = [];
  //   //this.filterDataByRole();
  // }

  // Filter employees based on selected role
  // filterDataByRole() {
  //   if (this.selectedRole === 'Employee') {
  //     this.paginatedEmployees = this.employeesList.filter(emp => emp.role === 'Employee');
  //   } else if (this.selectedRole === 'Manager') {
  //     this.paginatedEmployees = this.employeesList.filter(emp => emp.role === 'Manager');
  //   }
  // }

 

  
}
