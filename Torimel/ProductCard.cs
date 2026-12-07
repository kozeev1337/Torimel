using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Torimel
{
    public partial class ProductCard : UserControl
    {
        private DataRow currentRow;

        public ProductCard()
        {
            InitializeComponent();
            this.Click += new EventHandler(ProductCard_Click);
            if (lblInfo != null) lblInfo.Click += new EventHandler(ProductCard_Click);
            if (lblPrice != null) lblPrice.Click += new EventHandler(ProductCard_Click);
            if (picImage != null) picImage.Click += new EventHandler(ProductCard_Click);
        }

        public void Bind(DataRow r)
        {
            currentRow = r;

            if (lblInfo != null) lblInfo.Text = r["ProductName"].ToString();
            if (lblPrice != null) lblPrice.Text = Convert.ToDecimal(r["Price"]).ToString("N0") + " ₽";

            if (picImage != null)
            {
                string imageName = r["ImageFileName"] as string;
                picImage.Image = LoadImage(imageName);
                picImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        public static Image LoadImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return LoadFallback();

            string path = Path.Combine(Application.StartupPath, "Resources", "Images", fileName);
            if (File.Exists(path)) return Image.FromFile(path);

            string projectPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\Resources\Images", fileName));
            if (File.Exists(projectPath)) return Image.FromFile(projectPath);

            return LoadFallback();
        }

        private static Image LoadFallback()
        {
            string fallback = Path.Combine(Application.StartupPath, "Resources", "Images", "picture.png");
            if (File.Exists(fallback)) return Image.FromFile(fallback);

            string projectFallback = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\Resources\Images", "picture.png"));
            if (File.Exists(projectFallback)) return Image.FromFile(projectFallback);

            return null;
        }

        private void ProductCard_Click(object sender, EventArgs e)
        {
            if (currentRow != null)
            {
                ProductForm productForm = new ProductForm(currentRow);
                productForm.Show();
                this.FindForm().Hide();
            }
        }

        private void lblInfo_Click(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void picImage_Click(object sender, EventArgs e)
        {

        }
    }
}
