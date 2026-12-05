(() => {
  const $ = id => document.getElementById(id);
  const chat = $('ai-chat'), fab = $('ai-fab'), log = $('ai-log'), input = $('ai-input');

  function toggle(open) {
    chat.hidden = !open;
    fab.setAttribute('aria-expanded', open);
    (open ? input : fab).focus();
  }

  function add(tag, cls, text, parent = log) {
    const el = document.createElement(tag);
    el.className = cls;
    if (text) el.textContent = text;
    parent.appendChild(el);
    return el;
  }

  async function ask(question) {
    add('div', 'ai-msg me', question);
    try {
      const res = await fetch('?handler=Advice&q=' + encodeURIComponent(question));
      if (!res.ok) throw new Error(res.status);
      const data = await res.json();
      const box = add('div', 'ai-msg', data.text);
      data.skills.forEach(s => add('div', s.has ? 'has' : 'miss', (s.has ? '✓ ' : '✗ ') + s.name, box));
      if (data.sources.length) add('strong', '', 'Бесплатные материалы:', box);
      data.sources.forEach(s => {
        const a = add('a', '', s.skill + ': ' + s.title + ' ↗', box);
        a.href = s.url;
        a.target = '_blank';
        a.rel = 'noopener';
      });
    } catch {
      add('div', 'ai-msg', 'Не получилось получить ответ. Попробуй ещё раз.');
    }
    log.scrollTop = log.scrollHeight;
  }

  fab.addEventListener('click', () => toggle(chat.hidden));
  $('ai-close').addEventListener('click', () => toggle(false));
  document.addEventListener('keydown', e => { if (e.key === 'Escape' && !chat.hidden) toggle(false); });
  document.querySelectorAll('.ai-chips button').forEach(b => b.addEventListener('click', () => ask(b.textContent)));
  $('ai-form').addEventListener('submit', e => {
    e.preventDefault();
    const q = input.value.trim();
    if (!q) return;
    input.value = '';
    ask(q);
  });
})();
