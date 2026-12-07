/* ======================
   TESTIMONIAL SWIPER
====================== */

(function () {
    if (typeof Swiper === "undefined") return;

    const root = document.querySelector(".testimonialSwiper");
    const wrapper = root?.querySelector(".swiper-wrapper");
    const paginationEl = document.querySelector(".testimonial-pagination");
    if (!root || !wrapper) return;

    const DESKTOP_SLIDES_PER_VIEW = 3.5;
    const originalSlides = [
        ...wrapper.querySelectorAll(":scope > .swiper-slide"),
    ];
    const originalCount = originalSlides.length;
    if (!originalCount) return;

    const loopAdditionalSlides = Math.ceil(DESKTOP_SLIDES_PER_VIEW);
    const mobileSlidesPerView = 1.15;
    const tabletSlidesPerView = Math.min(
        1.8,
        Math.max(originalCount - 0.4, 1.1),
    );

    // Same count Swiper uses before it disables loop: rounded slidesPerView,
    // plus 1 when centeredSlides makes that number even, plus the loop buffer.
    function slidesRequiredForLoop(slidesPerView) {
        let perView = Math.ceil(Number(slidesPerView));
        if (perView % 2 === 0) perView += 1;
        const looped =
            Math.max(1, Math.ceil(perView / 2)) + loopAdditionalSlides;
        return perView + looped;
    }

    const requiredTotalSlides = Math.max(
        slidesRequiredForLoop(mobileSlidesPerView),
        slidesRequiredForLoop(tabletSlidesPerView),
        slidesRequiredForLoop(DESKTOP_SLIDES_PER_VIEW),
    );
    const loopEnabled = originalCount > 1;

    if (loopEnabled) {
        let cloneIndex = 0;
        // Add only complete sets of testimonials so the order never breaks
        // where the loop wraps (no repeated neighbours once there are enough).
        while (
            wrapper.querySelectorAll(":scope > .swiper-slide").length <
                requiredTotalSlides ||
            cloneIndex % originalCount !== 0
        ) {
            const clone = originalSlides[cloneIndex % originalCount].cloneNode(
                true,
            );
            clone.setAttribute("data-testimonial-clone", "true");
            clone.setAttribute("aria-hidden", "true");
            wrapper.appendChild(clone);
            cloneIndex += 1;
        }
    }

    const testimonialSwiper = new Swiper(root, {
        initialSlide: 0,
        slidesPerView: mobileSlidesPerView,
        spaceBetween: 24,
        centeredSlides: true,
        loop: loopEnabled,
        loopAdditionalSlides,
        speed: 850,
        grabCursor: true,
        watchSlidesProgress: true,
        slideToClickedSlide: true,
        navigation: {
            nextEl: ".testimonial-next",
            prevEl: ".testimonial-prev",
        },
        breakpoints: {
            640: {
                slidesPerView: tabletSlidesPerView,
                spaceBetween: 28,
                centeredSlides: true,
            },
            1024: {
                slidesPerView: DESKTOP_SLIDES_PER_VIEW,
                spaceBetween: 32,
                centeredSlides: true,
            },
            1280: {
                slidesPerView: DESKTOP_SLIDES_PER_VIEW,
                spaceBetween: 32,
                centeredSlides: true,
            },
        },
        on: {
            init(swiper) {
                // Keep first logical slide in center at startup.
                // Start on a middle copy of the first testimonial so there are
                // slides on both sides of the center card on page load.
                if (swiper.params.loop) {
                    const middle = (swiper.slides.length - 1) / 2;
                    let startIndex = 0;
                    swiper.slides.forEach((slide, index) => {
                        const isFirst =
                            Number(slide.getAttribute("data-swiper-slide-index")) %
                                originalCount === 0;
                        if (
                            isFirst &&
                            Math.abs(index - middle) < Math.abs(startIndex - middle)
                        ) {
                            startIndex = index;
                        }
                    });
                    swiper.slideTo(startIndex, 0, false);
                }
                buildAndSyncPagination(swiper);
                updateTestimonialDepth(swiper);
                requestAnimationFrame(() => syncPagination(swiper));
            },
            touchStart() {
                root.classList.add("is-dragging");
            },
            touchEnd() {
                root.classList.remove("is-dragging");
            },
            setTranslate(swiper) {
                updateTestimonialDepth(swiper);
            },
            slideChange(swiper) {
                syncPagination(swiper);
                updateTestimonialDepth(swiper);
            },
            realIndexChange(swiper) {
                syncPagination(swiper);
            },
            transitionEnd(swiper) {
                syncPagination(swiper);
            },
            resize(swiper) {
                if (swiper.params.loop) swiper.slideToLoop(swiper.realIndex, 0, false);
                syncPagination(swiper);
                updateTestimonialDepth(swiper);
            },
        },
    });

    function updateTestimonialDepth(swiper = testimonialSwiper) {
        swiper.slides.forEach((slide) => {
            const card = slide.querySelector(".testimonial-card");
            if (!card) return;

            const distance = Math.min(Math.abs(slide.progress), 1);
            const opacity = Math.max(0.3, 1 - distance * 0.7);
            const scale = Math.max(0.95, 1 - distance * 0.05);
            const blur = Math.min(1, distance * 1.5);

            card.style.opacity = opacity;
            card.style.transform = `scale(${scale})`;
            card.style.filter = blur > 0.05 ? `blur(${blur}px)` : "none";
            card.classList.toggle("is-muted", distance > 0.35);
        });
    }

    function buildAndSyncPagination(swiper) {
        if (!paginationEl) return;

        paginationEl.innerHTML = "";
        for (let i = 0; i < originalCount; i += 1) {
            const bullet = document.createElement("span");
            bullet.className = "swiper-pagination-bullet";
            bullet.setAttribute("role", "button");
            bullet.setAttribute("aria-label", `Go to slide ${i + 1}`);
            bullet.addEventListener("click", () => {
                if (swiper.params.loop) {
                    swiper.slideToLoop(i);
                } else {
                    swiper.slideTo(i);
                }
                syncPagination(swiper);
            });
            paginationEl.appendChild(bullet);
        }

        syncPagination(swiper);
    }

    function syncPagination(swiper) {
        if (!paginationEl) return;

        const activeSlide = swiper.slides?.[swiper.activeIndex];
        const slideIndexAttr = Number(
            activeSlide?.getAttribute("data-swiper-slide-index"),
        );

        const logicalIndex = Number.isFinite(slideIndexAttr)
            ? (slideIndexAttr % originalCount + originalCount) % originalCount
            : (swiper.realIndex % originalCount + originalCount) % originalCount;

        const bullets = paginationEl.querySelectorAll(".swiper-pagination-bullet");
        bullets.forEach((bullet, index) => {
            bullet.classList.toggle(
                "swiper-pagination-bullet-active",
                index === logicalIndex,
            );
        });
    }
})();