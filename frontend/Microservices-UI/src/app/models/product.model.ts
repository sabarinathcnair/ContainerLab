export interface ProductRequest {
  name: string;
  description: string | null;
  price: number;
  categoryId: string;
}

export interface ProductResponse {
  id: string;
  name: string;
  description: string | null;
  price: number;
  categoryId: string;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}
