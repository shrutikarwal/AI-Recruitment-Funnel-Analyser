import { Routes } from '@angular/router';

export const routes: Routes = [

  {
    path: '',
    pathMatch: 'full',
    loadComponent: () =>
      import('./auth/login/login.component').then(m => m.LoginComponent)
  },

  {
    path: '',
    loadComponent: () =>
      import('./dashboard-shell.component').then(m => m.DashboardShellComponent),
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./dashboard/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'jobs',
        loadComponent: () =>
          import('./jobs/jobs.component').then(m => m.JobsComponent)
      },
      {
        path: 'jobs/:id',
        loadComponent: () =>
          import('./jobDetails/jobDetails.component').then(m => m.JobDetailsComponent)
      },
      {
        path: 'predictions',
        loadComponent: () =>
          import('./predictions/predictions.component').then(m => m.PredictionsComponent)
      },
      {
        path: 'predictions/:id',
        loadComponent: () =>
          import('./predictionDetails/predictionDetails.component').then(m => m.PredictionDetailsComponent)
      }
    ]
  }
];