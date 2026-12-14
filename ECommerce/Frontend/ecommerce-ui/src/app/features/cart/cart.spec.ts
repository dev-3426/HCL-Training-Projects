import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { BehaviorSubject, Subject, map, combineLatest, of } from 'rxjs';
import { vi } from 'vitest';
import { CartComponent } from './cart';
import { CartItem, CartResponse, CartService } from '../../services/cart.service';

describe('CartComponent', () => {
  let component: CartComponent;
  let fixture: ComponentFixture<CartComponent>;
  let cartSubject: BehaviorSubject<CartResponse>;
  let cartServiceMock: {
    cart$: ReturnType<BehaviorSubject<CartResponse>['asObservable']>;
    cartSummary$: ReturnType<typeof combineLatest>;
    notifications$: ReturnType<Subject<string>['asObservable']>;
    loadCart: ReturnType<typeof vi.fn>;
    updateQuantity: ReturnType<typeof vi.fn>;
    removeItem: ReturnType<typeof vi.fn>;
    clearCart: ReturnType<typeof vi.fn>;
  };

  const sampleItem: CartItem = {
    cartItemId: 10,
    productId: 1,
    productName: 'Laptop',
    categoryName: 'Electronics',
    unitPrice: 50000,
    quantity: 1,
    subtotal: 50000,
    availableStock: 3,
    isProductActive: true
  };

  beforeEach(async () => {
    cartSubject = new BehaviorSubject<CartResponse>({
      cartId: 1,
      userId: 5,
      items: [sampleItem],
      totalItems: 1,
      totalAmount: 50000
    });

    const count$ = cartSubject.pipe(map((c) => c.totalItems));
    const total$ = cartSubject.pipe(map((c) => c.totalAmount));
    const notifications = new Subject<string>();

    cartServiceMock = {
      cart$: cartSubject.asObservable(),
      cartSummary$: combineLatest([count$, total$]).pipe(map(([count, total]) => ({ count, total }))),
      notifications$: notifications.asObservable(),
      loadCart: vi.fn().mockReturnValue(of(cartSubject.value)),
      updateQuantity: vi.fn().mockReturnValue(of(cartSubject.value)),
      removeItem: vi.fn().mockReturnValue(of({ cartId: 1, userId: 5, items: [], totalItems: 0, totalAmount: 0 })),
      clearCart: vi.fn().mockReturnValue(of(void 0))
    };

    await TestBed.configureTestingModule({
      imports: [CartComponent],
      providers: [
        provideRouter([]),
        { provide: CartService, useValue: cartServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CartComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should load cart on init', () => {
    expect(cartServiceMock.loadCart).toHaveBeenCalled();
    expect(component.loading).toBe(false);
  });

  it('should reject zero, negative, or over-stock quantities without calling API', () => {
    component.updateQuantity(sampleItem, 0);
    expect(component.errorMessage).toContain('positive');
    expect(cartServiceMock.updateQuantity).not.toHaveBeenCalled();

    component.updateQuantity(sampleItem, -2);
    expect(component.errorMessage).toContain('positive');
    expect(cartServiceMock.updateQuantity).not.toHaveBeenCalled();

    component.updateQuantity(sampleItem, 5);
    expect(component.errorMessage).toContain('Only 3 unit(s) available');
    expect(cartServiceMock.updateQuantity).not.toHaveBeenCalled();
  });

  it('should call updateQuantity for valid quantity and removeItem on delete', () => {
    component.updateQuantity(sampleItem, 2);
    expect(cartServiceMock.updateQuantity).toHaveBeenCalledWith(10, 2);

    component.removeItem(10);
    expect(cartServiceMock.removeItem).toHaveBeenCalledWith(10);
  });
});
