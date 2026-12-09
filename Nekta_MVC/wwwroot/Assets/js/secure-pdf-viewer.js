
(function () {

    "use strict";

    const viewer = document.getElementById("viewerContainer");
    const zoomLabel = document.getElementById("zoom");

    const pdfUrlElement = document.getElementById("pdfUrl");
    const workerUrlElement = document.getElementById("pdfWorkerUrl");

    const zoomInButton = document.getElementById("zoomIn");
    const zoomOutButton = document.getElementById("zoomOut");

    if (typeof pdfjsLib === "undefined") {

        console.error("PDF.js not loaded. Check pdf.min.js path.");

        viewer.innerHTML =
            '<div class="pdf-error">PDF.js library not loaded.</div>';

        return;
    }

    // PDF.js worker
    pdfjsLib.GlobalWorkerOptions.workerSrc =
        workerUrlElement.value;

    let pdfDoc = null;
    let scale = 1;
    let rendering = false;
    let pendingScale = null;

    // Load PDF
    async function loadPdf() {

        try {

            const pdfUrl = pdfUrlElement.value;

            const loadingTask = pdfjsLib.getDocument({
                url: pdfUrl
            });

            pdfDoc = await loadingTask.promise;

            await renderAll();

        }
        catch (error) {

            console.error("PDF loading error:", error);

            viewer.innerHTML =
                '<div class="pdf-error">Unable to load PDF.</div>';

        }
    }

    // Render all pages
    async function renderAll() {

        if (!pdfDoc) return;

        if (rendering) {
            pendingScale = scale;
            return;
        }

        rendering = true;

        viewer.innerHTML = "";

        zoomLabel.textContent =
            Math.round(scale * 100) + "%";

        zoomInButton.disabled = true;
        zoomOutButton.disabled = true;

        try {

            for (let i = 1; i <= pdfDoc.numPages; i++) {

                const page = await pdfDoc.getPage(i);

                const viewport = page.getViewport({
                    scale: scale
                });

                const wrap = document.createElement("div");
                wrap.className = "page";

                const canvas = document.createElement("canvas");

                const ctx = canvas.getContext("2d");

                canvas.width = Math.ceil(viewport.width);
                canvas.height = Math.ceil(viewport.height);

                wrap.appendChild(canvas);
                viewer.appendChild(wrap);

                await page.render({
                    canvasContext: ctx,
                    viewport: viewport
                }).promise;

                drawWatermark(
                    ctx,
                    canvas.width,
                    canvas.height
                );

            }

        }
        catch (error) {

            console.error("PDF rendering error:", error);

            viewer.innerHTML =
                '<div class="pdf-error">Error rendering PDF.</div>';

        }
        finally {

            rendering = false;

            zoomInButton.disabled = false;
            zoomOutButton.disabled = false;

            if (pendingScale !== null) {

                pendingScale = null;

                await renderAll();
            }
        }
    }

    // Watermark
    function drawWatermark(ctx, width, height) {

        ctx.save();

        ctx.font = "20px Arial";
        ctx.fillStyle = "rgba(120,120,120,0.20)";
        ctx.textAlign = "center";

        const watermark =
            "CONFIDENTIAL | " + new Date().toLocaleString();

        for (let y = -height; y < height * 2; y += 170) {

            for (let x = -width; x < width * 2; x += 280) {

                ctx.save();

                ctx.translate(x, y);
                ctx.rotate(-0.75);

                ctx.fillText(watermark, 0, 0);

                ctx.restore();

            }
        }

        ctx.restore();
    }

    // Zoom In
    zoomInButton.addEventListener("click", function () {

        if (scale < 3) {

            scale = Math.min(3, scale + 0.25);

            renderAll();
        }

    });

    // Zoom Out
    zoomOutButton.addEventListener("click", function () {

        if (scale > 0.5) {

            scale = Math.max(0.5, scale - 0.25);

            renderAll();
        }

    });

    // Blur viewer
    function blurViewer() {

        viewer.classList.add("blur");

        setTimeout(function () {

            viewer.classList.remove("blur");

        }, 1200);
    }

    // Disable right-click
    document.addEventListener("contextmenu", function (e) {

        e.preventDefault();

        blurViewer();

    });

    // Disable common keyboard shortcuts
    document.addEventListener("keydown", function (e) {

        if (
            e.key === "F12" ||
            e.key === "PrintScreen" ||
            (e.ctrlKey &&
                ["c", "a", "p", "s", "u"].includes(e.key.toLowerCase()))
        ) {

            e.preventDefault();

            blurViewer();
        }

    });

    // Disable copy and drag
    ["copy", "cut", "dragstart", "selectstart"].forEach(function (eventName) {

        document.addEventListener(eventName, function (e) {

            e.preventDefault();

            blurViewer();

        });

    });

    // Browser loses focus
    window.addEventListener("blur", function () {

        viewer.classList.add("blur");

    });

    window.addEventListener("focus", function () {

        viewer.classList.remove("blur");

    });

    // Initialize
    loadPdf();

})();
