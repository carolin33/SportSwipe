let currentEventIndex = 0;
let visibleEvents = [];
let allMappedEvents = [];
let savedEvents = [];
let isAnimating = false;

function getEventImageBySportType(sportType) {
    const normalizedSportType = (sportType || "").toLowerCase();

    if (
        normalizedSportType.includes("bieg górski") ||
        normalizedSportType.includes("bieg gorski") ||
        normalizedSportType.includes("trail")
    ) {
        return "/images/events/mountain-running.jpg";
    }

    if (
        normalizedSportType.includes("triathlon")
    ) {
        return "/images/events/triathlon.jpg";
    }

    if (
        normalizedSportType.includes("kolarski") ||
        normalizedSportType.includes("rower") ||
        normalizedSportType.includes("kolar")
    ) {
        return "/images/events/cycling.jpg";
    }

    if (
        normalizedSportType.includes("hyrox")
    ) {
        return "/images/events/hyrox.jpg";
    }

    if (
        normalizedSportType.includes("maraton") ||
        normalizedSportType.includes("półmaraton") ||
        normalizedSportType.includes("polmaraton") ||
        normalizedSportType.includes("bieg")
    ) {
        return "/images/events/running.jpg";
    }

    return "/images/events/running.jpg";
}
function renderCurrentEvent() {
    const eventCard = document.getElementById("eventCard");
    const event = visibleEvents[currentEventIndex];

    eventCard.classList.remove("event-card--swipe-left", "event-card--swipe-right", "event-card--enter");

    if (!event) {
        eventCard.innerHTML = `
            <div class="event-card__body">
                <h3 class="event-card__title">Brak kolejnych wydarzeń</h3>
                <p class="event-card__description">Zmień filtry albo wróć później.</p>
            </div>
        `;
        document.getElementById("eventCounter").textContent = "0 / 0";
        return;
    }

    const imagePath = getEventImageBySportType(event.sportType);

    eventCard.innerHTML = `
        <div class="event-card__image" style="
            background-image:
                linear-gradient(
                    180deg,
                    rgba(15, 23, 42, 0.08) 0%,
                    rgba(15, 23, 42, 0.38) 45%,
                    rgba(15, 23, 42, 0.86) 100%
                ),
                url('${imagePath}');
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
        ">
            <span class="event-card__badge" id="eventSportType">${event.sportType}</span>
        </div>
        <div class="event-card__body">
            <h3 class="event-card__title" id="eventName">${event.name}</h3>
            <p class="event-card__meta" id="eventMeta">${event.city} - ${event.date}</p>
            <p class="event-card__description" id="eventDescription">
                ${event.description}
            </p>
            <div class="event-card__details">
                <span id="eventDifficulty">${event.difficulty}</span>
                <span id="eventPrice">${event.price}</span>
            </div>
        </div>
    `;

    document.getElementById("eventCounter").textContent = `${currentEventIndex + 1} / ${visibleEvents.length}`;

    requestAnimationFrame(() => {
        eventCard.classList.add("event-card--enter");
    });
}
function renderSavedEvents() {
    const savedEventsList = document.getElementById("savedEventsList");

    if (!savedEventsList) return;

    if (savedEvents.length > 0) {
        const emptyMessage = document.getElementById("savedEventsEmpty");
        if (emptyMessage) {
            emptyMessage.style.display = "none";
        }
        const savedCards = savedEvents
            .map((event, index) => {
                const regLink = event.registrationLink
                    ? `<a href="${event.registrationLink}" target="_blank" class="btn btn--primary" style="padding: 3px 12px; font-size: 0.85rem; margin-right: auto; margin-left: 15px;">Zapisz się</a>`
                    : '';

                return `
                    <article class="saved-event-card">
                        <div>
                            <span class="saved-event-card__type">${event.sportType}</span>
                            <h3>${event.name}</h3>
                            <p>${event.city} - ${event.date}</p>
                        </div>

                        <div class="saved-event-card__meta">
                            <span>${event.difficulty}</span>
                            <span>${event.price}</span>
                            
                            ${regLink}

                            <button
                                class="saved-event-card__remove"
                                type="button"
                                data-saved-index="${index}"
                                aria-label="Usuń zapisane wydarzenie">
                                <i class="bi bi-x-lg" aria-hidden="true"></i>
                            </button>
                        </div>
                    </article>
                `;
            })
            .join("");

        savedEventsList.innerHTML += savedCards;
        savedEvents = []; // Czyścimy tablicę po wklejeniu na ekran
    }
}

async function saveCurrentEvent() {
    const event = visibleEvents[currentEventIndex];
    if (!event) return;

    const alreadySaved = savedEvents.some((savedEvent) => savedEvent.name === event.name);
    if (!alreadySaved) {
        savedEvents.push(event);
        renderSavedEvents();

        try {
            const formData = new FormData();
            formData.append('eventId', event.id);
            formData.append('status', 'Liked');

            const response = await fetch('/Events/Swipe', {
                method: 'POST',
                body: formData
            });

            if (!response.ok) {
                console.error("Nie udało się zapisać w bazie. Czy jesteś zalogowany?");
            }
        } catch (error) {
            console.error("Błąd połączenia z serwerem: ", error);
        }
    }
}

function showNextEvent(direction) {
    if (isAnimating || !visibleEvents[currentEventIndex]) return;

    isAnimating = true;
    const eventCard = document.getElementById("eventCard");

    if (direction === "left") eventCard.classList.add("event-card--swipe-left");
    if (direction === "right") eventCard.classList.add("event-card--swipe-right");

    setTimeout(() => {
        currentEventIndex += 1;
        if (currentEventIndex >= visibleEvents.length) {
            currentEventIndex = visibleEvents.length;
        }
        renderCurrentEvent();
        isAnimating = false;
    }, 350);
}

function initDynamicFilters() {
    const sportSelect = document.getElementById("sportTypeFilter");
    const citySelect = document.getElementById("cityFilter");
    const difficultySelect = document.getElementById("difficultyFilter");
    const clearFiltersButton = document.getElementById("clearFiltersButton");

    if (!sportSelect || !citySelect || !difficultySelect) return;

    const uniqueSports = [...new Set(allMappedEvents.map(e => e.sportType))].filter(Boolean);
    const uniqueCities = [...new Set(allMappedEvents.map(e => e.city))].filter(Boolean);
    const uniqueDiffs = [...new Set(allMappedEvents.map(e => e.difficulty))].filter(Boolean);

    sportSelect.innerHTML = `<option value="">Rodzaj wydarzenia</option>` +
        uniqueSports.map(s => `<option value="${s}">${s}</option>`).join('');

    citySelect.innerHTML = `<option value="">Lokalizacja</option>` +
        uniqueCities.map(c => `<option value="${c}">${c}</option>`).join('');

    difficultySelect.innerHTML = `<option value="">Poziom trudności</option>` +
        uniqueDiffs.map(d => `<option value="${d}">${d}</option>`).join('');

    const applyFilters = () => {
        visibleEvents = allMappedEvents.filter(e => {
            const matchSport = !sportSelect.value || e.sportType === sportSelect.value;
            const matchCity = !citySelect.value || e.city === citySelect.value;
            const matchDiff = !difficultySelect.value || e.difficulty === difficultySelect.value;
            return matchSport && matchCity && matchDiff;
        });

        currentEventIndex = 0;
        renderCurrentEvent();
    };

    sportSelect.addEventListener("change", applyFilters);
    citySelect.addEventListener("change", applyFilters);
    difficultySelect.addEventListener("change", applyFilters);

    if (clearFiltersButton) {
        clearFiltersButton.addEventListener("click", () => {
            sportSelect.value = "";
            citySelect.value = "";
            difficultySelect.value = "";

            visibleEvents = [...allMappedEvents];
            currentEventIndex = 0;
            renderCurrentEvent();
        });
    }

}
async function handleRemoveClick(e) {
    const removeBtn = e.target.closest(".saved-event-card__remove");
    if (removeBtn) {
        
        const card = removeBtn.closest(".saved-event-card");
        if (card) {
            card.remove();
        }
        const eventId = removeBtn.getAttribute("data-event-id")
        try {
            const formData = new FormData();
            formData.append('eventId', eventId)
            await fetch('/Events/RemoveSwipe', {
                method: 'POST',
                body: formData
            });
        } catch (error) {
            console.error("Błąd łączenia z serwerem przy usuwaniu: ", error);
        }
    }
}

document.body.addEventListener("click", handleRemoveClick);
function initSwipe() {
    const rawData = window.eventsFromDatabase && window.eventsFromDatabase.length > 0
        ? window.eventsFromDatabase
        : (typeof mockEvents !== 'undefined' ? mockEvents : []);

    allMappedEvents = rawData.map(event => ({
        id: event.Id || event.id,
        name: event.Name || event.name,
        sportType: event.SportType || event.sportType,
        city: event.City || event.city,
        date: event.Date ? new Date(event.Date).toLocaleDateString() : event.date,
        description: event.Description || event.description,
        difficulty: event.DifficultyLevel || event.difficulty,
        price: event.Price ? `${event.Price} zł` : event.price,
        registrationLink: event.RegistrationLink || event.registrationLink
    }));

    visibleEvents = [...allMappedEvents];
    currentEventIndex = 0;

    const likeButton = document.getElementById("likeButton");
    const skipButton = document.getElementById("skipButton");

    if (likeButton && skipButton) {
        likeButton.onclick = () => {
            saveCurrentEvent();
            showNextEvent("right");
        };
        skipButton.onclick = () => {
            showNextEvent("left");
        };
    }

    document.addEventListener("keydown", (event) => {
        const activeElement = document.activeElement;
        const isTyping =
            activeElement &&
            (
                activeElement.tagName === "INPUT" ||
                activeElement.tagName === "TEXTAREA" ||
                activeElement.tagName === "SELECT"
            );

        if (isTyping) {
            return;
        }

        if (event.key === "ArrowRight") {
            saveCurrentEvent();
            showNextEvent("right");
        }

        if (event.key === "ArrowLeft") {
            showNextEvent("left");
        }
    });

    initDynamicFilters();
    renderCurrentEvent();
    renderSavedEvents();

}
document.addEventListener("DOMContentLoaded", initSwipe);
