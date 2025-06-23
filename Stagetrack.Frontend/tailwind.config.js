/** @type {import('tailwindcss').Config} */
export default {
  darkMode: 'class',
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#fafafa',
          100: '#f4f4f5',
          200: '#e5e7eb',
          300: '#d1d5db',
          400: '#9ca3af',
          500: '#6b7280',
          600: '#2c2c2c',
          700: '#1a1a1a',
        },
        accent: {
          DEFAULT: '#E60026',
        },
        neutral: {
          50: '#fafafa',
          100: '#f5f5f5',
          200: '#e5e5e5',
          300: '#d4d4d4',
          400: '#a3a3a3',
          500: '#737373',
          600: '#525252',
          700: '#404040',
          800: '#262626',
          900: '#171717',
        },
        background: {
          light: '#fafafa',
          dark: '#181818',
        },
        japanese: {
          beige: '#D8CDBA',
          khaki: '#6E6A4E',
          red: '#C4472F',
          charcoal: '#181818',
          brown: '#A79C89',
        },
        classic: {
          background: '#FFFFFF',
          surface: '#F3F4F6',
          accent: '#3B82F6',
          text: '#111827',
          border: '#E5E7EB',
          yellow: '#FEF3C7',
          red: '#FEE2E2',
          green: '#DCFCE7',
        },
      }
    },
  },
  plugins: [],
} 