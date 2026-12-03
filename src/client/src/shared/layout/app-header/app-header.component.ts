import { Component, inject, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatProgressBar } from '@angular/material/progress-bar';
import { AccountService } from '@gofit/shared/services/account.service';
import { BusyService } from '@gofit/shared/services/busy.service';
import { NavItem } from '../nav-item';

@Component({
  selector: 'app-shell-header',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, MatButtonModule, MatIconModule, MatMenuModule, MatProgressBar],
  templateUrl: './app-header.component.html'
})
export class AppHeaderComponent {
  /** Items already filtered to what the current user may see. */
  navItems = input<NavItem[]>([]);
  showRegister = input(false);
  /** Show the ☰ button below md, for apps that use a drawer on phones. */
  showMenuButton = input(false);

  menuClick = output<void>();
  logoutClick = output<void>();

  accountService = inject(AccountService);
  busyService = inject(BusyService);
}
