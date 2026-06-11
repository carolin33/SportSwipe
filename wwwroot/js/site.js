document.addEventListener("DOMContentLoaded", () => {
    if (typeof initSwipe === "function") {
        initSwipe();
    }

    if (typeof initFilters === "function") {
        initFilters();
    }
});