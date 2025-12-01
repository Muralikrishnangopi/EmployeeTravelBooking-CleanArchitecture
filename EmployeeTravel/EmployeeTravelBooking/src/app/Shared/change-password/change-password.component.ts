import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { UserData } from 'src/app/Model/UserData.model';
import { AuthenticateService } from 'src/app/Services/Authentication/authenticate.service';
import { NotifyService } from 'src/app/Shared/NotifyService.service';

@Component({
  selector: 'app-change-password',
  templateUrl: './change-password.component.html',
  styleUrls: ['./change-password.component.css']
})
export class ChangePasswordComponent {
  passwordForm: FormGroup;
  submitted = false;

  constructor(private fb: FormBuilder,
    private ChangeRequest: AuthenticateService,
    private Notify: NotifyService
  ) {
    this.passwordForm = this.fb.group(
      {
        currentPassword: ['', [Validators.required]],
        newPassword: ['', [Validators.required, Validators.minLength(6)]],
        confirmPassword: ['', [Validators.required]],
      },
      {
        validators: [this.passwordsMatchValidator],
      }
    );
  }

  //Matching the Password and Confirm Password
  passwordsMatchValidator(control: AbstractControl) {
    const newPassword = control.get('newPassword')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;
  
    console.log(newPassword + " "+confirmPassword);
   if (newPassword && confirmPassword && newPassword !== confirmPassword) {
      return { mismatch: true }; // error key is 'mismatch'
    }
    return null;
  }

  //Submitting the New Password to the Backend
  onSubmit() {
    this.submitted = true;
    if (this.passwordForm.valid) {
      console.log('Form Submitted', this.passwordForm.value);
      const userData: string | null = localStorage.getItem("userData");
      console.log("Getting the email Id " + userData);
      if (userData) {
        const emailId = (JSON.parse(userData) as UserData)!.email;
        // Prepare the payload for the update request

        const updatePayload = {
          emailId: emailId,
          oldPassword: this.passwordForm.value["currentPassword"],
          newPassword: this.passwordForm.value["confirmPassword"]
        };

        this.ChangeRequest.changePassword(updatePayload).subscribe({
          next: (response) => {
            this.Notify.NotifySuceess('Password changed successfully!');

            this.passwordForm.reset();
            this.submitted = false;
          },
          error: (error) => {
            this.Notify.NotifyError(error.error.message || 'Failed to change password.');

          },
        });

      }
    }

  }
}
