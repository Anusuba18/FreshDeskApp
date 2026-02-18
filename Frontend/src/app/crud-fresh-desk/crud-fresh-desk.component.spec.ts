import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CrudFreshDeskComponent } from './crud-fresh-desk.component';

describe('CrudFreshDeskComponent', () => {
  let component: CrudFreshDeskComponent;
  let fixture: ComponentFixture<CrudFreshDeskComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CrudFreshDeskComponent]
    });
    fixture = TestBed.createComponent(CrudFreshDeskComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
