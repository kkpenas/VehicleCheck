
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Vehicle } from './../interfaces/vehicle.model';

@Injectable({ providedIn: 'root' })
export class VehicleService {
  private apiUrl = '/api/vehicle';

  constructor(private http: HttpClient) { }

  getVehicles(make?: string): Observable<Vehicle[]> {
    const url = make ? `${this.apiUrl}?make=${make}` : this.apiUrl;
    return this.http.get<Vehicle[]>(url);
  }
}
