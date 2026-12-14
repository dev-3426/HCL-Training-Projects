import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { OrderResponse, OrderService } from '../../../services/order.service';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetailsComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  order: OrderResponse | null = null;
  loading = true;
  cancelling = false;
  errorMessage = '';
  statusMessage = '';

  constructor(
    private route: ActivatedRoute,
    private orderService: OrderService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id || id <= 0) {
      this.errorMessage = 'Invalid order ID.';
      this.loading = false;
      return;
    }

    this.orderService
      .getOrderById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (order) => {
          this.order = order;
          this.loading = false;
        },
        error: (err) => {
          this.errorMessage = err?.status === 403
            ? 'You are not authorized to view this order.'
            : 'Unable to load order details.';
          this.loading = false;
        }
      });
  }

  canCancel(): boolean {
    if (!this.order) {
      return false;
    }
    return this.order.orderStatus === 'Pending' || this.order.orderStatus === 'Confirmed';
  }

  cancelOrder(): void {
    if (!this.order || !this.canCancel()) {
      return;
    }

    this.cancelling = true;
    this.errorMessage = '';
    this.statusMessage = '';

    this.orderService
      .cancelOrder(this.order.orderId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.order = updated;
          this.cancelling = false;
          this.statusMessage = 'Order has been cancelled.';
        },
        error: (err) => {
          this.cancelling = false;
          this.errorMessage = err?.error?.message || 'Unable to cancel order.';
        }
      });
  }
}
