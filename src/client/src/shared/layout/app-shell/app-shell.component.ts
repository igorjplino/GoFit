import { Component, computed, inject, input, viewChild } from '@angular/core';
import { NgTemplateOutlet } from '@angular/common';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRouteSnapshot, NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter, map } from 'rxjs';
import { MatSidenav, MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { AccountService } from '@gofit/shared/services/account.service';
import { AppHeaderComponent } from '../app-header/app-header.component';
import { BottomNavComponent } from '../bottom-nav/bottom-nav.component';
import { NavItem } from '../nav-item';

/**
 * Layout shared by both apps: header, page container and the phone navigation.
 * 'bottom' shows a tab bar below md (hidden on routes with data.hideBottomNav);
 * 'drawer' adds a ☰ button that opens a side drawer below md.
 */
@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [
    NgTemplateOutlet, RouterOutlet, RouterLink, RouterLinkActive,
    MatSidenavModule, MatListModule, MatIconModule, MatDividerModule,
    AppHeaderComponent, BottomNavComponent
  ],
  templateUrl: './app-shell.component.html'
})
export class AppShellComponent {
  navItems = input<NavItem[]>([]);
  mobileNav = input<'bottom' | 'drawer'>('bottom');
  showRegister = input(false);

  accountService = inject(AccountService);
  private router = inject(Router);

  private drawer = viewChild<MatSidenav>('drawer');

  visibleItems = computed(() => {
    if (!this.accountService.currentUser()) return [];
    return this.navItems().filter(item => !item.permission || this.accountService.hasPermission(item.permission));
  });

  private hideBottomNav = toSignal(
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd),
      map(() => this.routeHidesBottomNav())
    ),
    { initialValue: this.routeHidesBottomNav() }
  );

  showBottomNav = computed(() =>
    this.mobileNav() === 'bottom' && this.visibleItems().length > 0 && !this.hideBottomNav());

  constructor() {
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd),
      takeUntilDestroyed()
    ).subscribe(() => this.drawer()?.close());
  }

  openDrawer() {
    this.drawer()?.open();
  }

  logout() {
    this.drawer()?.close();
    this.accountService.logout().subscribe({
      next: () => this.router.navigateByUrl('/')
    });
  }

  private routeHidesBottomNav(): boolean {
    let route: ActivatedRouteSnapshot | null = this.router.routerState.snapshot.root;
    while (route) {
      if (route.data['hideBottomNav']) return true;
      route = route.firstChild;
    }
    return false;
  }
}
