using System;
using System.Windows.Forms;
using CafeOrderingSystem.Products;
using CafeOrderingSystem.Customers;
using CafeOrderingSystem.Cart;
using CafeOrderingSystem.Orders;

namespace CafeOrderingSystem.UserControls
{

    public partial class HomePage : UserControl
    {
        private ProductService productService;
        private CustomerService customerService;
        private CartService cartService;
        private OrderService orderService;

        public HomePage(ProductService productService, CustomerService customerService, CartService cartService, OrderService orderService)
        {
            InitializeComponent();
            this.productService = productService;
            this.customerService = customerService;
            this.cartService = cartService;
            this.orderService = orderService;
            RefreshCounts();
        }

        private void RefreshCounts()
        {
            try
            {
                lblProductsCount.Text = productService.ViewProducts().Count.ToString();
                lblCustomersCount.Text = customerService.GetCustomers().Count.ToString();
                lblCartTotal.Text = "Rs. " + cartService.CalculateTotal().ToString();
                lblOrdersCount.Text = orderService.GetOrders().Count.ToString();

                decimal totalSales = 0;

                foreach (CafeOrderingSystem.Orders.OrderModel o in orderService.GetOrders())
                {
                    totalSales = totalSales + o.TotalAmount;
                }

                lblSales.Text = "Total Sales: Rs. " + totalSales;
                lblLowStock.Text = "Low stock items: " + productService.CountLowStock(5);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the counts.\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh.\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
