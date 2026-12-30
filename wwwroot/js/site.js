{
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;

  // Kuwait clock in the header
  const clock = document.querySelector('.clock');
  if (clock) {
    const time = new Intl.DateTimeFormat('en-GB', { hour: '2-digit', minute: '2-digit', timeZone: 'Asia/Kuwait' });
    const tick = () => { clock.textContent = time.format(new Date()); };
    tick();
    setInterval(tick, 10000);
  }

  // Chat: without JavaScript every answer is visible. With it, visitors ask one at a time.
  const messages = document.querySelector('.messages');
  const ask = document.querySelector('.ask');
  if (messages && ask) {
    const answers = [...messages.querySelectorAll('.answered')];
    answers.forEach(a => a.remove());
    ask.hidden = false;
    ask.querySelectorAll('button').forEach((button, i) => button.addEventListener('click', () => {
      const [question, answer] = answers[i].children;
      messages.append(question);
      const next = button.nextElementSibling || ask.querySelector('button');
      button.remove();
      if (ask.querySelector('button')) next.focus({ preventScroll: true }); else ask.hidden = true;
      const typing = document.createElement('p');
      typing.className = 'me typing';
      typing.setAttribute('aria-hidden', 'true');
      typing.innerHTML = '<i></i><i></i><i></i>';
      messages.append(typing);
      setTimeout(() => typing.replaceWith(answer), calm ? 0 : 700);
    }));
  }

  // Statement: words light up as the section scrolls through the screen
  const section = document.querySelector('.statement');
  const words = [];
  if (section && !calm) {
    const p = section.firstElementChild;
    const parts = p.textContent.trim().split(/\s+/);
    p.textContent = '';
    parts.forEach((part, i) => {
      const span = document.createElement('span');
      span.textContent = part;
      words.push(span);
      p.append(i ? ' ' : '', span);
    });
  }

  const bar = document.querySelector('.progress');
  let queued = false;
  const update = () => {
    queued = false;
    const root = document.documentElement;
    bar.style.transform = `scaleX(${scrollY / Math.max(1, root.scrollHeight - innerHeight)})`;
    if (words.length) {
      const box = section.getBoundingClientRect();
      const done = (innerHeight * 0.75 - box.top) / (box.height * 0.8);
      words.forEach((word, i) => word.classList.toggle('lit', done > i / words.length));
    }
  };
  const queue = () => { if (!queued) { queued = true; requestAnimationFrame(update); } };
  addEventListener('scroll', queue, { passive: true });
  addEventListener('resize', queue);
  update();
}
