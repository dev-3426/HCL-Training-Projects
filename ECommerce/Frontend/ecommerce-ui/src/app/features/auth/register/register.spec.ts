import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { Register } from './register';
import { AuthService } from '../../../services/auth.service';

describe('Register Component', () => {
  let component: Register;
  let fixture: ComponentFixture<Register>;
  let authServiceMock: { register: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    authServiceMock = {
      register: vi.fn().mockReturnValue(of({ token: 'jwt', role: 'Customer' }))
    };

    await TestBed.configureTestingModule({
      imports: [Register],
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        provideRouter([])
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Register);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should validate required fields, password strength, and password match', () => {
    expect(component.registerForm.invalid).toBe(true);

    component.registerForm.setValue({
      name: 'J',
      email: 'bad-email',
      password: 'weak',
      confirmPassword: 'different'
    });

    expect(component.registerForm.get('name')?.hasError('minlength')).toBe(true);
    expect(component.registerForm.get('email')?.hasError('email')).toBe(true);
    expect(component.registerForm.get('password')?.hasError('minlength')).toBe(true);
    expect(component.registerForm.hasError('passwordMismatch')).toBe(true);
  });

  it('should call AuthService.register when form is valid', () => {
    component.registerForm.setValue({
      name: 'Jane Doe',
      email: 'jane@example.com',
      password: 'Password123',
      confirmPassword: 'Password123'
    });

    expect(component.registerForm.valid).toBe(true);
    component.onSubmit();

    expect(authServiceMock.register).toHaveBeenCalledWith({
      name: 'Jane Doe',
      email: 'jane@example.com',
      password: 'Password123'
    });
  });
});
