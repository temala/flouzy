import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from 'src/auth/auth.guard';
import { ClientListComponent } from './client/client-list/client-list.component';
import { CompanyAddComponent } from './company/company-add/company-add.component';
import { CompanyDetailsComponent } from './company/company-details/company-details.component';
import { CraListComponent } from './cra/cra-list/cra-list.component';
import { InvoiceAddComponent } from './Invoice/invoice-add/invoice-add.component';
import { InvoiceListComponent } from './Invoice/invoice-list/invoice-list.component';
import { InvoiceUpdateComponent } from './Invoice/invoice-update/invoice-update.component';
import { InvoiceQueryParamResolver } from './Invoice/services/invoice-query-param-resolver';
import { MissionListComponent } from './mission/mission-list/mission-list.component';
import { UserSettingsUpdateComponent } from './user-settings/user-settings-update/user-settings-update.component';
import { EstimateListComponent } from './estimate/estimate-list/estimate-list.component';
import { EstimateAddComponent } from './estimate/estimate-add/estimate-add.component';
import { EstimateUpdateComponent } from './estimate/estimate-update/estimate-update.component';
import { EstimateQueryParamResolver } from './estimate/services/estimate-query-param-resolver';

const routes: Routes = [
  { path: '', redirectTo: '/fr-FR', pathMatch: 'full' },
  { path: 'fr-FR', component: ClientListComponent, canLoad: [AuthGuard] },
  { path: 'en-US', component: ClientListComponent, canLoad: [AuthGuard] },
  { path: 'error', loadChildren: () => import('src/error/error.module').then(m => m.ErrorModule) },
  { path: 'authentication', loadChildren: () => import('src/auth/auth.module').then(m => m.AuthModule) },
  { path: 'client', component: ClientListComponent, canLoad: [AuthGuard] },
  { path: 'mission', component: MissionListComponent, canLoad: [AuthGuard] },
  { path: 'cra', component: CraListComponent, canLoad: [AuthGuard] },
  {
    path: 'invoice',
    children: [
      { path: '', component: InvoiceListComponent, pathMatch: 'full', canLoad: [AuthGuard] },
      { path: 'create-invoice', component: InvoiceAddComponent, canLoad: [AuthGuard], resolve: { invoice: InvoiceQueryParamResolver } },
      { path: 'update-invoice', component: InvoiceUpdateComponent, resolve: { invoice: InvoiceQueryParamResolver } },
    ]
  },
  {
    path: 'estimate',
    children: [
      { path: '', component: EstimateListComponent, pathMatch: 'full', canLoad: [AuthGuard] },
      { path: 'create-estimate', component: EstimateAddComponent, canLoad: [AuthGuard], resolve: { invoice: EstimateQueryParamResolver } },
      { path: 'update-estimate', component: EstimateUpdateComponent, resolve: { invoice: EstimateQueryParamResolver } },
    ]
  },
  {
    path: 'company',
    children: [
      { path: '', component: CompanyDetailsComponent, pathMatch: 'full', canLoad: [AuthGuard] },
      { path: 'create-company', component: CompanyAddComponent, canLoad: [AuthGuard] },
    ]
  },
  { path: 'userSettings', component: UserSettingsUpdateComponent, canLoad: [AuthGuard] },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {

}
