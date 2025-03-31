using System;


public class Pizza
{
    public Pizza ()
    {

    }
    public int Id { get; set; }
    public string Name { get; set; }
    public string Topping { get; set; }

    public List<Topping> Toppings { get; set; }



}

public class Topping
{
    public string Pepperoni { get; set; }
    public string Sausage { get; set; }
    public string Onion { get; set; }
    public string Mushroom { get; set; }
    public string PizzaSauce { get; set; }
    public string BBQSauce { get; set; }
    public string WhiteSauce { get; set; }
    public string GreenPepper { get; set; }

    public string Ham { get; set; }
    public string Pineapple { get; set; }

    public string CanadianBacon { get; set; }
    public string Bacon { get; set; }


}