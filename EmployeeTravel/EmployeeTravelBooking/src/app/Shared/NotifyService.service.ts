import { Injectable } from "@angular/core";
import { ToastrService } from "ngx-toastr";

@Injectable({
    providedIn: 'root'
  })
export class NotifyService {
    constructor(private toastr: ToastrService) {
        
    }
   NotifySuceess(message : string){
    this.toastr.success(message, 'Success', {
        timeOut: 3000, // 3 seconds timeout
        positionClass: 'toast-top-right', // Position of the toast
        closeButton: true, // Add a close button to the toast
      });
   }

   NotifyError(message : string){
    this.toastr.error(message);

   }
}