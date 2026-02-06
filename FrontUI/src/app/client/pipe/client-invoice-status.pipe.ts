import { Pipe, PipeTransform } from '@angular/core';
import { ClientInvoiceStatus } from '../model/ClientInvoiceStatus';

@Pipe({
  name: 'clientInvoiceStatus'
})
export class ClientInvoiceStatusPipe implements PipeTransform {

  transform(value: ClientInvoiceStatus, ..._: unknown[]): string {
    switch(value)
    {
      case ClientInvoiceStatus.Draft: return $localize`Draft`;
      case ClientInvoiceStatus.Created: return $localize`Created`;
      case ClientInvoiceStatus.Sent: return $localize`Sent`;
      case ClientInvoiceStatus.Late: return $localize`Late`;
      case ClientInvoiceStatus.Paid: return $localize`Paid`;
    }
  }
}
