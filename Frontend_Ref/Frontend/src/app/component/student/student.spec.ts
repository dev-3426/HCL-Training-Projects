import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { Student } from './student';
import { StudentService } from '../../services/student';

describe('Student registration', () => {
  let component: Student;
  let fixture: ComponentFixture<Student>;
  let addStudentSpy: ReturnType<typeof vi.fn>;
  let navigateSpy: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    addStudentSpy = vi.fn();
    navigateSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [Student],
      providers: [
        { provide: StudentService, useValue: { addStudent: addStudentSpy } },
        { provide: Router, useValue: { navigate: navigateSpy } },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(Student);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('creates the registration component', () => {
    expect(component).toBeTruthy();
  });

  it('keeps the submit button disabled when the fields are empty', () => {
    const button: HTMLButtonElement = fixture.nativeElement.querySelector(
      'button[type="submit"]',
    );

    expect(button.disabled).toBe(true);
  });

  it('enables the submit button when all fields are filled', () => {
    component.studentName = 'Arun';
    component.studentAge = 22;
    component.studentEmail = 'arun@example.com';
    component.studentCourse = 'Angular';
    fixture.detectChanges();

    const button: HTMLButtonElement = fixture.nativeElement.querySelector(
      'button[type="submit"]',
    );

    expect(button.disabled).toBe(false);
  });

  it('saves the student and navigates to the student list on submit', () => {
    component.studentName = 'Arun';
    component.studentAge = 22;
    component.studentEmail = 'arun@example.com';
    component.studentCourse = 'Angular';
    fixture.detectChanges();

    const button: HTMLButtonElement = fixture.nativeElement.querySelector(
      'button[type="submit"]',
    );
    button.click();

    expect(addStudentSpy).toHaveBeenCalledWith({
      name: 'Arun',
      age: 22,
      email: 'arun@example.com',
      course: 'Angular',
    });
    expect(navigateSpy).toHaveBeenCalledWith(['/student-list']);
  });
});
