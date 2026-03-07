import { Directive, effect, inject, Input, TemplateRef, ViewContainerRef } from '@angular/core';
import { AccountService } from '../../core/services/account.service';

@Directive({
  selector: '[appHasRole]',
  standalone: true
})
export class HasRole {
  @Input() set appHasRole(roles: string[]) {
    this.requiredRoles = roles;
    this.updateView();
  }

  private requiredRoles: string[] = [];
  private hasView = false;

  private accountService = inject(AccountService);
  private viewContainerRef = inject(ViewContainerRef);
  private templateRef = inject(TemplateRef);

  constructor() {
    effect(() => {
      this.accountService.currentUser();
      this.updateView();
    });
  }

  private updateView(): void {
    const user = this.accountService.currentUser();
    const hasRole = user?.roles.some(r => this.requiredRoles.includes(r)) ?? false;

    if (hasRole && !this.hasView) {
      this.viewContainerRef.createEmbeddedView(this.templateRef);
      this.hasView = true;
    } else if (!hasRole && this.hasView) {
      this.viewContainerRef.clear();
      this.hasView = false;
    }
  }
}
