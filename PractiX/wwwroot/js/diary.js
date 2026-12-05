(() => {
  const $ = id => document.getElementById(id);
  const done = $('done'), result = $('result'), hours = $('hours');

  // Подсказка о пустых полях и кнопка отправки обновляются во время ввода
  function check() {
    if (!$('send')) return;
    const h = Number(hours.value);
    const noResult = !result.value.trim();
    const noHours = !(Number.isInteger(h) && h >= 1 && h <= 60);
    const missing = [noResult && 'результат работы', noHours && 'количество часов'].filter(Boolean);
    result.classList.toggle('warn', noResult);
    hours.classList.toggle('warn', noHours);
    $('send').disabled = missing.length > 0;
    $('alert').hidden = missing.length === 0;
    $('alert-title').textContent = missing.length === 2 ? 'Не заполнены 2 поля' : 'Не заполнено 1 поле';
    $('alert-text').textContent = missing.join(' и ');
  }

  result.addEventListener('input', check);
  hours.addEventListener('input', check);

  $('use-draft')?.addEventListener('click', () => {
    const text = [...document.querySelectorAll('#ai-text p')].map(p => p.textContent.trim()).join('\n\n');
    if (done.value.trim() && !confirm('Заменить текст в поле «Что сделал(а)»?')) return;
    done.value = text;
    done.focus();
  });
})();
