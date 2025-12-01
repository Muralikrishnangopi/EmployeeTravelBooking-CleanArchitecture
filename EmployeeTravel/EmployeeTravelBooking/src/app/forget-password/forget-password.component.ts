import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import emailjs from '@emailjs/browser';
import { AuthenticateService } from '../Services/Authentication/authenticate.service';
import { NotifyService } from '../Shared/NotifyService.service';

@Component({
    selector: 'app-forget-password',
    templateUrl: './forget-password.component.html',
    styleUrls: ['./forget-password.component.css']
})
export class ForgetPasswordComponent {
    forgetPasswordForm: FormGroup;
    resetPasswordForm: FormGroup;
    otpSent = false;
    generatedOtp: string = '';

    constructor(private fb: FormBuilder, private Authenticate: AuthenticateService,
        private Notify: NotifyService,
        private router: Router) {
        this.forgetPasswordForm = this.fb.group({
            email: ['', [Validators.required, Validators.email]],
            otp: []
        });

        this.resetPasswordForm = this.fb.group({
            otp: ['', [Validators.required]],
            newPassword: ['', [Validators.required, Validators.minLength(6)]],
            confirmPassword: ['', [Validators.required]],
        },
            {
                validator: this.passwordMatchValidator
            });
    }

    onSubmit() {
        if (this.forgetPasswordForm.valid) {

            //Generating the Random Number for Sending the Otp to Email
            this.generatedOtp = Math.floor(100000 + Math.random() * 900000).toString(); // Generate 6-digit OTP
            console.log(this.generatedOtp);

            this.forgetPasswordForm.value.otp = this.generatedOtp;

            //Verifying the Email is Valid or Not
            this.Authenticate.VerifyEmail(this.forgetPasswordForm.value.email).subscribe({
                next: (response: any) => {
                    console.log(response);
                    //   Send OTP via EmailJS
                    emailjs.send(
                        'service_xn93btb',
                        'template_qbc6cof',
                        this.forgetPasswordForm.value,
                        'hk0zgxahSSnpQyXgw'
                    ).then(
                        () => {
                            this.Notify.NotifySuceess('OTP sent successfully!');
                            this.otpSent = true;
                        },
                        (error: any) => {

                            console.error('Error sending OTP:', error);
                            this.Notify.NotifyError('Failed to send OTP. Please try again.');
                        }
                    );
                },
                error: (error: { error: { message: any; }; }) => {
                    const message = error.error.message ?
                        error.error.message : "Failed to reset password"; console.log(error);
                    this.Notify.NotifyError(message);
                }
            }
            )

        }
    }

    //Password Validator
    passwordMatchValidator(Form: FormGroup) {
        const password = Form.get('newPassword')?.value;
        const confirmPassword = Form.get('confirmPassword')?.value;
        if (password && confirmPassword && password !== confirmPassword) {
            return { passwordMismatch: true };  // Return error if passwords don't match
        }
        return null;  // Return null if passwords match
    }


    //Resetting the Password 
    onResetPassword() {
        const { otp, newPassword, confirmPassword } = this.resetPasswordForm.value;

        if (otp !== this.generatedOtp) {
            this.Notify.NotifyError('Invalid OTP');
            return;
        }



        if (this.resetPasswordForm.valid) {
            const body = {
                Email: this.forgetPasswordForm.value.email,
                NewPassword: this.resetPasswordForm.value.newPassword
            }
            this.Authenticate.ForgotPassword(body).subscribe(
                {
                    next: (response: any) => {
                        console.log(response);
                        this.router.navigate(['/login']);
                        this.Notify.NotifySuceess("Password reset suceesfully")
                    },
                    error: (error: any) => {
                        const message = "Failed to reset password;"

                        console.log(error);
                        this.Notify.NotifyError(message);
                    }
                }
            )
        }

    }
}
