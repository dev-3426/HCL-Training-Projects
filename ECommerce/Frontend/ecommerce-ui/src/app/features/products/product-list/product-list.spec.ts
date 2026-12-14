import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { ProductList } from './product-list';
import { ProductService } from '../../../services/product';
import { CategoryService } from '../../../services/category';
import { CartService } from '../../../services/cart.service';
import { AuthService } from '../../../services/auth.service';

describe('ProductList', () => {
  let component: ProductList;
  let fixture: ComponentFixture<ProductList>;
  let productServiceMock: {
    search: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    productServiceMock = {
      search: vi.fn().mockImplementation((params) =>
        of({
          items: [
            {
              productId: 1,
              productName: 'Laptop',
              description: 'Gaming laptop',
              price: 55000,
              stockQuantity: 4,
              categoryId: 1,
              isActive: true,
              category: { categoryId: 1, categoryName: 'Electronics', description: '', isActive: true }
            }
          ],
          totalCount: 12,
          page: params?.page ?? 1,
          pageSize: 6,
          totalPages: 2
        })
      ),
      delete: vi.fn().mockReturnValue(of(void 0))
    };

    await TestBed.configureTestingModule({
      imports: [ProductList],
      providers: [
        provideRouter([]),
        { provide: ProductService, useValue: productServiceMock },
        {
          provide: CategoryService,
          useValue: {
            getAll: () => of([{ categoryId: 1, categoryName: 'Electronics', description: '', isActive: true }])
          }
        },
        {
          provide: CartService,
          useValue: { addToCart: vi.fn().mockReturnValue(of({})) }
        },
        {
          provide: AuthService,
          useValue: { isAdmin: () => false, isLoggedIn: () => true }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create and load initial paged products', () => {
    expect(component).toBeTruthy();
    expect(productServiceMock.search).toHaveBeenCalled();
    expect(component.products.length).toBe(1);
    expect(component.totalPages).toBe(2);
  });

  it('should apply category, price filters, and sorting', () => {
    component.selectedCategoryId = 1;
    component.minPrice = 1000;
    component.maxPrice = 60000;
    component.sortBy = 'price';
    component.sortOrder = 'desc';
    component.applyFilters();

    expect(productServiceMock.search).toHaveBeenLastCalledWith(
      expect.objectContaining({
        categoryId: 1,
        minPrice: 1000,
        maxPrice: 60000,
        sortBy: 'price',
        sortOrder: 'desc',
        page: 1
      })
    );
  });

  it('should navigate to next page on goToPage', () => {
    component.totalPages = 3;
    component.goToPage(2);

    expect(component.page).toBe(2);
    expect(productServiceMock.search).toHaveBeenLastCalledWith(
      expect.objectContaining({ page: 2 })
    );
  });
});
