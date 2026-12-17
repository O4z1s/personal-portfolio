// JavaScript used for the pages
document.addEventListener("DOMContentLoaded", function () {
    const year = document.getElementById("year");
    if (year) year.textContent = new Date().getFullYear();

    const welcome = document.getElementById("welcome-message");
    if (welcome) {
        const hour = new Date().getHours();
        let greeting = "Hello";
        if (hour < 12) greeting = "Good morning";
        else if (hour < 18) greeting = "Good afternoon";
        else greeting = "Good evening";
        welcome.textContent = greeting + "!!! Welcome to my portfolio!!!";
    }

    const moreButton = document.getElementById("more-button");
    const moreInfo = document.getElementById("more-info");
    if (moreButton && moreInfo) {
        moreButton.addEventListener("click", function () {
            moreInfo.classList.toggle("hidden");
        });
    }


    const aboutButton = document.getElementById("about-button");
    const aboutExtra = document.getElementById("about-extra");
    if (aboutButton && aboutExtra) {
        aboutButton.addEventListener("click", function () {
            aboutExtra.classList.toggle("hidden");
        });
    }

    const themeButton = document.getElementById("theme-button");
    if (themeButton) {
    themeButton.addEventListener("click", function () {
        document.body.classList.toggle("dark");
    });
    }

});
