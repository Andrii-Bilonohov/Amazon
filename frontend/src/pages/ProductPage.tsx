import React, { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ArrowLeft, Heart, ShieldCheck, ShoppingBag, Star, Truck } from 'lucide-react';
import { toyvoApi } from '../services/api';
import { Product } from '../types';
import { calcDiscount, formatPrice } from '../utils/formatters';
import { useStore } from '../context/StoreContext';
import './ProductPage.css';

export const ProductPage: React.FC = () => {
  const { slug } = useParams<{ slug: string }>();
  const [product, setProduct] = useState<Product | null>(null);
  const [activeImg, setActiveImg] = useState<string>('');
  const { addToCart, toggleFavorite, favorites } = useStore();

  useEffect(() => {
    if (slug) {
      toyvoApi.getProductBySlug(slug).then((item) => {
        if (item) {
          setProduct(item);
          setActiveImg(item.image);
        }
      });
    }
  }, [slug]);

  if (!product) {
    return (
      <div className="container" style={{ padding: '48px 24px' }}>
        <p>Завантаження товару...</p>
      </div>
    );
  }

  const isFav = favorites.includes(product.id);
  const discount = calcDiscount(product.price, product.oldPrice);

  return (
    <div className="container toyvo-product">
      <Link to="/" className="toyvo-product__back">
        <ArrowLeft size={16} />
        <span>Назад до каталогу</span>
      </Link>

      <div className="toyvo-product__grid">
        <div className="toyvo-product__gallery">
          <div className="toyvo-product__main-img">
            <img src={activeImg || product.image} alt={product.title} />
          </div>
          {product.images.length > 1 && (
            <div className="toyvo-product__thumbs">
              {product.images.map((img, idx) => (
                <button
                  key={idx}
                  type="button"
                  className={activeImg === img ? 'active' : ''}
                  onClick={() => setActiveImg(img)}
                >
                  <img src={img} alt={`${product.title} ${idx + 1}`} />
                </button>
              ))}
            </div>
          )}
        </div>

        <div className="toyvo-product__info">
          <div className="toyvo-product__tags">
            <span className="badge-secondary">{product.category}</span>
            {discount && <span className="badge-accent">Знижка -{discount}%</span>}
          </div>

          <h1>{product.title}</h1>

          <div className="toyvo-product__rating-row">
            <span className="toyvo-product__stars">
              <Star size={16} fill="#73030D" color="#73030D" />
              <strong>{product.rating.toFixed(1)}</strong>
            </span>
            <span>{product.reviewsCount} відгуків</span>
            <span>Продавець: {product.seller.name}</span>
          </div>

          <p className="toyvo-product__desc">{product.description}</p>

          <div className="toyvo-product__specs">
            <h3>Характеристики</h3>
            <ul>
              {Object.entries(product.specs).map(([key, val]) => (
                <li key={key}>
                  <span>{key}</span>
                  <strong>{val}</strong>
                </li>
              ))}
            </ul>
          </div>
        </div>

        <aside className="toyvo-product__buy-box">
          <div className="toyvo-product__price-block">
            <span className="toyvo-product__price">{formatPrice(product.price)}</span>
            {product.oldPrice && (
              <span className="toyvo-product__old-price">{formatPrice(product.oldPrice)}</span>
            )}
          </div>

          <div className="toyvo-product__stock">
            В наявності: <strong>{product.stock} шт.</strong>
          </div>

          <div className="toyvo-product__buy-actions">
            <button
              type="button"
              className="btn-primary toyvo-product__add-btn"
              onClick={() => addToCart(product, 1)}
            >
              <ShoppingBag size={18} />
              <span>Додати до кошика</span>
            </button>

            <button
              type="button"
              className="btn-outline"
              onClick={() => toggleFavorite(product.id)}
            >
              <Heart size={18} fill={isFav ? '#73030D' : 'none'} />
              <span>{isFav ? 'В обраному' : 'В обране'}</span>
            </button>
          </div>

          <div className="toyvo-product__perks">
            <div>
              <Truck size={16} color="#73030D" />
              <span>Швидка доставка ToyVo Express</span>
            </div>
            <div>
              <ShieldCheck size={16} color="#732F3B" />
              <span>100% оригінальна продукція</span>
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
};
