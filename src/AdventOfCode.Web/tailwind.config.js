/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    './**/*.razor',
    './**/*.html',
    './**/*.cs',
  ],
  theme: {
    extend: {
      colors: {
        'aoc-bg':     '#0f0f23',
        'aoc-bg2':    '#10101a',
        'aoc-text':   '#cccccc',
        'aoc-dim':    '#666666',
        'aoc-gold':   '#ffff66',
        'aoc-silver': '#9999cc',
        'aoc-green':  '#009900',
      },
      fontFamily: {
        mono: ['"Fira Code"', 'monospace'],
      },
    },
  },
  plugins: [],
}
