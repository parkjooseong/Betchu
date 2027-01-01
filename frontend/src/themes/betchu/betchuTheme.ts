import { defineTheme } from '@astryxdesign/core/theme';
import { neutralTheme } from '@astryxdesign/theme-neutral/built';

import { colors } from '../../theme/tokens';

export const colorModes = ['light'];
export const betchuTheme = defineTheme({
  name: 'betchu',
  extends: neutralTheme,
  tokens: {
    '--color-accent': colors.brandStrong,
    '--font-family-body': '"Cafe24 Ssurround", "Malgun Gothic", sans-serif',
    '--font-family-heading': '"Cafe24 Ssurround", "Malgun Gothic", sans-serif',
    '--radius-element': '1.5rem',
    '--radius-container': '2rem',
  },
});
