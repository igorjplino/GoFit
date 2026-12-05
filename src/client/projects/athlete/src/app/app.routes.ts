import { Routes } from '@angular/router';
import { AthleteHomeComponent } from './features/home/athlete-home.component';
import { NotFoundComponent } from '@gofit/shared/components/not-found/not-found.component';
import { ForbiddenComponent } from '@gofit/shared/components/forbidden/forbidden.component';
import { AthleteLayoutComponent } from './layout/athlete-layout/athlete-layout.component';
import { permissionGuard } from '@gofit/shared/guards/permission.guard';
import { guestGuard } from '@gofit/shared/guards/guest.guard';
import { noActiveWorkoutGuard } from './core/guards/no-active-workout.guard';
import { Permissions } from '@gofit/shared/constants/permissions';
import { WorkoutPlanListComponent } from './features/workout-plan-list/workout-plan-list.component';
import { WorkoutPlanCreateComponent } from './features/workout-plan-create/workout-plan-create.component';
import { WorkoutPlanEditComponent } from './features/workout-plan-edit/workout-plan-edit.component';
import { WorkoutEditComponent } from './features/workout-edit/workout-edit.component';
import { ActiveWorkoutComponent } from './features/active-workout/active-workout.component';
import { WorkoutHistoryComponent } from './features/workout-history/workout-history.component';
import { WorkoutHistoryDetailsComponent } from './features/workout-history-details/workout-history-details.component';
import { ProfileComponent } from './features/profile/profile.component';
import { PersonalInformationComponent } from './features/profile/personal-information/personal-information.component';
import { AccountSecurityComponent } from './features/profile/account-security/account-security.component';

export const routes: Routes = [
    {
        path: '',
        component: AthleteLayoutComponent,
        children: [
            { path: '', component: AthleteHomeComponent },
            { path: 'workout-plans', component: WorkoutPlanListComponent, canActivate: [permissionGuard(Permissions.Training.ViewWorkoutPlans)] },
            { path: 'workout-plans/create', component: WorkoutPlanCreateComponent, canActivate: [permissionGuard(Permissions.Training.CreateWorkoutPlans), noActiveWorkoutGuard] },
            { path: 'workout-plans/:id/edit', component: WorkoutPlanEditComponent, canActivate: [permissionGuard(Permissions.Training.EditWorkoutPlans), noActiveWorkoutGuard] },
            // Lazy: the day carousel's drag-and-drop reorder (CDK) would otherwise push the initial bundle over budget.
            { path: 'workout-plans/:id', loadComponent: () => import('./features/workout-plan-details/workout-plan-details.component').then(m => m.WorkoutPlanDetailsComponent), canActivate: [permissionGuard(Permissions.Training.ViewWorkoutPlans)] },
            { path: 'workouts/:id', component: WorkoutEditComponent, canActivate: [permissionGuard(Permissions.Training.EditWorkouts), noActiveWorkoutGuard] },
            { path: 'active-workout/:id', component: ActiveWorkoutComponent, canActivate: [permissionGuard(Permissions.Training.ViewWorkoutTracking)], data: { hideBottomNav: true } },
            { path: 'workout-history', component: WorkoutHistoryComponent, canActivate: [permissionGuard(Permissions.Training.ViewWorkoutTracking)] },
            { path: 'workout-history/:id', component: WorkoutHistoryDetailsComponent, canActivate: [permissionGuard(Permissions.Training.ViewWorkoutTracking)] },
            {
                path: 'profile',
                component: ProfileComponent,
                canActivate: [permissionGuard(Permissions.Profile.View)],
                children: [
                    { path: '', pathMatch: 'full', redirectTo: 'personal-information' },
                    { path: 'personal-information', component: PersonalInformationComponent },
                    { path: 'account-security', component: AccountSecurityComponent }
                ]
            },
            { path: 'account', canActivate: [guestGuard], loadChildren: () => import('./features/account/routes').then(r => r.accountRoutes) }
        ]
    },
    { path: 'forbidden', component: ForbiddenComponent },
    { path: 'not-found', component: NotFoundComponent },
    { path: '**', redirectTo: 'not-found', pathMatch: 'full' }
];
