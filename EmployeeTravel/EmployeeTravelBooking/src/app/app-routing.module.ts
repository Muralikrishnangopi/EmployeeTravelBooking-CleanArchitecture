import { NgModule } from  '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { PageNotFoundComponent } from './page-not-found/page-not-found.component';
import { AuthGuard } from './Shared/guard/auth.guard';

import { FaqComponent } from './faq/faq.component';
import { AboutUsComponent } from './about-us/about-us.component';
import { FooterComponent } from './footer/footer.component';
import { HomeComponent } from './home/home.component';
import { ForgetPasswordComponent } from './forget-password/forget-password.component';

const routes: Routes = [
  {path:'',redirectTo:'home',pathMatch:'full'},
  {path:'faq',component:FaqComponent},
  {path:'login', component: LoginComponent},
  {path:'forgot-password',component:ForgetPasswordComponent},
  
  {path: 'manager', loadChildren: ()=> import('./Modules/Manager/manager.module').then(m=>m.ManagerModule)
  },
  {path:'admin',loadChildren : ()=>import('./Modules/Admin/admin.module').then(admin=>admin.AdminModule)
  },
  {
    path:'employee',loadChildren: ()=>import('./Modules/Employee/employee.module').then(employee=>employee.EmployeeModule)
  },
  {path:'about-us',component:AboutUsComponent},
  {path:'footer',component:FooterComponent},
  {path:'home',component:HomeComponent},
  {path: '**', component:PageNotFoundComponent},

];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
