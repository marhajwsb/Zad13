public class ConcretePizzaBuilder : IPizzaBuilder
{
    private Pizza _pizza;

    public ConcretePizzaBuilder()
    {
        Reset();
    }

    public void Reset() => _pizza = new Pizza();

    public void SetDough() => _pizza.Dough = "Thin crust";

    public void AddMeat() => _pizza.Meat = "Salami";

    public void AddCheese() => _pizza.Cheese = "Mozzarella";

    public void AddVegetables() => _pizza.Vegetables = "Tomatoes, Olives";

    public void AddSpices() => _pizza.Spices = "Oregano";

    public Pizza GetPizza() => _pizza;
}