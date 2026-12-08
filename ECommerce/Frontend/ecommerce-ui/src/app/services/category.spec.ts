
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  provideHttpClientTesting,
  HttpTestingController
} from '@angular/common/http/testing';
import { CategoryService } from './category';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CategoryService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should retrieve categories', () => {
    const mockCategories = [
      {
        categoryId: 1,
        categoryName: 'Electronics',
        description: 'Devices',
        isActive: true
      }
    ];

    service.getAll().subscribe(result => {
      expect(result.length).toBe(1);
      expect(result[0].categoryName).toBe('Electronics');
    });

    const request = httpMock.expectOne(
      'http://localhost:5118/api/Category'
    );

    expect(request.request.method).toBe('GET');
    request.flush(mockCategories);
  });

  it('should create a category', () => {
    const category = {
      categoryName: 'Books',
      description: 'Books category',
      isActive: true
    };

    service.create(category).subscribe(result => {
      expect(result.categoryName).toBe('Books');
    });

    const request = httpMock.expectOne(
      'http://localhost:5118/api/Category'
    );

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(category);

    request.flush({
      categoryId: 2,
      ...category
    });
  });
});
