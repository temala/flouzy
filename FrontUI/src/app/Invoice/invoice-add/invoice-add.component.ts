import { Component, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { MatSelectChange } from '@angular/material/select';
import { ActivatedRoute, Router } from '@angular/router';
import { ClientListItem } from 'src/app/client/model/client-list-item';
import { ClientListOptions, ClientService } from 'src/app/client/services/client.service';

import { Client } from '../../client/model/client';
import { InvoicePatternAddComponent } from '../invoice-pattern-add/invoice-pattern-add.component';
import { InvoicePattern } from '../model/invoice-pattern';
import { InvoiceLine } from '../model/InvoiceLine';
import { InvoiceStatus } from '../model/InvoiceStatus';
import { InvoiceEventsService } from '../services/invoice-events.service';
import { InvoicePatternListOptions, InvoicePatternService } from '../services/invoice-pattern.service';
import { InvoiceService } from '../services/invoice.service';
import { Invoice } from './../model/invoice';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';
import { Currency } from 'src/app/user-settings/model/currency';

@Component({
  selector: 'app-invoice-add',
  templateUrl: './invoice-add.component.html',
  styleUrls: ['./invoice-add.component.scss']
})
export class InvoiceAddComponent implements OnInit {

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

  constructor(
    private invoiceServices: InvoiceService,
    private clientServices: ClientService,
    private formBuilder: UntypedFormBuilder,
    private invoiceEventsServices: InvoiceEventsService,
    private router: Router,
    private route: ActivatedRoute,
    private eventsServices: InvoiceEventsService,
    private patternService: InvoicePatternService,
    private dialog: MatDialog,
    private userSettingsService: UserSettingsService
  ) {
  }

  clientControl = new FormControl('', Validators.required);
  clientplaceholder = $localize`:@@Client:Client`;

  addInvoiceForm: UntypedFormGroup = new UntypedFormGroup({});

  clients!: ClientListItem[];
  lines: InvoiceLine[] = [];
  patternObjects: InvoicePattern[] = [];
  selectedPattern: InvoicePattern | undefined;
  currency!: Currency;

  ngOnInit(): void {
    this.currency = this.userSettingsService.getUserSetting()!.currency;
    this.addInvoiceForm = this.formBuilder.group({
      invoiceId: [null, [Validators.required, Validators.maxLength(70)]],
      billingDate: [new Date(), [Validators.required]],
      dueDate: [45],
      message: [null],
      client: this.clientControl,
    });

    var companyId = this.userSettingsService.getUserCompnayId();
    this.clientServices.getlist(companyId, new ClientListOptions(true)).subscribe(clients => {
      this.clients = clients;
      this.patternService.getlist(new InvoicePatternListOptions()).subscribe(patterns => {
        this.patternObjects = patterns;
        this.route.data.subscribe((data) => {
          var invoice = data['invoice'];
          if (invoice) {
            this.copyFromInvoice(invoice, clients);
          }
          if (this.lines.length == 0) {
            this.AddNewLine();
          }
        });
      });

    });
    this.eventsServices.InvoiceLineDeleted.subscribe(line => {
      this.DeleteLine(line);
    });
  }

  private copyFromInvoice(invoice: Invoice, clients: ClientListItem[]) {
    this.addInvoiceForm.patchValue({
      invoiceId: invoice.patternId,
      billingDate: new Date(invoice.billingDate),
      dueDate: invoice.dueDate,
      client: clients.find((c) => c.id === invoice.client.id),
      message: invoice.message
    });
    this.lines = invoice.invoiceLines || [];
    if (this.currency.code != invoice.currency.code) {
      invoice.currency = this.currency;
      this.lines = [];
    }
    if (invoice.patternId) {
      this.onPatternSelected(invoice.patternId);
    }
  }

  DeleteLine(line: InvoiceLine) {
    this.lines = this.lines.filter(l => l !== line);
    if (this.lines.length == 0) {
      this.AddNewLine();
    };
  }

  AddInvoice(form: UntypedFormGroup) {
    let invoice = new Invoice(form.value.Id);
    invoice.invoiceId = String(form.value.invoiceId);
    invoice.patternId = form.value.invoiceId;
    invoice.billingDate = form.value.billingDate;
    invoice.dueDate = form.value.dueDate;
    invoice.message = form.value.message;
    invoice.client = new Client(form.value.client.id, form.value.client.name, this.userSettingsService.getUserCompnayId());
    invoice.invoiceLines = this.lines;
    invoice.status = InvoiceStatus.Draft;
    invoice.currency = this.currency;
    invoice.userCompanyId = this.userSettingsService.getUserCompnayId();

    this.invoiceServices.Add(invoice).subscribe(result => {
      this.invoiceEventsServices.InvoiceCreated.emit(result);

      this.router.navigate(['invoice/']);
    });

  }

  AddNewLine() {
    this.lines.push(new InvoiceLine());
  }

  loadPatterns(): void {
    var clientId = this.addInvoiceForm.value.client?.id ?? 1;
    this.patternService.getlist(new InvoicePatternListOptions(clientId, true)).subscribe(patterns => {
      this.patternObjects = patterns;
      if (this.selectedPattern) this.onPatternSelected(this.selectedPattern.id);
    });
  }

  onClientSelectionChange(_: MatSelectChange) {
    this.loadPatterns();
  }

  onPatternSelected(patternId: number): void {
    this.selectedPattern = this.patternObjects.find(pattern => pattern.id == patternId);
    this.addInvoiceForm.patchValue({
      invoiceId: this.selectedPattern?.id
    });
  }

  openPatternCreatorDialog(): void {
    const dialogRef = this.dialog.open(InvoicePatternAddComponent, {
      width: '50vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loadPatterns();
      }
    });
  }
}
