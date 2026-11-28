/* mobile-menu logic */

const menuButton = document.getElementById("menuButton");
const sidebar = document.getElementById("sidebar");

if(menuButton && sidebar) {
    menuButton.addEventListener("click", function () {
        sidebar.classList.toggle("open");
         menuButton.classList.toggle("open");
        menuButton.setAttribute("aria-expanded", sidebar.classList.contains("open"));
});

    document.addEventListener("click", function (event) {
        if(
            !sidebar.contains(event.target) &&
            !menuButton.contains(event.target)
        ) {
            sidebar.classList.remove("open");
            menuButton.classList.remove("open");
            menuButton.setAttribute("aria-expanded", "false");
        }
    });
}