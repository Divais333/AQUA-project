// vite.config.js
import { defineConfig } from "file:///Users/simon/Library/CloudStorage/Dropbox/Coding/RAGEMP/GTA5AQUA/cef/node_modules/vite/dist/node/index.js";
import { svelte } from "file:///Users/simon/Library/CloudStorage/Dropbox/Coding/RAGEMP/GTA5AQUA/cef/node_modules/@sveltejs/vite-plugin-svelte/src/index.js";
import path from "path";
var __vite_injected_original_dirname = "/Users/simon/Library/CloudStorage/Dropbox/Coding/RAGEMP/GTA5AQUA/cef";
var vite_config_default = defineConfig({
  build: {
    outDir: "../../client_packages/cef",
    rollupOptions: {
      input: {
        main: path.resolve(__vite_injected_original_dirname, "index.html"),
        mapeditor: path.resolve(__vite_injected_original_dirname, "mapeditor.html")
      },
      external: ["api/rage", "api/functions", "router"]
    }
  },
  plugins: [
    svelte({
      onwarn: (warning, handler) => {
        if (warning.code.startsWith("a11y-"))
          return;
        handler(warning);
      }
    })
  ],
  resolve: {
    alias: {
      "@": path.resolve(__vite_injected_original_dirname, "./src"),
      "@api": path.resolve(__vite_injected_original_dirname, "./src/api"),
      "@components": path.resolve(__vite_injected_original_dirname, "./src/components"),
      "@fonts": path.resolve(__vite_injected_original_dirname, "./src/fonts"),
      "@json": path.resolve(__vite_injected_original_dirname, "./src/json"),
      "@popups": path.resolve(__vite_injected_original_dirname, "./src/popups"),
      "@router": path.resolve(__vite_injected_original_dirname, "./src/router.js"),
      "@store": path.resolve(__vite_injected_original_dirname, "./src/store"),
      "@styles": path.resolve(__vite_injected_original_dirname, "./src/styles"),
      "@aquafonts": path.resolve(__vite_injected_original_dirname, "./src/aquafonts"),
      "@views": path.resolve(__vite_injected_original_dirname, "./src/views")
    }
  }
});
export {
  vite_config_default as default
};
//# sourceMappingURL=data:application/json;base64,ewogICJ2ZXJzaW9uIjogMywKICAic291cmNlcyI6IFsidml0ZS5jb25maWcuanMiXSwKICAic291cmNlc0NvbnRlbnQiOiBbImNvbnN0IF9fdml0ZV9pbmplY3RlZF9vcmlnaW5hbF9kaXJuYW1lID0gXCIvVXNlcnMvc2ltb24vTGlicmFyeS9DbG91ZFN0b3JhZ2UvRHJvcGJveC9Db2RpbmcvUkFHRU1QL0dUQTVBUVVBL2NlZlwiO2NvbnN0IF9fdml0ZV9pbmplY3RlZF9vcmlnaW5hbF9maWxlbmFtZSA9IFwiL1VzZXJzL3NpbW9uL0xpYnJhcnkvQ2xvdWRTdG9yYWdlL0Ryb3Bib3gvQ29kaW5nL1JBR0VNUC9HVEE1QVFVQS9jZWYvdml0ZS5jb25maWcuanNcIjtjb25zdCBfX3ZpdGVfaW5qZWN0ZWRfb3JpZ2luYWxfaW1wb3J0X21ldGFfdXJsID0gXCJmaWxlOi8vL1VzZXJzL3NpbW9uL0xpYnJhcnkvQ2xvdWRTdG9yYWdlL0Ryb3Bib3gvQ29kaW5nL1JBR0VNUC9HVEE1QVFVQS9jZWYvdml0ZS5jb25maWcuanNcIjtpbXBvcnQgeyBkZWZpbmVDb25maWcgfSBmcm9tICd2aXRlJ1xuaW1wb3J0IHsgc3ZlbHRlIH0gZnJvbSAnQHN2ZWx0ZWpzL3ZpdGUtcGx1Z2luLXN2ZWx0ZSdcbmltcG9ydCBwYXRoIGZyb20gJ3BhdGgnXG5cbmV4cG9ydCBkZWZhdWx0IGRlZmluZUNvbmZpZyh7XG5cdGJ1aWxkOiB7XG5cdFx0b3V0RGlyOiAnLi4vLi4vY2xpZW50X3BhY2thZ2VzL2NlZicsXG5cdFx0cm9sbHVwT3B0aW9uczoge1xuXHRcdFx0aW5wdXQ6IHtcblx0XHRcdFx0bWFpbjogcGF0aC5yZXNvbHZlKF9fZGlybmFtZSwgJ2luZGV4Lmh0bWwnKSxcblx0XHRcdFx0bWFwZWRpdG9yOiBwYXRoLnJlc29sdmUoX19kaXJuYW1lLCAnbWFwZWRpdG9yLmh0bWwnKVxuXHRcdFx0fSxcblx0XHRcdGV4dGVybmFsOiBbJ2FwaS9yYWdlJywgJ2FwaS9mdW5jdGlvbnMnLCAncm91dGVyJ11cblx0XHR9XG5cdH0sXG5cdHBsdWdpbnM6IFtcblx0XHRzdmVsdGUoe1xuXHRcdFx0b253YXJuOiAod2FybmluZywgaGFuZGxlcikgPT4ge1xuXHRcdFx0XHRpZiAod2FybmluZy5jb2RlLnN0YXJ0c1dpdGgoJ2ExMXktJykpIHJldHVyblxuXHRcdFx0XHRoYW5kbGVyKHdhcm5pbmcpXG5cdFx0XHR9XG5cdFx0fSlcblx0XSxcblx0cmVzb2x2ZToge1xuXHRcdGFsaWFzOiB7XG5cdFx0XHQnQCc6IHBhdGgucmVzb2x2ZShfX2Rpcm5hbWUsICcuL3NyYycpLFxuXHRcdFx0J0BhcGknOiBwYXRoLnJlc29sdmUoX19kaXJuYW1lLCAnLi9zcmMvYXBpJyksXG5cdFx0XHQnQGNvbXBvbmVudHMnOiBwYXRoLnJlc29sdmUoX19kaXJuYW1lLCAnLi9zcmMvY29tcG9uZW50cycpLFxuXHRcdFx0J0Bmb250cyc6IHBhdGgucmVzb2x2ZShfX2Rpcm5hbWUsICcuL3NyYy9mb250cycpLFxuXHRcdFx0J0Bqc29uJzogcGF0aC5yZXNvbHZlKF9fZGlybmFtZSwgJy4vc3JjL2pzb24nKSxcblx0XHRcdCdAcG9wdXBzJzogcGF0aC5yZXNvbHZlKF9fZGlybmFtZSwgJy4vc3JjL3BvcHVwcycpLFxuXHRcdFx0J0Byb3V0ZXInOiBwYXRoLnJlc29sdmUoX19kaXJuYW1lLCAnLi9zcmMvcm91dGVyLmpzJyksXG5cdFx0XHQnQHN0b3JlJzogcGF0aC5yZXNvbHZlKF9fZGlybmFtZSwgJy4vc3JjL3N0b3JlJyksXG5cdFx0XHQnQHN0eWxlcyc6IHBhdGgucmVzb2x2ZShfX2Rpcm5hbWUsICcuL3NyYy9zdHlsZXMnKSxcblx0XHRcdCdAYXF1YWZvbnRzJzogcGF0aC5yZXNvbHZlKF9fZGlybmFtZSwgJy4vc3JjL2FxdWFmb250cycpLFxuXHRcdFx0J0B2aWV3cyc6IHBhdGgucmVzb2x2ZShfX2Rpcm5hbWUsICcuL3NyYy92aWV3cycpXG5cdFx0fVxuXHR9XG59KVxuIl0sCiAgIm1hcHBpbmdzIjogIjtBQUE4WCxTQUFTLG9CQUFvQjtBQUMzWixTQUFTLGNBQWM7QUFDdkIsT0FBTyxVQUFVO0FBRmpCLElBQU0sbUNBQW1DO0FBSXpDLElBQU8sc0JBQVEsYUFBYTtBQUFBLEVBQzNCLE9BQU87QUFBQSxJQUNOLFFBQVE7QUFBQSxJQUNSLGVBQWU7QUFBQSxNQUNkLE9BQU87QUFBQSxRQUNOLE1BQU0sS0FBSyxRQUFRLGtDQUFXLFlBQVk7QUFBQSxRQUMxQyxXQUFXLEtBQUssUUFBUSxrQ0FBVyxnQkFBZ0I7QUFBQSxNQUNwRDtBQUFBLE1BQ0EsVUFBVSxDQUFDLFlBQVksaUJBQWlCLFFBQVE7QUFBQSxJQUNqRDtBQUFBLEVBQ0Q7QUFBQSxFQUNBLFNBQVM7QUFBQSxJQUNSLE9BQU87QUFBQSxNQUNOLFFBQVEsQ0FBQyxTQUFTLFlBQVk7QUFDN0IsWUFBSSxRQUFRLEtBQUssV0FBVyxPQUFPO0FBQUc7QUFDdEMsZ0JBQVEsT0FBTztBQUFBLE1BQ2hCO0FBQUEsSUFDRCxDQUFDO0FBQUEsRUFDRjtBQUFBLEVBQ0EsU0FBUztBQUFBLElBQ1IsT0FBTztBQUFBLE1BQ04sS0FBSyxLQUFLLFFBQVEsa0NBQVcsT0FBTztBQUFBLE1BQ3BDLFFBQVEsS0FBSyxRQUFRLGtDQUFXLFdBQVc7QUFBQSxNQUMzQyxlQUFlLEtBQUssUUFBUSxrQ0FBVyxrQkFBa0I7QUFBQSxNQUN6RCxVQUFVLEtBQUssUUFBUSxrQ0FBVyxhQUFhO0FBQUEsTUFDL0MsU0FBUyxLQUFLLFFBQVEsa0NBQVcsWUFBWTtBQUFBLE1BQzdDLFdBQVcsS0FBSyxRQUFRLGtDQUFXLGNBQWM7QUFBQSxNQUNqRCxXQUFXLEtBQUssUUFBUSxrQ0FBVyxpQkFBaUI7QUFBQSxNQUNwRCxVQUFVLEtBQUssUUFBUSxrQ0FBVyxhQUFhO0FBQUEsTUFDL0MsV0FBVyxLQUFLLFFBQVEsa0NBQVcsY0FBYztBQUFBLE1BQ2pELGNBQWMsS0FBSyxRQUFRLGtDQUFXLGlCQUFpQjtBQUFBLE1BQ3ZELFVBQVUsS0FBSyxRQUFRLGtDQUFXLGFBQWE7QUFBQSxJQUNoRDtBQUFBLEVBQ0Q7QUFDRCxDQUFDOyIsCiAgIm5hbWVzIjogW10KfQo=
