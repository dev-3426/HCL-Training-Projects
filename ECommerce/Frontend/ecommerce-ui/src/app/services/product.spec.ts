
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  provideHttpClientTesting,
  HttpTestingController
} from '@angular/common/http/testing';
import { ProductService } from './product';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ProductService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should retrieve products', () => {
    const mockProducts = [
      {
        productId: 1,
        productName: 'Laptop',
        description: 'Test laptop',
        price: 50000,
        stockQuantity: 10,
        categoryId: 1,
        isActive: true
      }
    ];

    service.getAll().subscribe(result => {
      expect(result.length).toBe(1);
      expect(result[0].productName).toBe('Laptop');
    });

    const request = httpMock.expectOne(
      'http://localhost:5118/api/Product'
    );

    expect(request.request.method).toBe('GET');
    request.flush(mockProducts);
  });

  it('should create a product', () => {
    const product = {
      productName: 'Keyboard',
      description: 'Wireless keyboard',
      price: 1200,
      stockQuantity: 20,
      categoryId: 1,
      isActive: true
    };

    service.create(product).subscribe(result => {
      expect(result.productName).toBe('Keyboard');
    });

    const request = httpMock.expectOne(
      'http://localhost:5118/api/Product'
    );

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(product);

    request.flush({
      productId: 2,
      ...product
    });
  });
});
