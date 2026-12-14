import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { firstValueFrom } from 'rxjs';
import { CartService, CartResponse } from './cart.service';

describe('CartService', () => {
  let service: CartService;
  let httpMock: HttpTestingController;

  const sampleCart: CartResponse = {
    cartId: 1,
    userId: 5,
    items: [
      {
        cartItemId: 10,
        productId: 2,
        productName: 'Laptop',
        categoryName: 'Electronics',
        unitPrice: 50000,
        quantity: 2,
        subtotal: 100000,
        availableStock: 5,
        isProductActive: true
      }
    ],
    totalItems: 2,
    totalAmount: 100000
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [CartService, provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should load cart and update shared BehaviorSubject state', async () => {
    service.loadCart().subscribe();

    const req = httpMock.expectOne('http://localhost:5118/api/Cart');
    expect(req.request.method).toBe('GET');
    req.flush(sampleCart);

    const count = await firstValueFrom(service.cartCount$);
    const total = await firstValueFrom(service.cartTotal$);
    expect(count).toBe(2);
    expect(total).toBe(100000);
  });

  it('should add item to cart via POST', () => {
    service.addToCart(2, 1).subscribe((res) => {
      expect(res.totalItems).toBe(2);
    });

    const req = httpMock.expectOne('http://localhost:5118/api/Cart/items');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ productId: 2, quantity: 1 });
    req.flush(sampleCart);
  });

  it('should update item quantity via PUT and remove item via DELETE', () => {
    service.updateQuantity(10, 3).subscribe();
    const putReq = httpMock.expectOne('http://localhost:5118/api/Cart/items/10');
    expect(putReq.request.method).toBe('PUT');
    expect(putReq.request.body).toEqual({ quantity: 3 });
    putReq.flush(sampleCart);

    service.removeItem(10).subscribe();
    const delReq = httpMock.expectOne('http://localhost:5118/api/Cart/items/10');
    expect(delReq.request.method).toBe('DELETE');
    delReq.flush({ ...sampleCart, items: [], totalItems: 0, totalAmount: 0 });
  });
});
