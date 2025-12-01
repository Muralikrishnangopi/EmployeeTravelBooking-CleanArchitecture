import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ManagerModule } from './Modules/Manager/manager.module';
import { SharedModule } from './Modules/SharedModule';
import { AuthenticateService } from './Services/Authentication/authenticate.service';
import { LoginComponent } from './login/login.component';
import { PageNotFoundComponent } from './page-not-found/page-not-found.component';
import { AdminModule } from './Modules/Admin/admin.module';
import { EmployeeModule } from './Modules/Employee/employee.module';
import { NavigationComponent } from './navigation/navigation.component';
import { FaqComponent } from './faq/faq.component';
import { HeaderComponent } from './header/header.component';
import { HomeComponent } from './home/home.component';
import { FooterComponent } from './footer/footer.component';
import { AboutUsComponent } from './about-us/about-us.component';
import { DepartmentDetailsComponent } from './Admin/department-details/department-details.component';
import { ForgetPasswordComponent } from './forget-password/forget-password.component';
import { CreateDeptComponent } from './Admin/create-dept/create-dept.component';
import { EditDeptComponent } from './Admin/edit-dept/edit-dept.component';
import { DeleteDeptComponent } from './Admin/delete-dept/delete-dept.component';
@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    PageNotFoundComponent,
    HeaderComponent,
    HomeComponent,
    FooterComponent,
    NavigationComponent,
    AboutUsComponent,
    FaqComponent,
    DepartmentDetailsComponent,
    ForgetPasswordComponent,
    CreateDeptComponent,
    EditDeptComponent,
    DeleteDeptComponent
    
    
  ],
  imports: [
    BrowserModule,
    ManagerModule,
    EmployeeModule,
    AdminModule,
    SharedModule,

    AppRoutingModule
  ],
  providers: [AuthenticateService],
  bootstrap: [AppComponent]
})
export class AppModule { }
