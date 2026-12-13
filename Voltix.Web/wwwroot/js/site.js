// Voltix: the small bridge between the original front-end and the server.
// The design, the language switch and the theme are all still voltix.js.
(function () {
    function signedIn() { return document.body.getAttribute('data-signed-in') === '1'; }

    function token() {
        var input = document.querySelector('input[name="__RequestVerificationToken"]');
        return input ? input.value : '';
    }

    function paintFromServer() {
        var cart = document.body.getAttribute('data-cart-count') || '0';
        var wish = document.body.getAttribute('data-wish-count') || '0';

        document.querySelectorAll('.js-cart-count').forEach(function (badge) {
            badge.textContent = cart;
            badge.hidden = cart === '0';
        });

        document.querySelectorAll('.js-wish-count').forEach(function (badge) {
            badge.textContent = wish;
            badge.hidden = wish === '0';
        });
    }

    // the server needs to know the page language for its own messages,
    // so the choice made in the browser is copied into a cookie
    function rememberLanguage() {
        var lang = document.documentElement.lang === 'ar' ? 'ar' : 'en';
        document.cookie = 'vx-lang=' + lang + ';path=/;max-age=31536000;samesite=lax';
    }

    function text(english) {
        var map = (window.VX_I18N && window.VX_I18N.ar) || {};
        var lang = document.documentElement.lang || 'en';

        if (lang === 'ar' && map[english]) {
            return map[english];
        }

        return english;
    }

    function showError(form, field, message) {
        var span = form.querySelector('[data-valmsg-for="' + field + '"]');

        if (span) {
            span.textContent = message;
        }
    }

    // checks the account forms in the browser first, so the visitor reads the
    // message in the language of the page before anything is sent
    function validateAccountForm(form) {
        var action = form.getAttribute('action') || '';
        var isRegister = action.indexOf('Register') >= 0;
        var ok = true;
        var email = form.querySelector('[name="Email"]');
        var password = form.querySelector('[name="Password"]');

        if (isRegister) {
            var first = form.querySelector('[name="FirstName"]');
            var last = form.querySelector('[name="LastName"]');
            var confirm = form.querySelector('[name="ConfirmPassword"]');

            if (first && !first.value.trim()) { showError(form, 'FirstName', text('Enter your first name')); ok = false; }
            if (last && !last.value.trim()) { showError(form, 'LastName', text('Enter your last name')); ok = false; }
        }

        if (email && !email.value.trim()) {
            showError(form, 'Email', text('Enter your email'));
            ok = false;
        } else if (email && (email.value.indexOf('@') < 0 || email.value.indexOf('.') < 0)) {
            showError(form, 'Email', text('That email does not look right'));
            ok = false;
        }

        if (password && !password.value) {
            showError(form, 'Password', text('Enter a password'));
            ok = false;
        } else if (isRegister && password && password.value.length < 8) {
            showError(form, 'Password', text('The password needs at least 8 characters'));
            ok = false;
        }

        if (isRegister) {
            var repeat = form.querySelector('[name="ConfirmPassword"]');

            if (repeat && !repeat.value) {
                showError(form, 'ConfirmPassword', text('Repeat the password'));
                ok = false;
            } else if (repeat && password && repeat.value !== password.value) {
                showError(form, 'ConfirmPassword', text('The two passwords do not match'));
                ok = false;
            }
        }

        return ok;
    }

    document.addEventListener('DOMContentLoaded', function () {
        // runs after voltix.js painted the localStorage sample numbers
        paintFromServer();
        rememberLanguage();
    });

    // the language switch lives in voltix.js, so the cookie follows the click
    document.addEventListener('click', function (event) {
        if (event.target.closest('[data-lang-set]')) {
            window.setTimeout(rememberLanguage, 50);
        }
    });

    // capture phase: keeps voltix.js from handling these in the browser,
    // so the real form post to the server goes through
    document.addEventListener('click', function (event) {
        var target = event.target;

        if (target.closest('[data-add]') || target.closest('[data-remove-line]') ||
            target.closest('[data-qty-dec]') || target.closest('[data-qty-inc]')) {
            if (target.closest('form')) {
                event.stopPropagation();
            }
            return;
        }

        var wishButton = target.closest('[data-wish]');

        // on the wishlist page the heart sits inside a form that posts to the server
        if (wishButton && !wishButton.closest('form')) {
            event.stopPropagation();
            event.preventDefault();

            if (!signedIn()) {
                window.location.href = '/Account/Login';
                return;
            }

            var body = new URLSearchParams();
            body.append('productId', wishButton.getAttribute('data-wish'));
            body.append('__RequestVerificationToken', token());

            fetch('/Wishlist/Toggle', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: body.toString(),
                credentials: 'same-origin'
            }).then(function (response) {
                return response.json();
            }).then(function (data) {
                wishButton.classList.toggle('is-on', data.saved);
                wishButton.setAttribute('aria-pressed', data.saved ? 'true' : 'false');

                document.querySelectorAll('.js-wish-count').forEach(function (badge) {
                    badge.textContent = String(data.count);
                    badge.hidden = data.count === 0;
                });
            });
        }
    }, true);

    // the account forms get checked here before they are posted
    document.addEventListener('submit', function (event) {
        var form = event.target;
        var action = form.getAttribute('action') || '';

        if (action.indexOf('/Account/Register') >= 0 || action.indexOf('/Account/Login') >= 0) {
            if (!validateAccountForm(form)) {
                event.preventDefault();
            }
        }
    }, true);
    /* search suggestions: a short list under the box while the visitor types */
    function setupSuggestions(form) {
        var input = form.querySelector('input[name="q"]');

        if (!input) { return; }

        form.classList.add('vx-suggest-wrap');

        var list = document.createElement('div');
        list.className = 'vx-suggest';
        list.hidden = true;
        list.id = 'vx-suggest-' + Math.random().toString(36).slice(2, 7);
        list.setAttribute('role', 'listbox');
        list.setAttribute('aria-label', text('Search suggestions'));
        form.appendChild(list);

        input.setAttribute('role', 'combobox');
        input.setAttribute('aria-autocomplete', 'list');
        input.setAttribute('aria-expanded', 'false');
        input.setAttribute('aria-controls', list.id);
        input.setAttribute('autocomplete', 'off');

        var items = [];
        var active = -1;
        var requestId = 0;
        var timer = null;

        function close() {
            list.hidden = true;
            input.setAttribute('aria-expanded', 'false');
            input.removeAttribute('aria-activedescendant');
            active = -1;
        }

        function paintActive() {
            items.forEach(function (element, index) {
                element.classList.toggle('is-active', index === active);
            });

            if (items[active]) {
                input.setAttribute('aria-activedescendant', items[active].id);
            } else {
                input.removeAttribute('aria-activedescendant');
            }
        }

        function render(data) {
            list.textContent = '';
            items = [];
            active = -1;

            if (!data || data.length === 0) {
                var empty = document.createElement('div');
                empty.className = 'vx-suggest-empty';
                empty.textContent = text('No products found');
                list.appendChild(empty);
            } else {
                data.slice(0, 8).forEach(function (item, index) {
                    var link = document.createElement('a');
                    link.className = 'vx-suggest-item';
                    link.href = item.url;
                    link.id = list.id + '-' + index;
                    link.setAttribute('role', 'option');

                    var image = document.createElement('img');
                    image.src = item.image;
                    image.alt = '';
                    image.loading = 'lazy';

                    var box = document.createElement('span');
                    box.className = 'vx-suggest-text';

                    var name = document.createElement('strong');
                    name.textContent = item.name;

                    var meta = document.createElement('em');
                    meta.textContent = item.brand + ' \u00b7 ' + item.price + ' LE';

                    box.appendChild(name);
                    box.appendChild(meta);
                    link.appendChild(image);
                    link.appendChild(box);
                    list.appendChild(link);
                    items.push(link);
                });
            }

            list.hidden = false;
            input.setAttribute('aria-expanded', 'true');
        }

        function load() {
            var term = input.value.trim();

            if (term.length < 2) { close(); return; }

            requestId = requestId + 1;
            var mine = requestId;

            fetch('/Search/Suggest?term=' + encodeURIComponent(term), { credentials: 'same-origin' })
                .then(function (response) { return response.ok ? response.json() : []; })
                .then(function (data) { if (mine === requestId) { render(data); } })
                .catch(function () { if (mine === requestId) { close(); } });
        }

        input.addEventListener('input', function () {
            window.clearTimeout(timer);
            timer = window.setTimeout(load, 180);
        });

        input.addEventListener('keydown', function (event) {
            if (list.hidden) {
                if (event.key === 'ArrowDown') { load(); }
                return;
            }

            if (event.key === 'ArrowDown') {
                event.preventDefault();
                active = Math.min(active + 1, items.length - 1);
                paintActive();
            } else if (event.key === 'ArrowUp') {
                event.preventDefault();
                active = Math.max(active - 1, 0);
                paintActive();
            } else if (event.key === 'Enter') {
                if (active >= 0 && items[active]) {
                    event.preventDefault();
                    window.location.href = items[active].href;
                }
            } else if (event.key === 'Escape') {
                close();
            }
        });

        document.addEventListener('click', function (event) {
            if (!form.contains(event.target)) { close(); }
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('form.vx-search').forEach(setupSuggestions);
    });

    /* ---------- add to cart without leaving the page ---------- */
    // a small line under the button says what happened, then it fades away
    function cartToast(message) {
        var box = document.getElementById('vx-cart-toast');

        if (!box) {
            box = document.createElement('div');
            box.id = 'vx-cart-toast';
            box.className = 'vx-toast';
            box.setAttribute('role', 'status');
            box.setAttribute('aria-live', 'polite');
            document.body.appendChild(box);
        }

        box.textContent = message;
        box.classList.add('is-on');

        window.clearTimeout(box._timer);
        box._timer = window.setTimeout(function () {
            box.classList.remove('is-on');
        }, 3500);
    }

    function paintCartBadge(count) {
        document.body.setAttribute('data-cart-count', String(count));

        document.querySelectorAll('.js-cart-count').forEach(function (badge) {
            badge.textContent = String(count);
            badge.hidden = count === 0;
        });
    }

    document.addEventListener('submit', function (event) {
        var form = event.target;
        var action = form.getAttribute('action') || '';

        if (action.indexOf('/Cart/Add') < 0) { return; }

        // no fetch in this browser: let the plain form post and redirect
        if (!window.fetch) { return; }

        event.preventDefault();

        var button = form.querySelector('[data-add]');
        var data = new FormData(form);

        fetch('/Cart/Add', {
            method: 'POST',
            body: data,
            credentials: 'same-origin',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        }).then(function (response) {
            return response.json();
        }).then(function (result) {
            paintCartBadge(result.count);

            var message = text(result.message || 'Added to cart');

            if (result.message === 'The quantity was reduced to what is in stock.' && result.stock) {
                message = message + ' ' + text('Only') + ' ' + result.stock + ' ' + text('left in stock');
            }

            cartToast(message);

            if (button) {
                var was = button.innerHTML;
                button.classList.add('is-added');
                button.innerHTML = '<span>' + text('Added to cart') + '</span>';

                window.setTimeout(function () {
                    button.classList.remove('is-added');
                    button.innerHTML = was;
                }, 1800);
            }
        }).catch(function () {
            // the request never arrived: fall back to the ordinary form post
            form.submit();
        });
    }, true);

    /* ---------- quantity stepper on a product card ---------- */
    document.addEventListener('click', function (event) {
        var button = event.target.closest('[data-step]');

        if (!button) { return; }

        var box = button.closest('[data-step-box]');
        var input = box ? box.querySelector('input[name="quantity"]') : null;

        if (!input) { return; }

        event.preventDefault();

        var current = parseInt(input.value, 10) || 1;
        var max = parseInt(input.getAttribute('max'), 10) || 99;
        var next = current + parseInt(button.getAttribute('data-step'), 10);

        if (next < 1) { next = 1; }
        if (next > max) { next = max; }

        input.value = next;
    });

    /* ---------- stars: hovering a star fills the ones before it ---------- */
    function setupStars() {
        document.querySelectorAll('[data-star-row]').forEach(function (row) {
            var stars = row.querySelectorAll('label');

            stars.forEach(function (label, index) {
                label.addEventListener('mouseenter', function () {
                    stars.forEach(function (other, position) {
                        other.classList.toggle('is-hot', position <= index);
                    });
                });
            });

            row.addEventListener('mouseleave', function () {
                stars.forEach(function (other) {
                    other.classList.remove('is-hot');
                });
            });
        });
    }

    document.addEventListener('DOMContentLoaded', setupStars);

})();
