import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Minus, Plus, Trash2, CheckCircle2 } from 'lucide-react';
import { useStore } from '../context/StoreContext';
import { formatPrice } from '../utils/formatters';
import { CheckoutDetails } from '../types';
import './CartPage.css';

export const CartPage: React.FC = () => {
  const { cart, updateQuantity, removeFromCart, cartTotal, placeOrder, user } = useStore();
  const [orderCreatedId, setOrderCreatedId] = useState<string | null>(null);
  const [formError, setFormError] = useState('');

  const [details, setDetails] = useState<CheckoutDetails>({
    fullName: user?.fullName || '',
    phone: user?.phone || '',
    email: user?.email || '',
    city: user?.city || 'Київ',
    deliveryMethod: 'nova-poshta',
    deliveryAddress: user?.deliveryAddress || '',
    paymentMethod: 'card',
  });

  useEffect(() => {
    if (user) {
      setDetails((prev) => ({
        ...prev,
        fullName: prev.fullName || user.fullName,
        phone: prev.phone || user.phone,
        email: prev.email || user.email,
        city: prev.city || user.city,
        deliveryAddress: prev.deliveryAddress || user.deliveryAddress,
      }));
    }
  }, [user]);

  const handleCheckout = (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');

    if (!details.fullName.trim() || !details.phone.trim() || !details.deliveryAddress.trim()) {
      setFormError("Заповніть ім'я, телефон та адресу/відділення доставки.");
      return;
    }

    const order = placeOrder(details);
    if (order) {
      setOrderCreatedId(order.id);
    }
  };

  if (orderCreatedId) {
    return (
      <div className="container toyvo-cart-success">
        <CheckCircle2 size={56} color="#73030D" />
        <h2>Замовлення {orderCreatedId} успішно оформлено!</h2>
        <p>Деталі доставки та статус замовлення доступні в особистому кабінеті ToyVo.</p>
        <div style={{ display: 'flex', gap: '12px', flexWrap: 'wrap', justifyContent: 'center' }}>
          <Link to="/profile" className="btn-primary">
            Перейти в профіль
          </Link>
          <Link to="/" className="btn-outline">
            Продовжити покупки
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div className="container toyvo-cart">
      <h1>Кошик та оформлення замовлення</h1>

      {cart.length === 0 ? (
        <div className="toyvo-cart-empty">
          <p>У вашому кошику поки немає товарів.</p>
          <Link to="/" className="btn-primary">
            Перейти до каталогу
          </Link>
        </div>
      ) : (
        <div className="toyvo-cart__layout">
          <div className="toyvo-cart__left-col">
            <div className="toyvo-cart__list">
              {cart.map(({ product, quantity }) => (
                <div key={product.id} className="toyvo-cart-item">
                  <img src={product.image} alt={product.title} />

                  <div className="toyvo-cart-item__info">
                    <Link to={`/product/${product.slug}`}>{product.title}</Link>
                    <span className="toyvo-cart-item__cat">{product.category}</span>
                  </div>

                  <div className="toyvo-cart-item__qty">
                    <button
                      type="button"
                      onClick={() => updateQuantity(product.id, quantity - 1)}
                      aria-label="Зменшити"
                    >
                      <Minus size={14} />
                    </button>
                    <span>{quantity}</span>
                    <button
                      type="button"
                      onClick={() => updateQuantity(product.id, quantity + 1)}
                      aria-label="Збільшити"
                    >
                      <Plus size={14} />
                    </button>
                  </div>

                  <div className="toyvo-cart-item__price">
                    {formatPrice(product.price * quantity)}
                  </div>

                  <button
                    type="button"
                    className="toyvo-cart-item__remove"
                    onClick={() => removeFromCart(product.id)}
                    aria-label="Видалити"
                  >
                    <Trash2 size={18} />
                  </button>
                </div>
              ))}
            </div>

            <form className="toyvo-checkout-card" onSubmit={handleCheckout}>
              <h3>Дані отримувача та доставка</h3>

              <div className="toyvo-checkout-grid">
                <div className="toyvo-checkout-field">
                  <label>Ім&apos;я та прізвище *</label>
                  <input
                    type="text"
                    placeholder="Олександр Коваленко"
                    value={details.fullName}
                    onChange={(e) => setDetails({ ...details, fullName: e.target.value })}
                  />
                </div>

                <div className="toyvo-checkout-field">
                  <label>Телефон *</label>
                  <input
                    type="tel"
                    placeholder="+380 67 000 00 00"
                    value={details.phone}
                    onChange={(e) => setDetails({ ...details, phone: e.target.value })}
                  />
                </div>

                <div className="toyvo-checkout-field">
                  <label>Місто *</label>
                  <input
                    type="text"
                    placeholder="Київ"
                    value={details.city}
                    onChange={(e) => setDetails({ ...details, city: e.target.value })}
                  />
                </div>

                <div className="toyvo-checkout-field">
                  <label>Спосіб доставки</label>
                  <select
                    value={details.deliveryMethod}
                    onChange={(e) =>
                      setDetails({
                        ...details,
                        deliveryMethod: e.target.value as CheckoutDetails['deliveryMethod'],
                      })
                    }
                  >
                    <option value="nova-poshta">Нова Пошта (відділення / поштомат)</option>
                    <option value="ukrposhta">Укрпошта Експрес</option>
                    <option value="courier">Кур&apos;єр ToyVo Express</option>
                  </select>
                </div>
              </div>

              <div className="toyvo-checkout-field">
                <label>Відділення або адреса доставки *</label>
                <input
                  type="text"
                  placeholder="Наприклад: Відділення №14, вул. Велика Васильківська, 72"
                  value={details.deliveryAddress}
                  onChange={(e) => setDetails({ ...details, deliveryAddress: e.target.value })}
                />
              </div>

              <div className="toyvo-checkout-field">
                <label>Спосіб оплати</label>
                <div className="toyvo-payment-options">
                  <button
                    type="button"
                    className={`toyvo-payment-btn ${details.paymentMethod === 'card' ? 'active' : ''}`}
                    onClick={() => setDetails({ ...details, paymentMethod: 'card' })}
                  >
                    Карткою онлайн
                  </button>
                  <button
                    type="button"
                    className={`toyvo-payment-btn ${details.paymentMethod === 'cash-on-delivery' ? 'active' : ''}`}
                    onClick={() => setDetails({ ...details, paymentMethod: 'cash-on-delivery' })}
                  >
                    Оплата при отриманні
                  </button>
                </div>
              </div>

              {formError && <div className="toyvo-checkout-error">{formError}</div>}

              <button
                type="submit"
                className="btn-primary toyvo-checkout-submit"
              >
                Підтвердити замовлення на {formatPrice(cartTotal)}
              </button>
            </form>
          </div>

          <aside className="toyvo-cart__summary">
            <h3>Разом до сплати</h3>
            <div className="toyvo-cart__row">
              <span>Товари ({cart.reduce((s, i) => s + i.quantity, 0)} шт.)</span>
              <span>{formatPrice(cartTotal)}</span>
            </div>
            <div className="toyvo-cart__row">
              <span>Доставка</span>
              <span style={{ color: '#73030D', fontWeight: 600 }}>Безкоштовно</span>
            </div>
            <div className="toyvo-cart__total">
              <span>Усього</span>
              <span>{formatPrice(cartTotal)}</span>
            </div>
          </aside>
        </div>
      )}
    </div>
  );
};
