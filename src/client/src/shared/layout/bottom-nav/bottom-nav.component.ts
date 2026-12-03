import { Component, input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { NavItem } from '../nav-item';

/** Fixed bottom tab bar shown below md. */
@Component({
  selector: 'app-bottom-nav',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, MatIconModule],
  templateUrl: './bottom-nav.component.html'
})
export class BottomNavComponent {
  /** Items already filtered to what the current user may see. */
  navItems = input<NavItem[]>([]);
}
