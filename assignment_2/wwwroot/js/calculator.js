// Variabler for å holde styr på nåværende inndata, operatører og tidligere resultater
let currentInput = "";
let currentOperator = null;
let previousResult = null;
let shouldResetDisplay = false;

// Oppdater displayet med nåværende inndata eller resultat
function updateDisplay(value) {
    document.getElementById("display").value = value;
}

// Funksjon for å legge til tall til inntastningen
function addNumber(number) {
    if (shouldResetDisplay) {
        currentInput = "";
        shouldResetDisplay = false;
    }
    currentInput += number;
    updateDisplay(currentInput);
}

// Funksjon for å legge til operatør
function setOperator(operator) {
    // Hvis det allerede finnes en operatør og det ikke er noe tall, oppdater operatøren
    if (currentOperator !== null && currentInput === "") {
        currentOperator = operator;  // Erstatt operatøren
        updateDisplay(previousResult + " " + operator);
        return;
    }

    // Hvis input er tom og det finnes et tidligere resultat, bruk det tidligere resultatet
    if (currentInput === "" && previousResult !== null) {
        currentInput = previousResult.toString();
    }

    // Hvis operatør allerede finnes, utfør beregningen først
    if (currentOperator !== null) {
        getResult();
    }

    currentOperator = operator;
    previousResult = parseFloat(currentInput);
    currentInput = "";
    updateDisplay(previousResult + " " + operator);
}


// Beregn resultatet av den nåværende inndataen og operatøren
function getResult() {
    if (currentOperator === null || currentInput === "") {
        return;
    }

    const currentNumber = parseFloat(currentInput);
    let result = previousResult;

    switch (currentOperator) {
        case "+":
            result += currentNumber;
            break;
        case "-":
            result -= currentNumber;
            break;
        case "*":
            result*= currentNumber;
            break;
        case "/":
            if (currentNumber !== 0) {
                result /= currentNumber;
            } else {
                updateDisplay("Error");
                resetCalculator();
                return;
            }
            break;
        default:
            return;
    }

    updateDisplay(result);
    previousResult = result;
    currentInput = "";
    currentOperator = null;
    shouldResetDisplay = true;
}

// Funksjon for å nullstille hele kalkulatoren
function clearAll() {
    currentInput = "";
    previousResult = null;
    currentOperator = null;
    updateDisplay("");
}

// Funksjon for å slette den nåværende inntastningen (CE-knappen)
// Funksjon for å slette den siste inntastningen (CE-knappen)
function clearEntry() {
    if (currentInput.length > 0) {
        currentInput = currentInput.slice(0, -1); // Fjern siste karakter
        updateDisplay(currentInput);
    } else if (currentOperator !== null && currentInput === "") {
        // Hvis det ikke er noen inntasting, fjern operatøren
        currentOperator = null;
        updateDisplay(previousResult); // Viser forrige resultat uten operatøren
    }
}


// Funksjon for å nullstille etter en feil eller ferdig beregning
function resetCalculator() {
    currentInput = "";
    currentOperator = null;
    previousResult = null;
    shouldResetDisplay = false;
}