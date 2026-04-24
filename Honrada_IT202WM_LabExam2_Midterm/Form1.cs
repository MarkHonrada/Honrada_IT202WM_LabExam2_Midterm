using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Honrada_IT202WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeManageOrders();
        }

        public void price_item_TextValue(string mealName, string price)
        {
            PriceTB.Text = price;
        }

        public void quantityTxtBox()
        {
            if (string.IsNullOrWhiteSpace(QuantityTB.Text))
            {
                QuantityTB.Text = "1";
            }
        }



        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void fA1_CheckedChanged(object sender, EventArgs e)
        {
            if (fA1.Checked)
            {
                price_item_TextValue("10 pcs. Delicious Fried Chicken", "500.00");
                listBox1.Items.Add(fA1.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fA2_CheckedChanged(object sender, EventArgs e)
        {
            if (fA2.Checked)
            {
                price_item_TextValue("2 Large Fries", "150.00");
                listBox1.Items.Add(fA2.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fA3_CheckedChanged(object sender, EventArgs e)
        {
            if (fA3.Checked)
            {
                price_item_TextValue("1.5 Coke", "75.00");
                listBox1.Items.Add(fA3.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fA4_CheckedChanged(object sender, EventArgs e)
        {
            if (fA4.Checked)
            {
                price_item_TextValue("4 Side Dishes", "120.00");
                listBox1.Items.Add(fA4.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fA5_CheckedChanged(object sender, EventArgs e)
        {
            if (fA5.Checked)
            {
                price_item_TextValue("Special Pizza Delights", "500.00");
                listBox1.Items.Add(fA5.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fB1_CheckedChanged(object sender, EventArgs e)
        {
            if (fB1.Checked)
            {
                price_item_TextValue("4 cups Special Halo Halo Regular", "150.00");
                listBox1.Items.Add(fB1.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fB2_CheckedChanged(object sender, EventArgs e)
        {
            if (fB2.Checked)
            {
                price_item_TextValue("6 pcs. Delicious Fried Chicken", "400.00");
                listBox1.Items.Add(fB2.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fB3_CheckedChanged(object sender, EventArgs e)
        {
            if (fB3.Checked)
            {
                price_item_TextValue("1 Family Pack Carbonara", "200.00");
                listBox1.Items.Add(fB3.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }

        private void fB4_CheckedChanged(object sender, EventArgs e)
        {
            if (fB4.Checked)
            {
                price_item_TextValue("1 Family Pack Fries", "200.00");
                listBox1.Items.Add(fB4.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }   
        }

        private void fB5_CheckedChanged(object sender, EventArgs e)
        {
            if (fB5.Checked)
            {
                price_item_TextValue("1 Medium Hawaiian Pizza", "280.00");
                listBox1.Items.Add(fB5.Text + " - ₱" + PriceTB.Text);
                quantityTxtBox();
            }
        }
        private void InitializeManageOrders()
        {
            foreach (Control control in G5.Controls)
            {
                if (control is CheckBox chk)
                {
                    chk.CheckedChanged += (s, e) =>
                    {
                        if (chk.Checked)
                        {
                            price_item_TextValue(chk.Text, "250.00");
                            listBox1.Items.Add(chk.Text + " - ₱" + PriceTB.Text);
                            quantityTxtBox();
                        }
                    };
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double total = 0;
            int totalQuantity = 0;


            foreach (var item in listBox1.Items)
            {
                string itemString = item.ToString();

                int splitIndex = itemString.IndexOf('₱');
                if (splitIndex != -1)
                {
                    string priceString = itemString.Substring(splitIndex + 1).Trim();
                    if (double.TryParse(priceString, out double parsedPrice))
                    {
                        total += parsedPrice;
                        totalQuantity++;
                    }
                }
            }


            double discount = 0;
            if (double.TryParse(DiscountAmountTB.Text, out double parsedDiscount))
            {
                discount = parsedDiscount;
            }

            double discountedTotal = total - discount;
            if (discountedTotal < 0) discountedTotal = 0;


            TotalQuantityTB.Text = totalQuantity.ToString();
            TotalBillsTB.Text = total.ToString("0.00");
            DiscountedAmountTB.Text = discountedTotal.ToString("0.00");


            if (double.TryParse(CashGivenTB.Text, out double cashGiven))
            {
                double change = cashGiven - discountedTotal;
                ChangeTB.Text = change >= 0 ? change.ToString("0.00") : "Insufficient Cash";
            }
            else
            {
                ChangeTB.Text = "0.00";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Select an Item.", "Empty Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string receipt = "--- 4JEE RECEIPT ---\n\n";
            foreach (var item in listBox1.Items)
            {
                receipt += item.ToString() + "\n";
            }

            receipt += $"\nTotal Amount: ₱{TotalBillsTB.Text}";
            receipt += $"\nPayment Amount: ₱{CashGivenTB.Text}";
            receipt += $"\nChange: ₱{ChangeTB.Text}";
            receipt += "\n\nTransaction Complete. Thank You!";

            MessageBox.Show(receipt, "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Please select an item from the list to remove.", "Select Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PriceTB.Clear();
            QuantityTB.Clear();
            DiscountAmountTB.Clear();
            DiscountedAmountTB.Clear();
            TotalBillsTB.Clear();
            TotalQuantityTB.Clear();
            CashGivenTB.Clear();
            ChangeTB.Clear();

            listBox1.Items.Clear();
            foreach (Control c in G2.Controls)
                if (c is CheckBox chk) chk.Checked = false;

            foreach (Control c in G4.Controls)
                if (c is CheckBox chk) chk.Checked = false;

            foreach (Control c in G5.Controls)
                if (c is CheckBox chk) chk.Checked = false;

            gO1.Checked = false;
            gO2.Checked = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
