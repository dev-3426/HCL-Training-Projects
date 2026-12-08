
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ProductForm } from './product-form';
import { ProductService } from '../../../services/product';
import { CategoryService } from '../../../services/category';

describe('ProductForm', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductForm],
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
              isActive: true
            }),
            create: () => of({}),
            update: () => of(void 0)
          }
        },
        {
          provide: CategoryService,
          useValue: {
            getAll: () => of([])
          }
        }
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(ProductForm);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
