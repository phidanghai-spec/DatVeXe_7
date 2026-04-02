function swapLocations() {
    const inputs = document.querySelectorAll('.form-input');
    const temp = inputs[0].value;
    inputs[0].value = inputs[1].value;
    inputs[1].value = temp;
}

// Add tab switching functionality
document.querySelectorAll('.tab').forEach(tab => {
    tab.addEventListener('click', function () {
        document.querySelectorAll('.tab').forEach(t => t.classList.remove('active'));
        this.classList.add('active');
    });
});



    // Ẩn dropdown khi click ra ngoài
    $(document).on('click', function (event) {
        if (!$(event.target).closest('.admin-menu-container').length) {
            // Nếu click không nằm trong admin-menu-container
            if ($('.admin-dropdown-menu').is(':visible')) {
                $('.admin-dropdown-menu').hide();
            }
        }
    });
});