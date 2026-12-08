using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CafeOrderingSystem.Customers;

namespace CafeOrderingSystem.UserControls
{

    public partial class CustomersPage : UserControl
    {
        private CustomerService service;

        public CustomersPage(CustomerService customerService)
        {
            InitializeComponent();
            service = customerService;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                dgvCustomers.Rows.Clear();

                List<CustomerModel> customers = service.GetCustomers();

                foreach (CustomerModel c in customers)
                {
                    dgvCustomers.Rows.Add(c.Customerid, c.CustomerName, c.CustomerPhoneNo, c.CustomerAddress);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load customers.\n\n" + ex.Message,
                    "Customers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtId.Text = row.Cells[0].Value.ToString();
                txtName.Text = row.Cells[1].Value.ToString();
                txtPhone.Text = row.Cells[2].Value.ToString();
                txtAddress.Text = row.Cells[3].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read that row.\n\n" + ex.Message,
                    "Customers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtId.Text.Trim(), out id))
                {
                    MessageBox.Show("Please enter a valid Customer ID (a whole number).",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string name = txtName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please enter a Customer Name.",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string phone = txtPhone.Text.Trim();

                if (!IsPhoneValid(phone))
                {
                    MessageBox.Show("Please enter a valid Phone No. (11 digits, starting with 0).",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CustomerModel customer = new CustomerModel();
                customer.Customerid = id;
                customer.CustomerName = name;
                customer.CustomerPhoneNo = phone;
                customer.CustomerAddress = txtAddress.Text.Trim();

                bool result = service.AddCustomer(customer);

                if (result)
                {
                    MessageBox.Show("Customer Added Successfully!",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Customer Not Added!",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the customer.\n\n" + ex.Message,
                    "Customers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtId.Text.Trim(), out id))
                {
                    MessageBox.Show("Please enter the Customer ID you want to delete (or click its row).",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Delete customer ID " + id + "?",
                    "Delete Customer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                bool result = service.DeleteCustomer(id);

                if (result)
                {
                    MessageBox.Show("Customer Deleted Successfully!",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Customer Not Found!",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the customer.\n\n" + ex.Message,
                    "Customers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsPhoneValid(string phone)
        {
            if (phone.Length != 11)
            {
                return false;
            }

            foreach (char c in phone)
            {
                if (c < 48 || c > 57)
                {
                    return false;
                }
            }

            return true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text.Trim().ToLower();

                if (search == "")
                {
                    MessageBox.Show("Please enter a Customer ID or Name to search.",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dgvCustomers.Rows.Clear();

                List<CustomerModel> customers = service.GetCustomers();
                int found = 0;

                foreach (CustomerModel c in customers)
                {
                    if (c.Customerid.ToString() == search || c.CustomerName.ToLower().Contains(search))
                    {
                        dgvCustomers.Rows.Add(c.Customerid, c.CustomerName, c.CustomerPhoneNo, c.CustomerAddress);
                        found = found + 1;
                    }
                }

                if (found == 0)
                {
                    MessageBox.Show("Customer Not Found!",
                        "Customers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not search.\n\n" + ex.Message,
                    "Customers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh.\n\n" + ex.Message,
                    "Customers", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    "Customers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
        }
    }
}
