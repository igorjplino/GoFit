import { Component } from '@angular/core';
import { AppShellComponent } from '@gofit/shared/layout/app-shell/app-shell.component';
import { NavItem } from '@gofit/shared/layout/nav-item';
import { Permissions } from '@gofit/shared/constants/permissions';

@Component({
  selector: 'app-athlete-layout',
  standalone: true,
  imports: [AppShellComponent],
  templateUrl: './athlete-layout.component.html'
})
export class AthleteLayoutComponent {
  readonly navItems: NavItem[] = [
    { label: 'Home', icon: 'home', link: '/', exact: true },
    { label: 'Plans', icon: 'list_alt', link: '/workout-plans', permission: Permissions.Training.ViewWorkoutPlans },
    { label: 'History', icon: 'history', link: '/workout-history', permission: Permissions.Training.ViewWorkoutTracking },
    { label: 'Profile', icon: 'person', link: '/profile', permission: Permissions.Profile.View }
  ];
}
