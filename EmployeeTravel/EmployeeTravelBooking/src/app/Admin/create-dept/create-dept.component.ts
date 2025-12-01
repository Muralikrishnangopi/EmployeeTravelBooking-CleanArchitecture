import { Component, EventEmitter, Output } from '@angular/core';
import { FormGroup, FormControl, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { DepartmentService } from 'src/app/Services/Department/department.service';

@Component({
  selector: 'app-create-dept',
  templateUrl: './create-dept.component.html',
  styleUrls: ['./create-dept.component.css']
})
export class CreateDeptComponent {
  deptForm!: FormGroup;
  @Output() isSubmit = new EventEmitter<boolean>();
  constructor(private dept: DepartmentService, private notif: ToastrService) {

  }

  ngOnInit() {
    this.deptForm = new FormGroup({
      DeptName: new FormControl(null, [Validators.required])
    })
  }

  //SUBMITTING TO THE BACKEND
  onSubmit() {
    const body = {
      Name: this.deptForm.get('DeptName')?.value
    }
    this.dept.createDepartment(body).subscribe((res) => {
      console.log("Success");
      this.notif.success('SUCCESS', 'Department created Successfully', { timeOut:3000 })
      this.isSubmit.emit(false);
    },
      (err) => {
        this.isSubmit.emit(true);
        this.notif.error('ERROR', 'Something Went Wrong', { timeOut: 3000 });
      }
    )
  }
  onCancel() {
    this.isSubmit.emit(false);
  }
}
