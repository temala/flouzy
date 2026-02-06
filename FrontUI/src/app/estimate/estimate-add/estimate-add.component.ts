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
  selector: 'app-estimate-add',
  templateUrl: './estimate-add.component.html',
  styleUrls: ['./estimate-add.component.scss']
})
export class EstimateAddComponent implements OnInit {

  public get totalHT(): number {
    if (this.lines.length == 0) return 0;
    return this.lines.map(l => l.priceHT).reduce((x, y) => x + y);
  }

  public get tva(): number {
    if (this.lines.length == 0) return 0;
    return this.lines.map(l => (l.priceHT * l.tva) / 100).reduce((x, y) => x + y);
  }

  public get total(): number {
    return this.totalHT + this.tva;
  }

  constructor(private estimateServices: EstimateService, private clientServices: ClientService, private formBuilder: UntypedFormBuilder, private estimateEventsServices: EstimateEventsService, private settingService: UserSettingsService, private router: Router, private route: ActivatedRoute, private eventsServices: EstimateEventsService,
  ) {
  }

  clientControl = new FormControl('', Validators.required);
  clientplaceholder = $localize`:@@Client:Client`;

  addEstimateForm: UntypedFormGroup = new UntypedFormGroup({});

  clients!: ClientListItem[];
  lines: InvoiceLine[] = [];

  ngOnInit(): void {
    this.addEstimateForm = this.formBuilder.group({
      message: [null],
      client: this.clientControl,
    });

    var companyId = this.settingService.getUserCompnayId();
    this.clientServices.getlist(companyId, new ClientListOptions(true)).subscribe(clients => {
      this.clients = clients;
      this.route.data.subscribe((data) => {
        var estimate = data['invoice'];
        if (estimate) {
          this.copyFromEstimate(estimate, clients);
        }
        if (this.lines.length == 0) {
          this.AddNewLine();
        }
      });

    });
    this.eventsServices.EstimateLineDeleted.subscribe(line => {
      this.DeleteLine(line);
    });
  }

  private copyFromEstimate(estimate: Estimate, clients: ClientListItem[]) {
    this.addEstimateForm.patchValue({
      client: clients.find((c) => c.id === estimate.client.id),
      message: estimate.message
    });
    this.lines = estimate.invoiceLines || [];
  }

  DeleteLine(line: InvoiceLine) {
    this.lines = this.lines.filter(l => l !== line);
    if (this.lines.length == 0) {
      this.AddNewLine();
    };
  }

  AddEstimate(form: UntypedFormGroup) {
    let estimate = new Estimate(form.value.Id);
    estimate.message = form.value.message;
    estimate.client = new Client(form.value.client.id, form.value.client.name, this.settingService.getUserCompnayId());
    estimate.invoiceLines = this.lines;
    estimate.userCompanyId = this.settingService.getUserCompnayId();

    this.estimateServices.Add(estimate).subscribe(result => {
      this.estimateEventsServices.EstimateCreated.emit(result);

      this.router.navigate(['estimate/']);
    });
  }

  AddNewLine() {
    this.lines.push(new InvoiceLine());
  }

}
