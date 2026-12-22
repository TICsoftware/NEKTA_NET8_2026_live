 document.documentElement.classList.remove('no-js');

  const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  if (prefersReducedMotion) {
    // Skip motion entirely — just show everything in its resting state.
    gsap.set('.plate, .deco-left, .deco-right', { opacity: 1, x: 0, y: 0, scale: 1, rotate: 0 });
  } else {
    gsap.registerPlugin(ScrollTrigger);

    const plates    = gsap.utils.toArray('.plate');
  const decoLeft = document.querySelector('.deco-left');
  const decoRight= document.querySelector('.deco-right');

  /* ---------- plates: staggered pop-in with a slight overshoot ---------- */
  if (plates.length) {
  gsap.set(plates, { opacity: 0, y: 40, scale: .8, rotate: () => gsap.utils.random(-8, 8) });

  gsap.to(plates, {
    opacity: 1,
    y: 0,
    scale: 1,
    rotate: 0,
    duration: .8,
    ease: 'back.out(1.6)',
    stagger: { each: 0.06, from: 'start', grid: 'auto' },
    scrollTrigger: {
      trigger: '.plate-grid',
      start: 'top 85%',
      once: true
    }
  });

  /* ---------- plates: magnetic hover / tap ---------- */
  plates.forEach((plate) => {
    const img = plate.querySelector('.plate-img');
    const hoverIn = () => {
      gsap.to(plate, { scale: 1.08, y: -10, rotate: gsap.utils.random(-4, 4), duration: .35, ease: 'power2.out' });
      if (img) gsap.to(img,   { boxShadow: '0 16px 22px rgba(140,100,50,.28)', duration: .35 });
    };
    const hoverOut = () => {
      gsap.to(plate, { scale: 1, y: 0, rotate: 0, duration: .5, ease: 'elastic.out(1, 0.5)' });
    };
    plate.addEventListener('mouseenter', hoverIn);
    plate.addEventListener('mouseleave', hoverOut);
    plate.addEventListener('touchstart', hoverIn, { passive: true });
    plate.addEventListener('touchend', hoverOut, { passive: true });
  });
  }

  /* ---------- decorative food images: float in + idle bob ---------- */
  if (decoLeft || decoRight) {
  if (decoLeft) gsap.set(decoLeft,  { opacity: 0, x: -60, rotate: -16 });
  if (decoRight) gsap.set(decoRight, { opacity: 0, x: 60,  rotate: 16 });

  const decoTl = gsap.timeline({ scrollTrigger: { trigger: '.plates-section', start: 'top 70%' } });
  if (decoLeft) decoTl.to(decoLeft,  { opacity: 1, x: 0, rotate: -6, duration: 1, ease: 'power3.out' });
  if (decoRight) decoTl.to(decoRight, { opacity: 1, x: 0, rotate: 8,  duration: 1, ease: 'power3.out' }, '-=.8');

  if (decoLeft) gsap.to(decoLeft,  { y: -14, duration: 2.6, ease: 'sine.inOut', repeat: -1, yoyo: true, delay: 1 });
  if (decoRight) gsap.to(decoRight, { y: 14,  duration: 2.8, ease: 'sine.inOut', repeat: -1, yoyo: true, delay: 1.2 });
  }

  /*background curve line: gentle parallax drift on scroll ---------- */

  } // end reduced-motion check


  // ----------  Read more funtionality----------  //
    const readMoreBtn = document.getElementById('avReadMoreBtn');
  const avContent   = document.getElementById('avContent');
  if (readMoreBtn && avContent) {
  const readMoreLabel = readMoreBtn.querySelector('.av-read-more-text');

  readMoreBtn.addEventListener('click', () => {
    const isExpanded = avContent.classList.toggle('is-expanded');
    readMoreBtn.setAttribute('aria-expanded', isExpanded);
    if (readMoreLabel) readMoreLabel.textContent = isExpanded ? 'Read Less' : 'Read More';
  });
  }
   // ----------  Read more funtionality----------  //






  // ----------  Accrodian section ---------- //

// ----------  Accrodian section ---------- //

  /* ---------------- accordion toggle (only one item open at a time) ---------------- */
  const allAccItems = document.querySelectorAll('[data-acc-item]');

  function openAccItem(item) {
    if (!item) return;
    allAccItems.forEach((el) => el.classList.remove('is-open'));
    item.classList.add('is-open');
  }

  function toggleAccItem(item) {
    const wasOpen = item.classList.contains('is-open');
    allAccItems.forEach((el) => el.classList.remove('is-open'));
    if (!wasOpen) item.classList.add('is-open');
  }

  document.querySelectorAll('[data-acc-toggle]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const item = btn.closest('[data-acc-item]');
      toggleAccItem(item);
    });
  });

  /* ---------------- open accordion item from a logo/plate click ---------------- */
/* ---------------- open accordion item from a logo/plate click ---------------- */
document.querySelectorAll('[data-acc-target]').forEach((trigger) => {
    trigger.addEventListener('click', () => {
      const targetId = trigger.getAttribute('data-acc-target');
      const targetItem = document.querySelector(`[data-acc-item][data-acc-id="${targetId}"]`);
      if (!targetItem) return;

      openAccItem(targetItem);

      // wait for the .5s panel transition (open + any other panel collapsing) to finish
      // before measuring scroll position — otherwise the layout shift after
      // collapse/expand pushes the header out of view.
      setTimeout(() => {
        targetItem.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }, 550); // matches .acc-panel's 0.5s transition + small buffer
    });
});

  /* ---------------- generic media slider ---------------- */
  class AccSlider {
    constructor(root) {
      this.media = root; // the .acc-media wrapper
      this.sliderEl = root.querySelector('.acc-slider');
      this.slides = Array.from(root.querySelectorAll('.acc-slide'));
      this.dotsWrap = root.querySelector('[data-slider-dots]');
      this.prevBtn = root.querySelector('[data-slider-prev]');
      this.nextBtn = root.querySelector('[data-slider-next]');

      this.perView = Math.max(1, parseInt(root.dataset.perView, 10) || 1);
      this.pageIndex = 0;

      this.init();
    }

    init() {
      const count = this.slides.length;
      const pageCount = Math.ceil(count / this.perView);

      // expose per-view to CSS so slide widths divide the track correctly
      this.media.setAttribute('data-per-view', String(Math.min(this.perView, count) || 1));

      // not enough slides to page through — show them all, no nav
      if (pageCount <= 1) {
        this.media.classList.add('is-nav-hidden');
        return;
      }

      this.pageCount = pageCount;

      // build one dot per page (not per slide)
      if (this.dotsWrap) {
        for (let i = 0; i < pageCount; i++) {
          const dot = document.createElement('button');
          dot.className = 'acc-dot' + (i === 0 ? ' is-active' : '');
          dot.type = 'button';
          dot.setAttribute('aria-label', 'Go to slide ' + (i + 1));
          dot.addEventListener('click', () => this.goTo(i));
          this.dotsWrap.appendChild(dot);
        }
      }

      if (this.prevBtn) this.prevBtn.addEventListener('click', () => this.goTo(this.pageIndex - 1));
      if (this.nextBtn) this.nextBtn.addEventListener('click', () => this.goTo(this.pageIndex + 1));

      this.update();
    }

    goTo(newIndex) {
      // no loop: stay on the first/last page
      this.pageIndex = Math.max(0, Math.min(newIndex, this.pageCount - 1));
      this.update();
    }

    update() {
      // stop at the last full view so an odd slide count never leaves a blank space
      const firstVisible = Math.min(this.pageIndex * this.perView, this.slides.length - this.perView);
      if (this.sliderEl) {
        this.sliderEl.style.setProperty('--slider-offset', `-${firstVisible * (100 / this.perView)}%`);
      }
      if (this.dotsWrap) {
        Array.from(this.dotsWrap.children).forEach((dot, i) => {
          dot.classList.toggle('is-active', i === this.pageIndex);
        });
      }
      // mark the arrow as unavailable at either end
      if (this.prevBtn) this.prevBtn.setAttribute('aria-disabled', String(this.pageIndex === 0));
      if (this.nextBtn) this.nextBtn.setAttribute('aria-disabled', String(this.pageIndex === this.pageCount - 1));
      // pause videos on slides that have scrolled out of the current page
      const lastVisible = firstVisible + this.perView - 1;
      this.slides.forEach((slide, i) => {
        const video = slide.querySelector('video');
        if (video && (i < firstVisible || i > lastVisible)) {
          video.pause();
          slide.classList.remove('is-playing');
        }
      });
    }
  }

  document.querySelectorAll('.acc-media').forEach((mediaEl) => new AccSlider(mediaEl));

  /* ---------------- video play buttons ---------------- */
  document.querySelectorAll('[data-play-video]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const slide = btn.closest('.acc-slide');
      const video = slide.querySelector('video');
      video.play();
      slide.classList.add('is-playing');
      video.addEventListener('pause', () => slide.classList.remove('is-playing'));
      video.addEventListener('ended', () => slide.classList.remove('is-playing'));
    });
  });

  // ----------  Accrodian section ---------- //