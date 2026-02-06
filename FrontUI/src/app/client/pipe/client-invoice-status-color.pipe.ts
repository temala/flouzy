import { Pipe, PipeTransform } from '@angular/core';
import { ClientInvoiceStatus } from '../model/ClientInvoiceStatus';

@Pipe({
  name: 'clientInvoiceStatusColor'
})
export class ClientInvoiceStatusColorPipe implements PipeTransform {


  transform(value: ClientInvoiceStatus, ..._: unknown[]): string {
    switch(value)
    {
      case ClientInvoiceStatus.Draft: return "draft";
      case ClientInvoiceStatus.Created: return "created";
      case ClientInvoiceStatus.Sent: return  "sent";
      case ClientInvoiceStatus.Late: return  "late";
      case ClientInvoiceStatus.Paid: return  "paid";
    }
  }
}
