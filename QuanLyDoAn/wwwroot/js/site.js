// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener('DOMContentLoaded', function () {
    const searchButton = document.getElementById('search-button');
    const searchBar = document.getElementById('search-bar');

    // Thêm sự kiện click vào nút
    searchButton.addEventListener('click', function () {
        // Bật/tắt class d-none để ẩn/hiện thanh tìm kiếm
        searchBar.classList.toggle('d-none');

        // Tập trung (focus) vào ô input khi nó hiện ra
        if (!searchBar.classList.contains('d-none')) {
            searchBar.querySelector('input').focus();
        }
    });
});