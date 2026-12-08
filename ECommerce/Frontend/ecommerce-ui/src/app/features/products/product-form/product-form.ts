
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Category, CategoryService } from '../../../services/category';
import { ProductService, ProductDto } from '../../../services/product';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css'
})
export class ProductForm implements OnInit {

  categories: Category[] = [];
  productId: number | null = null;
  errorMessage = '';

  productForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private categoryService: CategoryService,
    private productService: ProductService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.productForm = this.fb.group({
      productName: ['', [
        Validators.required,
        Validators.minLength(2),
        Validators.maxLength(150)
      ]],
      description: ['', Validators.maxLength(500)],
      price: [0, [Validators.required, Validators.min(0)]],
      stockQuantity: [0, [Validators.required, Validators.min(0)]],
      categoryId: [0, [Validators.required, Validators.min(1)]],
      isActive: [true]
    });
  }

  ngOnInit(): void {
    this.categoryService.getAll().subscribe({
      next: data => this.categories = data.filter(c => c.isActive),
      error: () => this.errorMessage = 'Unable to load categories.'
    });

    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.productId = Number(id);

      this.productService.getById(this.productId).subscribe({
        next: product => this.productForm.patchValue(product),
        error: () => this.errorMessage = 'Unable to load product.'
      });
    }
  }

  onSubmit(): void {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const dto = this.productForm.getRawValue() as ProductDto;

    if (this.productId !== null) {
      this.productService.update(this.productId, dto).subscribe({
        next: () => this.router.navigate(['/products']),
        error: (err: any) => {
          this.errorMessage = err.error?.message || 'Unable to update product.';
        }
      });
    } else {
      this.productService.create(dto).subscribe({
        next: () => this.router.navigate(['/products']),
        error: (err: any) => {
          this.errorMessage = err.error?.message || 'Unable to create product.';
        }
      });
    }
  }
}
