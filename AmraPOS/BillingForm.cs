using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class BillingForm : Form
    {
        private List<Product> productList = new List<Product>();
        private List<Customer> customerList = new List<Customer>();
        private List<SaleItem> cartList = new List<SaleItem>();
        private double taxPercent = 5;
        private User currentUser = null;

        public BillingForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            txtDiscount.Text = "0";
            txtAmountReceived.Text = "0";

            if (cboPayment.Items.Count > 0)
            {
                cboPayment.SelectedIndex = 0;
            }

            LoadProductsAndCustomers();
            CalculateTotals();
        }

        private void LoadProductsAndCustomers()
        {
            productList = ProductData.LoadProducts();
            customerList = CustomerData.LoadCustomers();

            cboCustomer.Items.Clear();

            for (int i = 0; i < customerList.Count; i++)
            {
                cboCustomer.Items.Add(customerList[i].Name);
            }

            cboProduct.Items.Clear();

            for (int i = 0; i < productList.Count; i++)
            {
                cboProduct.Items.Add(productList[i].Name + "   Rs " + productList[i].Price);
            }

            if (cboCustomer.Items.Count > 0)
            {
                cboCustomer.SelectedIndex = 0;
            }

            if (cboProduct.Items.Count > 0)
            {
                cboProduct.SelectedIndex = 0;
                lblStockInfo.Text = "Stock: " + productList[0].Stock;
            }
        }

        private void ShowCart()
        {
            dgvCart.Rows.Clear();

            for (int i = 0; i < cartList.Count; i++)
            {
                SaleItem item = cartList[i];
                dgvCart.Rows.Add(item.ProductName, item.Price.ToString("0.00"),
                    item.Quantity.ToString(), item.Total.ToString("0.00"));
            }
        }

        private int FindCartIndex(int productId)
        {
            for (int i = 0; i < cartList.Count; i++)
            {
                if (cartList[i].ProductId == productId)
                {
                    return i;
                }
            }

            return -1;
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

        private int FindProductIndexByBarcode(string barcode)
        {
            for (int i = 0; i < productList.Count; i++)
            {
                if (productList[i].Barcode == barcode && barcode != "")
                {
                    return i;
                }
            }

            return -1;
        }

        private double GetDiscountPercent()
        {
            double discountPercent = 0;
            double.TryParse(txtDiscount.Text.Trim(), out discountPercent);

            if (discountPercent < 0)
            {
                discountPercent = 0;
            }

            if (discountPercent > 100)
            {
                discountPercent = 100;
            }

            return discountPercent;
        }

        private void FillSaleAmounts(Sale sale)
        {
            double subTotal = 0;

            for (int i = 0; i < cartList.Count; i++)
            {
                subTotal = subTotal + cartList[i].Total;
            }

            double discountPercent = GetDiscountPercent();
            double discountAmount = subTotal * discountPercent / 100;
            double taxAmount = (subTotal - discountAmount) * taxPercent / 100;

            sale.DiscountPercent = discountPercent;
            sale.TaxPercent = taxPercent;
            sale.SubTotal = subTotal;
            sale.DiscountAmount = discountAmount;
            sale.TaxAmount = taxAmount;
            sale.TotalAmount = subTotal - discountAmount + taxAmount;
        }

        private void CalculateTotals()
        {
            Sale tempSale = new Sale(0, 0, "", DateTime.Now);
            FillSaleAmounts(tempSale);

            lblSubTotal.Text = "Sub Total: Rs " + tempSale.SubTotal.ToString("0.00");
            lblDiscountValue.Text = "Discount: Rs " + tempSale.DiscountAmount.ToString("0.00");
            lblTax.Text = "Tax " + taxPercent + "%: Rs " + tempSale.TaxAmount.ToString("0.00");
            lblTotal.Text = "Total: Rs " + tempSale.TotalAmount.ToString("0.00");

            ShowChange(tempSale.TotalAmount);
        }

        private void ShowChange(double totalAmount)
        {
            if (cboPayment.SelectedIndex < 0)
            {
                return;
            }

            string paymentMethod = cboPayment.SelectedItem.ToString();

            if (paymentMethod != "Cash")
            {
                lblChangeValue.Text = "Change: Rs 0.00 (paid by " + paymentMethod + ")";
                return;
            }

            double amountReceived = 0;

            if (double.TryParse(txtAmountReceived.Text.Trim(), out amountReceived) == false)
            {
                amountReceived = 0;
            }

            if (amountReceived < totalAmount)
            {
                double remaining = totalAmount - amountReceived;
                lblChangeValue.Text = "Remaining: Rs " + remaining.ToString("0.00");
            }
            else
            {
                double change = amountReceived - totalAmount;
                lblChangeValue.Text = "Change: Rs " + change.ToString("0.00");
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboProduct.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a product first");
                    return;
                }

                int quantity = 0;

                if (int.TryParse(txtQuantity.Text.Trim(), out quantity) == false)
                {
                    MessageBox.Show("Please enter a valid quantity");
                    return;
                }

                if (quantity <= 0)
                {
                    MessageBox.Show("Quantity must be 1 or more");
                    return;
                }

                Product selectedProduct = productList[cboProduct.SelectedIndex];
                lblStockInfo.Text = "Stock: " + selectedProduct.Stock;

                if (AddItemToCart(selectedProduct, quantity) == false)
                {
                    return;
                }

                ShowCart();
                CalculateTotals();
                txtQuantity.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while adding item: " + ex.Message);
            }
        }

        private bool AddItemToCart(Product selectedProduct, int quantity)
        {
            if (quantity > selectedProduct.Stock)
            {
                MessageBox.Show("Not enough stock available. Available: " + selectedProduct.Stock);
                return false;
            }

            int foundIndex = FindCartIndex(selectedProduct.ProductId);

            if (foundIndex == -1)
            {
                double lineTotal = selectedProduct.Price * quantity;
                SaleItem newItem = new SaleItem(selectedProduct.ProductId, selectedProduct.Name,
                    selectedProduct.Price, quantity, lineTotal);
                cartList.Add(newItem);
                return true;
            }

            int newQuantity = cartList[foundIndex].Quantity + quantity;

            if (newQuantity > selectedProduct.Stock)
            {
                MessageBox.Show("Total quantity in the cart is more than the available stock");
                return false;
            }

            cartList[foundIndex].Quantity = newQuantity;
            cartList[foundIndex].Total = cartList[foundIndex].Price * newQuantity;
            return true;
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;

            try
            {
                string barcode = txtBarcode.Text.Trim();

                if (barcode == "")
                {
                    return;
                }

                int productIndex = FindProductIndexByBarcode(barcode);

                if (productIndex == -1)
                {
                    MessageBox.Show("No product found for this barcode: " + barcode);
                    txtBarcode.Text = "";
                    return;
                }

                Product product = productList[productIndex];

                if (product.Stock <= 0)
                {
                    MessageBox.Show("This product is out of stock");
                    txtBarcode.Text = "";
                    return;
                }

                if (AddItemToCart(product, 1))
                {
                    lblStockInfo.Text = "Stock: " + product.Stock;
                    ShowCart();
                    CalculateTotals();
                }

                txtBarcode.Text = "";
                txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while reading barcode: " + ex.Message);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Please select an item from the cart first");
                return;
            }

            int index = dgvCart.CurrentRow.Index;

            if (index < cartList.Count)
            {
                cartList.RemoveAt(index);
                ShowCart();
                CalculateTotals();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            cartList.Clear();
            ShowCart();
            CalculateTotals();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void txtAmountReceived_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void btnSaveSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboCustomer.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a customer first");
                    return;
                }

                if (cartList.Count == 0)
                {
                    MessageBox.Show("Cart is empty, please add products first");
                    return;
                }

                if (cboPayment.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a payment method");
                    return;
                }

                Customer customer = customerList[cboCustomer.SelectedIndex];
                List<Sale> saleList = SaleData.LoadSales();
                int newSaleId = SaleData.GetNextSaleId(saleList);

                Sale sale = new Sale(newSaleId, customer.CustomerId, customer.Name, DateTime.Now);
                FillSaleAmounts(sale);

                string paymentMethod = cboPayment.SelectedItem.ToString();
                sale.PaymentMethod = paymentMethod;

                if (paymentMethod == "Cash")
                {
                    double amountReceived = 0;

                    if (double.TryParse(txtAmountReceived.Text.Trim(), out amountReceived) == false)
                    {
                        MessageBox.Show("Please enter a valid amount received");
                        return;
                    }

                    if (amountReceived < sale.TotalAmount)
                    {
                        MessageBox.Show("Amount received is less than the total amount");
                        return;
                    }

                    sale.AmountReceived = amountReceived;
                    sale.ChangeReturned = amountReceived - sale.TotalAmount;
                }
                else
                {
                    sale.AmountReceived = sale.TotalAmount;
                    sale.ChangeReturned = 0;
                }

                SaleData.SaveSale(sale);
                SaleData.SaveSaleItems(cartList, sale.SaleId);

                for (int i = 0; i < cartList.Count; i++)
                {
                    int productIndex = FindProductIndex(cartList[i].ProductId);

                    if (productIndex != -1)
                    {
                        int remainingStock = productList[productIndex].Stock - cartList[i].Quantity;
                        productList[productIndex].Stock = remainingStock;
                    }
                }

                ProductData.SaveProducts(productList);
                ActivityData.Log(GetUserName(), "Sale #" + sale.SaleId + " of Rs "
                    + sale.TotalAmount.ToString("0.00") + " by " + paymentMethod);

                ReceiptForm receiptForm = new ReceiptForm();
                receiptForm.SetUser(currentUser);
                receiptForm.SetSale(sale, cartList);
                receiptForm.ShowDialog();

                cartList.Clear();
                txtDiscount.Text = "0";
                txtAmountReceived.Text = "0";
                LoadProductsAndCustomers();
                ShowCart();
                CalculateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving the bill: " + ex.Message);
            }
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
