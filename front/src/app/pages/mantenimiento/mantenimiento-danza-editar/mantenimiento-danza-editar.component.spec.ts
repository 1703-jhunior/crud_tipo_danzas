import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MantenimientoDanzaEditarComponent } from './mantenimiento-danza-editar.component';

describe('MantenimientoDanzaEditarComponent', () => {
  let component: MantenimientoDanzaEditarComponent;
  let fixture: ComponentFixture<MantenimientoDanzaEditarComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MantenimientoDanzaEditarComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(MantenimientoDanzaEditarComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should be created', () => {
    expect(component).toBeTruthy();
  });
});