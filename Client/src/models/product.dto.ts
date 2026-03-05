export interface ProductDto {
  id: number;
  name: string;
  description?: string;
  price: number;
  stock: number;
  isAvailable: boolean;
  imageUrl?: string;
  categoryId: number;
  categoryName?: string;
  createdAtUtc: string;
}

export interface CreateProductDto {
  name: string;
  description?: string;
  price: number;
  stock: number;
  isAvailable: boolean;
  imageUrl?: string;
  categoryId: number;
}

export interface UpdateProductDto {
  name: string;
  description?: string;
  price: number;
  stock: number;
  isAvailable: boolean;
  imageUrl?: string;
  categoryId: number;
}

export interface ProductParams {
  pageNumber: number;
  pageSize: number;
  name?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  isAvailable?: boolean;
  sortBy?: string;
}
