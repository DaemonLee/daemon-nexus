import { Component, inject, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe } from '@abp/ng.core';
import { ErpSettingsService } from '../../proxy/settings/erp-settings.service';
import { ToasterService } from '@abp/ng.theme.shared';

@Component({
  selector: 'app-accounts-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, LocalizationPipe],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <div class="card">
      <div class="card-header">
        <h5 class="mb-0"><i class="bi bi-calculator me-2"></i>{{ 'DaemonNexus::AccountsSettings' | abpLocalization }}</h5>
      </div>
      <div class="card-body">
        @if (loading()) {
          <div class="text-center py-4"><div class="spinner-border text-primary"></div></div>
        } @else {
          <form (ngSubmit)="save()">
            <h6 class="text-muted mb-3">{{ 'DaemonNexus::BillingAndTolerance' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::OverBillingAllowance' | abpLocalization }} (%)</label>
                <input type="number" class="form-control" min="0" max="100" step="0.1"
                  [(ngModel)]="settings['DaemonNexus.Accounts.OverBillingAllowance']" name="overBilling" />
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::RepostLimitPerRun' | abpLocalization }}</label>
                <input type="number" class="form-control" min="1"
                  [(ngModel)]="settings['DaemonNexus.Accounts.RepostLimit']" name="repostLimit" />
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::DeferredEntriesBasedOn' | abpLocalization }}</label>
                <select class="form-select" [(ngModel)]="settings['DaemonNexus.Accounts.DeferredBasedOn']" name="deferredBasis">
                  <option value="Days">{{ 'DaemonNexus::DaysDailyProration' | abpLocalization }}</option>
                  <option value="Months">{{ 'DaemonNexus::MonthsMonthlyProration' | abpLocalization }}</option>
                </select>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::FeatureToggles' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="discMargin"
                    [ngModel]="settings['DaemonNexus.Accounts.EnableDiscountsAndMargin'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Accounts.EnableDiscountsAndMargin'] = $event ? 'true' : 'false'" name="discMargin" />
                  <label class="form-check-label" for="discMargin">{{ 'DaemonNexus::EnableDiscountsAndMargin' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="roundRow"
                    [ngModel]="settings['DaemonNexus.Accounts.RoundRowWiseTax'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Accounts.RoundRowWiseTax'] = $event ? 'true' : 'false'" name="roundRow" />
                  <label class="form-check-label" for="roundRow">{{ 'DaemonNexus::RoundRowWiseTax' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="autoReversal"
                    [ngModel]="settings['DaemonNexus.Accounts.AutoCreateReversalEntry'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Accounts.AutoCreateReversalEntry'] = $event ? 'true' : 'false'" name="autoReversal" />
                  <label class="form-check-label" for="autoReversal">{{ 'DaemonNexus::AutoCreateReversalEntry' | abpLocalization }}</label>
                </div>
              </div>
            </div>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="stockExpense"
                    [ngModel]="settings['DaemonNexus.Accounts.BookStockExpenseGL'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Accounts.BookStockExpenseGL'] = $event ? 'true' : 'false'" name="stockExpense" />
                  <label class="form-check-label" for="stockExpense">{{ 'DaemonNexus::BookStockExpenseGlEntries' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="overdueBilling"
                    [ngModel]="settings['DaemonNexus.Accounts.EnableOverdueBilling'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Accounts.EnableOverdueBilling'] = $event ? 'true' : 'false'" name="overdueBilling" />
                  <label class="form-check-label" for="overdueBilling">{{ 'DaemonNexus::EnableOverdueBillingThreshold' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="commonPartyAccounting"
                    [ngModel]="settings['DaemonNexus.Accounts.EnableCommonPartyAccounting'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Accounts.EnableCommonPartyAccounting'] = $event ? 'true' : 'false'" name="commonPartyAccounting" />
                  <label class="form-check-label" for="commonPartyAccounting">{{ 'DaemonNexus::EnableCommonPartyAccounting' | abpLocalization }}</label>
                </div>
              </div>
            </div>

            @if (settings['DaemonNexus.Accounts.EnableOverdueBilling'] === 'true') {
              <div class="row mb-3">
                <div class="col-md-4">
                  <label class="form-label">{{ 'DaemonNexus::OverdueBillingBypassRole' | abpLocalization }}</label>
                  <input type="text" class="form-control"
                    [(ngModel)]="settings['DaemonNexus.Accounts.OverdueBillingBypassRole']" name="overdueBillingBypassRole"
                    [placeholder]="'::Placeholder:CreditControllerRoleExample' | abpLocalization" />
                </div>
              </div>
            }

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
export class AccountsSettingsComponent implements OnInit {
  private service = inject(ErpSettingsService);
  private toaster = inject(ToasterService);

  settings: Record<string, string> = {};
  loading = signal(true);
  saving = signal(false);

  ngOnInit() {
    this.service.getGroup('Accounts').subscribe({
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
