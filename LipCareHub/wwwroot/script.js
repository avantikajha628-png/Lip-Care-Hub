(() => {
  const homeScreen = document.getElementById('home');
  const quizScreen = document.getElementById('quiz');
  const resultScreen = document.getElementById('result');

  const startBtn = document.getElementById('startBtn');
  const quizBackArrow = document.getElementById('quizBackArrow');
  const resultBackArrow = document.getElementById('resultBackArrow');
  const retakeBtn = document.getElementById('retakeBtn');

  const steps = Array.from(document.querySelectorAll('.quiz-step'));
  const swatches = Array.from(document.querySelectorAll('.swatch'));

  const answers = { lipType: null, needSpf: null, wantTint: null, flavor: null };
  const fieldOrder = ['lipType', 'needSpf', 'wantTint', 'flavor'];
  let currentStep = 0;

  function showScreen(screen) {
    [homeScreen, quizScreen, resultScreen].forEach(s => s.classList.remove('active'));
    screen.classList.add('active');
  }

  function renderStep() {
    steps.forEach((step, i) => step.classList.toggle('active', i === currentStep));
    swatches.forEach((sw, i) => {
      sw.classList.remove('done', 'current');
      if (i < currentStep) sw.classList.add('done');
      if (i === currentStep) sw.classList.add('current');
    });
  }

  function resetQuiz() {
    currentStep = 0;
    fieldOrder.forEach(f => answers[f] = null);
    document.querySelectorAll('.option.selected').forEach(el => el.classList.remove('selected'));
    renderStep();
  }

  startBtn.addEventListener('click', () => {
    resetQuiz();
    showScreen(quizScreen);
  });

  // Back arrow: previous question, or home if on the first one
  quizBackArrow.addEventListener('click', () => {
    if (currentStep === 0) {
      showScreen(homeScreen);
    } else {
      currentStep -= 1;
      renderStep();
    }
  });

  // Back arrow on result: return to last question to change an answer
  resultBackArrow.addEventListener('click', () => {
    currentStep = steps.length - 1;
    renderStep();
    showScreen(quizScreen);
  });

  retakeBtn.addEventListener('click', () => {
    resetQuiz();
    showScreen(quizScreen);
  });

  // Handle option selection for every question
  steps.forEach(step => {
    const optionsWrap = step.querySelector('.options');
    const field = optionsWrap.dataset.field;

    optionsWrap.addEventListener('click', (e) => {
      const btn = e.target.closest('.option');
      if (!btn) return;

      optionsWrap.querySelectorAll('.option').forEach(o => o.classList.remove('selected'));
      btn.classList.add('selected');

      let value = btn.dataset.value;
      if (value === 'true') value = true;
      if (value === 'false') value = false;
      answers[field] = value;

      // Auto-advance after a short delay
      setTimeout(() => {
        if (currentStep < steps.length - 1) {
          currentStep += 1;
          renderStep();
        } else {
          submitQuiz();
        }
      }, 220);
    });
  });

  async function submitQuiz() {
    try {
      const res = await fetch('/api/recommend', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(answers)
      });

      if (!res.ok) throw new Error('Request failed');
      const product = await res.json();
      renderResult(product);
      showScreen(resultScreen);
    } catch (err) {
      console.error(err);
      alert('Could not fetch a recommendation. Please make sure the server is running and try again.');
    }
  }

  function renderResult(product) {
    document.getElementById('resultName').textContent = product.name;
    document.getElementById('resultPrice').textContent = `₹${Number(product.price).toFixed(0)}`;

    const icon = document.getElementById('balmIcon');
    icon.style.setProperty('--icon-color', product.color);

    const ingredientsEl = document.getElementById('resultIngredients');
    ingredientsEl.innerHTML = '';
    product.ingredients.forEach(i => {
      const li = document.createElement('li');
      li.textContent = i;
      ingredientsEl.appendChild(li);
    });

    const benefitsEl = document.getElementById('resultBenefits');
    benefitsEl.innerHTML = '';
    product.benefits.forEach(b => {
      const li = document.createElement('li');
      li.textContent = b;
      benefitsEl.appendChild(li);
    });
  }

  // Initial state
  renderStep();
})();
