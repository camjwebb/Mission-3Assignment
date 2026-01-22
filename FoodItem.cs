//Cameron Webb - IS413 - Mission 3 Assignment
//FootItem.cs

using System;
using System.Collections.Generic;
using System.Text;

namespace Mission_3Assignment
{
    internal class FoodItem
    {
        //Create all variables
        public string name;
        public string category;
        public int quantity;
        public DateTime expirationDate;

        //Create constructor 
        public FoodItem(string name, string category, int quantity, DateTime expirationDate)
        {
            this.name = name;
            this.category = category;
            this.quantity = quantity;
            this.expirationDate = expirationDate;
        }
    }
}
