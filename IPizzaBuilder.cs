public interface IPizzaBuilder
{
    void Reset();
    void SetDough();
    void AddMeat();
    void AddCheese();
    void AddVegetables();
    void AddSpices();
    Pizza GetPizza();
}