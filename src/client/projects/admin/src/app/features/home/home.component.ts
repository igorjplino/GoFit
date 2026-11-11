import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButton } from '@angular/material/button';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatIcon } from '@angular/material/icon';
import { AccountService } from '@gofit/shared/services/account.service';
import { Permissions } from '@gofit/shared/constants/permissions';

type Shortcut = {
  title: string;
  description: string;
  icon: string;
  link: string;
  permission: string;
};

const SHORTCUTS: Shortcut[] = [
  {
    title: 'Exercises',
    description: 'Browse, edit and delete the exercise catalog.',
    icon: 'fitness_center',
    link: '/exercise',
    permission: Permissions.Exercises.View
  },
  {
    title: 'Create exercise',
    description: 'Add a new exercise to the catalog.',
    icon: 'add_circle',
    link: '/exercise/create',
    permission: Permissions.Exercises.Create
  },
  {
    title: 'Users & permissions',
    description: 'See each user\'s role and what each role can do.',
    icon: 'admin_panel_settings',
    link: '/permissions',
    permission: Permissions.RoleManagement.View
  }
];

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, MatButton, MatCard, MatCardContent, MatIcon],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent {
  accountService = inject(AccountService);

  // Only the shortcuts this admin can actually open.
  shortcuts = computed(() =>
    this.accountService.currentUser()
      ? SHORTCUTS.filter(s => this.accountService.hasPermission(s.permission))
      : []
  );
}
