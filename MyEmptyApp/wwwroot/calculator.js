const form = document.querySelector("#calculator");
const result = document.querySelector("#result");
const output = document.querySelector("#value");
const details = document.querySelector("#details");
const format = new Intl.NumberFormat("uk-UA", { maximumSignificantDigits: 15 });

function parseNumber(id) {
  const input = document.querySelector(id).value.trim();
  // Перевіряємо весь рядок, щоб «12x» не сприймалося як 12.
  if (!/^[+-]?(?:\d+(?:[.,]\d*)?|[.,]\d+)$/.test(input)) return NaN;
  return Number(input.replace(",", "."));
}

const operations = {
  add: [ (a, b) => a + b, "+" ],
  subtract: [ (a, b) => a - b, "−" ],
  multiply: [ (a, b) => a * b, "×" ],
  divide: [ (a, b) => a / b, "÷" ]
};

function showError(message) {
  result.classList.add("has-error");
  output.value = "—";
  details.textContent = message;
}

form.addEventListener("submit", event => {
  event.preventDefault();
  const operation = event.submitter?.value ?? "add";
  const left = parseNumber("#left");
  const right = parseNumber("#right");
  if (!Number.isFinite(left) || !Number.isFinite(right)) {
    showError("Введіть два коректні числа.");
    return;
  }
  if (operation === "divide" && right === 0) {
    showError("На нуль ділити не можна.");
    return;
  }

  const [calculate, symbol] = operations[operation];
  const value = calculate(left, right);
  if (!Number.isFinite(value)) {
    showError("Результат виходить за межі підтримуваного діапазону.");
    return;
  }

  result.classList.remove("has-error");
  output.value = format.format(value);
  details.textContent = [format.format(left), symbol, format.format(right)].join(" ");
});
