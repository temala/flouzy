import { Client } from '../../client/model/client';
import { Component, Inject, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { InvoiceEventsService } from '../services/invoice-events.service';
import { InvoiceService } from '../services/invoice.service';
import { ClientListItem } from 'src/app/client/model/client-list-item';
import { ClientListOptions, ClientService } from 'src/app/client/services/client.service';
import { InvoiceLine } from '../model/InvoiceLine';
import { ActivatedRoute, Router } from '@angular/router';
import { Invoice } from '../model/invoice';

import { Currency } from 'src/app/user-settings/model/currency';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';
import { InvoicePatternListOptions, InvoicePatternService } from '../services/invoice-pattern.service';
import { InvoicePattern } from '../model/invoice-pattern';
import { MatSelectChange } from '@angular/material/select';


@Component({
  selector: 'app-invoice-update',
  templateUrl: './invoice-update.component.html',
  styleUrls: ['./invoice-update.component.scss']
})
export class InvoiceUpdateComponent implements OnInit {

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

  constructor(
    private invoiceServices: InvoiceService,
    private clientServices: ClientService,
    private formBuilder: UntypedFormBuilder,
    private eventsServices: InvoiceEventsService,
    private router: Router,
    private route: ActivatedRoute,
    private userSettingsService: UserSettingsService,
    private patternService: InvoicePatternService,
  ) {

  }

  updateInvoiceForm: UntypedFormGroup = new UntypedFormGroup({});

  clients!: ClientListItem[];
  lines: InvoiceLine[] = [];
  patternObjects: InvoicePattern[] = [];
  selectedPattern: InvoicePattern | undefined;
  invoice!: Invoice;
  Id!: number;
  currency!: Currency;

  ngOnInit(): void {
    this.currency = this.userSettingsService.getUserSetting()!.currency;
    this.updateInvoiceForm = this.formBuilder.group({
      invoiceId: [null, [Validators.required, Validators.maxLength(70)]],
      billingDate: [new Date(), [Validators.required]],
      dueDate: [45],
      message: [null],
      client: this.clientControl,
    });

    this.route.data.subscribe((data) => {
      this.invoice = data['invoice'];
      if (this.invoice) {
        this.updateInvoiceForm.setValue({
          invoiceId: this.invoice.invoiceId,
          billingDate: new Date(this.invoice.billingDate),
          dueDate: this.invoice.dueDate,
          client: this.invoice.client.id,
          message: this.invoice.message
        });

        this.lines = this.invoice.invoiceLines || [];

        if (this.currency.code != this.invoice.currency.code) {
          this.invoice.currency = this.currency;
          this.lines = [];
        }
      }
    });

    var companyId = this.userSettingsService.getUserCompnayId();
    this.clientServices.getlist(companyId, new ClientListOptions(true)).subscribe(clients => {
      this.clients = clients;
    });

    this.eventsServices.InvoiceLineDeleted.subscribe(line => {
      this.DeleteLine(line);
    });
  }
  DeleteLine(line: InvoiceLine) {
    this.lines = this.lines.filter(l => l.id !== line.id);
  }

  AddNewLine() {
    this.lines.push(new InvoiceLine());
  }

  UpdateInvoice(form: UntypedFormGroup) {
    if (this.invoice.id) {
      let invoice = new Invoice(this.invoice.id);
      invoice.invoiceId = form.value.invoiceId;
      invoice.billingDate = form.value.billingDate;
      invoice.dueDate = form.value.dueDate;
      invoice.message = form.value.message ?? "";
      invoice.client = new Client(form.value.client.id, form.value.client.name, this.userSettingsService.getUserCompnayId());
      invoice.invoiceLines = this.lines;

      var settings = this.userSettingsService.getUserSetting();
      invoice.currency = settings?.currency!;
      this.invoiceServices.Update(invoice).subscribe(invoiceListItem => {
        this.eventsServices.InvoiceUpdated.emit(invoiceListItem);
        this.router.navigate(['invoice/']);
      });
    }

  }

  onPatternSelected(patternId: number): void {
    this.selectedPattern = this.patternObjects.find(pattern => pattern.id == patternId);
    this.updateInvoiceForm.patchValue({
      invoiceId: this.selectedPattern?.id
    });
  }

  loadPatterns(): void {
    var clientId = this.updateInvoiceForm.value.client?.id ?? 1;
    this.patternService.getlist(new InvoicePatternListOptions(clientId, true)).subscribe(patterns => {
      this.patternObjects = patterns;
      if (this.selectedPattern) this.onPatternSelected(this.selectedPattern.id);
    });
  }

  onClientSelectionChange(_: MatSelectChange) {
    this.loadPatterns();
  }
}
