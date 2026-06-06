let currentEventIndex = 0;
let visibleEvents = [];
let isAnimating = false;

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

    eventCard.innerHTML = `
        <div class="event-card__image">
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

function showNextEvent(direction) {
    if (isAnimating) {
        return;
    }

    const eventCard = document.getElementById("eventCard");

    if (!visibleEvents[currentEventIndex]) {
        return;
    }

    isAnimating = true;

    if (direction === "left") {
        eventCard.classList.add("event-card--swipe-left");
    }

    if (direction === "right") {
        eventCard.classList.add("event-card--swipe-right");
    }

    setTimeout(() => {
        currentEventIndex += 1;

        if (currentEventIndex >= visibleEvents.length) {
            currentEventIndex = visibleEvents.length;
        }

        renderCurrentEvent();
        isAnimating = false;
    }, 350);
}

function initSwipe() {
    visibleEvents = [...mockEvents];
    currentEventIndex = 0;

    const likeButton = document.getElementById("likeButton");
    const skipButton = document.getElementById("skipButton");

    if (!likeButton || !skipButton) {
        return;
    }

    likeButton.addEventListener("click", () => {
        showNextEvent("right");
    });

    skipButton.addEventListener("click", () => {
        showNextEvent("left");
    });

    renderCurrentEvent();
}