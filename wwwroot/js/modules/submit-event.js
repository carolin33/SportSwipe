/*
let submissionToastTimeout;

function showSubmissionToast() {
    const toast = document.getElementById("submissionToast");

    if (!toast) {
        return;
    }

    toast.classList.add("is-visible");

    clearTimeout(submissionToastTimeout);

    submissionToastTimeout = setTimeout(() => {
        toast.classList.remove("is-visible");
    }, 4500);
}

function initSubmissionToast() {

    
    const toast = document.getElementById("submissionToast");
    const closeButton = document.getElementById("submissionToastClose");

    if (!toast || !closeButton) {
        return;
    }

    closeButton.addEventListener("click", () => {
        toast.classList.remove("is-visible");
        clearTimeout(submissionToastTimeout);
    });
}

function initSubmitEventForm() {
    const form = document.getElementById("submitEventForm");

    if (!form) {
        return;
    }

    form.addEventListener("submit", (event) => {
        event.preventDefault();

        const submittedEvent = {
            name: document.getElementById("submittedEventName").value.trim(),
            sportType: document.getElementById("submittedSportType").value,
            city: document.getElementById("submittedCity").value.trim(),
            date: document.getElementById("submittedDate").value,
            difficulty: document.getElementById("submittedDifficulty").value,
            price: document.getElementById("submittedPrice").value.trim(),
            description: document.getElementById("submittedDescription").value.trim(),
            registrationLink: document.getElementById("submittedLink").value.trim()
        };

        console.log("Submitted event waiting for admin approval:", submittedEvent);

        form.reset();
        showSubmissionToast();
    });

    initSubmissionToast();
   */
}