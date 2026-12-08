using System;
using System.Collections.Generic;

namespace CafeOrderingSystem.Products
{
    public class ProductService
    {
        private List<ProductModel> products = new List<ProductModel>();

        private ProductRepository repository = new ProductRepository();

        public void LoadProducts()
        {
            products = repository.LoadProducts();
        }

        public bool AddProduct(ProductModel product)
        {
            foreach (ProductModel p in products)
            {
                if (p.FOODNAME == product.FOODNAME)
                {
                    return false;
                }
            }

            products.Add(product);

            repository.SaveProducts(products);

            return true;
        }

        public ProductModel SearchProduct(string productName)
        {
            foreach (ProductModel product in products)
            {
                if (product.FOODNAME == productName)
                {

                    return product;
                }
            }

            return null;
        }

        public bool UpdateProduct(
            string productName,
            int newPrice,
            int newStock)
        {
            foreach (ProductModel product in products)
            {
                if (product.FOODNAME == productName)
                {
                    if (newPrice < 0 || newStock < 0)
                    {
                        return false;
                    }

                    product.FOODPRICE = newPrice;
                    product.FOODSTOCK = newStock;

                    repository.SaveProducts(products);

                    return true;
                }
            }

            return false;
        }

        public ProductModel FilterProduct(string productName)
        {
            foreach (ProductModel product in products)
            {
                if (product.FOODNAME.ToLower() == productName.ToLower() || product.FOODCATEGORY.ToLower() == productName.ToLower())
                {
                    return product;
                }
            }

            return null;
        }

        public List<ProductModel> GetProductsByCategory(string category)
        {
            List<ProductModel> result = new List<ProductModel>();

            foreach (ProductModel product in products)
            {
                if (product.FOODCATEGORY.ToLower() == category.ToLower())
                {
                    result.Add(product);
                }
            }

            return result;
        }

        public int CountLowStock(int limit)
        {
            int count = 0;

            foreach (ProductModel product in products)
            {
                if (product.FOODSTOCK < limit)
                {
                    count = count + 1;
                }
            }

            return count;
        }

        public bool DeleteProduct(string productName)
        {
            ProductModel productToDelete = null;

            foreach (ProductModel product in products)
            {
                if (product.FOODNAME == productName)
                {
                    productToDelete = product;
                    break;
                }
            }

            if (productToDelete != null)
            {
                products.Remove(productToDelete);

                repository.SaveProducts(products);

                return true;
            }

            return false;
        }

        public void SaveStock()
        {
            repository.SaveProducts(products);
        }

        public List<ProductModel> ViewProducts()
        {
            return products;
        }
    }
}
