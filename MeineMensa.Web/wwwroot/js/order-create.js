document.addEventListener("DOMContentLoaded", function () {

    // --- Read data attributes from the view ---
    const studentId = document.body.dataset.studentid;
    const mealsUrl = document.body.dataset.mealsurl;
    const drinksUrl = document.body.dataset.drinksurl;

    const orderDate = document.getElementById("orderDate");
    const mealSelect = document.getElementById("mealSelect");
    const drinkSelect = document.getElementById("drinkSelect");
    const totalPrice = document.getElementById("totalPrice");
    const orderForm = document.getElementById("orderForm");

    // --- Set minimum selectable date to today ---
    const today = new Date().toISOString().split('T')[0];
    orderDate.min = today;

    // --- Load available meals for the selected date ---
    function loadMeals(date) {
        fetch(`${mealsUrl}?studentId=${studentId}&date=${date}`)
            .then(response => response.json())
            .then(data => {
                mealSelect.innerHTML = '<option value="">-- Select a Meal --</option>';

                if (!data || data.length === 0) {
                    mealSelect.innerHTML += '<option disabled>No meals available</option>';
                } else {
                    data.forEach(meal => {
                        mealSelect.innerHTML += `<option value="${meal.id}" data-price="${meal.price.toFixed(2)}">
                            ${meal.name} (${meal.price.toFixed(2)} €)</option>`;
                    });
                }
                updateTotal();
            })
            .catch(() => alert('Failed to load meals for the selected date.'));
    }

    // --- Load available drinks ---
    function loadDrinks() {
        fetch(`${drinksUrl}?studentId=${studentId}`)
            .then(response => response.json())
            .then(data => {
                drinkSelect.innerHTML = '<option value="">-- Select a Drink --</option>';

                if (!data || data.length === 0) {
                    drinkSelect.innerHTML += '<option disabled>No drinks available</option>';
                } else {
                    data.forEach(drink => {
                        drinkSelect.innerHTML += `<option value="${drink.id}" data-price="${drink.price.toFixed(2)}">
                            ${drink.name} (${drink.price.toFixed(2)} €)</option>`;
                    });
                }
                updateTotal();
            })
            .catch(() => alert('Failed to load drinks.'));
    }

    // --- Calculate total price dynamically ---
    function updateTotal() {
        const mealPrice = parseFloat(mealSelect.selectedOptions[0]?.dataset.price || 0);
        const drinkPrice = parseFloat(drinkSelect.selectedOptions[0]?.dataset.price || 0);
        const total = mealPrice + drinkPrice;
        totalPrice.textContent = total.toFixed(2) + ' €';
    }

    // --- Initial load ---
    loadMeals(orderDate.value);
    loadDrinks();

    // --- Reload meals when date changes ---
    orderDate.addEventListener("change", function () {
        if (orderDate.value < today) {
            alert("You cannot select a past date for ordering.");
            orderDate.value = today;
            return;
        }
        loadMeals(orderDate.value);
    });

    // --- Update total when meal or drink changes ---
    mealSelect.addEventListener("change", updateTotal);
    drinkSelect.addEventListener("change", updateTotal);

    // --- Validate form before submit ---
    orderForm.addEventListener("submit", function (e) {
        if (!mealSelect.value || !drinkSelect.value) {
            e.preventDefault();
            alert('Please select both a meal and a drink before placing an order.');
        }
    });
});
