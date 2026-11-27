import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes)],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render the dashboard shell', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/dashboard');
    await fixture.whenStable();
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('app-sidebar')).toBeTruthy();
    expect(compiled.querySelector('app-sidebar.offcanvas-lg')).toBeTruthy();
    expect(compiled.querySelector('app-navigation-bar')).toBeTruthy();
    expect(compiled.querySelector('app-navigation-bar .navbar')).toBeTruthy();
    expect(compiled.querySelector('app-dashboard app-header .breadcrumb-item.active')?.textContent).toContain('Dashboard');
    expect(compiled.querySelector('app-dashboard .card')).toBeTruthy();
    expect(compiled.querySelectorAll('app-sidebar nav a').length).toBe(2);
  });

  it('should render Product on its own route', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/product');
    await fixture.whenStable();
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('app-product app-header .breadcrumb-item.active')?.textContent).toContain('Product');
    expect(compiled.querySelectorAll('app-product tbody tr').length).toBe(6);
    expect(compiled.querySelectorAll('app-product thead th').length).toBe(4);
  });
});
