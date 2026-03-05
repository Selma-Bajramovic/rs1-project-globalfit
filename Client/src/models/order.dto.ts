export interface OrderItemDto {
  id: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  subtotal: number;
}

export interface OrderDto {
  id: number;
  fullName: string;
  address: string;
  city: string;
  phone: string;
  deliveryNote?: string;
  totalAmount: number;
  deliveryFee: number;
  status: string;
  createdAtUtc: string;
  items: OrderItemDto[];
}

export interface CreateOrderItemDto {
  productId: number;
  quantity: number;
}

export interface CreateOrderDto {
  fullName: string;
  address: string;
  city: string;
  phone: string;
  deliveryNote?: string;
  items: CreateOrderItemDto[];
}
