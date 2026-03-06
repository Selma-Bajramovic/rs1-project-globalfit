export interface FavoriteDto {
  id: number;
  productId: number;
  productName: string;
  productPrice: number;
  productImageUrl?: string;
  categoryName?: string;
  createdAtUtc: string;
}
