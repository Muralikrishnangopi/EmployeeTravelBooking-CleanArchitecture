import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, map } from 'rxjs';
import { Profile } from '../../Model/profile.model';
import { EmployeeList } from '../../Model/EmployeeList.model';
import { UpdateTravelDetails } from '../../Model/UpdateTravelDetails';
import { TravelRequest } from 'src/app/Model/TravelRequest';



 export interface UpdatePassword{
  emailId : string,
  oldPassword : string,
  newPassword : string
 }



@Injectable({
  providedIn: 'root'
})
export class ManagerServicesService {
   private profile! : Profile;
   ManagerProfile = new BehaviorSubject<Profile | null>(null);

   private travelRequestsCount = new BehaviorSubject<number>(0);
   travelRequestsCount$ = this.travelRequestsCount.asObservable();

  constructor(private http : HttpClient) { }

  //Updating the Coubt of Non Pending Travel Request
  updateTravelRequestsCount(newCount: number) {
    this.travelRequestsCount.next(newCount); // Update BehaviorSubject
  }

  //Getting Profile for Manager
  getManagerProfile(employeeId : number) {
    return this.http.get<Profile>(`https://localhost:44364/api/Employee/GetEmployeesById/${employeeId}`).pipe(map(response=>{
      this.ManagerProfile.next(response);
      console.log(response);
      return response;
    }));

  }

  //Getting the Subordinates For the Manager
  getEmployees(EmployeeId:number):Observable<EmployeeList[]>{
    return this.http.get<EmployeeList[]>(`https://localhost:44364/api/Employee/GetSubordinates/${EmployeeId}`);
  }
   
  //Changing the Password
  changePassword(UpdatePassword : UpdatePassword){
    return this.http.put("https://localhost:44364/api/Auth/ChangePassword",UpdatePassword);
  }
  
  //Updating the Mnager Profile
  UpdateProfile(employeeProfile : Profile){
      return this.http.put<Profile>("https://localhost:44364/api/Employee/UpdateProfile",employeeProfile);
  }

  //Getting the Non Pending Travel Request
  GetEmployeeRequest(employeeId :number){
    return this.http.get<TravelRequest[]>(`https://localhost:44364/api/TravelRequest/GetRequestByManagerId/${employeeId}`);
  }

  //Updating the Travel Request Status
  UpdateTravel(update: UpdateTravelDetails) {
    return this.http.put(`https://localhost:44364/api/TravelRequest/UpdateTravelStatus/${update.travelId}`, update);
  }

  getTravelHistory(managerId : number):Observable<TravelRequest[]>{
    return this.http.get<TravelRequest[]>(`https://localhost:44364/api/TravelRequest/GetNonPendingList/${managerId}`);
  }

}
