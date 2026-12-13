import { Component, inject, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe } from '@abp/ng.core';
import { ErpSettingsService } from '../../proxy/settings/erp-settings.service';
import { ToasterService } from '@abp/ng.theme.shared';

@Component({
  selector: 'app-buying-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, LocalizationPipe],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <div class="card">
      <div class="card-header">
        <h5 class="mb-0"><i class="bi bi-cart4 me-2"></i>{{ 'DaemonNexus::BuyingSettings' | abpLocalization }}</h5>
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
                  <input type="checkbox" class="form-check-input" id="poReq"
                    [ngModel]="settings['DaemonNexus.Buying.PoRequired'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Buying.PoRequired'] = $event ? 'true' : 'false'" name="poReq" />
                  <label class="form-check-label" for="poReq">{{ 'DaemonNexus::PoRequiredBeforePrPi' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="prReq"
                    [ngModel]="settings['DaemonNexus.Buying.PrRequired'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Buying.PrRequired'] = $event ? 'true' : 'false'" name="prReq" />
                  <label class="form-check-label" for="prReq">{{ 'DaemonNexus::PrRequiredBeforePi' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="billReject"
                    [ngModel]="settings['DaemonNexus.Buying.BillForRejectedQty'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Buying.BillForRejectedQty'] = $event ? 'true' : 'false'" name="billReject" />
                  <label class="form-check-label" for="billReject">{{ 'DaemonNexus::BillForRejectedQty' | abpLocalization }}</label>
                </div>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::RateAndAllowance' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="bSameRate"
                    [ngModel]="settings['DaemonNexus.Buying.MaintainSameRate'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Buying.MaintainSameRate'] = $event ? 'true' : 'false'" name="bSameRate" />
                  <label class="form-check-label" for="bSameRate">{{ 'DaemonNexus::MaintainSameRateFromPo' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="useTxDateExRate"
                    [ngModel]="settings['DaemonNexus.Buying.UseTransactionDateExchangeRate'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Buying.UseTransactionDateExchangeRate'] = $event ? 'true' : 'false'" name="useTxDateExRate" />
                  <label class="form-check-label" for="useTxDateExRate">{{ 'DaemonNexus::UseTransactionDateExchangeRate' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::RateEnforcementAction' | abpLocalization }}</label>
                <select class="form-select form-select-sm" [(ngModel)]="settings['DaemonNexus.Buying.MaintainSameRateAction']" name="bRateAction">
                  <option value="Stop">{{ 'DaemonNexus::Stop' | abpLocalization }}</option>
                  <option value="Warn">{{ 'DaemonNexus::Warn' | abpLocalization }}</option>
                </select>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::OverOrderAllowance' | abpLocalization }}</label>
                <input type="number" class="form-control form-control-sm" min="0" max="100"
                  [(ngModel)]="settings['DaemonNexus.Buying.OverOrderAllowance']" name="overOrder" />
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::RoleAllowedToOverrideStopAction' | abpLocalization }}</label>
                <input type="text" class="form-control form-control-sm"
                  [(ngModel)]="settings['DaemonNexus.Buying.RoleToOverrideStopAction']" name="bRoleOverrideRate"
                  [placeholder]="'::Placeholder:PurchaseManagerRoleExample' | abpLocalization" />
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::BlanketOrderAllowance' | abpLocalization }}</label>
                <input type="number" class="form-control form-control-sm" min="0" max="100"
                  [(ngModel)]="settings['DaemonNexus.Buying.BlanketOrderAllowance']" name="blanketAllow" />
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::Subcontracting' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::BackflushBasedOn' | abpLocalization }}</label>
                <select class="form-select form-select-sm" [(ngModel)]="settings['DaemonNexus.Buying.BackflushSubcontractBasedOn']" name="backflush">
                  <option value="BOM">{{ 'DaemonNexus::Bom' | abpLocalization }}</option>
                  <option value="Material Transferred">{{ 'DaemonNexus::MaterialTransferred' | abpLocalization }}</option>
                </select>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::OverTransferAllowance' | abpLocalization }}</label>
                <input type="number" class="form-control form-control-sm" min="0" max="100"
                  [(ngModel)]="settings['DaemonNexus.Buying.OverTransferAllowance']" name="overTransfer" />
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::SupplierNamingBy' | abpLocalization }}</label>
                <select class="form-select form-select-sm" [(ngModel)]="settings['DaemonNexus.Buying.SupplierNamingBy']" name="suppNaming">
                  <option value="Supplier Name">{{ 'DaemonNexus::SupplierName' | abpLocalization }}</option>
                  <option value="Naming Series">{{ 'DaemonNexus::NamingSeries' | abpLocalization }}</option>
                </select>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ '::SupplierOverview' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-6">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="loadSupplierOverview"
                    [ngModel]="settings['DaemonNexus.Buying.LoadSupplierOverview'] !== 'false'"
                    (ngModelChange)="settings['DaemonNexus.Buying.LoadSupplierOverview'] = $event ? 'true' : 'false'" name="loadSupplierOverview" />
                  <label class="form-check-label" for="loadSupplierOverview">{{ '::EnableSupplierOverviewDashboard' | abpLocalization }}</label>
                </div>
                <small class="text-muted d-block mt-1">{{ 'DaemonNexus::SupplierOverviewHint' | abpLocalization }}</small>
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
export class BuyingSettingsComponent implements OnInit {
  private service = inject(ErpSettingsService);
  private toaster = inject(ToasterService);

  settings: Record<string, string> = {};
  loading = signal(true);
  saving = signal(false);

  ngOnInit() {
    this.service.getGroup('Buying').subscribe({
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
