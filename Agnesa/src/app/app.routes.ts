import { Routes } from '@angular/router';
import { LayoutComponent } from './layout/components/layout/layout.component';
import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';
import { requireAuthGuard } from './guards/require-auth-guard';

export const routes: Routes = [
  {
    path: 'admin',
    canActivate: [adminGuard],
    loadComponent: () => import('./admin/layout/admin-layout.component').then(m => m.AdminLayoutComponent),
    children: [
      { path: '', redirectTo: 'books', pathMatch: 'full' },
      { path: 'books', loadComponent: () => import('./admin/pages/books/admin-books.component').then(m => m.AdminBooksComponent) },
      { path: 'books/add-book', loadComponent: () => import('./admin/pages/books/add-book/add-book.component').then(m => m.AddBookComponent) },
      { path: 'books/edit-book/:id', loadComponent: () => import('./admin/pages/books/edit-book/edit-book.component').then(m => m.EditBookComponent) },
      { path: 'authors', loadComponent: () => import('./admin/pages/authors/admin-authors.component').then(m => m.AdminAuthorsComponent) },
      { path: 'authors/add-author', loadComponent: () => import('./admin/pages/authors/add-author/add-author.component').then(m => m.AddAuthorComponent) },
      { path: 'authors/edit-author/:id', loadComponent: () => import('./admin/pages/authors/edit-author/edit-author.component').then(m => m.EditAuthorComponent) },
      { path: 'publishers', loadComponent: () => import('./admin/pages/publishers/admin-publishers.component').then(m => m.AdminPublishersComponent) },
      { path: 'publishers/add-publisher', loadComponent: () => import('./admin/pages/publishers/add-publisher/add-publisher.component').then(m => m.AddPublisherComponent) },
      { path: 'publishers/edit-publisher/:id', loadComponent: () => import('./admin/pages/publishers/edit-publisher/edit-publisher.component').then(m => m.EditPublisherComponent) },
      { path: 'categories', loadComponent: () => import('./admin/pages/categories/admin-categories.component').then(m => m.AdminCategoriesComponent) },
      { path: 'categories/add-category', loadComponent: () => import('./admin/pages/categories/add-category/add-category.component').then(m => m.AddCategoryComponent) },
      { path: 'categories/edit-category/:id', loadComponent: () => import('./admin/pages/categories/edit-category/edit-category.component').then(m => m.EditCategoryComponent) },
      { path: 'discounts', loadComponent: () => import('./admin/pages/discounts/admin-discounts.component').then(m => m.AdminDiscountsComponent) },
      { path: 'discounts/add-discount', loadComponent: () => import('./admin/pages/discounts/add-discount/add-discount.component').then(m => m.AddDiscountComponent) },
      { path: 'discounts/edit-discount/:id', loadComponent: () => import('./admin/pages/discounts/edit-discount/edit-discount.component').then(m => m.EditDiscountComponent) },
      { path: 'orders', loadComponent: () => import('./admin/pages/orders/admin-orders.component').then(m => m.AdminOrdersComponent) },
      { path: 'orders/edit-order/:id', loadComponent: () => import('./admin/pages/orders/edit-order/edit-order.component').then(m => m.EditOrderComponent) },
      { path: 'users', loadComponent: () => import('./admin/pages/users/admin-users.component').then(m => m.AdminUsersComponent) },
      { path: 'audit-log', loadComponent: () => import('./admin/pages/audit-log/admin-audit-log.component').then(m => m.AdminAuditLogComponent) },
      { path: '**', redirectTo: 'books' },
    ]
  },
  {
    path: '',
    component: LayoutComponent,
    children: [
      { path: '', redirectTo: 'home', pathMatch: 'full' },
      {
        path: 'home',
        loadComponent: () => import('./pages/home/home.component').then(m => m.HomeComponent)
      },
      {
        path: 'books',
        loadComponent: () => import('./pages/books/books.component').then(m => m.BooksComponent)
      },
      {
        path: 'books/:id',
        loadComponent: () => import('./pages/book-detail/book-detail.component').then(m => m.BookDetailComponent)
      },
      {
        path: 'authors',
        loadComponent: () => import('./pages/authors/authors.component').then(m => m.AuthorsComponent)
      },
      {
        path: 'authors/:id',
        loadComponent: () => import('./pages/author-detail/author-detail.component').then(m => m.AuthorDetailComponent)
      },
      {
        path: 'contact',
        loadComponent: () => import('./pages/contact/contact.component').then(m => m.ContactComponent)
      },
      {
        path: 'author',
        loadComponent: () => import('./pages/about/about.component').then(m => m.AboutComponent)
      },
      {
        path: 'cart',
        canActivate: [requireAuthGuard],
        loadComponent: () => import('./pages/cart/cart.component').then(m => m.CartComponent)
      },
      {
        path: 'profile',
        canActivate: [requireAuthGuard],
        loadComponent: () => import('./pages/profile/profile.component').then(m => m.ProfileComponent)
      },
      {
        path: 'login',
        canActivate: [authGuard],
        loadComponent: () => import('./pages/auth/login/login.component').then(m => m.LoginComponent)
      },
      {
        path: 'register',
        canActivate: [authGuard],
        loadComponent: () => import('./pages/auth/register/register.component').then(m => m.RegisterComponent)
      }
    ]
  },
  { path: '**', redirectTo: 'home' }
];
