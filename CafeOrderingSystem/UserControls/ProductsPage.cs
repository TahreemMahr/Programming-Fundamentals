using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CafeOrderingSystem.Products;

namespace CafeOrderingSystem.UserControls
{

    public partial class ProductsPage : UserControl
    {
        private ProductService service;

        public ProductsPage(ProductService productService)
        {
            InitializeComponent();
            service = productService;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                ShowProducts(service.ViewProducts());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products.\n\n" + ex.Message,
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowProducts(List<ProductModel> products)
        {
            dgvProducts.Rows.Clear();

            foreach (ProductModel p in products)
            {
                int rowIndex = dgvProducts.Rows.Add(p.FOODNAME, p.FOODPRICE, p.FOODCATEGORY, p.FOODSTOCK, p.FILTERPRODUCT);

                if (p.FOODSTOCK < 5)
                {
                    dgvProducts.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    dgvProducts.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(150, 30, 30);
                }
            }

            lblLowStock.Text = "Low stock: " + service.CountLowStock(5) + " items";
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                string category = cmbFilterBy.Text.Trim();

                if (category == "")
                {
                    MessageBox.Show("Please pick a Category to filter by.",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<ProductModel> filtered = service.GetProductsByCategory(category);

                if (filtered.Count == 0)
                {
                    MessageBox.Show("No products found in '" + category + "'.",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ShowProducts(filtered);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not filter.\n\n" + ex.Message,
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtName.Text = row.Cells[0].Value.ToString();
                txtPrice.Text = row.Cells[1].Value.ToString();
                cmbCategory.Text = row.Cells[2].Value.ToString();
                txtStock.Text = row.Cells[3].Value.ToString();
                txtFilter.Text = row.Cells[4].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read that row.\n\n" + ex.Message,
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ReadPriceAndStock(out int price, out int stock)
        {
            price = 0;
            stock = 0;

            if (!int.TryParse(txtPrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("Please enter a valid Price (a whole number, 0 or more).",
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            {
                MessageBox.Show("Please enter a valid Stock (a whole number, 0 or more).",
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string category = cmbCategory.Text.Trim();
                string filter = txtFilter.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please enter a Food Name.",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (category == "")
                {
                    MessageBox.Show("Please enter or pick a Category.",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int price;
                int stock;

                if (!ReadPriceAndStock(out price, out stock))
                {
                    return;
                }

                if (filter == "")
                {
                    filter = category;
                }

                ProductModel product = new ProductModel(name, price, category, stock, filter);

                bool result = service.AddProduct(product);

                if (result)
                {
                    MessageBox.Show("Product Added Successfully!",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Product Already Exists!",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the product.\n\n" + ex.Message,
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please enter the Food Name you want to update (or click its row).",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int price;
                int stock;

                if (!ReadPriceAndStock(out price, out stock))
                {
                    return;
                }

                bool result = service.UpdateProduct(name, price, stock);

                if (result)
                {
                    MessageBox.Show("Product Updated Successfully!",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show("Product Not Found or Invalid Price / Stock!",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the product.\n\n" + ex.Message,
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please enter the Food Name you want to delete (or click its row).",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Delete '" + name + "'?",
                    "Delete Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                bool result = service.DeleteProduct(name);

                if (result)
                {
                    MessageBox.Show("Product Deleted Successfully!",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Product Not Available!",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the product.\n\n" + ex.Message,
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtSearch.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please enter a Food Name to search.",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductModel product = service.SearchProduct(name);

                if (product != null)
                {
                    txtName.Text = product.FOODNAME;
                    txtPrice.Text = product.FOODPRICE.ToString();
                    cmbCategory.Text = product.FOODCATEGORY;
                    txtStock.Text = product.FOODSTOCK.ToString();
                    txtFilter.Text = product.FILTERPRODUCT;

                    MessageBox.Show(
                        "Product Found!\n\nName: " + product.FOODNAME +
                        "\nPrice: Rs. " + product.FOODPRICE +
                        "\nCategory: " + product.FOODCATEGORY +
                        "\nStock: " + product.FOODSTOCK,
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Product Not Available!",
                        "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not search.\n\n" + ex.Message,
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            txtFilter.Text = "";
            txtSearch.Text = "";
            cmbCategory.Text = "";
        }
    }
}
