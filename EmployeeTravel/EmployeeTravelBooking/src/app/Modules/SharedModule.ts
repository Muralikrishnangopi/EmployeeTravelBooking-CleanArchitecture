import { CommonModule, DatePipe } from "@angular/common";
import { NgModule } from "@angular/core";
import { FormsModule, ReactiveFormsModule } from "@angular/forms";
import { ParsedatePipe } from "src/app/Shared/Pipe/DatePipe/parsedate.pipe";
import { TravelFilterPipe } from "src/app/Shared/Pipe/TravelFilterPipe/travel-filter.pipe";
import { LoadingSpinnerComponent } from "src/app/Shared/loading-spinner/loading-spinner.component";
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { ToastrModule } from 'ngx-toastr';
import { FooterComponent } from "src/app/Shared/footer/footer.component";
import { ChangePasswordComponent } from "../Shared/change-password/change-password.component";
import { TravelRequestComponent } from "../Shared/travel-request/travel-request.component";
import { EmployeeFilter } from "../Shared/Pipe/EmployeeFilter/employeefilter.pipe";

@NgModule({
    declarations: [
        TravelFilterPipe,
        ParsedatePipe,
        LoadingSpinnerComponent,
        FooterComponent,
        ChangePasswordComponent,
        TravelRequestComponent,
        EmployeeFilter
    ],
    imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        BrowserAnimationsModule,
        ToastrModule.forRoot()
    ],
    exports: [
        TravelFilterPipe,
        ParsedatePipe,
        EmployeeFilter,
        LoadingSpinnerComponent,
        FormsModule,
        ReactiveFormsModule,
        FooterComponent,
        TravelRequestComponent
    ],
    providers:[]
})

export class SharedModule{}