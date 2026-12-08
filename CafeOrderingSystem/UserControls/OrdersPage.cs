using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CafeOrderingSystem.Orders;
using CafeOrderingSystem.Products;

namespace CafeOrderingSystem.UserControls
{

    public partial class OrdersPage : UserControl
    {
        private OrderService service;
        private ProductService productService;

        public OrdersPage(OrderService orderService, ProductService productService)
        {
            InitializeComponent();
            service = orderService;
            this.productService = productService;
            RefreshProductList();
            RefreshGrid();
        }

        private void RefreshProductList()
        {
            try
            {
                cmbProduct.Items.Clear();

                List<ProductModel> products = productService.ViewProducts();

                foreach (ProductModel p in products)
                {
                    cmbProduct.Items.Add(p.FOODNAME);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the product list.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                ShowOrders(service.GetOrders());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load orders.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowOrders(List<OrderModel> orders)
        {
            dgvOrders.Rows.Clear();

            decimal totalSales = 0;

            foreach (OrderModel o in orders)
            {
                dgvOrders.Rows.Add(o.OrderId, o.CustomerId, o.ProductName, o.Quantity, o.TotalAmount);
                totalSales = totalSales + o.TotalAmount;
            }

            lblTotalSales.Text = "Total Sales: Rs. " + totalSales;
        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId;

                if (!int.TryParse(txtSearchCustomer.Text.Trim(), out customerId))
                {
                    MessageBox.Show("Please enter a valid Customer ID to search.",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<OrderModel> found = new List<OrderModel>();
                List<OrderModel> orders = service.GetOrders();

                foreach (OrderModel o in orders)
                {
                    if (o.CustomerId == customerId)
                    {
                        found.Add(o);
                    }
                }

                if (found.Count == 0)
                {
                    MessageBox.Show("No orders found for Customer ID " + customerId + ".",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    return;
                }

                ShowOrders(found);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not search orders.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
                txtOrderId.Text = row.Cells[0].Value.ToString();
                txtCustomerId.Text = row.Cells[1].Value.ToString();
                cmbProduct.Text = row.Cells[2].Value.ToString();
                txtQuantity.Text = row.Cells[3].Value.ToString();
                txtTotal.Text = row.Cells[4].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read that row.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                string name = cmbProduct.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please pick a product first.",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int quantity;

                if (!int.TryParse(txtQuantity.Text.Trim(), out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid Quantity first.",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductModel product = productService.SearchProduct(name);

                if (product == null)
                {
                    MessageBox.Show("Product Not Available! Type the Total Amount by hand instead.",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal total = product.FOODPRICE * quantity;
                txtTotal.Text = total.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not calculate the total.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int orderId;
                int customerId;
                int quantity;
                decimal totalAmount;

                if (!int.TryParse(txtOrderId.Text.Trim(), out orderId))
                {
                    MessageBox.Show("Please enter a valid Order ID (a whole number).",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtCustomerId.Text.Trim(), out customerId))
                {
                    MessageBox.Show("Please enter a valid Customer ID (a whole number).",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string productName = cmbProduct.Text.Trim();

                if (productName == "")
                {
                    MessageBox.Show("Please pick or type a Product Name.",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
                {
                    MessageBox.Show("Please enter a valid Quantity (a whole number).",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtTotal.Text.Trim(), out totalAmount))
                {
                    MessageBox.Show("Please enter a valid Total Amount (a number).",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OrderModel order = new OrderModel();
                order.OrderId = orderId;
                order.CustomerId = customerId;
                order.ProductName = productName;
                order.Quantity = quantity;
                order.TotalAmount = totalAmount;

                bool result = service.AddOrder(order);

                if (result)
                {
                    MessageBox.Show("Order Added Successfully!",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Order Not Added!",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the order.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtOrderId.Text.Trim(), out id))
                {
                    MessageBox.Show("Please enter the Order ID you want to delete (or click its row).",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Delete order ID " + id + "?",
                    "Delete Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                bool result = service.DeleteOrder(id);

                if (result)
                {
                    MessageBox.Show("Order Deleted Successfully!",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Order Not Found!",
                        "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the order.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshProductList();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not clear.\n\n" + ex.Message,
                    "Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtOrderId.Text = "";
            txtCustomerId.Text = "";
            cmbProduct.Text = "";
            txtQuantity.Text = "";
            txtTotal.Text = "";
        }
    }
}
