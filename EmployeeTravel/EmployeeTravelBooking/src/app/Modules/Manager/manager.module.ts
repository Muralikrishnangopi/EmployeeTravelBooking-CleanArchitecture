import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';


import { HttpClientModule} from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ManagerRoutingModule } from './manager-routing.module';
import { TravelRequestHistoryComponent } from 'src/app/Manager/travel-request-history/travel-request-history.component';

import { EmployeeListComponent } from 'src/app/Manager/employee-list/employee-list.component';
import { ManagerNavigationComponent } from 'src/app/Manager/manager-navigation/manager-navigation.component';
import { ManagerProfileComponent } from 'src/app/Manager/manager-profile/manager-profile.component';
import { ReviewRequestComponent } from 'src/app/Manager/review-request/review-request.component';
import { SharedModule } from '../SharedModule';
import { ManagerServicesService } from 'src/app/Services/Manager/manager-services.service';
@NgModule({
  declarations: [
    ManagerNavigationComponent,
    EmployeeListComponent,
    ReviewRequestComponent,
    ManagerProfileComponent,
    TravelRequestHistoryComponent,
  ],
  imports: [
    BrowserModule,
    ManagerRoutingModule,
    SharedModule,
    ReactiveFormsModule,
    FormsModule,
    HttpClientModule
  ],
  providers: [ManagerServicesService],

})
export class ManagerModule { }
