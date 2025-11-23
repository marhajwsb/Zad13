public class Director
{
    private IPizzaBuilder _builder;

    public void SetBuilder(IPizzaBuilder builder)
    {
        _builder = builder;
    }


    public void BuildClassicPizza()
    {
        _builder.Reset();
        _builder.SetDough();
        _builder.AddCheese();
        _builder.AddSpices();
    }


    public void BuildMeatPizza()
    {
        _builder.Reset();
        _builder.SetDough();
        _builder.AddMeat();
        _builder.AddCheese();
        _builder.AddSpices();
    }


    public void BuildVegePizza()
    {
        _builder.Reset();
        _builder.SetDough();
        _builder.AddVegetables();
        _builder.AddCheese();
        _builder.AddSpices();
    }
}