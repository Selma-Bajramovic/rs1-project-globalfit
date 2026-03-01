import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { AccountService } from '../services/account.service';
import { ToastService } from '../services/toast.service';

export const adminGuard: CanActivateFn = () => {
  const accountService = inject(AccountService);
  const toast = inject(ToastService);

  const roles = accountService.currentUser()?.roles || [];
  
  if (roles.includes('Admin') || roles.includes('Moderator')) {
    return true;
  } else {
    toast.error('You do not have permission to access this area.');
    return false;
  }
};