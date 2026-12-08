
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ProductDetails } from './product-details';
import { ProductService } from '../../../services/product';

describe('ProductDetails', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductDetails],
      providers: [
        provideRouter([]),
        {
          provide: ProductService,
          useValue: {
            getById: () => of({
              productId: 1,
              productName: 'Laptop',
              description: 'Test laptop',
              price: 50000,
              stockQuantity: 10,
              categoryId: 1,
              isActive: true,
              category: {
                categoryId: 1,
                categoryName: 'Electronics',
                description: 'Devices',
                isActive: true
              }
            })
          }
        }
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(ProductDetails);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
