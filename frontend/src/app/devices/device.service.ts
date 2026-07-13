import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface Device {
  id: number;
  name: string;
  status: string;
}

@Injectable({ providedIn: 'root' })
export class DeviceService {
  private http = inject(HttpClient);

  // Signal-based state (modern Angular reactivity)
  readonly devices = signal<Device[]>([]);

  load(): void {
    this.http
      .get<Device[]>(`${environment.apiBaseUrl}/devices`)
      .subscribe((d) => this.devices.set(d));
  }
}
