const { defineConfig } = require('eslint/config');
const expoConfig = require('eslint-config-expo/flat');

module.exports = defineConfig([
  { ignores: ['dist/**', 'coverage/**', 'src/themes/betchu/betchu.js', 'src/themes/betchu/betchu*.d.ts'] },
  expoConfig,
  { files: ['scripts/*.cjs'], languageOptions: { globals: { __dirname: 'readonly' } } },
  {
    rules: {
      'import/order': [
        'error',
        {
          alphabetize: { order: 'asc', caseInsensitive: true },
          groups: ['builtin', 'external', 'internal', 'parent', 'sibling', 'index'],
          'newlines-between': 'always',
        },
      ],
    },
  },
]);
