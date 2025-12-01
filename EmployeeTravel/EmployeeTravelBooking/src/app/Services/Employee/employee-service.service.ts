import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map } from 'rxjs';
import { Profile } from 'src/app/Model/profile.model';

@Injectable({
  providedIn: 'root'
})
export class EmployeeServiceService {

  constructor(private http:HttpClient) { }


  //Getting the Employee For Profile
  getEmployeeProfile(employeeId : number) {
    return this.http.get<Profile>(`https://localhost:44364/api/Employee/GetEmployeesById/${employeeId}`).pipe(map(response=>{
      console.log(response);
      return response;
    }));
}
}
