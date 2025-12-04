
import { Component, OnInit } from '@angular/core';
import { SignalRService } from '../services/signalr.service';
import { Vehicle } from '../interfaces/vehicle.model';

@Component({
  selector: 'app-registration',
  templateUrl: './registration.component.html'
})
export class RegistrationComponent implements OnInit {
  vehicles: Vehicle[] = [];

  constructor(private signalRService: SignalRService) { }

  ngOnInit() {
    this.signalRService.startConnection();
    this.signalRService.registrationStatus$.subscribe(data => this.vehicles = data);
  }
}
