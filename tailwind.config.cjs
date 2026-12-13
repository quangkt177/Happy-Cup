/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./Happy Cup/Views/**/*.cshtml', './Happy Cup/wwwroot/js/*.js'],
  prefix: 'tw-',
  corePlugins: { preflight: false },
  theme: {
    extend: {
      colors: {
        brand: '#BB2731', primary: '#0071FE', accent: '#FF7272',
        'accent-1': '#B22A2E', canvas: '#000000', surface: '#FFFFFF',
        hairline: '#EBEBEB', info: '#2E72D2', neutral: '#F9F9F6',
        'neutral-2': '#E1E1E1', muted: '#676C71', 'brand-dark': '#052A45'
      },
      fontFamily: { sans: ['Roboto', 'Segoe UI', 'Arial', 'sans-serif'] }
    }
  }
};
