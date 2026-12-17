// Checks the contact form in the browser. It does not send a message.
document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("contact-form");
    if (!form) return;

    form.addEventListener("submit", function (event) {
        event.preventDefault();

        const name = document.getElementById("full-name").value.trim();
        const email = document.getElementById("email").value.trim();
        const subject = document.getElementById("subject").value.trim();
        const message = document.getElementById("message").value.trim();
        const result = document.getElementById("form-result");
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const errors = [];

        if (name === "") errors.push("Please write your name.");
        if (email === "") errors.push("Please write your email.");
        else if (!emailPattern.test(email)) errors.push("Please write a valid email address.");
        if (subject === "") errors.push("Please put a subject.");
        if (message === "") errors.push("Please write a message.");

        if (errors.length > 0) {
            result.textContent = errors.join(" ");
            result.className = "message error";
        } else {
            result.textContent = "Thank you! Everything is A-Okay! (As this is just a simple project, the message didn't actually send to my inbox)";
            result.className = "message success";
            form.reset();
        }
    });
});
