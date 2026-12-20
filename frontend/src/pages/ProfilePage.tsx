import React, { useEffect, useState } from 'react';
import { Package, UserCheck, LogOut, Save, Check } from 'lucide-react';
import { useStore } from '../context/StoreContext';
import { formatPrice } from '../utils/formatters';

export const ProfilePage: React.FC = () => {
  const { orders, user, openAuthModal, logoutUser, updateUserProfile } = useStore();
  const [fullName, setFullName] = useState(user?.fullName || '');
  const [phone, setPhone] = useState(user?.phone || '');
  const [city, setCity] = useState(user?.city || '');
  const [deliveryAddress, setDeliveryAddress] = useState(user?.deliveryAddress || '');
  const [savedNotice, setSavedNotice] = useState(false);

  useEffect(() => {
    if (user) {
      setFullName(user.fullName);
      setPhone(user.phone);
      setCity(user.city);
      setDeliveryAddress(user.deliveryAddress);
    }
  }, [user]);

  const handleSaveProfile = (e: React.FormEvent) => {
    e.preventDefault();
    updateUserProfile({ fullName, phone, city, deliveryAddress });
    setSavedNotice(true);
    setTimeout(() => setSavedNotice(false), 2500);
  };

  return (
    <div className="container" style={{ paddingTop: '28px' }}>
      <div
        style={{
          backgroundColor: 'var(--color-surface)',
          borderRadius: 'var(--radius-md)',
          padding: '26px',
          border: '1px solid var(--color-gray-light)',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          flexWrap: 'wrap',
          gap: '18px',
          marginBottom: '28px',
          boxShadow: 'var(--shadow-sm)',
        }}
      >
        <div style={{ display: 'flex', alignItems: 'center', gap: '18px' }}>
          <div
            style={{
              width: '58px',
              height: '58px',
              borderRadius: '50%',
              backgroundColor: 'var(--color-primary)',
              color: 'var(--color-white)',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              flexShrink: 0,
            }}
          >
            <UserCheck size={28} />
          </div>
          <div>
            <h1 style={{ fontSize: '23px', fontWeight: 800 }}>
              {user ? user.fullName : 'Особистий кабінет ToyVo'}
            </h1>
            <p style={{ color: 'var(--color-gray)', fontSize: '14px' }}>
              {user
                ? `${user.email} • ${user.memberTier}`
                : 'Увійдіть або зареєструйтеся, щоб зберігати адресу доставки та замовлення'}
            </p>
          </div>
        </div>

        {user ? (
          <button type="button" className="btn-outline" onClick={logoutUser}>
            <LogOut size={16} />
            <span>Вийти</span>
          </button>
        ) : (
          <div style={{ display: 'flex', gap: '10px', flexWrap: 'wrap' }}>
            <button
              type="button"
              className="btn-primary"
              onClick={() => openAuthModal('login')}
            >
              Увійти
            </button>
            <button
              type="button"
              className="btn-secondary"
              onClick={() => openAuthModal('register')}
            >
              Реєстрація
            </button>
          </div>
        )}
      </div>

      {user && (
        <form
          onSubmit={handleSaveProfile}
          style={{
            backgroundColor: 'var(--color-surface)',
            borderRadius: 'var(--radius-md)',
            padding: '24px',
            border: '1px solid var(--color-gray-light)',
            marginBottom: '28px',
            display: 'flex',
            flexDirection: 'column',
            gap: '16px',
            boxShadow: 'var(--shadow-sm)',
          }}
        >
          <h2 style={{ fontSize: '18px', fontWeight: 700 }}>Контактні дані та доставка</h2>

          <div
            style={{
              display: 'grid',
              gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))',
              gap: '14px',
            }}
          >
            <div style={{ display: 'flex', flexDirection: 'column', gap: '6px' }}>
              <label style={{ fontSize: '13px', fontWeight: 600 }}>Ім&apos;я та прізвище</label>
              <input
                type="text"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                style={{
                  height: '42px',
                  padding: '0 14px',
                  borderRadius: '8px',
                  border: '1.5px solid var(--color-gray-light)',
                }}
              />
            </div>

            <div style={{ display: 'flex', flexDirection: 'column', gap: '6px' }}>
              <label style={{ fontSize: '13px', fontWeight: 600 }}>Телефон</label>
              <input
                type="tel"
                value={phone}
                onChange={(e) => setPhone(e.target.value)}
                style={{
                  height: '42px',
                  padding: '0 14px',
                  borderRadius: '8px',
                  border: '1.5px solid var(--color-gray-light)',
                }}
              />
            </div>

            <div style={{ display: 'flex', flexDirection: 'column', gap: '6px' }}>
              <label style={{ fontSize: '13px', fontWeight: 600 }}>Місто</label>
              <input
                type="text"
                value={city}
                onChange={(e) => setCity(e.target.value)}
                style={{
                  height: '42px',
                  padding: '0 14px',
                  borderRadius: '8px',
                  border: '1.5px solid var(--color-gray-light)',
                }}
              />
            </div>
          </div>

          <div style={{ display: 'flex', flexDirection: 'column', gap: '6px' }}>
            <label style={{ fontSize: '13px', fontWeight: 600 }}>Відділення або адреса</label>
            <input
              type="text"
              value={deliveryAddress}
              onChange={(e) => setDeliveryAddress(e.target.value)}
              style={{
                height: '42px',
                padding: '0 14px',
                borderRadius: '8px',
                border: '1.5px solid var(--color-gray-light)',
              }}
            />
          </div>

          <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
            <button type="submit" className="btn-primary">
              {savedNotice ? <Check size={16} /> : <Save size={16} />}
              <span>{savedNotice ? 'Збережено' : 'Зберегти зміни'}</span>
            </button>
          </div>
        </form>
      )}

      <h2 style={{ fontSize: '20px', fontWeight: 700, marginBottom: '16px' }}>
        Мої замовлення ({orders.length})
      </h2>

      {orders.length === 0 ? (
        <div
          style={{
            backgroundColor: 'var(--color-surface)',
            borderRadius: 'var(--radius-md)',
            padding: '48px 24px',
            textAlign: 'center',
            color: 'var(--color-gray)',
            border: '1px solid var(--color-gray-light)',
          }}
        >
          У вас поки немає оформлених замовлень.
        </div>
      ) : (
        <div style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
          {orders.map((order) => (
            <div
              key={order.id}
              style={{
                backgroundColor: 'var(--color-surface)',
                borderRadius: 'var(--radius-md)',
                padding: '20px 24px',
                border: '1px solid var(--color-gray-light)',
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                flexWrap: 'wrap',
                gap: '14px',
              }}
            >
              <div style={{ display: 'flex', alignItems: 'center', gap: '14px' }}>
                <Package size={22} color="#73030D" />
                <div>
                  <strong>Замовлення {order.id}</strong>
                  <div style={{ fontSize: '13px', color: 'var(--color-gray)' }}>
                    від {order.date} • {order.items.length} поз. • {order.deliveryInfo.city}
                  </div>
                </div>
              </div>

              <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
                <span className="badge-secondary">В обробці</span>
                <strong style={{ fontSize: '18px' }}>{formatPrice(order.total)}</strong>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
