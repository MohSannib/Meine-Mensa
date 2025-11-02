using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;

namespace MeineMensa.Web.Services
{
    public class OrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // --- Get all children of a guardian ---
        public IEnumerable<Student> GetChildrenOfGuardian(string guardianUserId)
        {
            var guardian = _unitOfWork.Guardians
                .GetFirstOrDefault(g => g.User.UserName == guardianUserId,
                    "Students.TopUps,Students.Orders.OrderMeals.Meal,Students.Orders.OrderDrinks.Drink,Students.BlockedItems");

            if (guardian == null)
                throw new Exception("Guardian not found.");

            return guardian.Students;
        }

        // --- Get total balance for a student ---
        public decimal GetTotalBalance(int studentId)
        {
            var student = _unitOfWork.Students
                .GetFirstOrDefault(s => s.Id == studentId, "TopUps");

            if (student == null) return 0;

            return student.TopUps.Sum(t => t.Amount);
        }

        // --- Get available meals for a student on a specific date ---
        public IEnumerable<MenuPlan> GetAvailableMealsForStudent(int studentId, DateTime date)
        {
            // 🔹 Get the student with their blocked items (meals/drinks)
            var student = _unitOfWork.Students
                .GetFirstOrDefault(s => s.Id == studentId, "BlockedItems");

            if (student == null)
                return new List<MenuPlan>();

            // 🔹 Get all menu plans for the selected date, including meal details
            var mealsForDate = _unitOfWork.MenuPlans.GetAll(
                mp => mp.Date.Date == date.Date,
                "Meal"
            );

            // 🔹 Exclude blocked meals for this student
            var blockedMealIds = student.BlockedItems
                .Where(b => b.MealId.HasValue)
                .Select(b => b.MealId.Value)
                .ToList();

            // 🔹 Filter meals:
            //     1. Not blocked
            //     2. Not closed (must be ordered at least 12 hours before)
            var availableMeals = mealsForDate
                .Where(mp =>
                    !blockedMealIds.Contains(mp.MealId) &&
                    DateTime.Now <= mp.Date.Date.AddHours(-12) // 12 hours before the meal day
                )
                .ToList();

            return availableMeals;
        }


        // --- Get available drinks for a student ---
        public IEnumerable<Drink> GetAvailableDrinksForStudent(int studentId)
        {
            // 🔹 Get the student with their blocked items
            var student = _unitOfWork.Students
                .GetFirstOrDefault(s => s.Id == studentId, "BlockedItems");

            if (student == null)
                return new List<Drink>();

            // 🔹 Get all available drinks from the system
            var drinks = _unitOfWork.Drinks.GetAll(d => d.IsAvailable, null);

            // 🔹 Exclude blocked drinks for this student
            var blockedDrinkIds = student.BlockedItems
                .Where(b => b.DrinkId.HasValue)
                .Select(b => b.DrinkId.Value)
                .ToList();

            // 🔹 Filter drinks: Not blocked
            var availableDrinks = drinks
                .Where(d => !blockedDrinkIds.Contains(d.Id))
                .ToList();

            return availableDrinks;
        }



        // --- Create an order for a student ---
        public void CreateOrder(int studentId, int mealId, int drinkId, int mealQuantity, int drinkQuantity, bool allowDebt)
        {
            // --- Get student and validate ---
            var student = _unitOfWork.Students.GetFirstOrDefault(s => s.Id == studentId, "TopUps");
            if (student == null)
                throw new Exception("Student not found.");

            var meal = _unitOfWork.Meals.GetFirstOrDefault(m => m.Id == mealId);
            var drink = _unitOfWork.Drinks.GetFirstOrDefault(d => d.Id == drinkId);
            if (meal == null || drink == null)
                throw new Exception("Meal or Drink not found.");

            // --- Validate ordering time (must be at least 12 hours before the day starts) ---
            var now = DateTime.Now;
            var startOfDay = DateTime.Today.AddDays(1); // next day start
            if (now > startOfDay.AddHours(-12))
                throw new Exception("Orders must be placed at least 12 hours before the meal day.");

            // --- Check available quantities ---
            if (meal.AvailableQuantity < mealQuantity)
                throw new Exception($"Not enough '{meal.Name}' available. Remaining: {meal.AvailableQuantity}");
            if (drink.AvailableQuantity < drinkQuantity)
                throw new Exception($"Not enough '{drink.Name}' available. Remaining: {drink.AvailableQuantity}");

            // --- Calculate total price ---
            var totalPrice = (meal.Price * mealQuantity) + (drink.Price * drinkQuantity);
            var totalBalance = student.TopUps.Sum(t => t.Amount);

            // --- Determine status based on balance ---
            var orderStatus = totalBalance >= totalPrice ? OrderStatus.Bezahlt :
                              (allowDebt ? OrderStatus.Offen :
                              throw new Exception("Insufficient balance and debt not allowed."));

            // --- Create order record ---
            var order = new Order
            {
                StudentId = studentId,
                OrderDate = DateTime.Now,
                Status = orderStatus
            };

            order.OrderMeals.Add(new OrderMeal
            {
                MealId = mealId,
                Quantity = mealQuantity,
                Price = meal.Price
            });

            order.OrderDrinks.Add(new OrderDrink
            {
                DrinkId = drinkId,
                Quantity = drinkQuantity,
                Price = drink.Price
            });

            _unitOfWork.Orders.Add(order);

            // --- Deduct from TopUps ---
            var remaining = totalPrice;
            foreach (var topUp in student.TopUps.OrderBy(t => t.Date))
            {
                if (remaining <= 0) break;
                if (topUp.Amount >= remaining)
                {
                    topUp.Amount -= remaining;
                    remaining = 0;
                }
                else
                {
                    remaining -= topUp.Amount;
                    topUp.Amount = 0;
                }
                _unitOfWork.Update(topUp);
            }

            // --- Deduct quantities from stock ---
            meal.AvailableQuantity -= mealQuantity;
            drink.AvailableQuantity -= drinkQuantity;
            _unitOfWork.Update(meal);
            _unitOfWork.Update(drink);

            // --- Record negative balance if debt allowed ---
            if (allowDebt && remaining > 0)
            {
                _unitOfWork.TopUps.Add(new TopUp
                {
                    StudentId = studentId,
                    Amount = -remaining,
                    Date = DateTime.Now
                });
            }

            // --- Save all changes ---
            _unitOfWork.Complete();
        }
    }
}
