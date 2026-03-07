import { Routes } from '@angular/router';
import { authGuard } from '../core/guards/auth-guard';
import { adminGuard } from '../core/guards/admin-guard';
import { guestGuard } from '../core/guards/guest-guard';
import { NotFound } from '../shared/errors/not-found/not-found';
import { ServerError } from '../shared/errors/server-error/server-error';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('../features/home/home').then((m) => m.Home),
  },
  {
    path: 'membership',
    loadComponent: () =>
      import('../features/membership/membership').then((m) => m.MembershipComponent),
  },
  {
    path: 'shop',
    loadComponent: () =>
      import('../features/shop/shop/shop').then((m) => m.Shop),
  },
  {
    path: 'shop/:id',
    loadComponent: () =>
      import('../features/shop/product-detail/product-detail').then((m) => m.ProductDetail),
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('../features/account/register/register').then((m) => m.Register),
  },
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('../features/account/login/login').then((m) => m.Login),
  },
  {
    path: '',
    runGuardsAndResolvers: 'always',
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('../features/dashboard/dashboard').then((m) => m.Dashboard),
      },
      {
        path: 'training',
        loadComponent: () =>
          import('../features/training/training').then((m) => m.Training),
      },
      {
        path: 'my-reservations',
        loadComponent: () =>
          import('../features/reservations/my-reservations/my-reservations').then(
            (m) => m.MyReservations
          ),
      },
      {
        path: 'cart',
        loadComponent: () =>
          import('../features/shop/cart/cart').then((m) => m.Cart),
      },
      {
        path: 'checkout',
        loadComponent: () =>
          import('../features/shop/checkout/checkout').then((m) => m.Checkout),
      },
      {
        path: 'favorites',
        loadComponent: () =>
          import('../features/shop/favorites/favorites').then((m) => m.Favorites),
      },
      {
        path: 'my-orders',
        loadComponent: () =>
          import('../features/orders//my-orders/my-orders').then((m) => m.MyOrders),
      },
    ],
  },
  {
    path: 'admin',
    canActivate: [adminGuard],
    loadComponent: () =>
      import('../features/admin/admin').then((m) => m.Admin),
  },
  {
    path: 'admin/products',
    canActivate: [adminGuard],
    loadComponent: () =>
      import('../features/shop/admin/admin-products').then((m) => m.AdminProducts),
  },
  {
    path: 'admin/orders',
    canActivate: [adminGuard],
    loadComponent: () =>
      import('../features/orders/admin-orders/admin-orders').then((m) => m.AdminOrders),
  },
  { path: 'server-error', component: ServerError },
  { path: '**', component: NotFound },
];
