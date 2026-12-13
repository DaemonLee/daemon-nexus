import { Component, inject, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe } from '@abp/ng.core';
import { ErpSettingsService } from '../../proxy/settings/erp-settings.service';
import { ToasterService } from '@abp/ng.theme.shared';

@Component({
  selector: 'app-selling-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, LocalizationPipe],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <div class="card">
      <div class="card-header">
        <h5 class="mb-0"><i class="bi bi-graph-up me-2"></i>{{ 'DaemonNexus::SellingSettings' | abpLocalization }}</h5>
      </div>
      <div class="card-body">
        @if (loading()) {
          <div class="text-center py-4"><div class="spinner-border text-primary"></div></div>
        } @else {
          <form (ngSubmit)="save()">
            <h6 class="text-muted mb-3">{{ 'DaemonNexus::TransactionRequirements' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="soReq"
                    [ngModel]="settings['DaemonNexus.Selling.SoRequired'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.SoRequired'] = $event ? 'true' : 'false'" name="soReq" />
                  <label class="form-check-label" for="soReq">{{ 'DaemonNexus::SalesOrderRequiredBeforeDn' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="dnReq"
                    [ngModel]="settings['DaemonNexus.Selling.DnRequired'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.DnRequired'] = $event ? 'true' : 'false'" name="dnReq" />
                  <label class="form-check-label" for="dnReq">{{ 'DaemonNexus::DeliveryNoteRequiredBeforeSi' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="multiItems"
                    [ngModel]="settings['DaemonNexus.Selling.AllowMultipleItems'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.AllowMultipleItems'] = $event ? 'true' : 'false'" name="multiItems" />
                  <label class="form-check-label" for="multiItems">{{ 'DaemonNexus::AllowSameItemMultipleTimes' | abpLocalization }}</label>
                </div>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::PricingAndRates' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="sameRate"
                    [ngModel]="settings['DaemonNexus.Selling.MaintainSameRate'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.MaintainSameRate'] = $event ? 'true' : 'false'" name="sameRate" />
                  <label class="form-check-label" for="sameRate">{{ 'DaemonNexus::MaintainSameRateFromSource' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::RateEnforcementAction' | abpLocalization }}</label>
                <select class="form-select form-select-sm" [(ngModel)]="settings['DaemonNexus.Selling.MaintainSameRateAction']" name="rateAction">
                  <option value="Stop">{{ 'DaemonNexus::StopHardBlock' | abpLocalization }}</option>
                  <option value="Warn">{{ 'DaemonNexus::WarnOnly' | abpLocalization }}</option>
                </select>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="editRate"
                    [ngModel]="settings['DaemonNexus.Selling.EditablePriceListRate'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.EditablePriceListRate'] = $event ? 'true' : 'false'" name="editRate" />
                  <label class="form-check-label" for="editRate">{{ 'DaemonNexus::EditablePriceListRate' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::RoleAllowedToOverrideStopAction' | abpLocalization }}</label>
                <input type="text" class="form-control form-control-sm"
                  [(ngModel)]="settings['DaemonNexus.Selling.RoleToOverrideStopAction']" name="roleOverrideRate"
                  [placeholder]="'::Placeholder:SalesManagerRoleExample' | abpLocalization" />
              </div>
            </div>

            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="valSell"
                    [ngModel]="settings['DaemonNexus.Selling.ValidateSellingPrice'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.ValidateSellingPrice'] = $event ? 'true' : 'false'" name="valSell" />
                  <label class="form-check-label" for="valSell">{{ 'DaemonNexus::ValidateSellingPriceGteBuying' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::BlanketOrderAllowance' | abpLocalization }}</label>
                <input type="number" class="form-control form-control-sm" min="0" max="100"
                  [(ngModel)]="settings['DaemonNexus.Selling.BlanketOrderAllowance']" name="blanketAllow" />
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="fallback"
                    [ngModel]="settings['DaemonNexus.Selling.FallbackToDefaultPriceList'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.FallbackToDefaultPriceList'] = $event ? 'true' : 'false'" name="fallback" />
                  <label class="form-check-label" for="fallback">{{ 'DaemonNexus::FallbackToDefaultPriceList' | abpLocalization }}</label>
                </div>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::AccountingFeatures' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="discAcc"
                    [ngModel]="settings['DaemonNexus.Selling.EnableDiscountAccounting'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.EnableDiscountAccounting'] = $event ? 'true' : 'false'" name="discAcc" />
                  <label class="form-check-label" for="discAcc">{{ 'DaemonNexus::EnableDiscountAccounting' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="zeroQty"
                    [ngModel]="settings['DaemonNexus.Selling.AllowZeroQtyInQuotation'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.AllowZeroQtyInQuotation'] = $event ? 'true' : 'false'" name="zeroQty" />
                  <label class="form-check-label" for="zeroQty">{{ 'DaemonNexus::AllowZeroQtyInQuotation' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::CustomerNamingBy' | abpLocalization }}</label>
                <select class="form-select form-select-sm" [(ngModel)]="settings['DaemonNexus.Selling.CustomerNamingBy']" name="custNaming">
                  <option value="Customer Name">{{ 'DaemonNexus::CustomerName' | abpLocalization }}</option>
                  <option value="Naming Series">{{ 'DaemonNexus::NamingSeries' | abpLocalization }}</option>
                </select>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::ProformaInvoicing' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="enableProforma"
                    [ngModel]="settings['DaemonNexus.Selling.EnableProformaInvoice'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Selling.EnableProformaInvoice'] = $event ? 'true' : 'false'" name="enableProforma" />
                  <label class="form-check-label" for="enableProforma">{{ 'DaemonNexus::EnableProformaInvoice' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::DefaultProformaPrintFormat' | abpLocalization }}</label>
                <input type="text" class="form-control form-control-sm"
                  [(ngModel)]="settings['DaemonNexus.Selling.DefaultProformaPrintFormat']" name="defaultProformaPrintFormat"
                  [placeholder]="'::Placeholder:ProformaPrintFormatExample' | abpLocalization" />
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::ProformaEmailTemplate' | abpLocalization }}</label>
                <input type="text" class="form-control form-control-sm"
                  [(ngModel)]="settings['DaemonNexus.Selling.ProformaEmailTemplate']" name="proformaEmailTemplate"
                  [placeholder]="'::Placeholder:ProformaEmailTemplateExample' | abpLocalization" />
                <small class="text-muted d-block mt-1">{{ 'DaemonNexus::ProformaEmailTemplateHelp' | abpLocalization }}</small>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ '::CustomerOverview' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-6">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="loadCustomerOverview"
                    [ngModel]="settings['DaemonNexus.Selling.LoadCustomerOverview'] !== 'false'"
                    (ngModelChange)="settings['DaemonNexus.Selling.LoadCustomerOverview'] = $event ? 'true' : 'false'" name="loadCustomerOverview" />
                  <label class="form-check-label" for="loadCustomerOverview">{{ '::EnableCustomerOverviewDashboard' | abpLocalization }}</label>
                </div>
                <small class="text-muted d-block mt-1">{{ 'DaemonNexus::CustomerOverviewHint' | abpLocalization }}</small>
              </div>
            </div>

            <div class="d-flex justify-content-end mt-4">
              <button type="submit" class="btn btn-primary" [disabled]="saving()">
                <i class="bi bi-check-lg me-1"></i>{{ 'DaemonNexus::Save' | abpLocalization }}
              </button>
            </div>
          </form>
        }
      </div>
    </div>
  `,
})
export class SellingSettingsComponent implements OnInit {
  private service = inject(ErpSettingsService);
  private toaster = inject(ToasterService);

  settings: Record<string, string> = {};
  loading = signal(true);
  saving = signal(false);

  ngOnInit() {
    this.service.getGroup('Selling').subscribe({
      next: (data) => { this.settings = data; this.loading.set(false); },
      error: (err: any) => { this.loading.set(false); this.toaster.error(err?.error?.error?.message || '::OperationFailed'); },
    });
  }

  save() {
    this.saving.set(true);
    this.service.update(this.settings).subscribe({
      next: () => { this.saving.set(false); this.toaster.success('DaemonNexus::SuccessfullySaved'); },
      error: (err: any) => { this.saving.set(false); this.toaster.error(err?.error?.error?.message ?? '::SaveFailed'); },
    });
  }
}
