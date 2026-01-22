//Cameron Webb - IS413 - Mission 3 Assignment
//Program.cs

using Mission_3Assignment;
using System;
using System.Diagnostics.Metrics;

//Initialize all variables
int selection;
string name;
string category;
int quantity = 0;
DateTime expirationDate = DateTime.MinValue;
bool loopVariable = true;
string input;
List<FoodItem> foodList = new List<FoodItem>();

//Main loop for program
while (loopVariable)
{
    Console.WriteLine("\nWelcome to your FoodItem list! Please select one of the following options by their corresponding number: ");
    Console.WriteLine("1. Add Food Items");
    Console.WriteLine("2. Delete Food Items");
    Console.WriteLine("3. Print List of Current Food Items");
    Console.WriteLine("4. Exit the Program");
    input = Console.ReadLine();

    //Check for valid input
    if (int.TryParse(input, out selection) && selection >= 1 && selection <= 4)
    {
        //Add Food Item
        if (selection == 1)
        {
            bool loopVariable2 = true;
            bool loopVariable3 = true;
            Console.WriteLine("\nWhat is the name of the food item?");
            name = Console.ReadLine();

            Console.WriteLine("What category is this food in?");
            category = Console.ReadLine();

            while (loopVariable2)
            {
                Console.WriteLine("What is the quantity of this food? (please format as a whole number)");
                string input2 = Console.ReadLine();
                if (int.TryParse(input2, out quantity) && quantity >= 0) //Added check to prevent negative quantities and not quantities
                {
                    loopVariable2 = false;
                }
                else
                {
                    Console.WriteLine("Please input a whole number.\n");
                }
            }

            while (loopVariable3)
            {
                Console.WriteLine("What is the expiration date? (please format with slashes like this MM/DD/YYYY)");
                string input3 = Console.ReadLine();
                if (DateTime.TryParse(input3, out expirationDate) && expirationDate >= DateTime.Today) //Added check to prevent past dates and not dates
                {
                    loopVariable3 = false;
                }
                else
                {
                    Console.WriteLine("Please input a date in the correct format.");
                    Console.WriteLine("Make sure the date is on or after Today's date. If it isn't, how about you just throw it away right now.\n");
                }
            }
            FoodItem food = new FoodItem(name, category, quantity, expirationDate);
            foodList.Add(food);
        }

        //Delete Food Item
        if (selection == 2)
        {
            Console.WriteLine("\nWrite the name of the food item you would like to delete.");
            string nameToDelete = Console.ReadLine();
            FoodItem itemToDelete = foodList.Find(f => f.name.Equals(nameToDelete, StringComparison.OrdinalIgnoreCase)); //Ignore case when searching for item to delete
            if (itemToDelete != null)
            {
                foodList.Remove(itemToDelete);
                Console.WriteLine($"{nameToDelete} has been removed from the list.");
            }
            else
            {
                Console.WriteLine($"No food item named '{nameToDelete}' was found");
            }

        }

        //Print Food Item List
        if (selection == 3)
        {
            Console.WriteLine("\nList of Current Food Items: ");
            foreach (FoodItem item in foodList)
            {
                Console.WriteLine($"Name: {item.name}\n\tCategory: {item.category}\n\tQuantity: {item.quantity}\n\tExpiration Date: {item.expirationDate}");
            }
        }

        //Exit Program
        if (selection == 4)
        {
            loopVariable = false;
        }
    }
    else
    {
        Console.WriteLine("Invalid input. Please try again.");
    }
}




