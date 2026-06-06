let currentEventIndex = 0;
let visibleEvents = [];

function renderCurrentEvent() {
    const event = visibleEvents[currentEventIndex];

    if (!event) {
        document.getElementById("eventCard").innerHTML = `
            <div class="event-card__body">
                <h3 class="event-card__title">Brak kolejnych wydarzeñ</h3>
                <p class="event-card__description">Zmieñ filtry albo wróæ póŸniej.</p>
            </div>
        `;

        document.getElementById("eventCounter").textContent = "0 / 0";
        return;
    }

    document.getElementById("eventName").textContent = event.name;
    document.getElementById("eventSportType").textContent = event.sportType;
    document.getElementById("eventMeta").textContent = `${event.city} - ${event.date}`;
    document.getElementById("eventDescription").textContent = event.description;
    document.getElementById("eventDifficulty").textContent = event.difficulty;
    document.getElementById("eventPrice").textContent = event.price;
    document.getElementById("eventCounter").textContent = `${currentEventIndex + 1} / ${visibleEvents.length}`;
}

function showNextEvent() {
    currentEventIndex += 1;

    if (currentEventIndex >= visibleEvents.length) {
        currentEventIndex = visibleEvents.length;
    }

    renderCurrentEvent();
}

function initSwipe() {
    visibleEvents = [...mockEvents];
    currentEventIndex = 0;

    const likeButton = document.getElementById("likeButton");
    const skipButton = document.getElementById("skipButton");

    if (!likeButton || !skipButton) {
        return;
    }

    likeButton.addEventListener("click", showNextEvent);
    skipButton.addEventListener("click", showNextEvent);

    renderCurrentEvent();
}