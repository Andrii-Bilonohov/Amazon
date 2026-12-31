import React from 'react';
import { Link } from 'react-router-dom';
import { Heart, ShoppingCart, Star, Check } from 'lucide-react';
import { Product } from '../../types';
import { calcDiscount, formatPrice } from '../../utils/formatters';
import { useStore } from '../../context/StoreContext';
import './ProductCard.css';

interface ProductCardProps {
  product: Product;
}

export const ProductCard: React.FC<ProductCardProps> = ({ product }) => {
  const { addToCart, toggleFavorite, favorites, cart } = useStore();
  const isFav = favorites.includes(product.id);
  const inCart = cart.some((item) => item.product.id === product.id);
  const discount = calcDiscount(product.price, product.oldPrice);

  return (
    <article className="toyvo-card">
      <div className="toyvo-card__media">
        <Link to={`/product/${product.slug}`}>
          <img src={product.image} alt={product.title} loading="lazy" />
        </Link>

        <div className="toyvo-card__badges">
          {discount && <span className="badge-accent">-{discount}%</span>}
          {product.isHit && <span className="badge-secondary">ХІТ</span>}
          {product.isNew && <span className="badge-accent">NEW</span>}
        </div>

        <button
          type="button"
          className={`toyvo-card__fav-btn ${isFav ? 'active' : ''}`}
          onClick={() => toggleFavorite(product.id)}
          aria-label="Додати в обране"
        >
          <Heart size={18} fill={isFav ? '#73030D' : 'none'} />
        </button>
      </div>

      <div className="toyvo-card__body">
        <div className="toyvo-card__meta">
          <span className="toyvo-card__category">{product.category}</span>
          <span className="toyvo-card__rating">
            <Star size={14} fill="#73030D" color="#73030D" />
            {product.rating.toFixed(1)}
          </span>
        </div>

        <Link to={`/product/${product.slug}`} className="toyvo-card__title">
          {product.title}
        </Link>

        <div className="toyvo-card__footer">
          <div className="toyvo-card__prices">
            <span className="toyvo-card__price">{formatPrice(product.price)}</span>
            {product.oldPrice ? (
              <span className="toyvo-card__old-price">{formatPrice(product.oldPrice)}</span>
            ) : (
              <span className="toyvo-card__old-price toyvo-card__old-price--empty">0</span>
            )}
          </div>

          <button
            type="button"
            className={inCart ? 'btn-secondary toyvo-card__cart-btn' : 'btn-primary toyvo-card__cart-btn'}
            onClick={() => addToCart(product, 1)}
          >
            {inCart ? (
              <>
                <Check size={16} />
                <span>У кошику</span>
              </>
            ) : (
              <>
                <ShoppingCart size={16} />
                <span>У кошик</span>
              </>
            )}
          </button>
        </div>
      </div>
    </article>
  );
};
