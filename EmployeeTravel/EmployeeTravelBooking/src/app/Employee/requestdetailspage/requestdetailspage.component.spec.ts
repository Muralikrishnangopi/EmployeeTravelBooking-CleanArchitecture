import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RequestdetailspageComponent } from './requestdetailspage.component';

describe('RequestdetailspageComponent', () => {
  let component: RequestdetailspageComponent;
  let fixture: ComponentFixture<RequestdetailspageComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [RequestdetailspageComponent]
    });
    fixture = TestBed.createComponent(RequestdetailspageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
