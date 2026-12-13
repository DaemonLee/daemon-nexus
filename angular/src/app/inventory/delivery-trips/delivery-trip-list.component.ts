import { Component, inject, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, PermissionService } from '@abp/ng.core';
import { ConfirmationService, Confirmation } from '@abp/ng.theme.shared';
import { DeliveryTripStore } from '../store/delivery-trip.store';
import type { DeliveryTripDto } from '../../proxy/inventory/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge/status-badge.component';
import { PaginationComponent, PageEvent } from '../../shared/components/pagination/pagination.component';

@Component({
  selector: 'app-delivery-trip-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, LocalizationPipe, StatusBadgeComponent, PaginationComponent],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <div class="card">
      <div class="card-header d-flex justify-content-between align-items-center">
        <h5 class="mb-0">
          <i class="bi bi-truck me-2"></i>{{ 'DaemonNexus::DeliveryTrips' | abpLocalization }}
        </h5>
        <a routerLink="new" class="btn btn-primary btn-sm">
          <i class="bi bi-plus-lg me-1"></i>{{ 'DaemonNexus::NewDeliveryTrip' | abpLocalization }}
        </a>
      </div>
      <div class="card-body">
        @if (store.isLoading()) {
          <div class="text-center py-4">
            <div class="spinner-border text-primary" role="status">
              <span class="visually-hidden">{{ '::Loading' | abpLocalization }}</span>
            </div>
          </div>
        } @else {
          <div class="table-responsive">
            <table class="table table-hover align-middle">
              <thead class="table-light">
                <tr>
                  <th>{{ 'DaemonNexus::TripNumber' | abpLocalization }}</th>
                  <th>{{ 'DaemonNexus::Driver' | abpLocalization }}</th>
                  <th>{{ 'DaemonNexus::Vehicle' | abpLocalization }}</th>
                  <th>{{ 'DaemonNexus::DepartureTime' | abpLocalization }}</th>
                  <th class="text-end">{{ 'DaemonNexus::TotalDistance' | abpLocalization }}</th>
                  <th class="text-center">{{ 'DaemonNexus::Stops' | abpLocalization }}</th>
                  <th class="text-center">{{ 'DaemonNexus::Status' | abpLocalization }}</th>
                  <th class="text-end">{{ 'DaemonNexus::Actions' | abpLocalization }}</th>
                </tr>
              </thead>
              <tbody>
                @for (trip of store.entities(); track trip.id) {
                  <tr>
                    <td>
                      <a [routerLink]="[trip.id, 'edit']" class="fw-semibold text-decoration-none">
                        {{ trip.tripNumber }}
                      </a>
                    </td>
                    <td>{{ trip.driverName || trip.driver }}</td>
                    <td>{{ trip.vehicle }}</td>
                    <td>{{ trip.departureTime | date:'short' }}</td>
                    <td class="text-end fw-medium">{{ trip.totalDistance | number:'1.2-2' }} {{ trip.uom || 'Km' }}</td>
                    <td class="text-center">
                      <span class="badge bg-secondary">{{ trip.deliveryStops?.length || 0 }}</span>
                    </td>
                    <td class="text-center">
                      <app-status-badge [status]="getStatusString(trip.status)" />
                    </td>
                    <td class="text-end">
                      <div class="btn-group btn-group-sm">
                        @if (trip.status === 0) {
                          <button class="btn btn-outline-info" (click)="schedule(trip.id)" [title]="'DaemonNexus::Schedule' | abpLocalization">
                            <i class="bi bi-calendar-check"></i>
                          </button>
                        }
                        @if (trip.status === 1) {
                          <button class="btn btn-outline-primary" (click)="startTransit(trip.id)" [title]="'DaemonNexus::StartTransit' | abpLocalization">
                            <i class="bi bi-truck"></i>
                          </button>
                        }
                        @if (trip.status === 2 || trip.status === 1) {
                          <button class="btn btn-outline-success" (click)="complete(trip.id)" [title]="'DaemonNexus::Complete' | abpLocalization">
                            <i class="bi bi-check-circle"></i>
                          </button>
                          @if (canNotifyCustomers(trip)) {
                            <button class="btn btn-outline-info" (click)="notifyCustomers(trip.id)" title="{{ 'DaemonNexus::NotifyCustomers' | abpLocalization }}">
                              <i class="bi bi-envelope"></i>
                            </button>
                          }
                        }
                        @if (trip.status !== 3 && trip.status !== 4) {
                          <button class="btn btn-outline-secondary" (click)="calculateArrivalTimes(trip.id)" title="{{ 'DaemonNexus::CalculateArrivalTimes' | abpLocalization }}">
                            <i class="bi bi-clock-history"></i>
                          </button>
                          <button class="btn btn-outline-warning" (click)="cancel(trip.id)" [title]="'DaemonNexus::Cancel' | abpLocalization">
                            <i class="bi bi-x-circle"></i>
                          </button>
                        }
                        <a [routerLink]="[trip.id, 'edit']" class="btn btn-outline-primary" [title]="'DaemonNexus::Edit' | abpLocalization">
                          <i class="bi bi-pencil"></i>
                        </a>
                        <button class="btn btn-outline-danger" (click)="delete(trip.id)" [title]="'DaemonNexus::Delete' | abpLocalization">
                          <i class="bi bi-trash"></i>
                        </button>
                      </div>
                    </td>
                  </tr>
                } @empty {
                  <tr>
                    <td colspan="8" class="text-center text-muted py-4">
                      {{ 'DaemonNexus::NoDataAvailable' | abpLocalization }}
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>

          <app-pagination
            [totalCount]="store.totalCount()"
            [pageSize]="pageSize"
            [currentPage]="pageIndex"
            (pageChange)="onPageChange($event)"
          />
        }
      </div>
    </div>
  `
})
export class DeliveryTripListComponent implements OnInit {
  protected readonly store = inject(DeliveryTripStore);
  private readonly confirmation = inject(ConfirmationService);
  private readonly permissionService = inject(PermissionService);

  pageIndex = 0;
  pageSize = 10;

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.store.load({
      skipCount: this.pageIndex * this.pageSize,
      maxResultCount: this.pageSize,
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadData();
  }

  schedule(id: string): void {
    this.store.schedule(id);
  }

  startTransit(id: string): void {
    this.store.startTransit(id);
  }

  complete(id: string): void {
    this.confirmation.warn('DaemonNexus::CompleteConfirmationMessage', 'DaemonNexus::Complete').subscribe((status: Confirmation.Status) => {
      if (status === Confirmation.Status.confirm) {
        this.store.complete(id);
      }
    });
  }

  cancel(id: string): void {
    this.confirmation.warn('DaemonNexus::CancelConfirmationMessage', 'DaemonNexus::Cancel').subscribe((status: Confirmation.Status) => {
      if (status === Confirmation.Status.confirm) {
        this.store.cancel(id);
      }
    });
  }

  canNotifyCustomers(trip: DeliveryTripDto): boolean {
    if (!this.permissionService.getGrantedPolicy('DaemonNexus.DeliveryTrips.Edit')) {
      return false;
    }
    const hasDeliveryNotes = trip.deliveryStops?.some(s => !!s.deliveryNoteId || !!s.deliveryNoteNumber) ?? false;
    return !hasDeliveryNotes || this.permissionService.getGrantedPolicy('DaemonNexus.DeliveryNotes');
  }

  notifyCustomers(id: string): void {
    this.store.notifyCustomers(id);
  }

  calculateArrivalTimes(id: string): void {
    this.store.calculateArrivalTimes(id);
  }

  delete(id: string): void {
    this.confirmation.warn('DaemonNexus::DeleteConfirmationMessage', 'DaemonNexus::Delete').subscribe((status: Confirmation.Status) => {
      if (status === Confirmation.Status.confirm) {
        this.store.delete(id);
      }
    });
  }

  getStatusString(status: number): string {
    switch (status) {
      case 0: return 'Draft';
      case 1: return 'Submitted';
      case 2: return 'ToDeliver';
      case 3: return 'Completed';
      case 4: return 'Cancelled';
      default: return 'Draft';
    }
  }
}
