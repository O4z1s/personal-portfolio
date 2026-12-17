// Search and category filter for the project cards.
document.addEventListener("DOMContentLoaded", function () {
    const searchInput = document.getElementById("project-search");
    const categorySelect = document.getElementById("project-category");
    const cards = document.querySelectorAll(".project-card");
    const noProjects = document.getElementById("no-projects");

    function filterProjects() {
        const searchText = searchInput.value.toLowerCase();
        const category = categorySelect.value;
        let visibleCount = 0;

        cards.forEach(function (card) {
            const name = card.dataset.name;
            const cardCategory = card.dataset.category;
            const matchesText = name.includes(searchText);
            const matchesCategory = category === "all" || category === cardCategory;

            if (matchesText && matchesCategory) {
                card.classList.remove("hidden");
                visibleCount++;
            } else {
                card.classList.add("hidden");
            }
        });

        noProjects.classList.toggle("hidden", visibleCount !== 0);
    }

    searchInput.addEventListener("input", filterProjects);
    categorySelect.addEventListener("change", filterProjects);
});
