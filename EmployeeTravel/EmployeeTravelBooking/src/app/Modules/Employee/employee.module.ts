import { NgModule } from "@angular/core";
import { SharedModule } from "../SharedModule";
import { HomepageComponent } from "src/app/Employee/homepage/homepage.component";
import { PolicyComponent } from "src/app/Employee/policy/policy.component";
import { RequestdetailspageComponent } from "src/app/Employee/requestdetailspage/requestdetailspage.component";
import { NavigationComponent } from "src/app/Employee/navigation/navigation.component";
import { EmployeeRoutingModule } from "./employee-routing.module";
import { BrowserModule } from "@angular/platform-browser";




  
@NgModule({
    declarations: [
        NavigationComponent,
        RequestdetailspageComponent,
        PolicyComponent,
        HomepageComponent,

    ],
    imports: [
        BrowserModule,
        EmployeeRoutingModule,
        SharedModule
      
    ],
    exports:[

    ]
  })
  export class EmployeeModule { }
  