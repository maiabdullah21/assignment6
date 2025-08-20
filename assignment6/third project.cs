using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment6
{
    public abstract class Discount
    {
        public string Name { get; set; }

        public abstract decimal CalculateDiscount(decimal price, int quantity);
    }
    public class PercentageDiscount : Discount
    {
        private decimal percentage;

        public PercentageDiscount(decimal percentage)
        {
            this.percentage = percentage;
            Name = $"{percentage}% Discount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (percentage / 100);
        }
    }

    public class FlatDiscount : Discount
    {
        private decimal flatAmount;

        public FlatDiscount(decimal flatAmount)
        {
            this.flatAmount = flatAmount;
            Name = $"Flat Discount ${flatAmount}";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return flatAmount * Math.Min(quantity, 1); 
        }
    }

    public class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount()
        {
            Name = "Buy One Get One (50% off)";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return (price / 2) * (quantity / 2);
        }
    }
    /////////////////////////////////////

    public abstract class User
    {
        public string Name { get; set; }

        public abstract Discount GetDiscount();
    }

    public class RegularUser : User
    {
        public override Discount GetDiscount()
        {
            return new PercentageDiscount(5); 
        }
    }

    public class PremiumUser : User
    {
        public override Discount GetDiscount()
        {
            return new FlatDiscount(100); 
        }
    }

    public class GuestUser : User
    {
        public override Discount GetDiscount()
        {
            return null; 
        }
    }
}
