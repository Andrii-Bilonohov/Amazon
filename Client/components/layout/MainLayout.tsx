import React, { useEffect, useState } from 'react';
import { Header } from '../header/Header';
import { Footer } from './Footer';
import { CatalogMegaMenu } from '../catalog/CatalogMegaMenu';
import { AuthModal } from '../auth/AuthModal';
import { toyvoApi } from '../../services/api';
import { Category } from '../../types';

export const MainLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [catalogOpen, setCatalogOpen] = useState(false);
  const [categories, setCategories] = useState<Category[]>([]);

  useEffect(() => {
    toyvoApi.getCategories().then(setCategories);
  }, []);

  return (
    <div style={{ minHeight: '100vh', display: 'flex', flexDirection: 'column' }}>
      <Header
        catalogOpen={catalogOpen}
        onToggleCatalog={() => setCatalogOpen((prev) => !prev)}
      />
      <CatalogMegaMenu
        categories={categories}
        isOpen={catalogOpen}
        onClose={() => setCatalogOpen(false)}
      />
      <main style={{ flex: 1 }}>{children}</main>
      <Footer />
      <AuthModal />
    </div>
  );
};
