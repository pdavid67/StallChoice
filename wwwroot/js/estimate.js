// Match the server's integer-cent arithmetic.
const units = document.getElementById("Units");
const price = document.getElementById("Price");
const cost = document.getElementById("Cost");
const profit = document.getElementById("profit");
const dollars = new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" });
function updateEstimate() {
    const valid = [units, price, cost].every(input => input.value !== "" && input.validity.valid);
    if (!valid) { profit.value = "—"; return; }
    const cents = Math.round(price.valueAsNumber * 100) - Math.round(cost.valueAsNumber * 100);
    profit.value = dollars.format(units.valueAsNumber * cents / 100);
}
for (const input of [units, price, cost]) input.addEventListener("input", updateEstimate);
updateEstimate();
