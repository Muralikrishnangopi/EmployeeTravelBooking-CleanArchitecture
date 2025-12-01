import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { EmployeeListComponent } from 'src/app/Manager/employee-list/employee-list.component';
import { ManagerNavigationComponent } from 'src/app/Manager/manager-navigation/manager-navigation.component';
import { ManagerProfileComponent } from 'src/app/Manager/manager-profile/manager-profile.component';
import { TravelRequestHistoryComponent } from 'src/app/Manager/travel-request-history/travel-request-history.component';
import { ReviewRequestComponent } from 'src/app/Manager/review-request/review-request.component';
import { ChangePasswordComponent } from 'src/app/Shared/change-password/change-password.component';
import { AuthGuard } from 'src/app/Shared/guard/auth.guard';
import { TravelRequestComponent } from 'src/app/Shared/travel-request/travel-request.component';
 
 
const routes: Routes = [
  {path:'manager', component: ManagerNavigationComponent ,canActivate:[AuthGuard],
  children:[
  { path: '', redirectTo: 'Dashboard',pathMatch:'full' },  // Default child route
  {path: 'RequestHistory', component:TravelRequestHistoryComponent},
  {path : 'ReviewRequests', component:ReviewRequestComponent},
  {path: 'RaiseTravelRequest', component:TravelRequestComponent},
  {path: 'EmployeesList' , component : EmployeeListComponent},
  {path: 'Dashboard' , component: ManagerProfileComponent},
  {path: 'ChangePassword' , component: ChangePasswordComponent},
],
  }
];
 
@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ManagerRoutingModule { }