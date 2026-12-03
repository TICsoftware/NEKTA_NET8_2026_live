document.addEventListener("DOMContentLoaded", () => {
  const gallery = document.querySelector(".story-gallery");
  if (!gallery) return;

  const center = gallery.querySelector(".gallery-center");
  const left = gallery.querySelector(".gallery-left");
  const right = gallery.querySelector(".gallery-right");
  const galleryLeft = gallery.querySelector(".story-gallery-left");
  const turmeric = gallery.querySelector(".story-turmuric");
  const leaf = gallery.querySelector(".story-leaf");

  if (center) gsap.set(center, { scale: 0.65, rotate: 0, opacity: 0 });
  if (left) gsap.set(left, { x: -200, y: 80, rotate: -35, opacity: 0 });
  if (right) gsap.set(right, { x: 200, y: 80, rotate: 35, opacity: 0 });
  if (galleryLeft) gsap.set(galleryLeft, { x: -150, opacity: 0, rotate: -15 });
  if (turmeric) gsap.set(turmeric, { x: 150, y: -50, opacity: 0, rotate: 20 });
  if (leaf) gsap.set(leaf, { x: 100, y: 60, opacity: 0, rotate: -20 });

  if (!center && !left && !right && !galleryLeft && !turmeric && !leaf) return;

  const tl = gsap.timeline({
    scrollTrigger: {
      trigger: gallery,
      start: "top 50%",
      toggleActions: "play none none reverse",
    },
  });

  if (center) {
    tl.to(center, {
      scale: 1,
      opacity: 1,
      duration: 1,
      ease: "power4.out",
    });
  }

  if (left) {
    tl.to(
      left,
      {
        x: 0,
        y: 0,
        rotate: -8,
        opacity: 1,
        duration: 1,
        ease: "power4.out",
      },
      "-=0.7",
    );
  }

  if (right) {
    tl.to(
      right,
      {
        x: 0,
        y: 0,
        rotate: 8,
        opacity: 1,
        duration: 1,
        ease: "power4.out",
      },
      "-=1",
    );
  }

  if (galleryLeft) {
    tl.to(
      galleryLeft,
      {
        x: 0,
        opacity: 1,
        rotate: 0,
        duration: 0.9,
        ease: "power3.out",
      },
      "-=0.4",
    );
  }

  if (turmeric) {
    tl.to(
      turmeric,
      {
        x: 0,
        y: 0,
        opacity: 1,
        rotate: 0,
        duration: 0.9,
        ease: "power3.out",
      },
      "-=0.6",
    );
  }

  if (leaf) {
    tl.to(
      leaf,
      {
        x: 0,
        y: 0,
        opacity: 1,
        rotate: 0,
        duration: 0.9,
        ease: "power3.out",
      },
      "-=0.7",
    );
  }
});
