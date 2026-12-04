import path from 'path';
import { defineConfig, Plugin } from 'vitest/config';
import react from '@vitejs/plugin-react';

function stubCss(): Plugin {
  return {
    name: 'stub-css-for-tests',
    enforce: 'pre',
    load(id) {
      const cleanId = id.split('?')[0];
      if (!cleanId.endsWith('.css'))
        return null;

      // Return a plain JS module with no source map so the debugger
      // never tries to parse CSS sourceMappingURL comments.
      if (cleanId.endsWith('.module.css')) {
        return {
          code: `
            const handler = {
              get: (_t, key) => (typeof key === 'string' ? key : undefined),
            };
            export default new Proxy({}, handler);
          `,
          map: { version: 3, sources: [], names: [], mappings: '' },
        };
      }

      return {
        code: 'export default {};',
        map: { version: 3, sources: [], names: [], mappings: '' },
      };
    },
  };
}

export default defineConfig({
  plugins: [stubCss(), react()],
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
    globals: false,
    css: false,
    server: {
      deps: {
        inline: [],
      },
    },
  },
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
});
