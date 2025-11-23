var director = new Director();
var builder = new ConcretePizzaBuilder();


director.SetBuilder(builder);


Console.WriteLine("Classic Pizza");
director.BuildClassicPizza();
Console.WriteLine(builder.GetPizza());


Console.WriteLine("\nMeat Pizza");
director.BuildMeatPizza();
Console.WriteLine(builder.GetPizza());


Console.WriteLine("\nVege Pizza");
director.BuildVegePizza();
Console.WriteLine(builder.GetPizza());