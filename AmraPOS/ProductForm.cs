using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class ProductForm : Form
    {
        private List<Product> productList = new List<Product>();
        private int selectedProductId = 0;
        private User currentUser = null;

        public ProductForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;

            if (user != null && user.Role != "Admin")
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnStockIn.Enabled = false;
                btnStockOut.Enabled = false;
            }
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProductList();
        }

        private void LoadProductList()
        {
            productList = ProductData.LoadProducts();
            SortByName(productList);
            ShowProducts(productList);
            ClearFields();
        }

        private void SortByName(List<Product> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - 1 - i; j++)
                {
                    if (list[j].Name.ToLower().CompareTo(list[j + 1].Name.ToLower()) > 0)
                    {
                        Product temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        private void ShowProducts(List<Product> list)
        {
            dgvProducts.Rows.Clear();

            for (int i = 0; i < list.Count; i++)
            {
                Product product = list[i];

                dgvProducts.Rows.Add(product.ProductId.ToString(), product.Name, product.Category,
                    product.Price.ToString("0.00"), product.Stock.ToString(), product.Barcode,
                    product.PurchasePrice.ToString("0.00"), product.MinStockLevel.ToString(),
                    product.GetStockStatus());
            }

            lblCount.Text = "Total Products: " + list.Count;
            ShowInventoryValue();
        }

        private void ShowInventoryValue()
        {
            double totalValue = 0;
            int lowStockCount = 0;
            int outOfStockCount = 0;

            for (int i = 0; i < productList.Count; i++)
            {
                totalValue = totalValue + productList[i].GetStockValue();

                if (productList[i].Stock <= 0)
                {
                    outOfStockCount = outOfStockCount + 1;
                }
                else if (productList[i].Stock <= productList[i].MinStockLevel)
                {
                    lowStockCount = lowStockCount + 1;
                }
            }

            lblInventoryValue.Text = "Total Inventory Value (purchase price): Rs " + totalValue.ToString("0.00");
            lblStockNote.Text = "Low Stock Products: " + lowStockCount
                + "     Out of Stock Products: " + outOfStockCount;
        }

        private int FindProductIndex(int productId)
        {
            for (int i = 0; i < productList.Count; i++)
            {
                if (productList[i].ProductId == productId)
                {
                    return i;
                }
            }

            return -1;
        }

        private double GetValidPrice()
        {
            double price = 0;

            if (double.TryParse(txtPrice.Text.Trim(), out price) == false)
            {
                return -1;
            }

            if (price <= 0)
            {
                return -1;
            }

            return price;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string category = txtCategory.Text.Trim();
                string barcode = txtBarcode.Text.Trim();
                double purchasePrice = 0;
                int stock = 0;
                int minStockLevel = 0;

                if (name == "" || category == "")
                {
                    MessageBox.Show("Name and category are required");
                    return;
                }

                double price = GetValidPrice();

                if (price == -1)
                {
                    MessageBox.Show("Please enter a valid price");
                    return;
                }

                if (double.TryParse(txtPurchasePrice.Text.Trim(), out purchasePrice) == false)
                {
                    MessageBox.Show("Please enter a valid purchase price");
                    return;
                }

                if (int.TryParse(txtStock.Text.Trim(), out stock) == false)
                {
                    MessageBox.Show("Please enter a valid stock quantity");
                    return;
                }

                if (int.TryParse(txtMinStock.Text.Trim(), out minStockLevel) == false)
                {
                    MessageBox.Show("Please enter a valid minimum stock level");
                    return;
                }

                if (stock < 0 || minStockLevel < 0 || purchasePrice < 0)
                {
                    MessageBox.Show("Stock, minimum stock and purchase price cannot be negative");
                    return;
                }

                if (ProductData.IsBarcodeUsed(productList, barcode, 0))
                {
                    MessageBox.Show("This barcode is already used by another product");
                    return;
                }

                int newId = ProductData.GetNextId(productList);
                Product newProduct = new Product(newId, name, category, price, stock,
                    barcode, purchasePrice, minStockLevel);

                productList.Add(newProduct);
                ProductData.SaveProducts(productList);

                ActivityData.Log(GetUserName(), "Product added: " + name);
                LoadProductList();
                MessageBox.Show("Product added successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while adding product: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedProductId == 0)
                {
                    MessageBox.Show("Please select a product from the grid first");
                    return;
                }

                int index = FindProductIndex(selectedProductId);

                if (index == -1)
                {
                    MessageBox.Show("Product not found in the list");
                    return;
                }

                string name = txtName.Text.Trim();
                string category = txtCategory.Text.Trim();
                string barcode = txtBarcode.Text.Trim();
                double purchasePrice = 0;
                int stock = 0;
                int minStockLevel = 0;

                if (name == "" || category == "")
                {
                    MessageBox.Show("Name and category are required");
                    return;
                }

                double price = GetValidPrice();

                if (price == -1)
                {
                    MessageBox.Show("Please enter a valid price");
                    return;
                }

                if (double.TryParse(txtPurchasePrice.Text.Trim(), out purchasePrice) == false)
                {
                    MessageBox.Show("Please enter a valid purchase price");
                    return;
                }

                if (int.TryParse(txtStock.Text.Trim(), out stock) == false)
                {
                    MessageBox.Show("Please enter a valid stock quantity");
                    return;
                }

                if (int.TryParse(txtMinStock.Text.Trim(), out minStockLevel) == false)
                {
                    MessageBox.Show("Please enter a valid minimum stock level");
                    return;
                }

                if (ProductData.IsBarcodeUsed(productList, barcode, selectedProductId))
                {
                    MessageBox.Show("This barcode is already used by another product");
                    return;
                }

                productList[index].Name = name;
                productList[index].Category = category;
                productList[index].Price = price;
                productList[index].Stock = stock;
                productList[index].Barcode = barcode;
                productList[index].PurchasePrice = purchasePrice;
                productList[index].MinStockLevel = minStockLevel;
                ProductData.SaveProducts(productList);

                ActivityData.Log(GetUserName(), "Product updated: " + name);
                LoadProductList();
                MessageBox.Show("Product updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating product: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedProductId == 0)
                {
                    MessageBox.Show("Please select a product from the grid first");
                    return;
                }

                int index = FindProductIndex(selectedProductId);

                if (index == -1)
                {
                    MessageBox.Show("Product not found in the list");
                    return;
                }

                DialogResult answer = MessageBox.Show("Do you want to delete this product?", "Confirm",
                    MessageBoxButtons.OKCancel);

                if (answer != DialogResult.OK)
                {
                    return;
                }

                string deletedName = productList[index].Name;
                productList.RemoveAt(index);
                ProductData.SaveProducts(productList);

                ActivityData.Log(GetUserName(), "Product deleted: " + deletedName);
                LoadProductList();
                MessageBox.Show("Product deleted successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting product: " + ex.Message);
            }
        }

        private int GetAdjustQuantity()
        {
            int quantity = 0;

            if (int.TryParse(txtAdjustQty.Text.Trim(), out quantity) == false)
            {
                return -1;
            }

            if (quantity <= 0)
            {
                return -1;
            }

            return quantity;
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            AdjustStock(true);
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            AdjustStock(false);
        }

        private void AdjustStock(bool increase)
        {
            try
            {
                if (selectedProductId == 0)
                {
                    MessageBox.Show("Please select a product from the grid first");
                    return;
                }

                int quantity = GetAdjustQuantity();

                if (quantity == -1)
                {
                    MessageBox.Show("Please enter a valid adjustment quantity");
                    return;
                }

                int index = FindProductIndex(selectedProductId);

                if (index == -1)
                {
                    MessageBox.Show("Product not found in the list");
                    return;
                }

                if (increase)
                {
                    productList[index].Stock = productList[index].Stock + quantity;
                }
                else
                {
                    if (quantity > productList[index].Stock)
                    {
                        MessageBox.Show("You cannot remove more than the available stock");
                        return;
                    }

                    productList[index].Stock = productList[index].Stock - quantity;
                }

                ProductData.SaveProducts(productList);
                ActivityData.Log(GetUserName(), "Stock adjusted for " + productList[index].Name);
                LoadProductList();
                MessageBox.Show("Stock updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while adjusting stock: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtCategory.Text = "";
            txtPrice.Text = "";
            txtPurchasePrice.Text = "";
            txtStock.Text = "";
            txtBarcode.Text = "";
            txtMinStock.Text = "";
            txtAdjustQty.Text = "";
            selectedProductId = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (searchText == "")
            {
                ShowProducts(productList);
                return;
            }

            List<Product> foundList = new List<Product>();

            for (int i = 0; i < productList.Count; i++)
            {
                string name = productList[i].Name.ToLower();
                string category = productList[i].Category.ToLower();
                string barcode = productList[i].Barcode.ToLower();

                if (name.Contains(searchText) || category.Contains(searchText) || barcode.Contains(searchText))
                {
                    foundList.Add(productList[i]);
                }
            }

            ShowProducts(foundList);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();
            List<Product> foundList = new List<Product>();

            for (int i = 0; i < productList.Count; i++)
            {
                if (productList[i].Name.ToLower().Contains(searchText))
                {
                    foundList.Add(productList[i]);
                }
            }

            ShowProducts(foundList);
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value);
            int index = FindProductIndex(productId);

            if (index == -1)
            {
                return;
            }

            selectedProductId = productId;
            txtName.Text = productList[index].Name;
            txtCategory.Text = productList[index].Category;
            txtPrice.Text = productList[index].Price.ToString("0.00");
            txtStock.Text = productList[index].Stock.ToString();
            txtBarcode.Text = productList[index].Barcode;
            txtPurchasePrice.Text = productList[index].PurchasePrice.ToString("0.00");
            txtMinStock.Text = productList[index].MinStockLevel.ToString();
        }

        private string GetUserName()
        {
            if (currentUser == null)
            {
                return "Unknown";
            }

            return currentUser.UserName;
        }
    }
}
