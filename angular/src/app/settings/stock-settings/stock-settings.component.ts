import { Component, inject, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe } from '@abp/ng.core';
import { ErpSettingsService } from '../../proxy/settings/erp-settings.service';
import { ToasterService } from '@abp/ng.theme.shared';

@Component({
  selector: 'app-stock-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, LocalizationPipe],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <div class="card">
      <div class="card-header">
        <h5 class="mb-0"><i class="bi bi-boxes me-2"></i>{{ 'DaemonNexus::StockSettings' | abpLocalization }}</h5>
      </div>
      <div class="card-body">
        @if (loading()) {
          <div class="text-center py-4"><div class="spinner-border text-primary"></div></div>
        } @else {
          <form (ngSubmit)="save()">
            <h6 class="text-muted mb-3">{{ 'DaemonNexus::ValuationAndStockControl' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::DefaultValuationMethod' | abpLocalization }}</label>
                <select class="form-select" [(ngModel)]="settings['DaemonNexus.Stock.DefaultValuationMethod']" name="valMethod">
                  <option value="FIFO">FIFO</option>
                  <option value="Moving Average">{{ 'DaemonNexus::MovingAverage' | abpLocalization }}</option>
                  <option value="LIFO">LIFO</option>
                </select>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::OverDeliveryReceiptAllowance' | abpLocalization }}</label>
                <input type="number" class="form-control" min="0" max="100" step="0.1"
                  [(ngModel)]="settings['DaemonNexus.Stock.OverDeliveryReceiptAllowance']" name="overAllowance" />
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::PickSerialBatchBasedOn' | abpLocalization }}</label>
                <select class="form-select" [(ngModel)]="settings['DaemonNexus.Stock.PickSerialBatchBasedOn']" name="pickBasis">
                  <option value="FIFO">{{ 'DaemonNexus::FifoOldestFirst' | abpLocalization }}</option>
                  <option value="LIFO">{{ 'DaemonNexus::LifoNewestFirst' | abpLocalization }}</option>
                  <option value="Expiry">{{ 'DaemonNexus::ExpiryEarliestExpiry' | abpLocalization }}</option>
                </select>
              </div>
            </div>

            <div class="row mb-3">
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::ItemNamingBy' | abpLocalization }}</label>
                <select class="form-select" [(ngModel)]="settings['DaemonNexus.Stock.ItemNamingBy']" name="itemNaming">
                  <option value="Item Code">{{ 'DaemonNexus::ItemCode' | abpLocalization }}</option>
                  <option value="Naming Series">{{ 'DaemonNexus::NamingSeries' | abpLocalization }}</option>
                </select>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::StockFrozenUpToDays' | abpLocalization }}</label>
                <input type="number" class="form-control" min="0"
                  [(ngModel)]="settings['DaemonNexus.Stock.StockFrozenUpToDays']" name="frozenDays" />
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::FeatureToggles' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="allowNeg"
                    [ngModel]="settings['DaemonNexus.Stock.AllowNegativeStock'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Stock.AllowNegativeStock'] = $event ? 'true' : 'false'" name="allowNeg" />
                  <label class="form-check-label" for="allowNeg">{{ 'DaemonNexus::AllowNegativeStock' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="autoInsert"
                    [ngModel]="settings['DaemonNexus.Stock.AutoInsertPriceListRate'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Stock.AutoInsertPriceListRate'] = $event ? 'true' : 'false'" name="autoInsert" />
                  <label class="form-check-label" for="autoInsert">{{ 'DaemonNexus::AutoInsertPriceListRate' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="enableReserv"
                    [ngModel]="settings['DaemonNexus.Stock.EnableStockReservation'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Stock.EnableStockReservation'] = $event ? 'true' : 'false'" name="enableReserv" />
                  <label class="form-check-label" for="enableReserv">{{ 'DaemonNexus::EnableStockReservation' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-4 mt-3">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="allowUomConv"
                    [ngModel]="settings['DaemonNexus.Stock.AllowUomWithConversionRateDefinedInItem'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Stock.AllowUomWithConversionRateDefinedInItem'] = $event ? 'true' : 'false'" name="allowUomConv" />
                  <label class="form-check-label" for="allowUomConv">{{ 'DaemonNexus::AllowUomWithConversionRateDefinedInItem' | abpLocalization }}</label>
                </div>
              </div>
              <div class="col-md-8 mt-3">
                <div class="form-check form-switch">
                  <input type="checkbox" class="form-check-input" id="autoRepostAudit"
                    [ngModel]="settings['DaemonNexus.Stock.AutoRepostIncorrectValuationEntries'] === 'true'"
                    (ngModelChange)="settings['DaemonNexus.Stock.AutoRepostIncorrectValuationEntries'] = $event ? 'true' : 'false'" name="autoRepostAudit" />
                  <label class="form-check-label" for="autoRepostAudit">{{ 'DaemonNexus::AutoRepostIncorrectValuationEntries' | abpLocalization }}</label>
                </div>
                <small class="text-muted">{{ 'DaemonNexus::AutoRepostIncorrectValuationEntriesHint' | abpLocalization }}</small>
              </div>
            </div>

            <h6 class="text-muted mb-3 mt-4">{{ 'DaemonNexus::QualityInspection' | abpLocalization }}</h6>
            <div class="row mb-3">
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::ActionIfQiNotSubmitted' | abpLocalization }}</label>
                <select class="form-select" [(ngModel)]="settings['DaemonNexus.Stock.ActionIfQINotSubmitted']" name="qiAction">
                  <option value="Stop">{{ 'DaemonNexus::StopBlockSubmission' | abpLocalization }}</option>
                  <option value="Warn">{{ 'DaemonNexus::WarnAllowWithWarning' | abpLocalization }}</option>
                </select>
              </div>
              <div class="col-md-4">
                <label class="form-label">{{ 'DaemonNexus::ActionIfQiRejected' | abpLocalization }}</label>
                <select class="form-select" [(ngModel)]="settings['DaemonNexus.Stock.ActionIfQIRejected']" name="qiReject">
                  <option value="Stop">{{ 'DaemonNexus::StopBlockSubmission' | abpLocalization }}</option>
                  <option value="Warn">{{ 'DaemonNexus::WarnAllowWithWarning' | abpLocalization }}</option>
                </select>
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
export class StockSettingsComponent implements OnInit {
  private service = inject(ErpSettingsService);
  private toaster = inject(ToasterService);

  settings: Record<string, string> = {};
  loading = signal(true);
  saving = signal(false);

  ngOnInit() {
    this.service.getGroup('Stock').subscribe({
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
