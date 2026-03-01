import {
  ChangeDetectionStrategy,
  Component,
  effect,
  inject,
  input,
  output,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DanzaDto } from '../../../models/danza/DanzaDto.model';
import { DanzaTipoDto } from '../../../models/danza/DanzaTipoDto.model';
import { DanzaService } from '../../../services/danza/danza.service';

@Component({
  selector: 'app-mantenimiento-danza-editar',
  imports: [ReactiveFormsModule],
  templateUrl: './mantenimiento-danza-editar.component.html',
  styleUrls: ['./mantenimiento-danza-editar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoDanzaEditarComponent {

  danza = input<DanzaDto | null>(null);
  tiposDanza = input<DanzaTipoDto[] | null>(null);
  modo = input<'crear' | 'editar'>('crear');

  cancelado = output<void>();
  guardado = output<void>();

  private readonly danzaService = inject(DanzaService);
  private readonly formBuilder = inject(FormBuilder);

  readonly form = this.formBuilder.group({
    idTipo: [0, [Validators.required]],
    nombre: ['', [Validators.required]],
    origen: [''],
    ritmo: [''],
    vestimenta: [''],
    descripcion: [''],
  });

  cargando = false;

  constructor() {
    effect(() => {
      const d = this.danza();
      this.form.reset({
        idTipo: d?.idTipo ?? 0,
        nombre: d?.nombre ?? '',
        origen: d?.origen ?? '',
        ritmo: d?.ritmo ?? '',
        vestimenta: d?.vestimenta ?? '',
        descripcion: d?.descripcion ?? '',
      });
    });
  }

  onCancelar(): void {
    this.cancelado.emit();
  }

  onGuardar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.cargando) return;

    this.cargando = true;
    const valores = this.form.getRawValue();
    const actual = this.danza();
    const nowIso = new Date().toISOString();

    const payload: DanzaDto = {
      id: actual?.id ?? 0,
      idTipo: Number(valores.idTipo),
      nombre: valores.nombre ?? '',
      origen: valores.origen,
      ritmo: valores.ritmo,
      vestimenta: valores.vestimenta,
      descripcion: valores.descripcion,
      userCreate: actual?.userCreate ?? 0,
      userUpdate: actual?.userUpdate ?? 0,
      dateCreated: nowIso,
      dateUpdate: nowIso,
    };

    const request$ = this.modo() === 'editar' && payload.id > 0
      ? this.danzaService.update(payload.id, payload)
      : this.danzaService.create(payload);

    request$.subscribe({
      next: () => { this.guardado.emit(); },
      error: (error) => {
        console.error('Error al guardar danza', error);
        this.cargando = false;
      },
      complete: () => { this.cargando = false; }
    });
  }
}