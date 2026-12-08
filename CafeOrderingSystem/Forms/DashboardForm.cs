using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CafeOrderingSystem.Products;
using CafeOrderingSystem.Customers;
using CafeOrderingSystem.Cart;
using CafeOrderingSystem.Orders;
using CafeOrderingSystem.UserControls;

namespace CafeOrderingSystem.Forms
{

    public partial class DashboardForm : Form
    {
        private ProductService productService;
        private CustomerService customerService;
        private CartService cartService;
        private OrderService orderService;

        public DashboardForm()
        {
            InitializeComponent();

            try
            {

                productService = new ProductService();
                customerService = new CustomerService();
                orderService = new OrderService();
                cartService = new CartService(productService);

                LoadAllData();
                LoadPage(new HomePage(productService, customerService, cartService, orderService));
                Highlight(btnHome);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the dashboard.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllData()
        {
            try
            {
                productService.LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                customerService.LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                cartService.LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                orderService.LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadPage(UserControl page)
        {
            try
            {
                List<UserControl> oldPages = new List<UserControl>();

                foreach (Control control in contentPanel.Controls)
                {
                    UserControl oldPage = control as UserControl;

                    if (oldPage != null)
                    {
                        oldPages.Add(oldPage);
                    }
                }

                foreach (UserControl oldPage in oldPages)
                {
                    contentPanel.Controls.Remove(oldPage);
                    oldPage.Dispose();
                }

                page.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(page);
                page.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open that page.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Highlight(Button active)
        {
            try
            {
                ResetButtons(panelMenu);
                active.UseVisualStyleBackColor = false;
                active.FlatStyle = FlatStyle.Flat;
                active.BackColor = Color.FromArgb(60, 60, 90);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not highlight the menu button.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetButtons(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                Button b = c as Button;

                if (b != null)
                {
                    b.UseVisualStyleBackColor = false;
                    b.FlatStyle = FlatStyle.Flat;
                    b.BackColor = Color.FromArgb(30, 30, 45);
                }

                if (c.HasChildren)
                {
                    ResetButtons(c);
                }
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPage(new HomePage(productService, customerService, cartService, orderService));
                Highlight(btnHome);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Home.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPage(new ProductsPage(productService));
                Highlight(btnProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Products.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPage(new CustomersPage(customerService));
                Highlight(btnCustomers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Customers.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPage(new CartPage(cartService, productService, orderService));
                Highlight(btnCart);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Cart.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPage(new OrdersPage(orderService, productService));
                Highlight(btnOrders);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Orders.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult answer = MessageBox.Show(
                    "Thank you for using Cafe Ordering System!\n\nDo you want to exit?",
                    "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not exit.\n\n" + ex.Message,
                    "Cafe Ordering System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
