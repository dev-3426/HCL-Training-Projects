import { Routes } from '@angular/router';
import { Home } from './components/home/home';
import { CategoryList } from './features/categories/category-list/category-list';
import { CategoryForm } from './features/categories/category-form/category-form';
import { ProductList } from './features/products/product-list/product-list';
import { ProductForm } from './features/products/product-form/product-form';
import { ProductDetails } from './features/products/product-details/product-details';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { CartComponent } from './features/cart/cart';
import { CheckoutComponent } from './features/orders/checkout/checkout';
import { OrderConfirmationComponent } from './features/orders/order-confirmation/order-confirmation';
import { OrderDetailsComponent } from './features/orders/order-details/order-details';
import { OrderHistoryComponent } from './features/orders/order-history/order-history';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login },
  { path: 'register', component: Register },

  { path: 'categories', component: CategoryList },
  {
    path: 'categories/add',
    component: CategoryForm,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'categories/edit/:id',
    component: CategoryForm,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },

  { path: 'products', component: ProductList },
  {
    path: 'products/add',
    component: ProductForm,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'products/edit/:id',
    component: ProductForm,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  { path: 'products/details/:id', component: ProductDetails },
  { path: 'cart', component: CartComponent, canActivate: [authGuard] },
  { path: 'orders', component: OrderHistoryComponent, canActivate: [authGuard] },
  { path: 'orders/checkout', component: CheckoutComponent, canActivate: [authGuard] },
  { path: 'orders/confirmation/:id', component: OrderConfirmationComponent, canActivate: [authGuard] },
  { path: 'orders/:id', component: OrderDetailsComponent, canActivate: [authGuard] },

  { path: '**', redirectTo: '' }
];
