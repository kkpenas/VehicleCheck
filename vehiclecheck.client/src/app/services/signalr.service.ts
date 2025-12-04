
import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject } from 'rxjs';
import { Vehicle } from './../interfaces/vehicle.model';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private hubConnection!: signalR.HubConnection;
  private registrationStatus = new BehaviorSubject<Vehicle[]>([]);
  registrationStatus$ = this.registrationStatus.asObservable();

  startConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('/registrationHub')
      .build();


    this.hubConnection.start().catch(err => console.error(err));

    this.hubConnection.on('ReceiveRegistrationStatus', (data: Vehicle[]) => {
      this.registrationStatus.next(data);
    });
  }
}
