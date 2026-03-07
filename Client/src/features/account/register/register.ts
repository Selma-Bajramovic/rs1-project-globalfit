import { Component, inject, signal, AfterViewChecked } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators, AsyncValidatorFn } from '@angular/forms';
import { Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, first, map, of, switchMap } from 'rxjs';
import { RegisterDto } from '../../../models/user.dto';
import { AccountService } from '../../../core/services/account.service';
import { TextInput } from '../../../shared/text-input/text-input';

declare const grecaptcha: any;

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, TextInput],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register implements AfterViewChecked {
  private accountService = inject(AccountService);
  private router = inject(Router);
  private fb = inject(FormBuilder);

  protected credentialsForm: FormGroup;
  protected profileForm: FormGroup;
  protected currentStep = signal(1);
  protected validationErrors = signal<string[]>([]);
  protected captchaVerified = signal(false);
  private captchaRendered = false;

  constructor() {
    this.credentialsForm = this.fb.group({
      email: ['', [Validators.required, Validators.email], [this.emailNotTakenValidator()]],
      displayName: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(4), Validators.maxLength(8)]],
      confirmPassword: ['', [Validators.required, this.matchValues('password')]]
    });

    this.profileForm = this.fb.group({
      gender: ['male', Validators.required],
      dateOfBirth: ['', Validators.required],
      city: ['', Validators.required],
      country: ['', Validators.required],
    });

    this.credentialsForm.controls['password'].valueChanges.subscribe(() => {
      this.credentialsForm.controls['confirmPassword'].updateValueAndValidity();
    });

    (window as any)['onCaptchaSuccess'] = () => {
      this.captchaVerified.set(true);
    };

    (window as any)['onCaptchaExpired'] = () => {
      this.captchaVerified.set(false);
    };
  }

  ngAfterViewChecked(): void {
    if (this.currentStep() === 2 && !this.captchaRendered) {
      const el = document.querySelector('.g-recaptcha');
      if (el && (window as any)['grecaptcha']?.render) {
        try {
          (window as any)['grecaptcha'].render(el, {
            sitekey: '6LeLDoMsAAAAAPqG-BfwP1WykwFoIWJ2c3XVFKjb',
            callback: (window as any)['onCaptchaSuccess'],
            'expired-callback': (window as any)['onCaptchaExpired']
          });
          this.captchaRendered = true;
        } catch (e) {
          this.captchaRendered = true;
        }
      }
    }

    if (this.currentStep() === 1) {
      this.captchaRendered = false;
    }
  }

  matchValues(matchTo: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const parent = control.parent;
      if (!parent) return null;
      const matchValue = parent.get(matchTo)?.value;
      return control.value === matchValue ? null : { passwordMismatch: true };
    };
  }

  emailNotTakenValidator(): AsyncValidatorFn {
    return (control: AbstractControl) => {
      const email = control.value?.trim();
      if (!email) return of(null);
      return of(email).pipe(
        debounceTime(400),
        distinctUntilChanged(),
        switchMap(value =>
          this.accountService.emailExists(value).pipe(
            map(exists => (exists ? { emailTaken: true } : null)),
            first()
          )
        )
      );
    };
  }

  nextStep(): void {
    if (this.credentialsForm.valid) {
      this.currentStep.update(prevStep => prevStep + 1);
    }
  }

  prevStep(): void {
    this.captchaVerified.set(false);
    this.currentStep.update(prevStep => prevStep - 1);
  }

  register(): void {
    if (this.profileForm.valid && this.credentialsForm.valid && this.captchaVerified()) {
      const formData: RegisterDto = {
        ...this.credentialsForm.value,
        ...this.profileForm.value
      };

      this.accountService.register(formData).subscribe({
        next: () => {
          this.router.navigateByUrl('/dashboard');
        },
        error: error => {
          console.error('Registration error:', error);
          this.validationErrors.set(error);
        }
      });
    }
  }

  cancel(): void {
    this.router.navigateByUrl('/');
  }
}
