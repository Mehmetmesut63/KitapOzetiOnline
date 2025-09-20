(function () {
    const topBtn = document.getElementById('backToTop');
    function onScroll() {
        if (window.scrollY > 300) topBtn?.classList.add('show'); else topBtn?.classList.remove('show');
    }
    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();

    // aktif chip
    document.querySelectorAll('[data-chip]').forEach(el => {
        el.addEventListener('click', () => {
            document.querySelectorAll('[data-chip]').forEach(x => x.classList.remove('active'));
            el.classList.add('active');
        });
    });
})();
