namespace MauiAppCombustivel
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double precoEtanol = Convert.ToDouble(txtPrecoEtanol.Text);
                double precoGasolina = Convert.ToDouble(txtPrecoGasolina.Text);
                string msg = "";
                if (precoEtanol <= 0.7 * precoGasolina)
                {
                    msg = "Abasteça com etanol";
                }
                else
                {
                    msg = "Abasteça com gasolina";
                }
                DisplayAlertAsync("Diagnóstico", msg, "Ok");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Algo deu Errado", ex.Message, "Sair");
            }
        }
    }
}
