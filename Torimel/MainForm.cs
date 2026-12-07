using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Torimel
{
    public partial class MainForm : Form
    {
        private DateTime thisMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        private bool pick;

        public MainForm(bool pick = false)
        {
            InitializeComponent();
            this.pick = pick;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dtCat = Db.Table(@"SELECT 0 AS Код_категории, 'Все категории' AS Название_категории 
                                             UNION ALL 
                                             SELECT Код_категории, Название_категории FROM Категории");
                cmbCat.DataSource = dtCat;
                cmbCat.DisplayMember = "Название_категории";
                cmbCat.ValueMember = "Код_категории";
            }
            catch { }

            if (cmbSort.Items.Count == 0)
                cmbSort.Items.AddRange(new object[] { "Без сортировки", "Цена ↑", "Цена ↓" });
            cmbSort.SelectedIndex = 0;

            bool isAuth = Session.IsAuth;
            txtSearch.Visible = isAuth;
            cmbSort.Visible = isAuth;
            cmbCat.Visible = isAuth;

            btnOrders.Visible = Session.IsStaff;

            LoadCatalog();
        }

        private void LoadCatalog()
        {
            try
            {
                string order = cmbSort.SelectedIndex == 1 ? "ORDER BY Price ASC"
                             : cmbSort.SelectedIndex == 2 ? "ORDER BY Price DESC"
                             : "ORDER BY p.Код_товара";

                int categoryId = 0;
                if (cmbCat.SelectedValue != null && cmbCat.SelectedValue != DBNull.Value)
                    int.TryParse(cmbCat.SelectedValue.ToString(), out categoryId);

                var t = Db.Table(@"SELECT p.Код_товара AS ProductId, p.Наименование AS ProductName, p.Производство AS Manufacturer, p.Состав AS Composition,
                      p.Описание AS Description, p.Изображение AS ImageFileName, c.Название_категории AS CategoryName,
                      ISNULL((SELECT SUM(Количество) FROM Товарные_позиции WHERE Код_товара = p.Код_товара), 0) AS Qty,
                      CASE WHEN EXISTS (SELECT 1 FROM Строки_заказов oi
                                        JOIN Заказы o ON o.Код_заказа = oi.Код_заказа
                                        JOIN Товарные_позиции si ON si.Код_позиции = oi.Код_позиции
                                        WHERE si.Код_товара = p.Код_товара AND o.Дата_заказа >= @a AND o.Дата_заказа < @b)
                           THEN p.Цена ELSE ROUND(p.Цена * 0.75, 2) END AS Price
                      FROM Товары p JOIN Категории c ON c.Код_категории = p.Код_категории
                      WHERE (p.Наименование LIKE @s OR p.Описание LIKE @s)
                        AND (@cat = 0 OR p.Код_категории = @cat) " + order,
                    "@a", thisMonth.AddMonths(-1), "@b", thisMonth,
                    "@s", "%" + txtSearch.Text + "%",
                    "@cat", categoryId);

                pnlCatalog.Controls.Clear();
                foreach (DataRow r in t.Rows)
                {
                    var card = new ProductCard();
                    card.Bind(r);
                    pnlCatalog.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки каталога: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadCatalog();
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => LoadCatalog();
        private void cmbCat_SelectedIndexChanged(object sender, EventArgs e) => LoadCatalog();

        private void btnCart_Click(object sender, EventArgs e)
        {
            if (Session.Cart.Count == 0)
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                CartForm cartForm = new CartForm();
                cartForm.Show();
                this.Hide();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (!pick)
            {
                Session.Clear();
                LoginForm login = new LoginForm();
                login.Show();
            }
            this.Close();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            new OrdersForm().ShowDialog();
        }
    }
}
