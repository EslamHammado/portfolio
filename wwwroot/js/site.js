{
  // Booking demo: sends a pretend request through the steps and stops at the first one that fails.
  // Without JavaScript the form stays hidden and the steps read as a plain list.
  const form = document.querySelector('.booking');
  if (form) {
    const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
    const steps = [...document.querySelectorAll('.steps li')];
    const [code, message] = form.querySelector('.result').children;
    const texts = steps.map(step => step.querySelector('.what').textContent);
    let run = 0;

    const show = (step, state, label) => {
      step.dataset.state = state;
      step.querySelector('.state').textContent = label;
    };
    const reset = () => {
      run++;
      steps.forEach((step, i) => {
        show(step, '', '');
        step.querySelector('.what').textContent = texts[i];
      });
      form.dataset.state = '';
      code.textContent = '';
      message.textContent = form.dataset.ready;
    };

    form.hidden = false;
    form.addEventListener('change', reset);
    form.addEventListener('submit', async event => {
      event.preventDefault();
      reset();
      const current = run;
      const answers = new FormData(form);
      for (const [i, step] of steps.entries()) {
        if (!calm) await new Promise(done => setTimeout(done, 220));
        if (current !== run) return;
        if (answers.get(step.dataset.key) === 'fails') {
          show(step, 'stopped', form.dataset.stopped);
          step.querySelector('.what').textContent = step.dataset.stopped;
          steps.slice(i + 1).forEach(rest => show(rest, 'missed', form.dataset.missed));
          form.dataset.state = 'stopped';
          code.textContent = step.dataset.code;
          message.textContent = step.dataset.stopped;
          return;
        }
        show(step, 'passed', form.dataset.passed);
      }
      form.dataset.state = 'passed';
      code.textContent = '201 Created';
      message.textContent = form.dataset.done;
    });
  }

  // Copy the email address
  const copy = document.querySelector('.copy');
  if (copy && navigator.clipboard) {
    const label = copy.textContent;
    copy.hidden = false;
    copy.addEventListener('click', async () => {
      await navigator.clipboard.writeText(copy.previousElementSibling.textContent);
      copy.textContent = copy.dataset.copied;
      setTimeout(() => { copy.textContent = label; }, 2000);
    });
  }
}
