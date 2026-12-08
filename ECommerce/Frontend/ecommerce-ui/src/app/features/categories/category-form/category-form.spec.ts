
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { CategoryForm } from './category-form';
import { CategoryService } from '../../../services/category';

describe('CategoryForm', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CategoryForm],
      providers: [
        provideRouter([]),
        {
          provide: CategoryService,
          useValue: {
            getAll: () => of([]),
            getById: () => of({
              categoryId: 1,
              categoryName: 'Electronics',
              description: 'Devices',
              isActive: true
            }),
            create: () => of({}),
            update: () => of(void 0)
          }
        }
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(CategoryForm);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
