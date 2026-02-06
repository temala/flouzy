import { AfterViewInit, Component, Input, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { MissionAddComponent } from 'src/app/mission/mission-add/mission-add.component';
import { MissionListOptions, MissionService } from 'src/app/mission/services/mission.service';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';

import { InvoiceLine } from '../model/InvoiceLine';
import { Product } from '../model/product';
import { unit } from '../model/unit';
import { InvoiceEventsService } from './../services/invoice-events.service';
import { FormControl } from '@angular/forms';
import { MatSelectChange } from '@angular/material/select';

@Component({
  selector: 'app-invoice-line',
  templateUrl: './invoice-line.component.html',
  styleUrls: ['./invoice-line.component.scss']
})
export class InvoiceLineComponent implements OnInit, AfterViewInit {
  @Input() invoiceLine!: InvoiceLine;

  products: Product[] = [];

  units: unit[] = Object.values(unit);

  productControl = new FormControl('');
  missionPlaceholder = $localize`:@@selectMission:Select a mission`;

  constructor(private missionServices: MissionService, private router: Router, private eventService: InvoiceEventsService, private userSettingsService: UserSettingsService, public addMissionDialog: MatDialog,) {

  }

  ngOnInit(): void {
    if (!this.invoiceLine.product) {
      this.invoiceLine.product = new Product();
    }
    if (!this.invoiceLine.quantity) {
      this.invoiceLine.quantity = 1;
    }
    if (!this.invoiceLine.unit) {
      this.invoiceLine.unit = unit.day;
    }
    if (!this.invoiceLine.date) {
      this.invoiceLine.date = new Date();
    }
  }

  ngAfterViewInit(): void {
    var currency = this.userSettingsService.getUserSetting()!.currency;
    this.missionServices.getlist(this.userSettingsService.getUserCompnayId(),new MissionListOptions(true)).subscribe(missions => {
      missions.forEach(mission => {
        if (mission.Currency.code == currency.code) {
          let product = new Product();
          product.id = mission.id;
          product.name = mission.name;
          product.priceHT = mission.HT;
          product.tva = mission.TVA;
          product.TTC = mission.TTC;
          product.currency=mission.Currency;
          this.products.push(product);
        }
      })
    });
  }

  productSelectionChange(selectedProduct: MatSelectChange) {
    this.invoiceLine.product = selectedProduct.value;
  }

  compareProducts(p1: Product, p2: Product): boolean {
    return p1 && p2 ? p1.id === p2.id : p1 === p2;
  }

  onDelete(invoiceLine: InvoiceLine) {
    this.eventService.InvoiceLineDeleted.emit(invoiceLine);
  }

  navigateToSettings(): void {
    this.router.navigate(['/userSettings']);
  }

  addMission(): void {
    var ref = this.addMissionDialog.open(MissionAddComponent, {
      width: '70vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box'
    });

    ref.afterClosed().subscribe(result => {
      if (result) {
        let product = new Product();
        product.id = result.id;
        product.name = result.name;
        product.priceHT = result.HT;
        product.tva = result.TVA;
        product.TTC = result.TTC;
        product.currency=result.Currency;
        this.products.push(product);
        this.invoiceLine.product = product;
      }
    });
  }

}
