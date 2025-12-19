// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

//active tabs and shit 
const tabs = document.querySelectorAll('.tab');
const lists = document.querySelectorAll('.vehicle-list');
const cards = document.querySelectorAll('.carte');

tabs.forEach(tab => {
    tab.addEventListener('click', () => {

        // Switch active tab
        tabs.forEach(t => t.classList.remove('active'));
        tab.classList.add('active');

        // Get type
        const type = tab.getAttribute('data-type').toLowerCase();

        // Filter cards
        cards.forEach(card => {
            if (type === "all" || card.classList.contains(`type-${type}`)) {
                card.style.display = "block";
            } else {
                card.style.display = "none";
            }
        });

    });
});

//Toast notification
const toastEl = document.getElementById('mainToast');
const toast = new bootstrap.Toast(toastEl);
toast.show();


// Write your JavaScript code.
