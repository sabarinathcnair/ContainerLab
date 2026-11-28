import { Component, ElementRef, OnInit, ViewChild, inject, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

import { HeaderComponent } from '../../components/header/header';
import { CategoryResponse, CreateCategoryRequest } from '../../models/category.model';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-category',
  standalone: true,
  imports: [FormsModule, HeaderComponent],
  templateUrl: './category.html',
})
export class CategoryComponent implements OnInit {
  @ViewChild('addCategoryDialog') private addCategoryDialog?: ElementRef<HTMLDialogElement>;

  private readonly categoryService = inject(CategoryService);

  protected readonly categories = signal<CategoryResponse[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');
  protected readonly successMessage = signal('');
  protected readonly isSaving = signal(false);
  protected readonly dialogError = signal('');

  protected newCategory: CreateCategoryRequest = this.emptyCategory();

  ngOnInit(): void {
    this.loadCategories();
  }

  protected openAddDialog(): void {
    this.newCategory = this.emptyCategory();
    this.dialogError.set('');
    this.addCategoryDialog?.nativeElement.showModal();
  }

  protected closeAddDialog(): void {
    this.addCategoryDialog?.nativeElement.close();
  }

  protected loadCategories(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.categoryService.getActive().subscribe({
      next: (categories) => {
        this.categories.set(categories);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load categories.');
        this.isLoading.set(false);
      },
    });
  }

  protected submitCategory(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.dialogError.set('');

    this.categoryService.create(this.newCategory).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.successMessage.set('Category added successfully.');
        this.closeAddDialog();
        this.loadCategories();
      },
      error: (error: { error?: unknown }) => {
        this.isSaving.set(false);
        this.dialogError.set(
          typeof error.error === 'string' ? error.error : 'Unable to add category.'
        );
      },
    });
  }

  private emptyCategory(): CreateCategoryRequest {
    return {
      name: '',
      description: null,
    };
  }
}
