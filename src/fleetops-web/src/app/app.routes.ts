import { Routes } from '@angular/router';
import { MainLayout } from './layouts/main-layout/main-layout';
import { Overview } from './features/overview/pages/overview/overview';
import { Orders } from './features/orders/pages/orders/orders';

export const routes: Routes = [
  {
    path: '',
    component: MainLayout,
    children: [
      {
        path: '',
        redirectTo: 'overview',
        pathMatch: 'full',
      },
      {
        path: 'overview',
        component: Overview,
        title: 'overview',
      },
      {
        path: 'orders',
        component: Orders,
        title: 'orders',
      },
    ],
  },
];
