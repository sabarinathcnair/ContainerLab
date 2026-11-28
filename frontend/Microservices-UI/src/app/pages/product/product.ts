import { Component, ElementRef, OnInit, ViewChild, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { HeaderComponent } from '../../components/header/header';
import { CategoryResponse } from '../../models/category.model';
import { ProductRequest, ProductResponse } from '../../models/product.model';
import { CategoryService } from '../../services/category.service';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, HeaderComponent],
  templateUrl: './product.html',
})
export class ProductComponent implements OnInit {
  @ViewChild('addProductDialog') private addProductDialog?: ElementRef<HTMLDialogElement>;

  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);

  protected readonly products = signal<ProductResponse[]>([]);
  protected readonly categories = signal<CategoryResponse[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');
  protected readonly successMessage = signal('');
  protected readonly isSaving = signal(false);
  protected readonly dialogError = signal('');

  protected newProduct: ProductRequest = this.emptyProduct();

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  protected openAddDialog(): void {
    this.newProduct = this.emptyProduct();
    this.dialogError.set('');
    this.loadCategories();
    this.addProductDialog?.nativeElement.showModal();
  }

  protected closeAddDialog(): void {
    this.addProductDialog?.nativeElement.close();
  }

  protected submitProduct(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.dialogError.set('');

    this.productService.create(this.newProduct).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.successMessage.set('Product added successfully.');
        this.closeAddDialog();
        this.loadProducts();
      },
      error: (error: { error?: unknown }) => {
        this.isSaving.set(false);
        this.dialogError.set(
          typeof error.error === 'string' ? error.error : 'Unable to add product.'
        );
      },
    });
  }

  protected categoryName(categoryId: string): string {
    return this.categories().find((category) => category.id === categoryId)?.name ?? categoryId;
  }

  protected loadProducts(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.productService.getAll().subscribe({
      next: (products) => {
        this.products.set(products.filter((product) => product.isActive));
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load products.');
        this.isLoading.set(false);
      },
    });
  }

  private loadCategories(): void {
    this.categoryService.getActive().subscribe({
      next: (categories) => this.categories.set(categories),
      error: () => this.dialogError.set('Unable to load categories.'),
    });
  }

  private emptyProduct(): ProductRequest {
    return {
      name: '',
      description: null,
      price: 0,
      categoryId: '',
    };
  }
}
