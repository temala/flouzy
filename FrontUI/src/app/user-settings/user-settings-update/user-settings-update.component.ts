import { Component, OnInit } from '@angular/core';
import { FormBuilder, UntypedFormGroup, Validators,FormControl } from '@angular/forms';
import { UserSettingsService } from '../service/user-settings.service';
import { UserSettings } from '../model/user-settings';
import { Router } from '@angular/router';
import { Currency } from '../model/currency';
import { CurrenciesService } from '../service/currencies.service';

@Component({
  selector: 'app-user-settings',
  templateUrl: './user-settings-update.component.html',
  styleUrls: ['./user-settings-update.component.css']
})
export class UserSettingsUpdateComponent implements OnInit {
  languageControl = new FormControl('',Validators.required);
  languageplaceholder = $localize`:@@PreferredLanguage:Preferred Language`;
  userSettingsForm: UntypedFormGroup = new UntypedFormGroup({})
  languages = ['en-US', 'fr-FR'];

  currencies: Currency[] = [];
  selectedCurrency?: Currency;
  defaultUserCompanyId?:number;

  constructor(
    private fb: FormBuilder,
    private userSettingsService: UserSettingsService,
    private currenciesService: CurrenciesService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.userSettingsForm = this.fb.group({
        id: [null],
        preferredLanguage: this.languageControl
    });
    this.loadUserSettings();
  }

  loadUserSettings(): void {
    this.currenciesService.fetchCurrencies().subscribe(result => {
      this.currencies = result;
      var settings = this.userSettingsService.getUserSetting();
      if (settings != null) {
        this.userSettingsForm.patchValue({
          id: settings.id,
          preferredLanguage: settings.preferredLanguage
        });
        this.selectedCurrency = this.currencies.find(currency => currency.code == (settings!.currency.code));
        this.defaultUserCompanyId = settings.defaultUserCompanyId;
      }
    });
  }

  onCurrencyChange(newCurrency: any) {
    this.selectedCurrency = newCurrency;
  }

  onSubmit(): void {
    if (this.userSettingsForm!.valid && this.selectedCurrency) {
      const updatedSettings = new UserSettings(
        this.userSettingsForm.value.id, this.userSettingsForm.value.preferredLanguage, this.selectedCurrency);

      if (updatedSettings.id == null) {
        this.userSettingsService.createUserSettings(updatedSettings).subscribe();
      } else {
        this.userSettingsService.updateUserSettings(updatedSettings).subscribe();
      }
      const currentUrl = this.router.url;
      const currentLocale = currentUrl.split('/')[1];
      const newUrl = currentUrl.replace(`/${currentLocale}`, `/${this.userSettingsForm.value.preferredLanguage}`);
      this.router.navigateByUrl(newUrl);
    }
  }
}
