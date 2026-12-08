using System;

namespace CafeOrderingSystem.Cart
{
    public class CartModel
    {
        private string foodname;

        private int foodprice;

        private int foodstock;

        public CartModel(string name, int price, int stock)
        {
            foodname = name;
            foodprice = price;
            foodstock = stock;
        }

        public string FOODNAME
        {
            get
            {

                return foodname;
            }
            set
            {

                foodname = value;
            }
        }

        public int FOODPRICE
        {

            get
            {

                return foodprice;
            }
            set
            {

                foodprice = value;
            }
        }

        public int FOODSTOCK
        {
            get
            {

                return foodstock;
            }
            set
            {

                foodstock = value;
            }
        }

        public int SUBTOTAL
        {
            get
            {

                return foodprice * foodstock;
            }
        }
    }
}
