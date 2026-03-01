import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AccountService } from '../../../core/services/account.service';
import { TextInput } from '../../../shared/text-input/text-input';
import { LoginDto } from '../../../models/user.dto';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, TextInput],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private accountService = inject(AccountService);
  private router = inject(Router);
  private fb = inject(FormBuilder);

  protected loginForm: FormGroup;
  protected validationErrors = signal<string[]>([]);

  constructor() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required]],
    });
  }

  login(): void {
    if (this.loginForm.valid) {
      const formData: LoginDto = this.loginForm.value;

      this.accountService.login(formData).subscribe({
        next: () => {
          this.router.navigateByUrl('/dashboard');
        },
        error: error => {
          console.error('Login error:', error);
          this.validationErrors.set(error);
        }
      });
    }
  }

  cancel(): void {
    this.router.navigateByUrl('/');
  }
}