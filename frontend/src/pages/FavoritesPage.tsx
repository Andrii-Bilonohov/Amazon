import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { toyvoApi } from '../services/api';
import { Product } from '../types';
import { useStore } from '../context/StoreContext';
import { ProductCard } from '../components/product/ProductCard';

export const FavoritesPage: React.FC = () => {
  const { favorites } = useStore();
  const [products, setProducts] = useState<Product[]>([]);

  useEffect(() => {
    toyvoApi.getProducts().then((all) => {
      setProducts(all.filter((p) => favorites.includes(p.id)));
    });
  }, [favorites]);

  return (
    <div className="container" style={{ paddingTop: '28px' }}>
      <h1 style={{ fontSize: '28px', fontWeight: 800, marginBottom: '22px' }}>
        Обране ({products.length})
      </h1>

      {products.length === 0 ? (
        <div
          style={{
            backgroundColor: 'var(--color-surface)',
            borderRadius: 'var(--radius-md)',
            padding: '56px 24px',
            textAlign: 'center',
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            gap: '16px',
            border: '1px solid var(--color-gray-light)',
          }}
        >
          <p>Список обраного порожній.</p>
          <Link to="/" className="btn-primary">
            Вибрати товари
          </Link>
        </div>
      ) : (
        <div
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(auto-fill, minmax(275px, 1fr))',
            gap: '22px',
          }}
        >
          {products.map((product) => (
            <ProductCard key={product.id} product={product} />
          ))}
        </div>
      )}
    </div>
  );
};
