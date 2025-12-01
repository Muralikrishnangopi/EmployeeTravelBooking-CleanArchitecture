import { Injectable } from '@angular/core';
import emailjs from '@emailjs/browser';
import { ToastrService } from 'ngx-toastr';
@Injectable({
  providedIn: 'root'
})
export class EmailService {

  constructor(private notif:ToastrService) { }

  //Sending the Notification to the Email
  sendNotification(Data:any)
  {
    console.log(Data);
      emailjs.send(
        'service_xn93btb',
        'template_2g2drsq',
        Data,
        'hk0zgxahSSnpQyXgw'
    ).then(
        () => {
            this.notif.success('Password sent successfully!');
        },
        (error) => {
            console.error('Error sending Password:', error);
            this.notif.error('Failed to send Password. Please try again.');
        }
    );
  }

  // forgotPasswordOtp(Data:any)
  // {
  //   emailjs.send(
  //     'service_xn93btb',
  //     'template_qbc6cof',
  //      Data,
  //     'hk0zgxahSSnpQyXgw'
  // ).then(
  //     () => {
  //         this.notif.success('OTP sent successfully!');
  //     },
  //     (error) => {
       
  //         console.error('Error sending OTP:', error);
  //         this.notif.error('Failed to send OTP. Please try again.');
  //     }
  // );
  // }

}
