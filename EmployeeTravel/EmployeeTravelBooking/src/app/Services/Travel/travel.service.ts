import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TravelRequest } from 'src/app/Model/TravelRequest';
import { UserData } from 'src/app/Model/UserData.model';

@Injectable({
  providedIn: 'root'
})
export class TravelService {

    loginurl='https://localhost:44364/api/User/Authenticate'
    signupurl='https://localhost:44364/api/User/Register'


  constructor(private http:HttpClient) { }
   apiurl='https://localhost:44364/api/TravelRequest/CreateTravelRequest'

   //Creating the New Travel Request
   AddRequest(Request:any):Observable<any>
   {
     Request.employeeId = (JSON.parse("" + localStorage.getItem("userData")) as UserData).id;
    console.log(Request);
    return this.http.post<any>(this.apiurl,Request);
   }

   //Getting the Travel Request By Employee Id
   getRequest(EmployeeId :number):Observable<TravelRequest[]>{
    return this.http.get<TravelRequest[]>(`https://localhost:44364/api/TravelRequest/GetRequestByEmployeeId/${EmployeeId}`);
   }
}
