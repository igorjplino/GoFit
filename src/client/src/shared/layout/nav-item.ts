/** One entry of an app's main navigation, shown in the header, the bottom bar or the drawer. */
export interface NavItem {
    label: string;
    icon: string;
    link: string;
    /** When set, the item is shown only to users with this permission. */
    permission?: string;
    /** Match the route exactly when marking the item active (use for '/'). */
    exact?: boolean;
}
