import React from 'react';
import { ToyVoLogo } from '../common/ToyVoLogo';
import './Footer.css';

export const Footer: React.FC = () => {
  return (
    <footer className="toyvo-footer">
      <div className="container toyvo-footer__inner">
        <div className="toyvo-footer__brand">
          <ToyVoLogo variant="light" height={36} />
          <p>
            ToyVo — сучасний маркетплейс колекційних фігурок, конструкторів, настільних ігор та розумних іграшок.
          </p>
        </div>

        <div className="toyvo-footer__links">
          <div>
            <h4>Покупцям</h4>
            <ul>
              <li>Доставка та оплата</li>
              <li>Гарантія оригінальності</li>
              <li>Повернення товару</li>
            </ul>
          </div>
          <div>
            <h4>Партнерам</h4>
            <ul>
              <li>Продавати на ToyVo</li>
              <li>API для продавців</li>
              <li>Бренд-зона</li>
            </ul>
          </div>
        </div>
      </div>

      <div className="toyvo-footer__bottom">
        <div className="container">
          <span>© {new Date().getFullYear()} ToyVo Marketplace. Усі права захищено.</span>
        </div>
      </div>
    </footer>
  );
};
