import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Department } from 'src/app/Model/Department';

@Injectable({
  providedIn: 'root'
})
export class DepartmentService {

  baseURL:string='https://localhost:44364/api/Department';
  constructor(private http:HttpClient) { }

  //Getting All the Departments
  GetAllDepartments()
  {
    return this.http.get<Department[]>(`${this.baseURL}/GetAllDepartments`)
  }
  
  //Getting the Departments By their id
  GetDepartmentById(id:number)
  {
    return this.http.get<Department>(`${this.baseURL}/GetDepartmentById/${id}`);
  }

  //Creating the New Department
  createDepartment(deptObj:any)
  {
    return this.http.post(`${this.baseURL}/CreateDepartment`,deptObj)
  }

  //Updating the Existing Department
  updateDepartment(deptid:number,deptObj:any)
  {
    return this.http.put(`${this.baseURL}/UpdateDepartment/${deptid}`,deptObj)
  }

  //Deleting the Department
  deleteDepartment(id:number)
  {
    console.log(id);
    return this.http.delete(`${this.baseURL}/DeleteDepartment/${id}`)
  }

  //Updating the Department While Deleting
  updateDepartmentForEmployees(oldDeptId:number,newDeptId:number)
  {
    const body={
      OldDepartmentId:oldDeptId,
      NewDepartmentId:newDeptId
    }
    return this.http.put(`${this.baseURL}/UpdateDepartmentForEmployees`,body);
  }
}
