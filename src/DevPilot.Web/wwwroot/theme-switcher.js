/* QSA-derived theme behavior, independent of application data. */
(() => {
  const root = document.documentElement;
  const key = root.dataset.themeKey || 'qsa-ui-demo-theme';
  const valid = t => t === 'light' || t === 'dark';
  const safeGet = () => { try { return localStorage.getItem(key); } catch { return null; } };
  function applyTheme(theme, persist = false) {
    const t = valid(theme) ? theme : 'dark';
    root.dataset.theme = t;
    if (persist) { try { localStorage.setItem(key, t); } catch {} }
    document.querySelectorAll('[data-theme-toggle]').forEach(button => {
      button.textContent = t === 'dark' ? '☀ Light' : '☾ Dark';
      button.setAttribute('aria-label', t === 'dark' ? 'Switch to light theme' : 'Switch to dark theme');
      button.setAttribute('aria-pressed', String(t === 'dark'));
    });
  }
  applyTheme(safeGet() || root.dataset.theme);
  document.addEventListener('DOMContentLoaded', () => {
    applyTheme(root.dataset.theme);
    document.addEventListener('click', e => {
      const button = e.target.closest('button');
      if (!button) return;
      if (button.hasAttribute('data-theme-toggle')) applyTheme(root.dataset.theme === 'dark' ? 'light' : 'dark', true);
      if (button.hasAttribute('data-rail-toggle')) {
        const shell = document.querySelector('.shell');
        if (!shell) return;
        const hidden = shell.classList.toggle('rail-hidden');
        button.textContent = hidden ? 'Show projects' : 'Hide projects';
        button.setAttribute('aria-expanded', String(!hidden));
      }
    });
  });
})();
