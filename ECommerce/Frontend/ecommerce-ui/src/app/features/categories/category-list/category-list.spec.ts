
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { CategoryList } from './category-list';
import { CategoryService } from '../../../services/category';

describe('CategoryList', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CategoryList],
      providers: [
        provideRouter([]),
        {
          provide: CategoryService,
          useValue: {
            getAll: () => of([]),
            delete: () => of(void 0)
          }
        }
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(CategoryList);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
