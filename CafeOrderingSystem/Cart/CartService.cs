using System;
using System.Collections.Generic;
using CafeOrderingSystem.Products;

namespace CafeOrderingSystem.Cart
{
    public class CartService
    {
        private List<CartModel> cart = new List<CartModel>();

        private CartRepository repository = new CartRepository();

        private ProductService productService;

        public CartService(ProductService service)
        {
            productService = service;
        }

        public void LoadCart()
        {
            cart = repository.LoadCart();
        }

        public bool AddToCart(string productName, int quantity)
        {
            if (quantity <= 0)
            {

                return false;
            }

            ProductModel product = productService.SearchProduct(productName);

            if (product == null)
            {
                return false;
            }

            if (product.FOODSTOCK < quantity)
            {
                return false;
            }

            foreach (CartModel item in cart)
            {
                if (item.FOODNAME == productName)
                {
                    item.FOODSTOCK += quantity;

                    product.FOODSTOCK -= quantity;

                    productService.SaveStock();

                    repository.SaveCart(cart);

                    return true;
                }
            }

            CartModel newItem = new CartModel(
                product.FOODNAME,
                product.FOODPRICE,
                quantity
            );

            cart.Add(newItem);

            product.FOODSTOCK -= quantity;

            productService.SaveStock();

            repository.SaveCart(cart);

            return true;
        }

        public bool RemoveFromCart(string productName)
        {
            CartModel itemToRemove = null;

            foreach (CartModel item in cart)
            {
                if (item.FOODNAME == productName)
                {
                    itemToRemove = item;
                    break;
                }
            }

            if (itemToRemove != null)
            {

                ProductModel product =
                    productService.SearchProduct(productName);

                if (product != null)
                {
                    product.FOODSTOCK += itemToRemove.FOODSTOCK;

                    productService.SaveStock();
                }

                cart.Remove(itemToRemove);

                repository.SaveCart(cart);

                return true;
            }

            return false;
        }

        public bool UpdateCartQuantity(
            string productName,
            int newQuantity)
        {
            if (newQuantity <= 0)
            {
                return false;
            }

            foreach (CartModel item in cart)
            {
                if (item.FOODNAME == productName)
                {
                    ProductModel product =
                        productService.SearchProduct(productName);

                    if (product == null)
                    {
                        return false;
                    }

                    int difference = newQuantity - item.FOODSTOCK;

                    if (difference > 0 && product.FOODSTOCK < difference)
                    {
                        return false;
                    }

                    product.FOODSTOCK -= difference;

                    item.FOODSTOCK = newQuantity;

                    productService.SaveStock();

                    repository.SaveCart(cart);

                    return true;
                }
            }

            return false;
        }

        public List<CartModel> ViewCart()
        {
            return cart;
        }

        public int CalculateTotal()
        {
            int total = 0;

            foreach (CartModel item in cart)
            {

                total += item.SUBTOTAL;
            }

            return total;
        }

        public void ClearCart()
        {
            foreach (CartModel item in cart)
            {
                ProductModel product =
                    productService.SearchProduct(item.FOODNAME);

                if (product != null)
                {
                    product.FOODSTOCK += item.FOODSTOCK;
                }
            }

            productService.SaveStock();

            cart.Clear();

            repository.SaveCart(cart);
        }

        public void CompleteCheckout()

        {
            cart.Clear();

            repository.SaveCart(cart);
        }
    }
}
