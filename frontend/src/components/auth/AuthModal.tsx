import React, { useEffect, useState } from 'react';
import { X, Lock, Mail, User, Phone, MapPin } from 'lucide-react';
import { useStore } from '../../context/StoreContext';
import { ToyVoLogo } from '../common/ToyVoLogo';
import './AuthModal.css';

export const AuthModal: React.FC = () => {
  const {
    authModalOpen,
    authModalTab,
    closeAuthModal,
    loginUser,
    registerUser,
  } = useStore();

  const [tab, setTab] = useState<'login' | 'register'>(authModalTab);
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('client@toyvo.ua');
  const [phone, setPhone] = useState('+380 67 555 24 18');
  const [city, setCity] = useState('Київ');
  const [password, setPassword] = useState('••••••••');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    setTab(authModalTab);
    setError('');
  }, [authModalTab, authModalOpen]);

  useEffect(() => {
    if (!authModalOpen) return;
    const onKey = (e: KeyboardEvent) => {
      if (e.key === 'Escape') closeAuthModal();
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, [authModalOpen, closeAuthModal]);

  if (!authModalOpen) return null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    if (!email.trim() || !email.includes('@')) {
      setError('Введіть коректну електронну пошту.');
      return;
    }
    if (password.trim().length < 4) {
      setError('Пароль має містити щонайменше 4 символи.');
      return;
    }

    setSubmitting(true);
    try {
      if (tab === 'login') {
        await loginUser(email.trim(), password);
      } else {
        if (!fullName.trim()) {
          setError("Вкажіть ваше ім'я та прізвище.");
          setSubmitting(false);
          return;
        }
        await registerUser({
          fullName: fullName.trim(),
          email: email.trim(),
          phone: phone.trim(),
          city: city.trim() || 'Київ',
        });
      }
    } catch {
      setError('Не вдалося виконати запит. Спробуйте ще раз.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="toyvo-auth-backdrop" onClick={closeAuthModal}>
      <div
        className="toyvo-auth-modal"
        onClick={(e) => e.stopPropagation()}
        role="dialog"
        aria-modal="true"
      >
        <div className="toyvo-auth-modal__header">
          <ToyVoLogo variant="dark" height={32} />
          <button
            type="button"
            className="toyvo-auth-modal__close"
            onClick={closeAuthModal}
            aria-label="Закрити вікно"
          >
            <X size={18} />
          </button>
        </div>

        <div className="toyvo-auth-modal__tabs">
          <button
            type="button"
            className={tab === 'login' ? 'active' : ''}
            onClick={() => {
              setTab('login');
              setError('');
            }}
          >
            Увійти
          </button>
          <button
            type="button"
            className={tab === 'register' ? 'active' : ''}
            onClick={() => {
              setTab('register');
              setError('');
            }}
          >
            Реєстрація
          </button>
        </div>

        <form className="toyvo-auth-modal__form" onSubmit={handleSubmit}>
          {tab === 'register' && (
            <div className="toyvo-auth-field">
              <label>
                <User size={15} />
                <span>Ім&apos;я та прізвище</span>
              </label>
              <input
                type="text"
                placeholder="Наприклад: Марія Шевченко"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
              />
            </div>
          )}

          <div className="toyvo-auth-field">
            <label>
              <Mail size={15} />
              <span>Електронна пошта</span>
            </label>
            <input
              type="email"
              placeholder="name@example.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
          </div>

          {tab === 'register' && (
            <>
              <div className="toyvo-auth-field">
                <label>
                  <Phone size={15} />
                  <span>Телефон</span>
                </label>
                <input
                  type="tel"
                  placeholder="+380 67 000 00 00"
                  value={phone}
                  onChange={(e) => setPhone(e.target.value)}
                />
              </div>

              <div className="toyvo-auth-field">
                <label>
                  <MapPin size={15} />
                  <span>Місто доставки</span>
                </label>
                <input
                  type="text"
                  placeholder="Київ, Львів, Дніпро..."
                  value={city}
                  onChange={(e) => setCity(e.target.value)}
                />
              </div>
            </>
          )}

          <div className="toyvo-auth-field">
            <label>
              <Lock size={15} />
              <span>Пароль</span>
            </label>
            <input
              type="password"
              placeholder="Введіть пароль"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
          </div>

          {error && <div className="toyvo-auth-modal__error">{error}</div>}

          <button
            type="submit"
            className="btn-primary toyvo-auth-modal__submit"
            disabled={submitting}
          >
            {submitting
              ? 'Обробка...'
              : tab === 'login'
              ? 'Увійти в акаунт ToyVo'
              : 'Створити акаунт ToyVo'}
          </button>
        </form>
      </div>
    </div>
  );
};
