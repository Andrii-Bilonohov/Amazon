import { CATEGORIES, MOCK_PRODUCTS } from '../data/mockProducts';
import { Category, Product, UserProfile } from '../types';

/**
 * Шар API-інтеграції ToyVo.
 * Замініть реалізацію методів на реальні fetch/axios запити до вашого backend API,
 * не змінюючи сигнатури функцій — компоненти UI продовжать працювати без змін.
 */
export const toyvoApi = {
  async getProducts(): Promise<Product[]> {
    return Promise.resolve(MOCK_PRODUCTS);
  },

  async getProductBySlug(slug: string): Promise<Product | undefined> {
    return Promise.resolve(MOCK_PRODUCTS.find((p) => p.slug === slug));
  },

  async getCategories(): Promise<Category[]> {
    return Promise.resolve(CATEGORIES);
  },

  async login(email: string, _password: string): Promise<UserProfile> {
    return Promise.resolve({
      id: 'usr-101',
      fullName: 'Олександр Коваленко',
      email,
      phone: '+380 67 555 24 18',
      city: 'Київ',
      deliveryAddress: 'Відділення Нової Пошти №14, вул. Велика Васильківська, 72',
      memberTier: 'ToyVo Club Gold',
    });
  },

  async register(payload: {
    fullName: string;
    email: string;
    phone: string;
    city: string;
  }): Promise<UserProfile> {
    return Promise.resolve({
      id: `usr-${Date.now()}`,
      fullName: payload.fullName,
      email: payload.email,
      phone: payload.phone,
      city: payload.city || 'Київ',
      deliveryAddress: 'Вкажіть відділення або адресу доставки у профілі',
      memberTier: 'ToyVo Club Member',
    });
  },
};
