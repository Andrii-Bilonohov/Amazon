import React from 'react';
import { Blocks, Sparkles, Dices, Gamepad2, Puzzle, Heart, LayoutGrid } from 'lucide-react';
import { Category } from '../../types';
import { useStore } from '../../context/StoreContext';
import './CategorySidebar.css';

interface CategorySidebarProps {
  categories: Category[];
}

const iconMap: Record<string, React.ReactNode> = {
  Blocks: <Blocks size={18} />,
  Sparkles: <Sparkles size={18} />,
  Dices: <Dices size={18} />,
  Gamepad2: <Gamepad2 size={18} />,
  Puzzle: <Puzzle size={18} />,
  Heart: <Heart size={18} />,
};

export const CategorySidebar: React.FC<CategorySidebarProps> = ({ categories }) => {
  const { selectedCategory, setSelectedCategory } = useStore();

  return (
    <aside className="toyvo-sidebar">
      <div className="toyvo-sidebar__header">
        <h3>Категорії ToyVo</h3>
      </div>

      <ul className="toyvo-sidebar__list">
        <li>
          <button
            type="button"
            className={`toyvo-sidebar__item ${selectedCategory === 'all' ? 'active' : ''}`}
            onClick={() => setSelectedCategory('all', 'all')}
          >
            <span className="toyvo-sidebar__icon">
              <LayoutGrid size={18} />
            </span>
            <span className="toyvo-sidebar__label">Усі товари</span>
          </button>
        </li>

        {categories.map((cat) => (
          <li key={cat.id}>
            <button
              type="button"
              className={`toyvo-sidebar__item ${selectedCategory === cat.slug ? 'active' : ''}`}
              onClick={() => setSelectedCategory(cat.slug, 'all')}
            >
              <span className="toyvo-sidebar__icon">{iconMap[cat.icon] || <Blocks size={18} />}</span>
              <span className="toyvo-sidebar__label">{cat.name}</span>
              <span className="toyvo-sidebar__count">{cat.count}</span>
            </button>
          </li>
        ))}
      </ul>
    </aside>
  );
};
