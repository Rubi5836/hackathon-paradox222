// Импорт CSV: кнопки «Выбрать/Заменить CSV», перетаскивание файла и автоматическая отправка.
(function () {
  var input = document.getElementById('csv-input');
  var zone = document.getElementById('dropzone');
  if (!input || !zone) return;
  var form = input.form;

  document.querySelectorAll('[data-pick]').forEach(function (btn) {
    btn.addEventListener('click', function () { input.click(); });
  });

  input.addEventListener('change', function () {
    if (input.files.length) form.submit();
  });

  ['dragenter', 'dragover'].forEach(function (name) {
    zone.addEventListener(name, function (e) { e.preventDefault(); zone.classList.add('drag'); });
  });
  ['dragleave', 'drop'].forEach(function (name) {
    zone.addEventListener(name, function (e) { e.preventDefault(); zone.classList.remove('drag'); });
  });
  zone.addEventListener('drop', function (e) {
    if (e.dataTransfer && e.dataTransfer.files.length) {
      input.files = e.dataTransfer.files;
      form.submit();
    }
  });
})();
