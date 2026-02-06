import { Pipe, PipeTransform } from "@angular/core";
import { InvoiceStatus } from "../model/InvoiceStatus";


@Pipe({ name: 'InvoiceStatusColor' })
export class invoiceStatusColorPipe implements PipeTransform {
  transform(value: InvoiceStatus, ..._: unknown[]): string {
    switch (value) {
      case InvoiceStatus.Draft: return "draft";
      case InvoiceStatus.Created: return "created";
      case InvoiceStatus.Sent: return "sent";
      case InvoiceStatus.Late: return "late";
      case InvoiceStatus.Paid: return "paid";
    }
  }
}
