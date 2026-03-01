import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { DanzaService } from '../../../services/danza/danza.service';
import { DanzaTipoService } from '../../../services/danzaTipo/danza-tipo.service';
import { DanzaDto } from '../../../models/danza/DanzaDto.model';
import { DanzaTipoDto } from '../../../models/danza/DanzaTipoDto.model';
import { MantenimientoDanzaEditarComponent } from '../mantenimiento-danza-editar/mantenimiento-danza-editar.component';

@Component({
  selector: 'app-mantenimiento-danza-list',
  imports: [MantenimientoDanzaEditarComponent],
  templateUrl: './mantenimiento-danza-list.component.html',
  styleUrls: ['./mantenimiento-danza-list.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoDanzaListComponent implements OnInit {

  _danzaService = inject(DanzaService);
  _danzaTipoService = inject(DanzaTipoService);

  danzas = signal<DanzaDto[]>([]);
  tiposDanza: DanzaTipoDto[] = [];

  mostrarModal = false;
  modoEdicion: 'crear' | 'editar' = 'crear';
  danzaSeleccionada: DanzaDto | null = null;

  constructor() { }

  ngOnInit() {
    this.getAllDanzas();
    this.getTiposDanza();
  }

  getAllDanzas() {
    this._danzaService.getAll().subscribe({
      next: (data) => { this.danzas.set(data); },
      error: (err) => { console.log('Error al cargar danzas', err); },
      complete: () => { console.log('getAllDanzas completed'); }
    });
  }

  getTiposDanza() {
    this._danzaTipoService.getAll().subscribe({
      next: (data) => { this.tiposDanza = data; },
      error: (err) => { console.log('Error al cargar tipos', err); }
    });
  }

  getDescripcionTipo(idTipo: number): string {
    const tipo = this.tiposDanza.find(t => t.id === idTipo);
    return tipo ? tipo.descripcion : '-';
  }

  abrirAgregar(): void {
    this.modoEdicion = 'crear';
    this.danzaSeleccionada = null;
    this.mostrarModal = true;
  }

  abrirEditar(danza: DanzaDto): void {
    this.modoEdicion = 'editar';
    this.danzaSeleccionada = { ...danza };
    this.mostrarModal = true;
  }

  cerrarModal(): void {
    this.mostrarModal = false;
    this.danzaSeleccionada = null;
  }

  onGuardado(): void {
    this.cerrarModal();
    this.getAllDanzas();
  }

  eliminarDanza(danza: DanzaDto): void {
    const confirmado = window.confirm(`¿Está seguro de eliminar "${danza.nombre}"?`);
    if (!confirmado) return;

    this._danzaService.delete(danza.id).subscribe({
      next: () => { this.getAllDanzas(); },
      error: (err) => { console.log('Error al eliminar', err); }
    });
  }
}