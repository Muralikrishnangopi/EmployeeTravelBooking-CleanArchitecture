import { HttpClient } from '@angular/common/http';
import { Injectable, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { Employee } from 'src/app/Model/Employee';
import { TravelRequest } from 'src/app/Model/TravelRequest';



@Injectable({
  providedIn: 'root'
})
export class EmployeeListService {
      constructor(private httpClient:HttpClient){}

      baseurl ="https://localhost:44364/api/Admin";
      updateEmployeeUrl="https://localhost:44364/api/Employee"
      apiUrl = "https://localhost:44364/api/TravelRequest/TravelList";

      //Add Employee Method 
      AddEmployee(data:Employee):Observable<Employee>{
        return this.httpClient.post<Employee>(`${this.baseurl}/AddEmployee`,data);
      }

      //Updating the Employee
      UpdateEmployee(Id:number,data:Employee):Observable<Employee>{

        return this.httpClient.put<Employee>(`${this.updateEmployeeUrl}/UpdateEmployee/${Id}`,data);
      }

      //Retrieving All The Employees
      GetEmployee():Observable<Employee[]>{
        return this.httpClient.get<Employee[]>(`${this.updateEmployeeUrl}/GetAllEmployees`);
      }

      //Getting the Specific Employee
      GetEmployeeById(id: number): Observable<Employee> {
        return this.httpClient.get<Employee>(`${this.updateEmployeeUrl}/getEmployeesById/${id}`);
      }

      //Retrieving All Travel Requests
      GetTravelRequests(): Observable<any[]> {
        return this.httpClient.get<TravelRequest[]>(`${this.apiUrl}`);
      }


      //Retrieving All the Managers
      GetManagers(): Observable<any> {
        return this.httpClient.get(`${this.baseurl}/GetAllManagers`); // Replace with actual endpoint for fetching managers
      }

      //Deleting the Specific Employe
      DeleteEmployee(id:number):Observable<Employee>{
        return this.httpClient.delete<Employee>(`${this.baseurl}/DeleteEmployee/${id}`);
      }

      //Updating the Manager While deleting 
      updateManagerForSubordinates(newManagerId:number,oldmanagerId:number)
      {
        const body={NewManagerId:newManagerId,OldManagerId:oldmanagerId};
         return this.httpClient.put(`${this.updateEmployeeUrl}/UpdateManagerForSubordinates`,body);
      }
}
