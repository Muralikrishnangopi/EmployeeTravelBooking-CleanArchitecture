import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import * as moment from 'moment';

import { UserData } from 'src/app/Model/UserData.model';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';
import { TravelService } from 'src/app/Services/Travel/travel.service';
import { NotifyService } from 'src/app/Shared/NotifyService.service';

@Component({
  selector: 'app-travel-request',
  templateUrl: './travel-request.component.html',
  styleUrls: ['./travel-request.component.css']
})
export class TravelRequestComponent implements OnInit {
  travelform!: FormGroup;
  DateBegin! : Date;

  minStartDate!: Date;
  minEndDate!: Date;
  


  constructor(private fb: FormBuilder,private service:TravelService,
    private router : Router,
    private Notice : NotifyService,
    private Authenticate:AuthenticateService
  ) {

  }
  ngOnInit(): void {
    if(!localStorage.getItem("managerId")){
      this.router.navigate(['/manager/Dashboard']);
    }

       // Calculate the minimum start date (7 days from today)
       const today = new Date();
       this.minStartDate = new Date(today.setDate(today.getDate() + 7));
      

    this.travelform = this.fb.group({



      origin: [
        '',
        [
          Validators.required,
          Validators.minLength(3),
          Validators.pattern(/^[A-Za-z\s]+$/)
        ]
      ],

      travelin: [
        '',
        [
          Validators.required,
          Validators.pattern(/^(Domestic|International)$/)
        ]
      ],


      destination: [
        '',
        [
          Validators.required,
          Validators.minLength(3),
          Validators.pattern(/^[A-Za-z\s]+$/)
        ]
      ],


      purpose: [
        '',
        [
          Validators.required,
          Validators.pattern(/^(?!Select one).*$/)
        ]
      ],


      client: [
        '',
        [
          Validators.required,
          Validators.minLength(3),
          Validators.pattern(/^[A-Za-z0-9\s]+$/)
        ]
      ],


  


      startdate: [
        '',
        [
          Validators.required,
          this.validateStartDate.bind(this)
        ]
      ],


      enddate: [
        '',
        [
          Validators.required,
          this.validateEndDate.bind(this)

        ]
      ],
      triptype:['',[Validators.required]],
      businessimpact:['',[Validators.required]]
    });



  }
   // Validation for Start Date
   validateStartDate(control: AbstractControl): { [key: string]: boolean } | null {
    const startDate = new Date(control.value);

    console.log("Start Date Validation :"+this.minStartDate);

    if (!control.value) {
      return null;
    }
    if (moment(startDate.toISOString().split('T')[0]).isBefore(this.minStartDate.toISOString().split('T')[0])) {
      return { startDateInvalid: true }; // Invalid if start date is before 7 days from today
    }
    return null;
  }

  // Validation for End Date
  validateEndDate(control: AbstractControl): { [key: string]: boolean } | null {
    if (!this.travelform) {
      return null;
    }

    const startDate = new Date(this.travelform.get('startdate')?.value);
    const endDate = new Date(control.value);

    if (!control.value || !startDate) {
      return null;
    }
    if (moment(endDate.toISOString().split('T')[0]).isSameOrBefore(startDate.toISOString().split('T')[0])) {
      return { endDateInvalid: true }; // Invalid if end date is before or same as start date
    }
    return null;
  }

  onStartDateChange(event: any): void {
    const selectedDate = new Date(event.target.value);
    if (selectedDate) {
      // Set minimum end date based on the selected start date
      this.minEndDate = new Date(selectedDate);
      console.log(this.minEndDate);
      this.minEndDate.setDate(this.minEndDate.getDate() + 1); // End date must be at least 1 day after start date
    }
  }



  //Submitting the Data to Backend
  onSubmit(): void {

    if (this.travelform.invalid) {
      this.travelform.markAllAsTouched();
      console.error('Form validation errors:', this.travelform.errors);
      return;
    }
    
    
    this.service.AddRequest(this.travelform.value).subscribe({
      
        next:(data) => {
        this.Notice.NotifySuceess('Request successfully Added');
        console.log('Request successfully added:', data);
        // let role = (JSON.parse(""+localStorage.getItem("userData")) as UserData).role;
        window.history.back();
        
      },
      error:(error)=>{
         this.Notice.NotifyError('Failed to Add Request');
      }
      
    }
    );
  }

}
