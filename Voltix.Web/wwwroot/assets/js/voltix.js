/* ==========================================================================
   Voltix front-end behaviour
   Vanilla JavaScript, no dependencies. Bootstrap 5 handles the menu,
   the tabs, the dropdowns, the accordion and the toasts; everything
   below is the shop logic and the two switches.

   1. Storage helpers      5. Quantity steppers
   2. Theme switch         6. Tables: sort and filter
   3. Language switch      7. Gallery, compare, demo forms
   4. Cart and wishlist

   How to read this file: every part starts with a numbered comment, so search
   for the number (Ctrl+F "2. Theme switch") to jump to it. A function whose
   name starts with "bind" only attaches an event listener; the work happens
   inside it when the visitor clicks.
   ========================================================================== */

(function () {
    'use strict';

    var KEY = {
        theme: 'vx-theme',
        lang: 'vx-lang',
        cart: 'vx-cart',
        wish: 'vx-wishlist'
    };

    /* 1. Storage helpers -------------------------------------------------- */
    function read(key, fallback) {
        try {
            var value = window.localStorage.getItem(key);
            return value === null ? fallback : value;
        } catch (error) {
            return fallback;
        }
    }

    function write(key, value) {
        try {
            window.localStorage.setItem(key, value);
        } catch (error) {
            /* private mode: the page still works, it just forgets */
        }
    }

    function readList(key) {
        try {
            var parsed = JSON.parse(read(key, '[]'));
            return Array.isArray(parsed) ? parsed : [];
        } catch (error) {
            return [];
        }
    }

    /* 2. Theme switch ----------------------------------------------------- */
    function setTheme(theme) {
        var dark = theme === 'dark';
        document.documentElement.setAttribute('data-bs-theme', dark ? 'dark' : 'light');
        write(KEY.theme, dark ? 'dark' : 'light');

        document.querySelectorAll('[data-theme-set]').forEach(function (button) {
            var on = button.getAttribute('data-theme-set') === (dark ? 'dark' : 'light');
            button.classList.toggle('is-on', on);
            button.setAttribute('aria-pressed', on ? 'true' : 'false');
        });

        document.querySelectorAll('[data-theme-toggle]').forEach(function (button) {
            button.setAttribute('aria-pressed', dark ? 'true' : 'false');
            var sun = button.querySelector('[data-icon-sun]');
            var moon = button.querySelector('[data-icon-moon]');
            if (sun && moon) {
                sun.hidden = dark;
                moon.hidden = !dark;
            }
        });
    }

    /* 3. Language switch -------------------------------------------------- */
    var AR = (window.VX_I18N && window.VX_I18N.ar) || {};
    // Every element with data-i18n keeps its English text here on the first run,
    // so switching back to English never has to reload the page.
    var textCache = [];
    var attrCache = [];

    function cacheStrings() {
        document.querySelectorAll('[data-i18n]').forEach(function (element) {
            textCache.push({ element: element, en: element.textContent });
        });

        ['data-i18n-ph', 'data-i18n-aria', 'data-i18n-label', 'data-label'].forEach(function (marker) {
            var target = marker === 'data-label' ? 'data-label' : marker;
            document.querySelectorAll('[' + target + ']').forEach(function (element) {
                var key = element.getAttribute(target);
                var attribute = marker === 'data-i18n-ph' ? 'placeholder'
                    : marker === 'data-i18n-aria' ? 'aria-label'
                    : marker === 'data-i18n-label' ? 'title'
                    : 'data-label';
                attrCache.push({ element: element, attribute: attribute, en: key });
            });
        });
    }

    function translate(key, lang) {
        if (lang !== 'ar') { return key; }
        return Object.prototype.hasOwnProperty.call(AR, key) ? AR[key] : key;
    }

    function setLang(lang) {
        var arabic = lang === 'ar';
        document.documentElement.lang = arabic ? 'ar' : 'en';
        document.documentElement.dir = arabic ? 'rtl' : 'ltr';
        write(KEY.lang, arabic ? 'ar' : 'en');

        // the server writes its own messages (toasts, validation), so it needs
        // the same choice in a cookie, not only in this browser's storage
        document.cookie = 'vx-lang=' + (arabic ? 'ar' : 'en') + '; path=/; max-age=31536000; samesite=lax';

        textCache.forEach(function (item) {
            item.element.textContent = translate(item.en, arabic ? 'ar' : 'en');
        });

        attrCache.forEach(function (item) {
            item.element.setAttribute(item.attribute, translate(item.en, arabic ? 'ar' : 'en'));
        });

        document.querySelectorAll('[data-lang-toggle]').forEach(function (button) {
            button.textContent = arabic ? 'English' : 'اللغة العربية';
            button.setAttribute('lang', arabic ? 'en' : 'ar');
        });

        document.querySelectorAll('[data-lang-set]').forEach(function (button) {
            var on = button.getAttribute('data-lang-set') === (arabic ? 'ar' : 'en');
            button.classList.toggle('is-on', on);
            button.setAttribute('aria-pressed', on ? 'true' : 'false');
        });
    }

    /* 4. Cart and wishlist ------------------------------------------------ */
    function readCart() {
        try {
            var cart = JSON.parse(read(KEY.cart, '{}'));
            return cart && typeof cart === 'object' ? cart : {};
        } catch (error) {
            return {};
        }
    }

    function cartCount() {
        return Object.keys(readCart()).reduce(function (total, id) {
            return total + Number(readCart()[id] || 0);
        }, 0);
    }

    function paintCounts() {
        var count = cartCount();
        document.querySelectorAll('.js-cart-count').forEach(function (badge) {
            badge.textContent = String(count);
            badge.hidden = count === 0;
        });

        var wish = readList(KEY.wish).length;
        document.querySelectorAll('.js-wish-count').forEach(function (badge) {
            badge.textContent = String(wish);
            badge.hidden = wish === 0;
        });
    }

    function addToCart(id, quantity) {
        var cart = readCart();
        cart[id] = Number(cart[id] || 0) + (quantity || 1);
        write(KEY.cart, JSON.stringify(cart));
        paintCounts();
    }

    function toggleWish(id, button) {
        var list = readList(KEY.wish);
        var index = list.indexOf(String(id));
        if (index === -1) {
            list.push(String(id));
        } else {
            list.splice(index, 1);
        }
        write(KEY.wish, JSON.stringify(list));

        if (button) {
            var on = index === -1;
            button.classList.toggle('is-on', on);
            button.setAttribute('aria-pressed', on ? 'true' : 'false');
        }
        paintCounts();
        return index === -1;
    }

    function paintWishButtons() {
        var list = readList(KEY.wish).map(String);
        document.querySelectorAll('[data-wish]').forEach(function (button) {
            var on = list.indexOf(String(button.getAttribute('data-wish'))) !== -1;
            button.classList.toggle('is-on', on);
            button.setAttribute('aria-pressed', on ? 'true' : 'false');
        });
    }

    /* 5. Quantity steppers ------------------------------------------------ */
    function money(value) {
        return '<span class="vx-num">' + new Intl.NumberFormat('en-US').format(Math.round(value)) + ' LE</span>';
    }

    function refreshSummary() {
        var lines = document.querySelectorAll('[data-line]');
        if (!lines.length) { return; }

        var subtotal = 0;
        lines.forEach(function (line) {
            var price = Number(line.getAttribute('data-price'));
            var quantity = Number(line.querySelector('[data-qty-value]').textContent);
            subtotal += price * quantity;
        });

        var subtotalNode = document.querySelector('[data-subtotal]');
        var totalNode = document.querySelector('[data-total]');
        if (subtotalNode) { subtotalNode.innerHTML = money(subtotal); }
        if (totalNode) { totalNode.innerHTML = money(subtotal); }
    }

    function bindQuantity(root) {
        root.querySelectorAll('[data-qty-dec]').forEach(function (button) {
            button.addEventListener('click', function () {
                var value = root.querySelector('[data-qty-value]');
                var next = Math.max(1, Number(value.textContent) - 1);
                value.textContent = String(next);
                var line = root.closest('[data-line]');
                if (line) {
                    var price = Number(line.getAttribute('data-price'));
                    var cell = line.querySelector('[data-line-total]');
                    if (cell) { cell.innerHTML = money(price * next); }
                    refreshSummary();
                }
            });
        });

        root.querySelectorAll('[data-qty-inc]').forEach(function (button) {
            button.addEventListener('click', function () {
                var value = root.querySelector('[data-qty-value]');
                var max = Number(root.getAttribute('data-max') || 99);
                var next = Math.min(max, Number(value.textContent) + 1);
                value.textContent = String(next);
                var line = root.closest('[data-line]');
                if (line) {
                    var price = Number(line.getAttribute('data-price'));
                    var cell = line.querySelector('[data-line-total]');
                    if (cell) { cell.innerHTML = money(price * next); }
                    refreshSummary();
                }
            });
        });
    }

    /* 6. Tables: sort and filter ------------------------------------------ */
    function cellValue(row, index) {
        var cell = row.children[index];
        if (!cell) { return ''; }
        return (cell.getAttribute('data-sort-value') || cell.textContent).trim();
    }

    function bindSort(table) {
        table.querySelectorAll('th[data-sort]').forEach(function (head, index) {
            head.style.cursor = 'pointer';
            head.addEventListener('click', function () {
                var body = table.tBodies[0];
                var rows = Array.prototype.slice.call(body.rows);
                var numeric = head.getAttribute('data-sort') === 'number';
                var direction = head.getAttribute('aria-sort') === 'ascending' ? -1 : 1;

                rows.sort(function (a, b) {
                    var left = cellValue(a, index);
                    var right = cellValue(b, index);
                    if (numeric) {
                        return (parseFloat(left.replace(/[^0-9.-]/g, '')) - parseFloat(right.replace(/[^0-9.-]/g, ''))) * direction;
                    }
                    return left.localeCompare(right) * direction;
                });

                rows.forEach(function (row) { body.appendChild(row); });

                table.querySelectorAll('th[data-sort]').forEach(function (other) {
                    other.removeAttribute('aria-sort');
                });
                head.setAttribute('aria-sort', direction === 1 ? 'ascending' : 'descending');
            });
        });
    }

    function bindFilters() {
        document.querySelectorAll('[data-table-search]').forEach(function (input) {
            var table = document.querySelector(input.getAttribute('data-table-search'));
            if (!table) { return; }
            input.addEventListener('input', function () {
                var needle = input.value.trim().toLowerCase();
                Array.prototype.forEach.call(table.tBodies[0].rows, function (row) {
                    row.hidden = needle !== '' && row.textContent.toLowerCase().indexOf(needle) === -1;
                });
            });
        });

        document.querySelectorAll('[data-status-filter]').forEach(function (group) {
            var table = document.querySelector(group.getAttribute('data-status-filter'));
            if (!table) { return; }
            group.querySelectorAll('[data-status]').forEach(function (chip) {
                chip.addEventListener('click', function () {
                    var wanted = chip.getAttribute('data-status');
                    group.querySelectorAll('[data-status]').forEach(function (other) {
                        other.classList.toggle('is-on', other === chip);
                    });
                    Array.prototype.forEach.call(table.tBodies[0].rows, function (row) {
                        var status = row.getAttribute('data-status') || '';
                        row.hidden = wanted !== 'all' && status !== wanted;
                    });
                });
            });
        });
    }

    /* 7. Gallery, compare, demo forms ------------------------------------- */
    function toast(message) {
        var host = document.querySelector('.vx-toast-host');
        if (!host) {
            host = document.createElement('div');
            host.className = 'vx-toast-host toast-container position-fixed bottom-0 end-0 p-3';
            host.style.zIndex = '1090';
            document.body.appendChild(host);
        }

        var element = document.createElement('div');
        element.className = 'toast align-items-center';
        element.setAttribute('role', 'status');
        element.setAttribute('aria-live', 'polite');
        element.innerHTML = '<div class="d-flex"><div class="toast-body"></div>' +
            '<button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button></div>';
        element.querySelector('.toast-body').textContent = message;
        host.appendChild(element);

        if (window.bootstrap && window.bootstrap.Toast) {
            var instance = new window.bootstrap.Toast(element, { delay: 2600 });
            instance.show();
            element.addEventListener('hidden.bs.toast', function () { element.remove(); });
        } else {
            element.classList.add('show');
            window.setTimeout(function () { element.remove(); }, 2600);
        }
    }

    function bindGallery() {
        var main = document.querySelector('[data-gallery-main]');
        if (!main) { return; }
        document.querySelectorAll('[data-gallery-thumb]').forEach(function (thumb) {
            thumb.addEventListener('click', function () {
                var image = thumb.querySelector('img');
                if (!image) { return; }
                main.src = image.getAttribute('data-full') || image.src;
                main.alt = image.alt;
                document.querySelectorAll('[data-gallery-thumb]').forEach(function (other) {
                    other.classList.toggle('is-on', other === thumb);
                });
            });
        });
    }

    function bindDemoForms() {
        document.querySelectorAll('[data-demo-form]').forEach(function (form) {
            form.addEventListener('submit', function (event) {
                event.preventDefault();
                toast(form.getAttribute('data-demo-form') ||
                    'Static demo: connect this form to your backend.');
            });
        });
    }

    /* Category bar: dropdown, active item, products heading ---------------- */
    function currentCategory() {
        var params = new URLSearchParams(window.location.search);
        return params.get('category') || '';
    }

    function setCategoryHeading(category) {
        var title = document.querySelector('[data-cat-title]');
        if (!title || !category) { return; }
        title.setAttribute('data-i18n', category);
        textCache.forEach(function (item) {
            if (item.element === title) { item.en = category; }
        });
        title.textContent = translate(category, document.documentElement.lang);
    }

    function paintCategoryState() {
        var category = currentCategory();
        var all = !category;

        document.querySelectorAll('.vx-nav a[data-category], .vx-menu-nav a[data-category], .vx-cat-panel a[data-category]').forEach(function (link) {
            link.classList.toggle('is-active', link.getAttribute('data-category') === category);
        });
        document.querySelectorAll('.vx-nav a[data-cat-all], .vx-menu-nav a[data-cat-all], .vx-cat-panel a[data-cat-all]').forEach(function (link) {
            link.classList.toggle('is-active', all);
        });

        document.querySelectorAll('.vx-filter-list a').forEach(function (link) {
            var target = link.getAttribute('href') || '';
            var linkCategory = '';
            var match = target.match(/[?&]category=([^&]+)/);
            if (match) { linkCategory = decodeURIComponent(match[1]); }
            link.classList.toggle('is-on', linkCategory === category);
        });

        setCategoryHeading(category);
    }

    function bindCategoryMenu() {
        var toggle = document.querySelector('[data-cat-toggle]');
        var panel = document.querySelector('[data-cat-panel]');
        if (!toggle || !panel) { return; }

        function close() {
            panel.hidden = true;
            toggle.setAttribute('aria-expanded', 'false');
        }
        function open() {
            panel.hidden = false;
            toggle.setAttribute('aria-expanded', 'true');
        }

        toggle.addEventListener('click', function (event) {
            event.stopPropagation();
            if (panel.hidden) { open(); } else { close(); }
        });

        panel.addEventListener('click', function (event) {
            if (event.target.closest('a')) { close(); }
        });

        document.addEventListener('click', function (event) {
            if (!panel.hidden && !event.target.closest('.vx-cat-menu')) { close(); }
        });

        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape' && !panel.hidden) {
                close();
                toggle.focus();
            }
        });
    }

    // products.html reads ?category= and ?q= from the address bar, hides the cards
    // that do not match, and rebuilds the page numbers underneath.
    function bindUrlFilter() {
        var grid = document.querySelector('[data-product-grid]');
        if (!grid) { return; }

        var params = new URLSearchParams(window.location.search);
        var category = params.get('category') || '';
        var query = (params.get('q') || '').trim().toLowerCase();
        var columns = Array.prototype.slice.call(grid.children);
        var pageSize = 9;
        var page = 1;
        var matches = [];

        columns.forEach(function (column) {
            var card = column.querySelector('[data-product-card]');
            if (!card) { return; }
            var cardCategory = card.getAttribute('data-category') || '';
            var name = (card.getAttribute('data-name') || '').toLowerCase();
            var ok = (!category || cardCategory === category) && (!query || name.indexOf(query) !== -1);
            if (ok) { matches.push(column); }
            column.hidden = !ok;
        });

        function pages() { return Math.max(1, Math.ceil(matches.length / pageSize)); }

        function paintPager() {
            var pager = document.querySelector('[data-pager]');
            if (!pager) { return; }
            var list = pager.querySelector('.pagination');
            var total = pages();
            list.innerHTML = '';
            if (total < 2) { pager.hidden = true; return; }
            pager.hidden = false;

            function item(label, target, opts) {
                opts = opts || {};
                var li = document.createElement('li');
                li.className = 'page-item' + (opts.active ? ' active' : '') + (opts.disabled ? ' disabled' : '');
                var button = document.createElement('button');
                button.type = 'button';
                button.className = 'page-link';
                button.innerHTML = label;
                if (opts.disabled) {
                    button.disabled = true;
                } else {
                    button.addEventListener('click', function () { goTo(target); });
                }
                li.appendChild(button);
                list.appendChild(li);
            }

            if (page > 1) {
                item(translate('Previous', document.documentElement.lang), page - 1, {});
            }
            for (var n = 1; n <= total; n += 1) {
                item(String(n), n, { active: n === page });
            }
            if (page < total) {
                item(translate('Next', document.documentElement.lang), page + 1, {});
            }
        }

        function paint() {
            var from = (page - 1) * pageSize;
            matches.forEach(function (column, index) {
                column.hidden = index < from || index >= from + pageSize;
            });

            var counter = document.querySelector('[data-products-count]');
            if (counter) { counter.textContent = String(matches.length); }

            var empty = document.querySelector('[data-empty-state]');
            if (empty) { empty.classList.toggle('d-none', matches.length > 0); }

            paintPager();
        }

        function goTo(target) {
            page = Math.min(Math.max(1, target), pages());
            paint();
            var head = document.querySelector('[data-product-grid]');
            if (head) { head.scrollIntoView({ block: 'start', behavior: 'smooth' }); }
        }

        paint();
    }

    /* Start --------------------------------------------------------------- */
    function start() {
        var params = new URLSearchParams(window.location.search);
        cacheStrings();
        setTheme(params.get('theme') || read(KEY.theme, 'light'));
        setLang(params.get('lang') || read(KEY.lang, 'en'));
        paintCounts();
        paintWishButtons();
        bindGallery();
        bindDemoForms();
        bindCategoryMenu();
        paintCategoryState();
        bindUrlFilter();

        document.querySelectorAll('[data-qty]').forEach(bindQuantity);
        document.querySelectorAll('[data-sort-table]').forEach(bindSort);
        bindFilters();

        document.addEventListener('click', function (event) {
            var themeButton = event.target.closest('[data-theme-set]');
            if (themeButton) {
                setTheme(themeButton.getAttribute('data-theme-set'));
                return;
            }

            var themeToggle = event.target.closest('[data-theme-toggle]');
            if (themeToggle) {
                var nowDark = document.documentElement.getAttribute('data-bs-theme') === 'dark';
                setTheme(nowDark ? 'light' : 'dark');
                return;
            }

            var langButton = event.target.closest('[data-lang-set]');
            if (langButton) {
                setLang(langButton.getAttribute('data-lang-set'));
                return;
            }

            var langToggle = event.target.closest('[data-lang-toggle]');
            if (langToggle) {
                setLang(document.documentElement.lang === 'ar' ? 'en' : 'ar');
                return;
            }

            var addButton = event.target.closest('[data-add]');
            if (addButton) {
                var quantityNode = document.querySelector('[data-qty-value]');
                addToCart(addButton.getAttribute('data-add'), quantityNode ? Number(quantityNode.textContent) : 1);
                toast((addButton.getAttribute('data-added') || 'Added to cart') + '.');
                return;
            }

            var wishButton = event.target.closest('[data-wish]');
            if (wishButton) {
                toggleWish(wishButton.getAttribute('data-wish'), wishButton);
                var card = wishButton.closest('[data-wish-card]');
                if (card && wishButton.getAttribute('data-wish-remove') !== null && !wishButton.classList.contains('is-on')) {
                    card.remove();
                }
                return;
            }

            var removeButton = event.target.closest('[data-remove-line]');
            if (removeButton) {
                var line = removeButton.closest('[data-line]');
                if (line) {
                    line.remove();
                    refreshSummary();
                }
                return;
            }

            var compareRemove = event.target.closest('[data-compare-remove]');
            if (compareRemove) {
                var column = compareRemove.closest('[data-compare-column]');
                if (column) { column.remove(); }
                return;
            }
        });

        refreshSummary();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', start);
    } else {
        start();
    }
})();
