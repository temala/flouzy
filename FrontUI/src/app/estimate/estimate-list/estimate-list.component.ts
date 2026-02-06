import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';
import { UserSettings } from './../../user-settings/model/user-settings';
import { AfterViewInit, Component, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';

import { EstimateAddComponent } from '../estimate-add/estimate-add.component';
import { Estimate } from '../model/estimate';
import { EstimateListItem } from '../model/estimate-list-item';
import { EstimateEventsService } from '../services/estimate-events.service';
import { EstimateService } from '../services/estimate.service';

@Component({
  selector: 'app-estimate-list',
  templateUrl: './estimate-list.component.html',
  styleUrls: ['./estimate-list.component.scss']
})
export class EstimateListComponent implements AfterViewInit {

  @ViewChild(MatSort) sort = new MatSort();

  public displayedColumns: string[] = ['identifier', 'client', 'TTC', 'publishDate', 'actions'];

  public estimates!: MatTableDataSource<EstimateListItem>;

  public selectedEstimate!: EstimateListItem;

  constructor(public addEstimateDialog: MatDialog, private estimateServices: EstimateService,private userSettingsService:UserSettingsService, eventsServices: EstimateEventsService) {
    eventsServices.EstimateDeleted.subscribe(item => this.removeDeletedItem(item));
    eventsServices.EstimateCreated.subscribe(item => this.addCreatedItem(item));
    eventsServices.EstimateUpdated.subscribe(item => this.updateItemStatus(item));
    eventsServices.InvoiceLineUpdated.subscribe(item => this.updateItem(item));

  }

  updateItemStatus(item: Estimate): void {
    const index = this.estimates.data.findIndex(i => i.id === item.id);
    if (index !== -1) {
      this.estimates._updateChangeSubscription();
    }

  }

  updateItem(item: EstimateListItem): void {
    const index = this.estimates.data.findIndex(i => i.id === item.id);
    if (index !== -1) {
      this.estimates.data[index] = item;
      this.estimates._updateChangeSubscription();
    }
  }

  openDialog(): void {
    this.addEstimateDialog.open(EstimateAddComponent, {
      width: '70vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box'
    });
  }

  ngAfterViewInit(): void {
    this.estimateServices.getlist(this.userSettingsService.getUserCompnayId()).subscribe(estimates => {
      this.estimates = new MatTableDataSource(estimates);
      this.estimates.sort = this.sort;
    });
  }

  find(keyword: string) {
    this.estimateServices.find(keyword).subscribe(estimates => {
      this.estimates = new MatTableDataSource(estimates);
      this.estimates.sort = this.sort;
    });
  }

  onEstimateselected(estimate: EstimateListItem) {
    this.selectedEstimate = estimate;
  }

  unselectEstimate() {
    this.selectedEstimate = null as any;
  }

  addCreatedItem(insertedEstimate: EstimateListItem) {
    this.estimates.data.push(insertedEstimate);
    this.estimates.data = [...this.estimates.data];
    this.selectedEstimate = insertedEstimate;
  }

  removeDeletedItem(EstimateItem: EstimateListItem) {
    this.unselectEstimate();
    this.estimates.data = this.estimates.data.filter(item => {
      return item !== EstimateItem;
    });
  }

}
