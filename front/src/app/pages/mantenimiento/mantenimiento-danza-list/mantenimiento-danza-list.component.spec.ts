import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MantenimientoDanzaListComponent } from './mantenimiento-danza-list.component';

describe('MantenimientoDanzaListComponent', () => {
  let component: MantenimientoDanzaListComponent;
  let fixture: ComponentFixture<MantenimientoDanzaListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MantenimientoDanzaListComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(MantenimientoDanzaListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});