document.addEventListener("DOMContentLoaded", function () {
    fetch('/Home/GetPageContents')
        .then(response => response.json())
        .then(data => {
            const cmsElements = document.querySelectorAll('[data-cms]');

            cmsElements.forEach(element => {
                const sectionName = element.getAttribute('data-cms');

                if (data[sectionName]) {
                    element.innerHTML = data[sectionName];
                }
            });
        })
        .catch(error => console.error("Błąd podczas pobierania CMS:", error));
});