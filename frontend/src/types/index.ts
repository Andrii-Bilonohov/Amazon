export interface Subcategory {
  id: string;
  name: string;
  slug: string;
  tag?: 'ХІТ' | 'NEW' | 'SALE';
}

export interface Category {
  id: string;
  name: string;
  slug: string;
  icon: string;
  count: number;
  description: string;
  subcategories: Subcategory[];
}

export interface Product {
  id: string;
  title: string;
  slug: string;
  category: string;
  categorySlug: string;
  subcategorySlug?: string;
  price: number;
  oldPrice?: number;
  rating: number;
  reviewsCount: number;
  stock: number;
  isNew?: boolean;
  isHit?: boolean;
  image: string;
  images: string[];
  description: string;
  specs: Record<string, string>;
  seller: {
    name: string;
    rating: number;
  };
}

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface UserProfile {
  id: string;
  fullName: string;
  email: string;
  phone: string;
  city: string;
  deliveryAddress: string;
  memberTier: string;
}

export interface CheckoutDetails {
  fullName: string;
  phone: string;
  email: string;
  city: string;
  deliveryMethod: 'nova-poshta' | 'ukrposhta' | 'courier';
  deliveryAddress: string;
  paymentMethod: 'card' | 'cash-on-delivery';
}

export interface Order {
  id: string;
  date: string;
  status: 'processing' | 'shipped' | 'delivered';
  items: CartItem[];
  total: number;
  deliveryInfo: CheckoutDetails;
}

export type SortOption = 'popular' | 'price-asc' | 'price-desc' | 'rating';
