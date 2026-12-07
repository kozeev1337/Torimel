using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace Torimel
{
    public partial class ProductForm : Form
    {
        private int productId;

        public ProductForm(DataRow r)
        {
            InitializeComponent();

            productId = Convert.ToInt32(r["ProductId"]);
            string name = r["ProductName"].ToString();
            decimal price = Convert.ToDecimal(r["Price"]);

            Text = "Torimel — " + name;
            lblName.Text = name;
            lblManufacturer.Text = "Производство: " + r["Manufacturer"];
            lblCategory.Text = "Категория: " + r["CategoryName"];
            lblPrice.Text = "Цена со скидкой: " + price.ToString("N0") + " ₽";
            lblComposition.Text = "Состав: " + r["Composition"];
            lblDescription.Text = "Описание: " + r["Description"];

            picImage.Image = ProductCard.LoadImage(r["ImageFileName"] as string);
            picImage.SizeMode = PictureBoxSizeMode.Zoom;

            var range = Db.Table(@"SELECT MIN(z.Размер) AS MinSize, MAX(z.Размер) AS MaxSize FROM Товарные_позиции s
                                   JOIN Размер z ON z.Код_размера = s.Код_размера WHERE s.Код_товара = @p", "@p", productId);

            if (range.Rows.Count > 0 && range.Rows[0]["MinSize"] != DBNull.Value)
                lblRange.Text = "Размерный ряд: " + ((decimal)range.Rows[0]["MinSize"]).ToString("0.#") + " – " + ((decimal)range.Rows[0]["MaxSize"]).ToString("0.#");
            else
                lblRange.Text = "Размерный ряд: нет данных";

            var sizes = Db.Table(@"SELECT s.Код_позиции AS StockItemId, z.Размер AS SizeValue, s.Количество AS Quantity 
                                   FROM Товарные_позиции s
                                   JOIN Размер z ON z.Код_размера = s.Код_размера
                                   WHERE s.Код_товара = @p AND s.Количество > 0 ORDER BY z.Размер", "@p", productId);

            cmbSize.DisplayMember = "SizeValue";
            cmbSize.ValueMember = "StockItemId";
            cmbSize.DataSource = sizes;

            btnAdd.Visible = Session.IsAuth && sizes.Rows.Count > 0;
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            var row = cmbSize.SelectedItem as DataRowView;
            if (row != null)
            {
                numQty.Maximum = Convert.ToInt32(row["Quantity"]);
                if (numQty.Value > numQty.Maximum)
                    numQty.Value = numQty.Maximum;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbSize.SelectedIndex == -1 || cmbSize.SelectedValue == null)
            {
                MessageBox.Show("Выберите размер!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numQty.Value == 0)
            {
                MessageBox.Show("Укажите количество!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int stockItemId = Convert.ToInt32(cmbSize.SelectedValue);
            int qty = Convert.ToInt32(numQty.Value);
            var row = cmbSize.SelectedItem as DataRowView;
            string size = row != null ? row["SizeValue"].ToString() : "";

            Session.Cart.Add(new CartItem
            {
                StockItemId = stockItemId,
                Name = lblName.Text,
                Size = size,
                Qty = qty,
                Price = Convert.ToDecimal(lblPrice.Text.Replace("Цена со скидкой: ", "").Replace(" ₽", ""))
            });

            MessageBox.Show("Товар добавлен в корзину", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms["MainForm"] != null)
                Application.OpenForms["MainForm"].Show();
            this.Close();
        }
    }
}
