using ContosoPizza.Models;

namespace ContosoPizza.Services
{
    public static class PizzaService
    {
        // In-memory list of pizzas
        static List<Pizza> Pizzas { get; }

        // Next available ID
        static int NextId = 5;

        // Static constructor
        static PizzaService()
        {
            Pizzas = new List<Pizza>
            {
                new Pizza
                {
                    Id = 1,
                    Name = "Classic Italian",
                    IsGlutenFree = false
                },

                new Pizza
                {
                    Id = 2,
                    Name = "Veggie",
                    IsGlutenFree = true
                },

                new Pizza
                {
                    Id = 3,
                    Name = "Pepperoni",
                    IsGlutenFree = false
                },

                // Assignment Requirement:
                // Additional pizza record
                new Pizza
                {
                    Id = 4,
                    Name = "BBQ Chicken",
                    IsGlutenFree = false
                }
            };
        }

        // ==========================================
        // GET ALL PIZZAS
        // ==========================================
        public static List<Pizza> GetAll()
        {
            return Pizzas;
        }

        // ==========================================
        // GET PIZZA BY ID
        // ==========================================
        public static Pizza? Get(int id)
        {
            return Pizzas.FirstOrDefault(p => p.Id == id);
        }

        // ==========================================
        // ADD NEW PIZZA
        // ==========================================
        public static void Add(Pizza pizza)
        {
            pizza.Id = NextId++;
            Pizzas.Add(pizza);
        }

        // ==========================================
        // UPDATE EXISTING PIZZA
        // ==========================================
        public static bool Update(Pizza pizza)
        {
            var existingPizza = Get(pizza.Id);

            if (existingPizza is null)
                return false;

            existingPizza.Name = pizza.Name;
            existingPizza.IsGlutenFree = pizza.IsGlutenFree;

            return true;
        }

        // ==========================================
        // DELETE PIZZA
        // ==========================================
        public static bool Delete(int id)
        {
            var pizza = Get(id);

            if (pizza is null)
                return false;

            Pizzas.Remove(pizza);

            return true;
        }
    }
}