// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.querySelectorAll('.ngay-sinh-picker, .date-ddmmyyyy').forEach(function (input) {
    input.addEventListener('input', function () {
        var digits = this.value.replace(/\D/g, '').slice(0, 8);
        var formatted = digits;

        if (digits.length > 4) {
            formatted = digits.slice(0, 2) + '/' + digits.slice(2, 4) + '/' + digits.slice(4);
        } else if (digits.length > 2) {
            formatted = digits.slice(0, 2) + '/' + digits.slice(2);
        }

        this.value = formatted;
    });
});
