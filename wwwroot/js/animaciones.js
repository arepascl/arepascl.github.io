// Animaciones del portfolio:
// 1. Scroll suave con inercia (Lenis).
// 2. Cada elemento con data-revelar aparece suavemente cuando entra en pantalla.
// 3. Parallax ligero en la portada (se mueve más despacio y se desvanece al bajar).
// 4. Barra de progreso arriba y menú que marca la sección actual.
// Blazor pinta la página después de cargar, por eso se vigilan los cambios del DOM (MutationObserver).
(function () {
    // Si el usuario pide "reducir movimiento" en su sistema, no animamos nada
    if (matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    document.documentElement.classList.add('animar');

    // --- 1. Scroll suave ---
    // lerp = cuánto "alcanza" el scroll a la rueda en cada fotograma (más alto = más ágil, menos inercia)
    const lenis = window.Lenis ? new Lenis({ lerp: 0.16, wheelMultiplier: 1.1 }) : null;
    if (lenis) {
        (function bucle(t) { lenis.raf(t); requestAnimationFrame(bucle); })(performance.now());
        // Los enlaces del menú (#seccion) también se desplazan suave, dejando sitio al menú fijo
        document.addEventListener('click', e => {
            const a = e.target.closest('a[href^="#"]');
            const destino = a && document.querySelector(a.getAttribute('href'));
            if (!destino) return;
            e.preventDefault();
            lenis.scrollTo(destino, { offset: -76, duration: 0.9 });
        });
    }

    // --- 2. Aparecer al entrar en pantalla (solo la primera vez) ---
    const aparecer = new IntersectionObserver(entradas => {
        for (const e of entradas) {
            if (e.isIntersecting) {
                e.target.classList.add('visible');
                aparecer.unobserve(e.target);
            }
        }
    }, { threshold: 0.12, rootMargin: '0px 0px -6% 0px' });

    // --- 4b. Menú: resaltar la sección actual ---
    const menuActivo = new IntersectionObserver(entradas => {
        for (const e of entradas) {
            if (!e.isIntersecting) continue;
            document.querySelectorAll('.menu nav a').forEach(a =>
                a.classList.toggle('activo', a.getAttribute('href') === '#' + e.target.id));
        }
    }, { rootMargin: '-45% 0px -50% 0px' });

    const registrados = new WeakSet();
    function registrar() {
        document.querySelectorAll('[data-revelar], main section[id]').forEach(el => {
            if (registrados.has(el)) return;
            registrados.add(el);
            if (el.hasAttribute('data-revelar')) aparecer.observe(el);
            else menuActivo.observe(el);
        });
    }
    new MutationObserver(registrar).observe(document.body, { childList: true, subtree: true });
    registrar();

    // --- 3 y 4a. En cada fotograma: parallax de la portada y barra de progreso ---
    const barra = document.querySelector('.progreso');
    let ultimoY = -1;
    function cadaFotograma() {
        const y = scrollY;
        if (y !== ultimoY) {
            ultimoY = y;
            const total = document.documentElement.scrollHeight - innerHeight;
            barra.style.transform = `scaleX(${total > 0 ? y / total : 0})`;

            // Solo mientras la portada está a la vista
            if (y < innerHeight * 1.2) {
                const texto = document.querySelector('.portada-texto');
                const codigo = document.querySelector('.portada-codigo');
                const desvanecer = Math.max(0, 1 - y / (innerHeight * 0.85));
                // "translate" (no "transform") para no pisar la animación de entrada
                if (texto) { texto.style.translate = `0 ${y * 0.18}px`; texto.style.opacity = desvanecer; }
                if (codigo) { codigo.style.translate = `0 ${y * 0.08}px`; codigo.style.opacity = desvanecer; }
            }
        }
        requestAnimationFrame(cadaFotograma);
    }
    requestAnimationFrame(cadaFotograma);
})();
