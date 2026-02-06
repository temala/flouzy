import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Currency } from 'src/app/user-settings/model/currency';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';

@Component({
  selector: 'app-currency-mismatch-dialog',
  templateUrl: './currency-mismatch-dialog.component.html',
  styleUrls: ['./currency-mismatch-dialog.component.scss']
})
export class CurrencyMismatchDialogComponent {
  invoiceCurrency!: Currency;

  constructor(
    public dialogRef: MatDialogRef<CurrencyMismatchDialogComponent>, 
    private settingsService: UserSettingsService,
    @Inject(MAT_DIALOG_DATA) public data: { invoiceCurrency: Currency },
  ) { 
    this.invoiceCurrency = data.invoiceCurrency;
  }

  onChangeCurrency(): void {
    var settings = this.settingsService.getUserSetting();
    if (settings) {
      settings!.currency = this.invoiceCurrency;
      this.settingsService.updateUserSettings(settings!).subscribe(_ => this.dialogRef.close('changeCurrency'));
    }
  }

  onContinue(): void {
    this.dialogRef.close('continue');
  }
}
