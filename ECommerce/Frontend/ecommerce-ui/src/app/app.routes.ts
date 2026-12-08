
import { Routes } from '@angular/router';
import { Home } from './components/home/home';
import { CategoryList } from './features/categories/category-list/category-list';
import { CategoryForm } from './features/categories/category-form/category-form';
import { ProductList } from './features/products/product-list/product-list';
import { ProductForm } from './features/products/product-form/product-form';
import { ProductDetails } from './features/products/product-details/product-details';

export const routes: Routes = [
  { path: '', component: Home },

  { path: 'categories', component: CategoryList },
  { path: 'categories/add', component: CategoryForm },
  { path: 'categories/edit/:id', component: CategoryForm },

  { path: 'products', component: ProductList },
  { path: 'products/add', component: ProductForm },
  { path: 'products/edit/:id', component: ProductForm },
  { path: 'products/details/:id', component: ProductDetails },

  { path: '**', redirectTo: '' }
];
