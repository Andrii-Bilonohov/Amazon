import React, { createContext, useContext, useEffect, useState } from 'react';
import { CartItem, CheckoutDetails, Order, Product, UserProfile } from '../types';
import { toyvoApi } from '../services/api';

interface StoreContextType {
  cart: CartItem[];
  favorites: string[];
  orders: Order[];
  user: UserProfile | null;
  authModalOpen: boolean;
  authModalTab: 'login' | 'register';
  searchQuery: string;
  selectedCategory: string;
  selectedSubcategory: string;
  setSearchQuery: (q: string) => void;
  setSelectedCategory: (slug: string, subSlug?: string) => void;
  setSelectedSubcategory: (subSlug: string) => void;
  openAuthModal: (tab?: 'login' | 'register') => void;
  closeAuthModal: () => void;
  loginUser: (email: string, password: string) => Promise<void>;
  registerUser: (data: {
    fullName: string;
    email: string;
    phone: string;
    city: string;
  }) => Promise<void>;
  logoutUser: () => void;
  updateUserProfile: (data: Partial<UserProfile>) => void;
  addToCart: (product: Product, quantity?: number) => void;
  removeFromCart: (productId: string) => void;
  updateQuantity: (productId: string, quantity: number) => void;
  clearCart: () => void;
  toggleFavorite: (productId: string) => void;
  placeOrder: (details: CheckoutDetails) => Order | null;
  cartCount: number;
  cartTotal: number;
}

const StoreContext = createContext<StoreContextType | undefined>(undefined);

const STORAGE_KEYS = {
  CART: 'toyvo_cart_v3',
  FAVORITES: 'toyvo_favorites_v3',
  ORDERS: 'toyvo_orders_v3',
  USER: 'toyvo_user_v3',
};

export const StoreProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [cart, setCart] = useState<CartItem[]>(() => {
    try {
      const saved = localStorage.getItem(STORAGE_KEYS.CART);
      return saved ? JSON.parse(saved) : [];
    } catch {
      return [];
    }
  });

  const [favorites, setFavorites] = useState<string[]>(() => {
    try {
      const saved = localStorage.getItem(STORAGE_KEYS.FAVORITES);
      return saved ? JSON.parse(saved) : [];
    } catch {
      return [];
    }
  });

  const [orders, setOrders] = useState<Order[]>(() => {
    try {
      const saved = localStorage.getItem(STORAGE_KEYS.ORDERS);
      return saved ? JSON.parse(saved) : [];
    } catch {
      return [];
    }
  });

  const [user, setUser] = useState<UserProfile | null>(() => {
    try {
      const saved = localStorage.getItem(STORAGE_KEYS.USER);
      return saved ? JSON.parse(saved) : null;
    } catch {
      return null;
    }
  });

  const [authModalOpen, setAuthModalOpen] = useState(false);
  const [authModalTab, setAuthModalTab] = useState<'login' | 'register'>('login');
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedCategory, setSelectedCategory] = useState('all');
  const [selectedSubcategory, setSelectedSubcategory] = useState('all');

  useEffect(() => {
    localStorage.setItem(STORAGE_KEYS.CART, JSON.stringify(cart));
  }, [cart]);

  useEffect(() => {
    localStorage.setItem(STORAGE_KEYS.FAVORITES, JSON.stringify(favorites));
  }, [favorites]);

  useEffect(() => {
    localStorage.setItem(STORAGE_KEYS.ORDERS, JSON.stringify(orders));
  }, [orders]);

  useEffect(() => {
    if (user) {
      localStorage.setItem(STORAGE_KEYS.USER, JSON.stringify(user));
    } else {
      localStorage.removeItem(STORAGE_KEYS.USER);
    }
  }, [user]);

  const setCategoryWithSub = (slug: string, subSlug = 'all') => {
    setSelectedCategory(slug);
    setSelectedSubcategory(subSlug);
  };

  const openAuthModal = (tab: 'login' | 'register' = 'login') => {
    setAuthModalTab(tab);
    setAuthModalOpen(true);
  };

  const closeAuthModal = () => setAuthModalOpen(false);

  const loginUser = async (email: string, password: string) => {
    const profile = await toyvoApi.login(email, password);
    setUser(profile);
    setAuthModalOpen(false);
  };

  const registerUser = async (data: {
    fullName: string;
    email: string;
    phone: string;
    city: string;
  }) => {
    const profile = await toyvoApi.register(data);
    setUser(profile);
    setAuthModalOpen(false);
  };

  const logoutUser = () => setUser(null);

  const updateUserProfile = (data: Partial<UserProfile>) => {
    setUser((prev) => (prev ? { ...prev, ...data } : null));
  };

  const addToCart = (product: Product, quantity = 1) => {
    setCart((prev) => {
      const existing = prev.find((item) => item.product.id === product.id);
      if (existing) {
        return prev.map((item) =>
          item.product.id === product.id
            ? { ...item, quantity: Math.min(product.stock, item.quantity + quantity) }
            : item
        );
      }
      return [...prev, { product, quantity }];
    });
  };

  const removeFromCart = (productId: string) => {
    setCart((prev) => prev.filter((item) => item.product.id !== productId));
  };

  const updateQuantity = (productId: string, quantity: number) => {
    if (quantity <= 0) {
      removeFromCart(productId);
      return;
    }
    setCart((prev) =>
      prev.map((item) =>
        item.product.id === productId
          ? { ...item, quantity: Math.min(product.stock, quantity) }
          : item
      )
    );
  };

  const clearCart = () => setCart([]);

  const toggleFavorite = (productId: string) => {
    setFavorites((prev) =>
      prev.includes(productId) ? prev.filter((id) => id !== productId) : [...prev, productId]
    );
  };

  const placeOrder = (details: CheckoutDetails): Order | null => {
    if (cart.length === 0) return null;
    const total = cart.reduce((sum, item) => sum + item.product.price * item.quantity, 0);
    const newOrder: Order = {
      id: `TV-${Math.floor(100000 + Math.random() * 900000)}`,
      date: new Date().toLocaleDateString('uk-UA'),
      status: 'processing',
      items: [...cart],
      total,
      deliveryInfo: details,
    };
    setOrders((prev) => [newOrder, ...prev]);
    clearCart();
    return newOrder;
  };

  const cartCount = cart.reduce((sum, item) => sum + item.quantity, 0);
  const cartTotal = cart.reduce((sum, item) => sum + item.product.price * item.quantity, 0);

  return (
    <StoreContext.Provider
      value={{
        cart,
        favorites,
        orders,
        user,
        authModalOpen,
        authModalTab,
        searchQuery,
        selectedCategory,
        selectedSubcategory,
        setSearchQuery,
        setSelectedCategory: setCategoryWithSub,
        setSelectedSubcategory,
        openAuthModal,
        closeAuthModal,
        loginUser,
        registerUser,
        logoutUser,
        updateUserProfile,
        addToCart,
        removeFromCart,
        updateQuantity,
        clearCart,
        toggleFavorite,
        placeOrder,
        cartCount,
        cartTotal,
      }}
    >
      {children}
    </StoreContext.Provider>
  );
};

export const useStore = () => {
  const ctx = useContext(StoreContext);
  if (!ctx) throw new Error('useStore must be used within StoreProvider');
  return ctx;
};
