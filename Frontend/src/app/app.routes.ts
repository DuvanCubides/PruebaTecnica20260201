import { Routes } from '@angular/router';
import { Login } from './components/login/login';
import { Register } from './components/register/register';
import { Subjects } from './components/subjects/subjects';
import { Teachers } from './components/teachers/teachers';
import { Classroom } from './components/classroom/classroom';
import { PrivateLayout } from './components/private-layout/private-layout';
import { authGuard } from './guards/auth-guard';
import { Class } from './components/class/class';
import { Home } from './components/home/home';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },

  {
    path: '',
    component: PrivateLayout,
    canActivate: [authGuard],
    children: [
      { path: 'materias', component: Subjects },
      { path: 'profesores', component: Teachers },
      { path: 'clase', component: Class },
      { path: 'salon', component: Classroom },
      { path: 'home', component: Home },
    ],
  },

  { path: '**', redirectTo: 'login' },
];
