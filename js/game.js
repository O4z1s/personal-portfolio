// Number guessing game: the randomizer chooses a number from 1 to 50, which changes after every new game.
document.addEventListener("DOMContentLoaded", function () {
    const guessInput = document.getElementById("guess");
    const guessButton = document.getElementById("guess-button");
    const newGameButton = document.getElementById("new-game-button");
    const gameMessage = document.getElementById("game-message");
    const attemptsText = document.getElementById("attempts");
    const bestScoreText = document.getElementById("best-score");

    let secretNumber = 0;
    let attempts = 0;
    let gameFinished = false;
    let bestScore = null;

    function startGame() {
        secretNumber = Math.floor(Math.random() * 50) + 1;
        attempts = 0;
        gameFinished = false;
        attemptsText.textContent = attempts;
        gameMessage.textContent = "New game started. Guess a number from 1 to 50!";
        gameMessage.className = "message";
        guessInput.value = "";
        guessInput.disabled = false;
        guessButton.disabled = false;
    }

    function checkGuess() {
        const guess = Number(guessInput.value);

        if (guessInput.value.trim() === "" || !Number.isInteger(guess) || guess < 1 || guess > 50) {
            gameMessage.textContent = "Please enter a whole number from 1 to 50.";
            gameMessage.className = "message error";
            return;
        }

        if (gameFinished) {
            gameMessage.textContent = "This game is finished. Press New Game to play again.";
            return;
        }

        attempts++;
        attemptsText.textContent = attempts;

        if (guess === secretNumber) {
            gameFinished = true;
            gameMessage.textContent = "You got it! The number was " + secretNumber + ".";
            gameMessage.className = "message success";
            if (bestScore === null || attempts < bestScore) bestScore = attempts;
            bestScoreText.textContent = bestScore;
            guessInput.disabled = true;
            guessButton.disabled = true;
        } else if (guess < secretNumber) {
            gameMessage.textContent = "Too low. Try a bigger number!";
            gameMessage.className = "message";
        } else {
            gameMessage.textContent = "Too high. Try a smaller number!";
            gameMessage.className = "message";
        }
        guessInput.select();
    }

    guessButton.addEventListener("click", checkGuess);
    guessInput.addEventListener("keydown", function (event) {
        if (event.key === "Enter") checkGuess();
    });
    newGameButton.addEventListener("click", startGame);

    startGame();
});
