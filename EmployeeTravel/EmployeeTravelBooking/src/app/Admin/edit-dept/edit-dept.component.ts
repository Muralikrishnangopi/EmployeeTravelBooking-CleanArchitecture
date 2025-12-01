import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { DepartmentService } from 'src/app/Services/Department/department.service';

@Component({
  selector: 'app-edit-dept',
  templateUrl: './edit-dept.component.html',
  styleUrls: ['./edit-dept.component.css']
})
export class EditDeptComponent {
  editForm!: FormGroup;
  @Input() departmentData: any;//Getting the Data From Parent Component
  @Output() childData = new EventEmitter<boolean>();//Passing the Data to Parent Component
  constructor(private dept: DepartmentService, private fb: FormBuilder, private notif: ToastrService) { }
  
  ngOnInit() {
    this.editForm = this.fb.group({
      DeptName: [this.departmentData.name, Validators.required]
    })
  }
  
  //Updating the Departmnet Name 
  onEdit() {
    const body = {
      Id: this.departmentData.id,
      Name: this.editForm.get('DeptName')?.value
    }
    this.dept.updateDepartment(this.departmentData.id, body).subscribe(() => {
      this.childData.emit(false);
      this.notif.success('SUCCESS', 'Department Edited Successfully', { timeOut: 3000 });
    },
      () => {
        this.childData.emit(true);
      }
    )
  }

  //Emitting the Data to Parent Component
  onCancel() {
    this.childData.emit(false);
  }
}
