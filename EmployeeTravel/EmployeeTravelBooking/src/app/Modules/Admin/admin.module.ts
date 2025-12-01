import { NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { SharedModule } from '../SharedModule';
import { AddEmployeeComponent } from 'src/app/Admin/add-employee/add-employee.component';
import { ViewEmployeeComponent } from 'src/app/Admin/view-employee/view-employee.component';
import { EditEmployeeComponent } from 'src/app/Admin/edit-employee/edit-employee.component';
import { DeleteEmployeeComponent } from 'src/app/Admin/delete-employee/delete-employee.component';
import { NavigationBarComponent } from 'src/app/Admin/navigation-bar/navigation-bar.component';
import { AdminRoutingModule } from './admin-routing.module';
import { BrowserModule } from '@angular/platform-browser';
import { TravelManagementComponent } from "src/app/Admin/travel-management/travel-management.component";





@NgModule({
  declarations: [
    AddEmployeeComponent,
    ViewEmployeeComponent,
    EditEmployeeComponent,
    DeleteEmployeeComponent,
    NavigationBarComponent,
    TravelManagementComponent,
  ],
  imports: [
    BrowserModule,
    SharedModule,
    HttpClientModule,
    ReactiveFormsModule,
    AdminRoutingModule,
    
  ],
  exports:[
    NavigationBarComponent,
    TravelManagementComponent
  ]
})
export class AdminModule { }
