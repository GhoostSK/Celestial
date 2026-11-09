/*
 * اسکریپت‌های اختصاصی پروژه، جدا از فایل‌های قالب.
 */
(function () {
    'use strict';

    /**
     * دکمه‌ی «باز کردن همه / بستن همه» برای آکاردئون‌ها.
     * اگر بوت‌استرپ در دسترس باشد از API خودش استفاده می‌شود تا انیمیشن و
     * وضعیت aria درست بماند؛ در غیر این صورت کلاس‌ها دستی جابه‌جا می‌شوند.
     */
    function setupToggleAll(button) {
        var accordion = document.querySelector(button.dataset.accordion);

        if (!accordion) {
            button.hidden = true;
            return;
        }

        var label = button.querySelector('span');
        var icon = button.querySelector('i');

        function panels() {
            return Array.prototype.slice.call(accordion.querySelectorAll('.accordion-collapse'));
        }

        function triggerOf(panel) {
            return accordion.querySelector('[data-bs-target="#' + panel.id + '"]');
        }

        function setPanel(panel, expand) {
            var trigger = triggerOf(panel);

            if (window.bootstrap && window.bootstrap.Collapse) {
                var collapse = window.bootstrap.Collapse.getOrCreateInstance(panel, { toggle: false });
                expand ? collapse.show() : collapse.hide();
            } else {
                panel.classList.toggle('show', expand);
            }

            if (trigger) {
                trigger.classList.toggle('collapsed', !expand);
                trigger.setAttribute('aria-expanded', expand ? 'true' : 'false');
            }
        }

        function syncButton() {
            var allOpen = panels().every(function (panel) {
                return panel.classList.contains('show');
            });

            label.textContent = allOpen ? button.dataset.labelCollapse : button.dataset.labelExpand;
            button.setAttribute('aria-expanded', allOpen ? 'true' : 'false');

            if (icon) {
                icon.className = allOpen ? 'bi bi-arrows-collapse' : 'bi bi-arrows-expand';
            }
        }

        button.addEventListener('click', function () {
            var expand = panels().some(function (panel) {
                return !panel.classList.contains('show');
            });

            panels().forEach(function (panel) {
                setPanel(panel, expand);
            });

            syncButton();
        });

        // وقتی کاربر تک‌تک روزها را باز یا بسته می‌کند، متن دکمه هماهنگ بماند
        accordion.addEventListener('shown.bs.collapse', syncButton);
        accordion.addEventListener('hidden.bs.collapse', syncButton);

        syncButton();
    }

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('.itinerary-toggle-all').forEach(setupToggleAll);
    });
})();
