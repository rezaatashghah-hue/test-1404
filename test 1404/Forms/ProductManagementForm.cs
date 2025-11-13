using BaseProjet.Models;
using BaseProjet.Services;
using BaseProjet.Interfaces;
namespace test_1404.Forms
{
    public partial class ProductManagementForm : Form
    {
       ProductService productService = new ProductService();
        Product product =new Product();
        public ProductManagementForm()
        {
            InitializeComponent();
        }

        private void addProductButton_Click(object sender, EventArgs e)
        {
           product.Name=nameTextBox.Text;
          product.Price =  Convert.ToDecimal( priceProductTextBox.Text);
          product.Inventory=  Convert.ToInt32(inventoryTextBox.Text);
          product.Model = modelProdectTextBox.Text;
            
          productService.Add(product);
            FillDataGrid(productService.GetAll());
            resetForm();

        }
            
        public void FillDataGrid (List<Product> myProduct)
        {
            productDataGridView.DataSource= null;
            productDataGridView.DataSource = myProduct;
            productDataGridView.Refresh();
        }
        public void resetForm()
        {
            nameTextBox.Text = null;
            priceProductTextBox.Text = null;
            inventoryTextBox.Text = null;   
            modelProdectTextBox.Text = null;

        }



    }
}
