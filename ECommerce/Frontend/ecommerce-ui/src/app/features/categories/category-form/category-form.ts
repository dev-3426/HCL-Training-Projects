
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import {
  CategoryService,
  CategoryDto
} from '../../../services/category';

@Component({
  selector: 'app-category-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './category-form.html',
  styleUrl: './category-form.css'
})
export class CategoryForm implements OnInit {

  categoryId: number | null = null;
  errorMessage = '';

  categoryForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private categoryService: CategoryService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.categoryForm = this.fb.group({
      categoryName: ['', [
        Validators.required,
        Validators.minLength(2),
        Validators.maxLength(100)
      ]],
      description: ['', Validators.maxLength(500)],
      isActive: [true]
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.categoryId = Number(id);

      this.categoryService.getById(this.categoryId).subscribe({
        next: category => this.categoryForm.patchValue(category),
        error: () => {
          this.errorMessage = 'Unable to load category.';
        }
      });
    }
  }

  onSubmit(): void {
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    const dto = this.categoryForm.getRawValue() as CategoryDto;

    if (this.categoryId !== null) {
      this.categoryService.update(this.categoryId, dto).subscribe({
        next: () => this.router.navigate(['/categories']),
        error: (err: any) => {
          this.errorMessage =
            err.error?.message || 'Unable to update category.';
        }
      });
    } else {
      this.categoryService.create(dto).subscribe({
        next: () => this.router.navigate(['/categories']),
        error: (err: any) => {
          this.errorMessage =
            err.error?.message || 'Unable to create category.';
        }
      });
    }
  }
}
