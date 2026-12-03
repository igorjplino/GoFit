import { Component } from '@angular/core';
import { AppShellComponent } from '@gofit/shared/layout/app-shell/app-shell.component';
import { NavItem } from '@gofit/shared/layout/nav-item';
import { Permissions } from '@gofit/shared/constants/permissions';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [AppShellComponent],
  templateUrl: './admin-layout.component.html'
})
export class AdminLayoutComponent {
  readonly navItems: NavItem[] = [
    { label: 'Home', icon: 'home', link: '/', exact: true },
    { label: 'Exercises', icon: 'fitness_center', link: '/exercise', permission: Permissions.Exercises.View },
    { label: 'Permissions', icon: 'admin_panel_settings', link: '/permissions', permission: Permissions.RoleManagement.View }
  ];
}
