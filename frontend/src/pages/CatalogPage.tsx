import React, { useEffect, useMemo, useState } from 'react';
import { toyvoApi } from '../services/api';
import { Category, Product, SortOption } from '../types';
import { useStore } from '../context/StoreContext';
import { CategorySidebar } from '../components/sidebar/CategorySidebar';
import { ProductCard } from '../components/product/ProductCard';
import './CatalogPage.css';

export const CatalogPage: React.FC = () => {
  const [products, setProducts] = useState<Product[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [sortBy, setSortBy] = useState<SortOption>('popular');
  const {
    searchQuery,
    selectedCategory,
    selectedSubcategory,
    setSelectedCategory,
    setSelectedSubcategory,
  } = useStore();

  useEffect(() => {
    toyvoApi.getProducts().then(setProducts);
    toyvoApi.getCategories().then(setCategories);
  }, []);

  const currentCategoryObj = categories.find((c) => c.slug === selectedCategory);

  const filteredProducts = useMemo(() => {
    return products
      .filter((p) => {
        const matchesCat =
          selectedCategory === 'all' || p.categorySlug === selectedCategory;
        const matchesSub =
          selectedSubcategory === 'all' ||
          p.subcategorySlug === selectedSubcategory;
        const q = searchQuery.trim().toLowerCase();
        const matchesQuery =
          !q ||
          p.title.toLowerCase().includes(q) ||
          p.category.toLowerCase().includes(q) ||
          p.description.toLowerCase().includes(q);
        return matchesCat && matchesSub && matchesQuery;
      })
      .sort((a, b) => {
        if (sortBy === 'price-asc') return a.price - b.price;
        if (sortBy === 'price-desc') return b.price - a.price;
        if (sortBy === 'rating') return b.rating - a.rating;
        return b.reviewsCount - a.reviewsCount;
      });
  }, [products, selectedCategory, selectedSubcategory, searchQuery, sortBy]);

  return (
    <div className="container toyvo-catalog">
      <section className="toyvo-hero">
        <div className="toyvo-hero__content">
          <span className="badge-secondary">НОВА КОЛЕКЦІЯ TOYVO</span>
          <h1>Світ колекційних фігурок, конструкторів та ігор</h1>
          <p>
            Офіційні релізи, лімітовані серії та швидка доставка по всій Україні.
          </p>
          <div className="toyvo-hero__actions">
            <button
              type="button"
              className="btn-primary"
              onClick={() => setSelectedCategory('figures', 'all')}
            >
              Дивитися фігурки
            </button>
            <button
              type="button"
              className="btn-secondary"
              onClick={() => setSelectedCategory('constructors', 'all')}
            >
              Конструктори
            </button>
          </div>
        </div>
      </section>

      <div className="toyvo-catalog__layout">
        <CategorySidebar categories={categories} />

        <section className="toyvo-catalog__main">
          {currentCategoryObj && currentCategoryObj.subcategories.length > 0 && (
            <div className="toyvo-subbar">
              <button
                type="button"
                className={`toyvo-subbar__chip ${selectedSubcategory === 'all' ? 'active' : ''}`}
                onClick={() => setSelectedSubcategory('all')}
              >
                Усі в розділі
              </button>
              {currentCategoryObj.subcategories.map((sub) => (
                <button
                  key={sub.id}
                  type="button"
                  className={`toyvo-subbar__chip ${selectedSubcategory === sub.slug ? 'active' : ''}`}
                  onClick={() => setSelectedSubcategory(sub.slug)}
                >
                  {sub.name}
                </button>
              ))}
            </div>
          )}

          <div className="toyvo-catalog__toolbar">
            <h2>
              {selectedCategory === 'all'
                ? 'Усі товари'
                : currentCategoryObj?.name || 'Каталог'}
              <span className="toyvo-catalog__counter"> ({filteredProducts.length})</span>
            </h2>

            <div className="toyvo-catalog__sort">
              <label htmlFor="sort-select">Сортування:</label>
              <select
                id="sort-select"
                value={sortBy}
                onChange={(e) => setSortBy(e.target.value as SortOption)}
              >
                <option value="popular">За популярністю</option>
                <option value="rating">За рейтингом</option>
                <option value="price-asc">Спочатку дешевші</option>
                <option value="price-desc">Спочатку дорожчі</option>
              </select>
            </div>
          </div>

          {filteredProducts.length === 0 ? (
            <div className="toyvo-empty">
              <p>За вашим запитом нічого не знайдено.</p>
              <button
                type="button"
                className="btn-primary"
                onClick={() => setSelectedCategory('all', 'all')}
              >
                Скинути фільтри
              </button>
            </div>
          ) : (
            <div className="toyvo-catalog__grid">
              {filteredProducts.map((product) => (
                <ProductCard key={product.id} product={product} />
              ))}
            </div>
          )}
        </section>
      </div>
    </div>
  );
};
