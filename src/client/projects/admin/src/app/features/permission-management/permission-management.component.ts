import { Component, inject, OnInit, signal } from '@angular/core';
import { MatCard } from '@angular/material/card';
import { MatIcon } from '@angular/material/icon';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { RoleService } from '../../core/services/role.service';
import { UserManagementService } from '../../core/services/user-management.service';
import { AccountService } from '@gofit/shared/services/account.service';
import { Role } from '@gofit/shared/models/role';
import { UserSummary } from '@gofit/shared/models/user-summary';
import { PermissionCatalog } from '@gofit/shared/constants/permissions';

@Component({
  selector: 'app-permission-management',
  standalone: true,
  imports: [
    MatCard,
    MatIcon,
    MatPaginator
  ],
  templateUrl: './permission-management.component.html',
  styleUrl: './permission-management.component.scss'
})
export class PermissionManagementComponent implements OnInit {
  private roleService = inject(RoleService);
  private userManagementService = inject(UserManagementService);
  accountService = inject(AccountService);

  roles = signal<Role[]>([]);
  users = signal<UserSummary[]>([]);
  usersTotal = signal(0);
  loading = signal(true);
  error = signal<string | null>(null);

  usersPageNumber = 1;
  usersPageSize = 10;
  readonly usersPageSizeOptions = [10, 25, 50];

  permissionCatalog = PermissionCatalog;
  categories = [...new Set(PermissionCatalog.map(p => p.category))];

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.roleService.getRoles().subscribe({
      next: roles => this.roles.set(roles),
      error: () => this.error.set('Could not load roles.')
    });

    this.loadUsers();
  }

  onUsersPage(event: PageEvent): void {
    this.usersPageNumber = event.pageIndex + 1;
    this.usersPageSize = event.pageSize;
    this.loadUsers();
  }

  roleGrants(roleName: string, permission: string): boolean {
    return this.roles().find(r => r.name === roleName)?.permissions.includes(permission) ?? false;
  }

  permissionsFor(category: string) {
    return this.permissionCatalog.filter(p => p.category === category);
  }

  private loadUsers(): void {
    this.userManagementService.getUsers({
      pageNumber: this.usersPageNumber,
      pageSize: this.usersPageSize
    }).subscribe({
      next: page => {
        this.users.set(page.items);
        this.usersTotal.set(page.total);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load users.');
        this.loading.set(false);
      }
    });
  }
}
