import { Component, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ClientListItem } from 'src/app/client/model/client-list-item';
import { ClientListOptions, ClientService } from 'src/app/client/services/client.service';
import { InvoiceLine } from 'src/app/Invoice/model/InvoiceLine';

import { Client } from '../../client/model/client';
import { Estimate } from '../model/estimate';
import { EstimateEventsService } from '../services/estimate-events.service';
import { EstimateService } from '../services/estimate.service';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';

@Component({
  selector: 'app-estimate-update',
  templateUrl: './estimate-update.component.html',
  styleUrls: ['./estimate-update.component.scss']
})
export class EstimateUpdateComponent implements OnInit {

  public get totalHT(): number {
    return this.lines.map(l => l.priceHT).reduce((x, y) => x + y, 0);
  }

  public get tva(): number {
    return this.lines.map(l => (l.priceHT * l.tva) / 100).reduce((x, y) => x + y, 0);
  }

  public get total(): number {
    return this.totalHT + this.tva;
  }

  clientControl = new FormControl('', Validators.required);
  clientplaceholder = $localize`:@@Client:Client`;

  constructor(private estimateServices: EstimateService, private clientServices: ClientService, private settingService: UserSettingsService, private formBuilder: UntypedFormBuilder, private eventsServices: EstimateEventsService, private route: ActivatedRoute, private router: Router) {

  }

  updateEstimateForm: UntypedFormGroup = new UntypedFormGroup({});

  clients!: ClientListItem[];
  lines: InvoiceLine[] = [];

  estimate!: Estimate;

  ngOnInit(): void {
    this.updateEstimateForm = this.formBuilder.group({
      message: [null],
      client: this.clientControl,
    });

    var companyId = this.settingService.getUserCompnayId();
    this.clientServices.getlist(companyId, new ClientListOptions(true)).subscribe(clients => {
      this.clients = clients;
      this.route.data.subscribe((data) => {
        this.estimate = data['invoice'];
        if (this.estimate) {
          this.updateEstimateForm.patchValue({
            client: clients.find((c) => c.id === this.estimate.client.id),
            message: this.estimate.message
          });
          this.lines = this.estimate.invoiceLines || [];
        }
      });

    });

    this.eventsServices.EstimateLineDeleted.subscribe(line => {
      this.DeleteLine(line);
    });
  }
  DeleteLine(line: InvoiceLine) {
    this.lines = this.lines.filter(l => l.id !== line.id);
  }

  AddNewLine() {
    this.lines.push(new InvoiceLine());
  }

  UpdateEstimate(form: UntypedFormGroup) {
    const selectedClient = form.value.client;
    if (this.estimate.id) {
      let estimate = new Estimate(this.estimate.id);
      estimate.message = form.value.message ?? "";
      estimate.client = new Client(selectedClient.id, selectedClient?.name || '', this.settingService.getUserCompnayId())
      estimate.invoiceLines = this.lines;

      this.estimateServices.Update(estimate).subscribe(invoiceListItem => {
        this.eventsServices.EstimateUpdated.emit(invoiceListItem);
        this.router.navigate(['estimate/']);
      });
    }

  }
}
