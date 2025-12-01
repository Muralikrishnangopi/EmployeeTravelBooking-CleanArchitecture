export interface Employee {
    id: number;
    fullName: string;
    dob: string; 
    email: string;
    password: string;
    phoneNumber: string;
    role: string;
    token?:string
    managerId?: number;
    departmentId:string;
    
}
