import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Blocks,
  Sparkles,
  Dices,
  Gamepad2,
  Puzzle,
  Heart,
  ChevronRight,
  X,
  ArrowUpRight,
} from 'lucide-react';
import { Category } from '../../types';
import { useStore } from '../../context/StoreContext';
import './CatalogMegaMenu.css';

interface CatalogMegaMenuProps {
  categories: Category[];
  isOpen: boolean;
  onClose: () => void;
}

const iconMap: Record<string, React.ReactNode> = {
  Blocks: <Blocks size={19} />,
  Sparkles: <Sparkles size={19} />,
  Dices: <Dices size={19} />,
  Gamepad2: <Gamepad2 size={19} />,
  Puzzle: <Puzzle size={19} />,
  Heart: <Heart size={19} />,
};

export const CatalogMegaMenu: React.FC<CatalogMegaMenuProps> = ({
  categories,
  isOpen,
  onClose,
}) => {
  const [activeCatId, setActiveCatId] = useState<string>(categories[0]?.id || '1');
  const { setSelectedCategory } = useStore();
  const navigate = useNavigate();

  useEffect(() => {
    if (categories.length > 0 && !categories.some((c) => c.id === activeCatId)) {
      setActiveCatId(categories[0].id);
    }
  }, [categories, activeCatId]);

  useEffect(() => {
    if (!isOpen) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [isOpen, onClose]);

  if (!isOpen) return null;

  const activeCategory =
    categories.find((c) => c.id === activeCatId) || categories[0];

  const handleSelectCategory = (catSlug: string, subSlug = 'all') => {
    setSelectedCategory(catSlug, subSlug);
    onClose();
    navigate('/');
  };

  return (
    <div className="toyvo-megamenu-backdrop" onClick={onClose}>
      <div
        className="container toyvo-megamenu"
        onClick={(e) => e.stopPropagation()}
        role="dialog"
        aria-label="Каталог товарів ToyVo"
      >
        <div className="toyvo-megamenu__top">
          <div className="toyvo-megamenu__title">
            <span>Повний каталог ToyVo</span>
            <span className="badge-secondary">{categories.length} напрямків</span>
          </div>
          <button
            type="button"
            className="toyvo-megamenu__close"
            onClick={onClose}
            aria-label="Закрити каталог"
          >
            <X size={20} />
          </button>
        </div>

        <div className="toyvo-megamenu__body">
          <ul className="toyvo-megamenu__left">
            {categories.map((cat) => {
              const isSelected = activeCategory?.id === cat.id;
              return (
                <li key={cat.id}>
                  <button
                    type="button"
                    className={`toyvo-megamenu__cat-btn ${isSelected ? 'active' : ''}`}
                    onMouseEnter={() => setActiveCatId(cat.id)}
                    onClick={() => setActiveCatId(cat.id)}
                  >
                    <span className="toyvo-megamenu__cat-icon">
                      {iconMap[cat.icon] || <Blocks size={19} />}
                    </span>
                    <span className="toyvo-megamenu__cat-name">{cat.name}</span>
                    <span className="toyvo-megamenu__cat-count">{cat.count}</span>
                    <ChevronRight size={16} />
                  </button>
                </li>
              );
            })}
          </ul>

          {activeCategory && (
            <div className="toyvo-megamenu__right">
              <div className="toyvo-megamenu__cat-banner">
                <div>
                  <h3>{activeCategory.name}</h3>
                  <p>{activeCategory.description}</p>
                </div>
                <button
                  type="button"
                  className="btn-primary"
                  onClick={() => handleSelectCategory(activeCategory.slug, 'all')}
                >
                  <span>Усі товари розділу</span>
                  <ArrowUpRight size={16} />
                </button>
              </div>

              <div className="toyvo-megamenu__subgrid">
                {activeCategory.subcategories.map((sub) => (
                  <button
                    key={sub.id}
                    type="button"
                    className="toyvo-megamenu__subcard"
                    onClick={() => handleSelectCategory(activeCategory.slug, sub.slug)}
                  >
                    <span className="toyvo-megamenu__subname">{sub.name}</span>
                    {sub.tag && (
                      <span
                        className={
                          sub.tag === 'NEW' ? 'badge-accent' : 'badge-secondary'
                        }
                      >
                        {sub.tag}
                      </span>
                    )}
                  </button>
                ))}
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
