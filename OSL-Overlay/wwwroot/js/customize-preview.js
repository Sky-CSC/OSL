// Reduces the overlays shown in a frame (.cw-preview in the Customize pages, .op-preview in the other pages)
// so they fit the room available.
// Customize pages: computer (preview beside the settings) = taller preview, phone (preview above) = lower preview.
// data-crop : height of the overlay cut at the top (nothing is drawn there).
(function () {
    var SELECTOR = '.cw-preview, .op-preview';
    var wide = window.matchMedia('(min-width: 961px)');

    function fit(preview) {
        var crop = Number(preview.dataset.crop || 0);
        var w = Number(preview.dataset.w), h = Number(preview.dataset.h) - crop;
        var maxHeight = Number(wide.matches ? (preview.dataset.maxHeightWide || 560) : (preview.dataset.maxHeight || 300));
        var host = preview.parentElement;
        if (!host || !w || !h) return;
        var scale = Math.min(host.clientWidth / w, maxHeight / h);
        if (scale > 0) preview.style.setProperty('--s', scale);
    }

    function fitAll() {
        document.querySelectorAll(SELECTOR).forEach(fit);
    }

    var resizeObserver = new ResizeObserver(function (entries) {
        entries.forEach(function (entry) {
            var preview = entry.target.querySelector(SELECTOR);
            if (preview) fit(preview);
        });
    });

    function scan() {
        document.querySelectorAll(SELECTOR).forEach(function (preview) {
            var host = preview.parentElement;
            if (host && !host.__cwObserved) {
                host.__cwObserved = true;
                resizeObserver.observe(host);
            }
            fit(preview);
        });
    }

    // The window passes from phone to computer layout (or back): fit again
    if (wide.addEventListener) wide.addEventListener('change', fitAll);

    new MutationObserver(scan).observe(document.documentElement, { childList: true, subtree: true });
    document.addEventListener('DOMContentLoaded', scan);
})();
