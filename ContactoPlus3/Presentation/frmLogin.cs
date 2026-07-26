using ContactosPlus.Shared;

namespace ContactosPlus
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void userControl11_ValidarTexto(object sender, string usuario)
        {
            MessageBox.Show($"usuario: {usuario}");
        }

        private void userControl11_ValidarTexto_1(object sender, string e)
        {
            MessageBox.Show($"Usuario: {e}");
        }
    }
}
       


      
      




