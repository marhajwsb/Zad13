public class Pizza
    {
    public string Dough { get; set; }
    public string Meat { get; set; }
    public string Cheese { get; set; }
    public string Vegetables { get; set; }
    public string Spices { get; set; }


    public override string ToString()
    {
    return $"Pizza:\n Dough: {Dough}\n Meat: {Meat}\n Cheese: {Cheese}\n Vegetables: {Vegetables}\n Spices: {Spices}";
    }
}