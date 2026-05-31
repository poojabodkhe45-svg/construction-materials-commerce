export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
export interface Category {
  id: string;
  name: string;
  slug: string;
  description?: string;
  imageUrl?: string;
}
export interface Product {
  id: string;
  name: string;
  slug: string;
  sku: string;
  category: string;
  price: number;
  gstRate: number;
  unit: string;
  stock: number;
  isFeatured: boolean;
  isTopSelling: boolean;
  isNewArrival: boolean;
  images: { id: string; url: string; altText?: string; isPrimary: boolean }[];
}
export interface CartItem {
  productId: string;
  productName: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}
export interface Cart {
  id: string;
  items: CartItem[];
  subTotal: number;
  gstAmount: number;
  total: number;
}
export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: {
    id: string;
    fullName: string;
    email: string;
    phoneNumber: string;
    roles: string[];
  };
}
export interface Order {
  id: string;
  orderNumber: string;
  status: string;
  total: number;
  createdDate: string;
  items: CartItem[];
}
