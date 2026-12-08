using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CafeOrderingSystem.Cart;
using CafeOrderingSystem.Orders;
using CafeOrderingSystem.Products;

namespace CafeOrderingSystem.UserControls
{

    public partial class CartPage : UserControl
    {
        private CartService service;
        private ProductService productService;
        private OrderService orderService;

        public CartPage(CartService cartService, ProductService productService, OrderService orderService)
        {
            InitializeComponent();
            service = cartService;
            this.productService = productService;
            this.orderService = orderService;
            RefreshProductList();
            RefreshGrid();
        }

        private void RefreshProductList()
        {
            try
            {
                string selected = "";

                if (cmbProduct.SelectedItem != null)
                {
                    selected = cmbProduct.SelectedItem.ToString();
                }

                cmbProduct.Items.Clear();

                List<ProductModel> products = productService.ViewProducts();

                foreach (ProductModel p in products)
                {
                    cmbProduct.Items.Add(p.FOODNAME);
                }

                if (cmbProduct.Items.Count > 0)
                {
                    if (selected != "" && cmbProduct.Items.Contains(selected))
                    {
                        cmbProduct.SelectedItem = selected;
                    }
                    else
                    {
                        cmbProduct.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the product list.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                dgvCart.Rows.Clear();

                List<CartModel> items = service.ViewCart();

                foreach (CartModel item in items)
                {
                    dgvCart.Rows.Add(item.FOODNAME, item.FOODPRICE, item.FOODSTOCK, item.SUBTOTAL);
                }

                lblTotal.Text = "Total Bill: Rs. " + service.CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the cart.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                DataGridViewRow row = dgvCart.Rows[e.RowIndex];
                string name = row.Cells[0].Value.ToString();

                if (cmbProduct.Items.Contains(name))
                {
                    cmbProduct.SelectedItem = name;
                }

                txtNewQuantity.Text = row.Cells[2].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read that row.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SelectedProductName()
        {
            if (cmbProduct.SelectedItem == null)
            {
                return "";
            }

            return cmbProduct.SelectedItem.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = SelectedProductName();

                if (name == "")
                {
                    MessageBox.Show("Please pick a product first. Add products in Product Management if the list is empty.",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int quantity;

                if (!int.TryParse(txtQuantity.Text.Trim(), out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid Quantity (a whole number, more than 0).",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool result = service.AddToCart(name, quantity);

                if (result)
                {
                    MessageBox.Show("Product Added to Cart Successfully!",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    RefreshProductList();
                }
                else
                {
                    MessageBox.Show("Product Not Available or Insufficient Stock!",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add to the cart.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string name = SelectedProductName();

                if (name == "")
                {
                    MessageBox.Show("Please pick a product first (or click its row in the cart).",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int quantity;

                if (!int.TryParse(txtNewQuantity.Text.Trim(), out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid New Quantity (a whole number, more than 0).",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool result = service.UpdateCartQuantity(name, quantity);

                if (result)
                {
                    MessageBox.Show("Cart Stock Updated Successfully!",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show("Product Not Found or Insufficient Stock!",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the cart.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                string name = SelectedProductName();

                if (name == "")
                {
                    MessageBox.Show("Please pick a product first (or click its row in the cart).",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Remove '" + name + "' from the cart?",
                    "Remove from Cart", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                bool result = service.RemoveFromCart(name);

                if (result)
                {
                    MessageBox.Show("Product Removed from Cart Successfully!",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    RefreshProductList();
                }
                else
                {
                    MessageBox.Show("Product Not Found in Cart!",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not remove from the cart.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshGrid();

                int total = service.CalculateTotal();
                int count = service.ViewCart().Count;

                if (count == 0)
                {
                    MessageBox.Show("Your Cart is Empty!",
                        "Customer Bill", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "========== CUSTOMER BILL ==========\n\nItems: " + count +
                        "\nTotal Bill: Rs. " + total,
                        "Customer Bill", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not show the bill.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (service.ViewCart().Count == 0)
                {
                    MessageBox.Show("Your Cart is Already Empty!",
                        "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Clear the whole cart? Product stock will be given back.",
                    "Clear Cart", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                service.ClearCart();

                MessageBox.Show("Cart Cleared Successfully!\n\nProduct Stock Has Been Restored!",
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshGrid();
                RefreshProductList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not clear the cart.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId;

                if (!int.TryParse(txtCustomerId.Text.Trim(), out customerId))
                {
                    MessageBox.Show("Please enter a valid Customer ID to place the order.",
                        "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<CartModel> items = service.ViewCart();

                if (items.Count == 0)
                {
                    MessageBox.Show("Your Cart is Empty! Add products first.",
                        "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Place this order for Customer ID " + customerId +
                    "?\nTotal Bill: Rs. " + service.CalculateTotal(),
                    "Place Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                int nextOrderId = 1;
                List<OrderModel> oldOrders = orderService.GetOrders();

                foreach (OrderModel o in oldOrders)
                {
                    if (o.OrderId >= nextOrderId)
                    {
                        nextOrderId = o.OrderId + 1;
                    }
                }

                int firstOrderId = nextOrderId;
                int totalBill = service.CalculateTotal();

                foreach (CartModel item in items)
                {
                    OrderModel order = new OrderModel();
                    order.OrderId = nextOrderId;
                    order.CustomerId = customerId;
                    order.ProductName = item.FOODNAME;
                    order.Quantity = item.FOODSTOCK;
                    order.TotalAmount = item.SUBTOTAL;
                    orderService.AddOrder(order);
                    nextOrderId = nextOrderId + 1;
                }

                service.CompleteCheckout();

                MessageBox.Show("Order Placed Successfully!\n\nOrder ID: " + firstOrderId +
                    " to " + (nextOrderId - 1) +
                    "\nCustomer ID: " + customerId +
                    "\nTotal Bill: Rs. " + totalBill,
                    "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshGrid();
                RefreshProductList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not place the order.\n\n" + ex.Message,
                    "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                List<CartModel> items = service.ViewCart();

                if (items.Count == 0)
                {
                    MessageBox.Show("Your Cart is Empty! Nothing to put on the receipt.",
                        "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                StreamWriter writer = new StreamWriter("receipt.txt", false);

                try
                {
                    writer.WriteLine("========== CAFE ORDERING SYSTEM ==========");
                    writer.WriteLine("Date: " + DateTime.Now.ToString());
                    writer.WriteLine("------------------------------------------");

                    foreach (CartModel item in items)
                    {
                        writer.WriteLine(item.FOODNAME + " x " + item.FOODSTOCK +
                            " @ Rs. " + item.FOODPRICE + " = Rs. " + item.SUBTOTAL);
                    }

                    writer.WriteLine("------------------------------------------");
                    writer.WriteLine("Total Bill: Rs. " + service.CalculateTotal());
                    writer.WriteLine("Thank you! Please visit again.");
                }
                finally
                {
                    writer.Close();
                }

                MessageBox.Show("Receipt saved to receipt.txt (beside the app).",
                    "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the receipt.\n\n" + ex.Message,
                    "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshProductList();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh.\n\n" + ex.Message,
                    "Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
