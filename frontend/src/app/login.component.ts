import { Component, ViewChild, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import { DxFormModule, DxFormComponent, DxTextBoxModule, DxButtonModule } from 'devextreme-angular';

import { AuthService } from './auth.service';
import { LoginFormType } from './shared/models';
import { strongPassword } from './shared/helpers';

@Component({
  standalone: true,
  selector: 'app-login',
  imports: [CommonModule, DxFormModule, DxTextBoxModule, DxButtonModule],
  template: `
    <div
      style="min-height:100vh;display:flex;align-items:center;justify-content:center;background:#f5f5f5;"
    >
      <div
        style="background:#fff;width:380px;max-width:90vw;padding:20px;border-radius:12px;box-shadow:0 6px 18px rgba(0,0,0,.08)"
      >
        <h2 style="margin:0 0 16px 0;">Sign in</h2>

        <dx-form #loginForm [formData]="model" [showValidationSummary]="true" [colCount]="1">
          <dxi-item
            dataField="email"
            editorType="dxTextBox"
            [isRequired]="true"
            [label]="{ text: 'Email' }"
            [editorOptions]="{ mode: 'email', placeholder: 'demo@demo.com' }"
            [validationRules]="[
              { type: 'required', message: 'Email is required' },
              { type: 'email', message: 'Enter a valid email' }
            ]"
          >
          </dxi-item>

          <dxi-item
            dataField="password"
            editorType="dxTextBox"
            [isRequired]="true"
            [label]="{ text: 'Password' }"
            [editorOptions]="{ mode: 'password', placeholder: '••••••' }"
            [validationRules]="[
              { type: 'required', message: 'Password is required' },
              {
                type: 'pattern',
                pattern: strongPasswordString,
                message: 'Min 6 chars incl. upper, lower, number, special'
              }
            ]"
          >
          </dxi-item>

          <!-- Render the template named "buttons" -->
          <dxi-item template="buttons"></dxi-item>

          <!-- The buttons template -->
          <div *dxTemplate="let _ of 'buttons'">
            <div style="display:flex;gap:8px;justify-content:flex-end;margin-top:8px">
              <dx-button text="Login" type="default" [disabled]="loading" (onClick)="submit()">
              </dx-button>
            </div>
          </div>
        </dx-form>
      </div>
    </div>
  `,
})
export class LoginComponent {
  @ViewChild('loginForm', { static: true }) form!: DxFormComponent;

  private auth = inject(AuthService);
  private router = inject(Router);

  loading = false;
  model: LoginFormType = { email: '', password: '' };

  // expose regex as string for dxForm pattern rule
  strongPasswordString = strongPassword.source;

  submit() {
    const result = this.form.instance.validate();
    if (!result.isValid || this.loading) return;

    this.loading = true;
    const { email, password } = this.model;

    this.auth.login(email, password).subscribe({
      next: () => this.router.navigate(['/grid']),
      error: () => {
        alert('Invalid credentials');
        this.loading = false;
      },
      complete: () => (this.loading = false),
    });
  }
}
