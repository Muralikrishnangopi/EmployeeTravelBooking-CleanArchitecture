import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { HomepageComponent } from "src/app/Employee/homepage/homepage.component";
import { NavigationComponent } from "src/app/Employee/navigation/navigation.component";
import { PolicyComponent } from "src/app/Employee/policy/policy.component";
import { RequestdetailspageComponent } from "src/app/Employee/requestdetailspage/requestdetailspage.component";
import { TravelRequestComponent } from "src/app/Shared/travel-request/travel-request.component";
import { ChangePasswordComponent } from "src/app/Shared/change-password/change-password.component";
import { AuthGuard } from "src/app/Shared/guard/auth.guard";

const routes:Routes=[
    {
    path:'employee',component: NavigationComponent,children:[
    {path:'',redirectTo:'home',pathMatch:"full"},
    {path:'travelrequest',component:TravelRequestComponent},
    {path:'travelrequestdetail',component:RequestdetailspageComponent},
    {path:'travelpolicy',component:PolicyComponent},
    {path:'home',component:HomepageComponent},
    {path:'changepassword',component:ChangePasswordComponent}],canActivate:[AuthGuard]
    }

  ]

  @NgModule({
    imports: [RouterModule.forRoot(routes)],
    exports: [RouterModule]
  })
export class EmployeeRoutingModule {
  
}