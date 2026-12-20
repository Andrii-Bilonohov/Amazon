import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Heart, Search, ShoppingBag, User, Menu, X } from 'lucide-react';
import { ToyVoLogo } from '../common/ToyVoLogo';
import { useStore } from '../../context/StoreContext';
import './Header.css';

interface HeaderProps {
  catalogOpen: boolean;
  onToggleCatalog: () => void;
}

export const Header: React.FC<HeaderProps> = ({ catalogOpen, onToggleCatalog }) => {
  const { searchQuery, setSearchQuery, cartCount, favorites, user, openAuthModal } =
    useStore();
  const navigate = useNavigate();

  const handleSearchSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    navigate('/');
  };

  return (
    <header className="toyvo-header">
      <div className="container toyvo-header__inner">
        <div className="toyvo-header__left">
          <Link to="/" className="toyvo-header__logo">
            <ToyVoLogo variant="dark" height={36} />
          </Link>

          <button
            type="button"
            className="btn-primary toyvo-header__catalog-btn"
            onClick={onToggleCatalog}
            aria-expanded={catalogOpen}
          >
            {catalogOpen ? <X size={18} /> : <Menu size={18} />}
            <span>Каталог</span>
          </button>
        </div>

        <form className="toyvo-header__search" onSubmit={handleSearchSubmit}>
          <input
            type="text"
            placeholder="Шукати в ToyVo: конструктори, фігурки, настільні ігри..."
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
          />
          <button type="submit" className="btn-primary toyvo-header__search-btn">
            <Search size={18} />
            <span>Знайти</span>
          </button>
        </form>

        <nav className="toyvo-header__actions">
          {user ? (
            <Link to="/profile" className="toyvo-header__action-item">
              <User size={21} color="#73030D" />
              <span>{user.fullName.split(' ')[0]}</span>
            </Link>
          ) : (
            <button
              type="button"
              className="toyvo-header__action-item toyvo-header__action-btn"
              onClick={() => openAuthModal('login')}
            >
              <User size={21} />
              <span>Увійти</span>
            </button>
          )}

          <Link to="/favorites" className="toyvo-header__action-item">
            <div className="toyvo-header__icon-wrap">
              <Heart size={21} />
              {favorites.length > 0 && (
                <span className="toyvo-header__badge">{favorites.length}</span>
              )}
            </div>
            <span>Обране</span>
          </Link>

          <Link to="/cart" className="toyvo-header__action-item">
            <div className="toyvo-header__icon-wrap">
              <ShoppingBag size={21} />
              {cartCount > 0 && (
                <span className="toyvo-header__badge">{cartCount}</span>
              )}
            </div>
            <span>Кошик</span>
          </Link>
        </nav>
      </div>
    </header>
  );
};
