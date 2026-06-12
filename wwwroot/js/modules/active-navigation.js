function initActiveNavigation() {
    const navLinks = document.querySelectorAll(".site-navbar__link[href^='#']");

    if (!navLinks.length) {
        return;
    }

    const sections = Array.from(navLinks)
        .map((link) => {
            const sectionId = link.getAttribute("href");
            const section = document.querySelector(sectionId);

            return {
                link,
                section
            };
        })
        .filter((item) => item.section);

    if (!sections.length) {
        return;
    }

    let isClickScrolling = false;
    let clickScrollTimeout;

    function setActiveLink(activeLink) {
        navLinks.forEach((link) => {
            link.classList.remove("is-active");
        });

        activeLink.classList.add("is-active");
    }

    function updateActiveLinkByScrollPosition() {
        if (isClickScrolling) {
            return;
        }

        const scrollPosition = window.scrollY + 140;

        let currentItem = sections[0];

        sections.forEach((item) => {
            if (item.section.offsetTop <= scrollPosition) {
                currentItem = item;
            }
        });

        setActiveLink(currentItem.link);
    }

    navLinks.forEach((link) => {
        link.addEventListener("click", () => {
            setActiveLink(link);

            isClickScrolling = true;
            clearTimeout(clickScrollTimeout);

            clickScrollTimeout = setTimeout(() => {
                isClickScrolling = false;
                updateActiveLinkByScrollPosition();
            }, 900);
        });
    });

    updateActiveLinkByScrollPosition();

    window.addEventListener("scroll", updateActiveLinkByScrollPosition);
}