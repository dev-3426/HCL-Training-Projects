
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Category, CategoryService } from '../../../services/category';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-category-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './category-list.html',
  styleUrl: './category-list.css'
})
export class CategoryList implements OnInit {

  categories: Category[] = [];
  errorMessage = '';
  loading = true;

  constructor(
    private categoryService: CategoryService,
    private cdr: ChangeDetectorRef,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.loading = true;
    this.errorMessage = '';

    this.categoryService.getAll().subscribe({
      next: (data: Category[]) => {
        this.categories = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Category API error:', error);
        this.errorMessage = 'Unable to load categories.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  deleteCategory(id: number): void {
    if (!confirm('Are you sure you want to delete this category?')) {
      return;
    }

    this.categoryService.delete(id).subscribe({
      next: () => this.loadCategories(),
      error: () => {
        this.errorMessage = 'Unable to delete category.';
        this.cdr.detectChanges();
      }
    });
  }
}
