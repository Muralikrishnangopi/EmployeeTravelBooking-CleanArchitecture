export interface UserData{
    id: string,
    fullName:string,
    email : string,
    token: string,
    expiresIn : Date,
    role : string,
    managerId? : string
}
