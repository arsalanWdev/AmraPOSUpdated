using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class ReceiptForm : Form
    {
        private Sale currentSale = null;
        private List<SaleItem> currentItems = new List<SaleItem>();
        private float printFontSize = 7F;
        private User currentUser = null;

        public ReceiptForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        public void SetSale(Sale sale, List<SaleItem> itemList)
        {
            currentSale = sale;
            currentItems = itemList;
            ShowReceipt();
        }

        private void ShowReceipt()
        {
            if (currentSale == null)
            {
                return;
            }

            ShopSettings settings = SettingsData.LoadSettings();

            string text = "";
            text = text + CenterText(settings.ShopName, 40) + Environment.NewLine;
            text = text + CenterText(settings.Address, 40) + Environment.NewLine;
            text = text + CenterText("Phone: " + settings.Phone, 40) + Environment.NewLine;
            text = text + "----------------------------------------" + Environment.NewLine;
            text = text + "Bill No: " + currentSale.SaleId + Environment.NewLine;
            text = text + "Date: " + currentSale.SaleDate.ToString("dd-MM-yyyy HH:mm") + Environment.NewLine;
            text = text + "Customer: " + currentSale.CustomerName + Environment.NewLine;
            text = text + "Payment: " + currentSale.PaymentMethod + Environment.NewLine;
            text = text + "----------------------------------------" + Environment.NewLine;
            text = text + "Item".PadRight(18) + "Qty".PadLeft(5) + "Price".PadLeft(9) + "Total".PadLeft(10) + Environment.NewLine;
            text = text + "----------------------------------------" + Environment.NewLine;

            for (int i = 0; i < currentItems.Count; i++)
            {
                SaleItem item = currentItems[i];
                text = text + ShortText(item.ProductName, 18).PadRight(18) + item.Quantity.ToString().PadLeft(5)
                    + item.Price.ToString("0.00").PadLeft(9) + item.Total.ToString("0.00").PadLeft(10)
                    + Environment.NewLine;
            }

            text = text + "----------------------------------------" + Environment.NewLine;
            text = text + "Sub Total".PadRight(28) + currentSale.SubTotal.ToString("0.00").PadLeft(14) + Environment.NewLine;
            text = text + "Discount".PadRight(28) + currentSale.DiscountAmount.ToString("0.00").PadLeft(14) + Environment.NewLine;
            text = text + "Tax".PadRight(28) + currentSale.TaxAmount.ToString("0.00").PadLeft(14) + Environment.NewLine;
            text = text + "TOTAL".PadRight(28) + currentSale.TotalAmount.ToString("0.00").PadLeft(14) + Environment.NewLine;
            text = text + "Received".PadRight(28) + currentSale.AmountReceived.ToString("0.00").PadLeft(14) + Environment.NewLine;
            text = text + "Change".PadRight(28) + currentSale.ChangeReturned.ToString("0.00").PadLeft(14) + Environment.NewLine;
            text = text + "----------------------------------------" + Environment.NewLine;
            text = text + "Currency: " + settings.Currency + Environment.NewLine;
            text = text + CenterText(settings.ReceiptFooter, 40) + Environment.NewLine;

            txtReceipt.Text = text;
        }

        private string CenterText(string text, int width)
        {
            string shortValue = ShortText(text, width);

            if (shortValue.Length >= width)
            {
                return shortValue;
            }

            int leftPadding = (width - shortValue.Length) / 2;
            return shortValue.PadLeft(shortValue.Length + leftPadding);
        }

        private string ShortText(string text, int length)
        {
            if (text.Length <= length)
            {
                return text;
            }

            return text.Substring(0, length);
        }

        private void btnSaveReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentSale == null)
                {
                    MessageBox.Show("Please select a bill first");
                    return;
                }

                string receiptFolder = Application.StartupPath + "\\Receipts";

                if (Directory.Exists(receiptFolder) == false)
                {
                    Directory.CreateDirectory(receiptFolder);
                }

                string filePath = receiptFolder + "\\receipt_" + currentSale.SaleId + ".txt";

                StreamWriter writer = new StreamWriter(filePath);
                writer.Write(txtReceipt.Text);
                writer.Close();

                lblStatus.Text = "Receipt saved: " + filePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Receipt could not be saved: " + ex.Message);
            }
        }

        private void btnPrint58_Click(object sender, EventArgs e)
        {
            PrintReceipt(58);
        }

        private void btnPrint80_Click(object sender, EventArgs e)
        {
            PrintReceipt(80);
        }

        private void PrintReceipt(int widthMm)
        {
            try
            {
                if (currentSale == null)
                {
                    MessageBox.Show("Please select a bill first");
                    return;
                }

                int paperWidth = 220;
                printFontSize = 7F;

                if (widthMm == 80)
                {
                    paperWidth = 300;
                    printFontSize = 8F;
                }

                PrintDocument printDocument = new PrintDocument();
                printDocument.DocumentName = "Amra POS Receipt";
                PaperSize paperSize = new PaperSize("Thermal" + widthMm, paperWidth, 900);
                printDocument.DefaultPageSettings.PaperSize = paperSize;
                printDocument.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                printDocument.PrintPage += new PrintPageEventHandler(this.printDocument_PrintPage);

                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                    lblStatus.Text = "Receipt sent to printer (" + widthMm + "mm paper)";
                    ActivityData.Log(GetUserName(), "Receipt printed for bill " + currentSale.SaleId);
                }

                printDocument.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Receipt could not be printed: " + ex.Message);
            }
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font printFont = new Font("Courier New", printFontSize);
            e.Graphics.DrawString(txtReceipt.Text, printFont, Brushes.Black, 5, 5);
            printFont.Dispose();
        }

        private string GetUserName()
        {
            if (currentUser == null)
            {
                return "Unknown";
            }

            return currentUser.UserName;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
