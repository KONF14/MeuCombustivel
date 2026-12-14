namespace MeuCombustivel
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
                double Etanol = Convert.ToDouble(txt_etanol.Text);
                double Gasolina = Convert.ToDouble(txt_gasolina.Text);
                string msg = "";


                if (Etanol <= (Gasolina * 0.7))
                {
                    msg = "Etanol compensa mais!";

                }
                else
                {
                    msg = "Gasolina compensa mais!";
                }

                DisplayAlert("Resultado", msg, "Ok");

            }
            catch (Exception ex)
            {
                DisplayAlert("Ops",ex.Message,"Fechar");
            }
        }// FECHA METODO
    }//FECHA CLASS
}//FECHA NAMESPACE
