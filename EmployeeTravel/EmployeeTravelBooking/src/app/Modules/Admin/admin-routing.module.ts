import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { AddEmployeeComponent } from "src/app/Admin/add-employee/add-employee.component";
import { DeleteEmployeeComponent } from "src/app/Admin/delete-employee/delete-employee.component";
import { EditEmployeeComponent } from "src/app/Admin/edit-employee/edit-employee.component";
import { NavigationBarComponent } from "src/app/Admin/navigation-bar/navigation-bar.component";
import { ViewEmployeeComponent } from "src/app/Admin/view-employee/view-employee.component";
import { AuthGuard } from "src/app/Shared/guard/auth.guard";
import { TravelManagementComponent } from "src/app/Admin/travel-management/travel-management.component";
import { DepartmentDetailsComponent } from "src/app/Admin/department-details/department-details.component";

const routes: Routes = [
    {path:'admin',component:NavigationBarComponent,canActivate:[AuthGuard],
      children:[
      {path:'',redirectTo:'EmployeeDetails',pathMatch:"full"},
      {path:'AddEmployee', component:AddEmployeeComponent},
      {path: 'TravelManagement',component:TravelManagementComponent},
      {path:'Department-details',component:DepartmentDetailsComponent},
      {path:'EmployeeDetails',component:ViewEmployeeComponent},
      {path:'EditEmployee/:employeeId',component:EditEmployeeComponent},
      {path:'DeleteEmployee/:employeeId',component:DeleteEmployeeComponent}
    ]
}
  ];
  
  @NgModule({ 
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
  })
  export class AdminRoutingModule { }
  