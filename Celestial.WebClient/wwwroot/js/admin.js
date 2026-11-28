/*
 * اسکریپت پنل مدیریت. وابستگی بیرونی ندارد و فقط رفتارهای کوچک رابط کاربری
 * (سایدبار موبایل و تأیید حذف) را اضافه می‌کند.
 */
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        var shell = document.querySelector('.ad-shell');
        var toggle = document.querySelector('.ad-sidebar-toggle');

        if (shell && toggle) {
            toggle.addEventListener('click', function () {
                shell.classList.toggle('is-sidebar-open');
            });

            // کلیک روی پوشش تاریک، سایدبار را می‌بندد
            shell.addEventListener('click', function (event) {
                if (event.target === shell) shell.classList.remove('is-sidebar-open');
            });
        }

        // فرم‌هایی که عملیات بازگشت‌ناپذیر دارند، پیش از ارسال تأیید می‌گیرند
        document.querySelectorAll('form[data-confirm]').forEach(function (form) {
            form.addEventListener('submit', function (event) {
                if (!window.confirm(form.getAttribute('data-confirm'))) event.preventDefault();
            });
        });

        // فیلترهایی که با تغییر مقدار، فرم را ارسال می‌کنند
        document.querySelectorAll('[data-auto-submit]').forEach(function (field) {
            field.addEventListener('change', function () {
                if (field.form) field.form.submit();
            });
        });
    });
})();
