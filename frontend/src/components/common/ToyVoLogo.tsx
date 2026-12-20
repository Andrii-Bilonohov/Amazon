import React from 'react';

interface ToyVoLogoProps {
  variant?: 'light' | 'dark';
  height?: number;
}

/**
 * Векторний логотип ToyVo з фірмовою посмішкою-дугою (#73030D)
 */
export const ToyVoLogo: React.FC<ToyVoLogoProps> = ({ variant = 'dark', height = 36 }) => {
  const textColor = variant === 'dark' ? '#0D0D0D' : '#FFFFFF';
  const smileColor = '#73030D';

  return (
    <svg
      height={height}
      viewBox="0 0 144 50"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      aria-label="ToyVo"
    >
      <text
        x="2"
        y="32"
        fill={textColor}
        fontFamily="'Inter', 'Trebuchet MS', sans-serif"
        fontWeight="800"
        fontSize="33"
        letterSpacing="-0.5"
      >
        Toy
      </text>
      <text
        x="67"
        y="32"
        fill={textColor}
        fontFamily="'Inter', 'Trebuchet MS', sans-serif"
        fontWeight="700"
        fontSize="33"
        letterSpacing="-0.5"
      >
        vo
      </text>
      <path
        d="M78 38C91 46 108 43 116 29"
        stroke={smileColor}
        strokeWidth="3.2"
        strokeLinecap="round"
      />
      <path
        d="M111 29.5L116.5 27.5L118 33"
        stroke={smileColor}
        strokeWidth="2.6"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
};
