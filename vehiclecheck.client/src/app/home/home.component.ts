import { Component, OnInit } from '@angular/core';
import { VehicleService } from '../services/vehicle.service';
import { Vehicle } from '../interfaces/vehicle.model';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  public vehicles: Vehicle[] = [];

  public makeFilter = '';

  constructor(private vehicleService: VehicleService) { }

  ngOnInit() {
    this.loadVehicles();
  }

  loadVehicles() {
    this.vehicleService.getVehicles(this.makeFilter).subscribe(data => {
      this.vehicles = data;
    });
  }

  onFilterChange() {
    this.loadVehicles();
  }
}
