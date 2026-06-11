//function initFilters() {
//    const sportTypeFilter = document.getElementById("sportTypeFilter");
//    const cityFilter = document.getElementById("cityFilter");
//    const difficultyFilter = document.getElementById("difficultyFilter");

//    if (!sportTypeFilter || !cityFilter || !difficultyFilter) {
//        return;
//    }

//    const filters = [sportTypeFilter, cityFilter, difficultyFilter];

//    filters.forEach((filter) => {
//        filter.addEventListener("change", () => {
//            visibleEvents = mockEvents.filter((event) => {
//                const matchesSportType = !sportTypeFilter.value || event.sportType === sportTypeFilter.value;
//                const matchesCity = !cityFilter.value || event.city === cityFilter.value;
//                const matchesDifficulty = !difficultyFilter.value || event.difficulty === difficultyFilter.value;

//                return matchesSportType && matchesCity && matchesDifficulty;
//            });

//            currentEventIndex = 0;
//            renderCurrentEvent();
//        });
//    });
//}