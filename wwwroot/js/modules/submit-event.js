let submissionToastTimeout;

function showSubmissionToast(title, message, isError = false) {
    const toast = document.getElementById("submissionToast");
    if (!toast) {
        return;
    }
    toast.querySelector("h3").innerText = title;
    toast.querySelector("p").innerText = message;

    if (isError) {
        toast.style.backgroundColor = "#f8d7da"; 
        toast.style.color = "#721c24";
    } else {
        toast.style.backgroundColor = ""; 
        toast.style.color = "";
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
}

initSubmissionToast();