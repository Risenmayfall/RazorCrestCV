(() => {
  const mobile = navigator.maxTouchPoints > 0 &&
    (matchMedia('(pointer: coarse)').matches || /Android|iPhone|iPad|iPod/i.test(navigator.userAgent));
  if (!mobile) return;
  document.documentElement.classList.add('mobile-layout');

  const profile = window.RazorProfile;
  if (!profile || !Array.isArray(profile.sections)) return;
  const sections = profile.sections;
  document.querySelector('#mobile-heading span').textContent = `${profile.displayName} · ${profile.role}`;
  const status = document.getElementById('mobile-status');
  const skip = document.getElementById('mobile-skip');
  const panel = document.getElementById('mobile-record');
  const buttons = [...document.querySelectorAll('#mobile-nav button')];
  const openTimes = [3100, 2950, 1700], closeTimes = [3200, 3650, 1850];
  let unity, selected = -1, introTimer;
  const send = (method, value) => value === undefined
    ? unity.SendMessage('Razor Crest cockpit', method)
    : unity.SendMessage('Razor Crest cockpit', method, value);
  const enableNav = enabled => buttons.forEach(b => { b.disabled = !enabled; });
  const ready = () => {
    clearTimeout(introTimer); skip.hidden = true;
    status.textContent = 'Bir bölüme dokun'; enableNav(true);
  };
  function showRecord(index) {
    if (selected !== index) return;
    const heading = document.createElement('div'); heading.className = 'record-heading';
    const title = document.createElement('h2'); title.textContent = sections[index].title;
    const close = document.createElement('button'); close.className = 'close-record';
    close.type = 'button'; close.textContent = '×'; close.setAttribute('aria-label', 'Bölümü kapat');
    close.onclick = () => {
      send('Close'); panel.hidden = true; selected = -1; enableNav(false);
      buttons.forEach(b => b.setAttribute('aria-pressed', 'false'));
      status.textContent = 'Kokpite dönülüyor';
      setTimeout(() => { status.textContent = 'Bir bölüme dokun'; enableNav(true); }, closeTimes[index]);
    };
    heading.append(title, close); panel.replaceChildren(heading);
    if (sections[index].introduction) {
      const intro = document.createElement('p'); intro.textContent = sections[index].introduction; panel.append(intro);
    }
    (sections[index].records || []).filter(Boolean).forEach(({ title: name, detail, link, hideSubmenu }) => {
      const expandable = !!detail && !link && !hideSubmenu;
      const row = document.createElement(expandable ? 'details' : 'div');
      if (!expandable) row.className = 'record-line';
      const label = document.createElement(expandable ? 'summary' : 'strong');
      label.textContent = name; row.append(label);
      if (detail) { const p = document.createElement('p'); p.textContent = detail; row.append(p); }
      if (link && /^(https?:|mailto:)/i.test(link)) {
        const a = document.createElement('a'); a.href = link;
        a.textContent = link.startsWith('mailto:') ? 'E-posta gönder' : 'Bağlantıyı aç'; row.append(a);
      }
      panel.append(row);
    });
    panel.hidden = false; status.textContent = 'Holografik kayıt';
  }
  enableNav(false);
  buttons.forEach((b, index) => { b.onclick = () => {
    if (!unity || selected !== -1) return;
    selected = index; send('Select', index); enableNav(false);
    buttons.forEach((button, i) => button.setAttribute('aria-pressed', String(i === index)));
    status.textContent = 'Kayıt açılıyor';
    setTimeout(() => showRecord(index), openTimes[index]);
  }; });
  skip.onclick = () => { if (unity) { send('EndIntro'); ready(); } };
  window.RazorMobile = { start(instance) {
    unity = instance; status.textContent = 'Sinematik giriş oynatılıyor';
    introTimer = setTimeout(ready, 6800);
  }};
})();
